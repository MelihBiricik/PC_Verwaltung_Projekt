using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using PCVerwaltung.Classes;
using SkiaSharp;

namespace PCVerwaltung.ViewModels
{
    public partial class AuswertungenViewModel : ObservableObject
    {
        private readonly ObservableCollection<Rechnung> _rechnungen;
        private readonly ObservableCollection<Lagerwertstand> _lagerwerte;
        private readonly Func<DateTime> _heute;
        private bool _setztDatum;
        private SKColor _saeulenfarbe = SKColors.SteelBlue;
        private SKColor _textfarbe = SKColors.Gray;
        private readonly bool _kompakt;

        public AuswertungenViewModel(ObservableCollection<Rechnung> rechnungen, Func<DateTime>? heute = null, ObservableCollection<Lagerwertstand>? lagerwerte = null, bool kompakt = false)
        {
            _rechnungen = rechnungen;
            _lagerwerte = lagerwerte ?? App.Lagerwerte;
            _heute = heute ?? (() => DateTime.Today);
            _kompakt = kompakt;

            // VoreinstellungAnwenden aktualisiert bereits; hier nur anmelden.
            _rechnungen.CollectionChanged += BeimRechnungenGeaendert;
            _lagerwerte.CollectionChanged += BeimRechnungenGeaendert;
            VoreinstellungAnwenden(Voreinstellung);
        }

        public ZeitraumVoreinstellung[] Voreinstellungen => Enum.GetValues<ZeitraumVoreinstellung>();

        [ObservableProperty]
        private ZeitraumVoreinstellung _voreinstellung = ZeitraumVoreinstellung.DiesesJahr;

        partial void OnVoreinstellungChanged(ZeitraumVoreinstellung value)
        {
            VoreinstellungAnwenden(value);
        }

        private void VoreinstellungAnwenden(ZeitraumVoreinstellung wert)
        {
            if (wert == ZeitraumVoreinstellung.Frei) return;
            var zeitraum = Zeitraum.Aus(wert, _heute());
            _setztDatum = true;
            VonDatum = zeitraum.Von;
            BisDatum = zeitraum.Bis;
            _setztDatum = false;
            Aktualisieren();
        }

        [ObservableProperty]
        private DateTimeOffset? _vonDatum;

        partial void OnVonDatumChanged(DateTimeOffset? value)
        {
            if (!_setztDatum)
            {
                if (Voreinstellung != ZeitraumVoreinstellung.Frei)
                {
                    Voreinstellung = ZeitraumVoreinstellung.Frei;
                }
                Aktualisieren();
            }
        }

        [ObservableProperty]
        private DateTimeOffset? _bisDatum;

        partial void OnBisDatumChanged(DateTimeOffset? value)
        {
            if (!_setztDatum)
            {
                if (Voreinstellung != ZeitraumVoreinstellung.Frei)
                {
                    Voreinstellung = ZeitraumVoreinstellung.Frei;
                }
                Aktualisieren();
            }
        }

        /// <summary>
        /// Gibt den gewählten Zeitraum zurück oder null, wenn Von nach Bis liegt.
        /// </summary>
        public Zeitraum? AktuellerZeitraum
        {
            get
            {
                var von = VonDatum?.Date;
                var bis = BisDatum?.Date;
                return von > bis ? null : new Zeitraum(von, bis);
            }
        }

        [ObservableProperty]
        private string _fehlerText = "";

        [ObservableProperty]
        private bool _hatDaten;

        [ObservableProperty]
        private ISeries[] _serien = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _xAchsen = { new Axis() };

        [ObservableProperty]
        private Axis[] _yAchsen = { new Axis() };

        [ObservableProperty]
        private bool _nachUmsatz;

        [ObservableProperty]
        private ISeries[] _teileSerien = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _teileXAchsen = { new Axis() };

        [ObservableProperty]
        private Axis[] _teileYAchsen = { new Axis() };

        [ObservableProperty]
        private bool _hatTeileDaten;

        [ObservableProperty]
        private ISeries[] _lagerSerien = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _lagerXAchsen = { new Axis() };

        [ObservableProperty]
        private Axis[] _lagerYAchsen = { new Axis() };

        [ObservableProperty]
        private bool _hatLagerwertDaten;

        [ObservableProperty]
        private ObservableCollection<Gewinnzeile> _gewinnZeilen = new();

        [ObservableProperty]
        private ISeries[] _gewinnSerien = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _gewinnXAchsen = { new Axis() };

        [ObservableProperty]
        private Axis[] _gewinnYAchsen = { new Axis() };

        [ObservableProperty]
        private bool _hatGewinnDaten;

        public void FarbenSetzen(SKColor saeulenfarbe, SKColor textfarbe)
        {
            _saeulenfarbe = saeulenfarbe;
            _textfarbe = textfarbe;
            Aktualisieren();
        }

        private void Aktualisieren()
        {
            var zeitraum = AktuellerZeitraum;
            FehlerText = zeitraum == null ? "Das Von-Datum darf nicht nach dem Bis-Datum liegen." : "";
            var gefiltert = zeitraum == null ? Enumerable.Empty<Rechnung>() : zeitraum.Filtern(_rechnungen);
            var monate = Umsatzauswertung.NachMonatGruppieren(gefiltert);

            // Neueste zuerst geliefert -> umdrehen für chronologische Reihenfolge
            monate.Reverse();

            Serien = new ISeries[]
            {
                new ColumnSeries<decimal> 
                { 
                    Name = "Umsatz netto", 
                    Values = monate.Select(m => m.SummeNetto).ToArray(), 
                    Fill = new SolidColorPaint(_saeulenfarbe) 
                }
            };

            var monatsnamen = monate.Select(m => m.Monatsname).ToArray();
            XAchsen = new Axis[] 
            { 
                new Axis 
                { 
                    Labels = monatsnamen, 
                    LabelsPaint = new SolidColorPaint(_textfarbe) 
                } 
            };

            YAchsen = new Axis[] 
            { 
                new Axis 
                { 
                    Labeler = value => value.ToString("N0") + " €", 
                    LabelsPaint = new SolidColorPaint(_textfarbe) 
                } 
            };

            HatDaten = monate.Count > 0;
            TeileAktualisieren(zeitraum);
            LagerwertAktualisieren(zeitraum);
            GewinnAktualisieren(gefiltert);
        }

        private void GewinnAktualisieren(IEnumerable<Rechnung> gefiltert)
        {
            GewinnZeilen = new ObservableCollection<Gewinnzeile>(Gewinnberechnung.Zeilen(gefiltert));
            var monate = Gewinnberechnung.NachMonat(gefiltert);
            GewinnSerien = new ISeries[] { new ColumnSeries<decimal> { Name = "Gewinn netto", Values = monate.Select(m => m.Gewinn).ToArray(), Fill = new SolidColorPaint(_saeulenfarbe) } };
            GewinnXAchsen = new Axis[] { new Axis { Labels = monate.Select(m => m.Monatsname).ToArray(), LabelsPaint = new SolidColorPaint(_textfarbe) } };
            GewinnYAchsen = new Axis[] { new Axis { Labeler = value => value.ToString("N0") + " €", LabelsPaint = new SolidColorPaint(_textfarbe) } };
            HatGewinnDaten = monate.Count > 0;
        }

        partial void OnNachUmsatzChanged(bool value)
        {
            TeileAktualisieren(AktuellerZeitraum);
        }

        private void TeileAktualisieren(Zeitraum? zeitraum)
        {
            // Im kompakten Modus: Top 5 nach Menge
            bool nachUmsatz = !_kompakt && NachUmsatz;
            int anzahl = _kompakt ? 5 : 10;

            // Liste mit Top-Teilen basierend auf Zeitraum und Umsatz/Mengen-Flag erstellen
            var liste = zeitraum == null
                ? new List<Teilumsatz>()
                : Verkaufsauswertung.TopTeile(_rechnungen, zeitraum, nachUmsatz, anzahl);

            // Liste umdrehen, damit die größten Balken oben sind (horizontaler Chart)
            liste.Reverse();

            // Serien für die Teile erstellen
            TeileSerien = new ISeries[]
            {
                new RowSeries<decimal>
                {
                    Name = nachUmsatz ? "Umsatz brutto" : "Menge",
                    Values = liste.Select(t => nachUmsatz ? t.Umsatz : (decimal)t.Menge).ToArray(),
                    Fill = new SolidColorPaint(_saeulenfarbe)
                }
            };

            // X-Achse für die Werte (Umsatz/Menge)
            TeileXAchsen = new Axis[]
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(_textfarbe),
                    Name = _kompakt ? null : (NachUmsatz ? "Umsatz brutto" : "Menge"),
                    Labeler = value => NachUmsatz ? value.ToString("N0") + " €" : value.ToString("N0"),
                    MinLimit = 0,
                    MinStep = nachUmsatz ? 0 : 1,
                    TextSize = _kompakt ? 11 : 16
                }
            };

            // Y-Achse für die Bezeichnungen (Teile)
            TeileYAchsen = new Axis[]
            {
                new Axis
                {
                    Labels = _kompakt ? liste.Select(t => Kuerzen(t.Bezeichnung, 17)).ToArray() : liste.Select(t => t.Bezeichnung).ToArray(),
                    LabelsPaint = new SolidColorPaint(_textfarbe),
                    MinStep = 1,
                    ForceStepToMin = true,
                    TextSize = _kompakt ? 11 : 16
                }
            };

            HatTeileDaten = liste.Count > 0;
        }

        /// <summary>Kürzt einen Text auf die maximale Länge; der Rest wird durch „…“ ersetzt.</summary>
        private static string Kuerzen(string text, int maxLaenge)
        {
            return text.Length <= maxLaenge ? text : text.Substring(0, maxLaenge) + "…";
        }

        private void LagerwertAktualisieren(Zeitraum? zeitraum)
        {
            var punkte = _lagerwerte
                .Where(w => zeitraum != null && zeitraum.Enthaelt(w.Datum))
                .OrderBy(w => w.Datum)
                .ToList();

            LagerSerien = new ISeries[]
            {
                new LineSeries<decimal>
                {
                    Name = "Lagerwert",
                    Values = punkte.Select(p => p.Wert).ToArray(),
                    Fill = null,
                    GeometrySize = 8,
                    Stroke = new SolidColorPaint(_saeulenfarbe) { StrokeThickness = 3 },
                    GeometryStroke = new SolidColorPaint(_saeulenfarbe) { StrokeThickness = 3 }
                }
            };

            LagerXAchsen = new Axis[]
            {
                new Axis
                {
                    Labels = punkte.Select(p => p.Datum.ToString("dd.MM.yyyy")).ToArray(),
                    LabelsPaint = new SolidColorPaint(_textfarbe)
                }
            };

            LagerYAchsen = new Axis[]
            {
                new Axis
                {
                    Labeler = value => value.ToString("N0") + " €",
                    LabelsPaint = new SolidColorPaint(_textfarbe)
                }
            };

            HatLagerwertDaten = punkte.Count >= 2;
        }

        public void Verbinden()
        {
            _rechnungen.CollectionChanged -= BeimRechnungenGeaendert;
            _rechnungen.CollectionChanged += BeimRechnungenGeaendert;
            _lagerwerte.CollectionChanged -= BeimRechnungenGeaendert;
            _lagerwerte.CollectionChanged += BeimRechnungenGeaendert;
            Aktualisieren();
        }

        private void BeimRechnungenGeaendert(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Aktualisieren();
        }

        public void Trennen()
        {
            _rechnungen.CollectionChanged -= BeimRechnungenGeaendert;
            _lagerwerte.CollectionChanged -= BeimRechnungenGeaendert;
        }
    }
}
