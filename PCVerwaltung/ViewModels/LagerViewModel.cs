using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class LagerViewModel : ObservableObject
    {
        // Felder für die Eingangssammlungen
        private ObservableCollection<Case>? _cases;
        private ObservableCollection<CPU>? _cpus;
        private ObservableCollection<Mainboard>? _mainboards;
        private ObservableCollection<Ram>? _rams;
        private ObservableCollection<SSD>? _ssds;
        private ObservableCollection<Netzteil>? _netzteile;

        // Konstruktor mit Parametern
        public LagerViewModel(ObservableCollection<Case> cases, ObservableCollection<CPU> cpus, ObservableCollection<Mainboard> mainboards, ObservableCollection<Ram> rams, ObservableCollection<SSD> ssds, ObservableCollection<Netzteil> netzteile)
        {
            _cases = cases;
            _cpus = cpus;
            _mainboards = mainboards;
            _rams = rams;
            _ssds = ssds;
            _netzteile = netzteile;

            // Abonnieren der CollectionChanged-Ereignisse
            _cases.CollectionChanged += BeiSammlungGeaendert;
            _cpus.CollectionChanged += BeiSammlungGeaendert;
            _mainboards.CollectionChanged += BeiSammlungGeaendert;
            _rams.CollectionChanged += BeiSammlungGeaendert;
            _ssds.CollectionChanged += BeiSammlungGeaendert;
            _netzteile.CollectionChanged += BeiSammlungGeaendert;

            // Initialisierung durchführen
            Aktualisieren();
            BewegungenVerbinden(App.Lagerbewegungen);
        }

        // Parameterloser Konstruktor
        public LagerViewModel() : this(App.Cases, App.CPUs, App.Mainboards, App.Rams, App.SSDs, App.Netzteile)
        {
        }

        private void BeiSammlungGeaendert(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => Aktualisieren();

        // Methode zum Trennen der Abonnements
        public void Trennen()
        {
            BewegungenTrennen();
            if (_cases != null) _cases.CollectionChanged -= BeiSammlungGeaendert;
            if (_cpus != null) _cpus.CollectionChanged -= BeiSammlungGeaendert;
            if (_mainboards != null) _mainboards.CollectionChanged -= BeiSammlungGeaendert;
            if (_rams != null) _rams.CollectionChanged -= BeiSammlungGeaendert;
            if (_ssds != null) _ssds.CollectionChanged -= BeiSammlungGeaendert;
            if (_netzteile != null) _netzteile.CollectionChanged -= BeiSammlungGeaendert;
        }

        // Statische Typenliste
        public static readonly string[] Typen = { "Alle", "Gehäuse", "CPU", "Mainboard", "RAM", "SSD", "Netzteil" };

        // Observable Properties
        [ObservableProperty]
        private string _gewaehlterTyp = "Alle";

        [ObservableProperty]
        private string _suchtext = "";

        partial void OnGewaehlterTypChanged(string value)
        {
            Aktualisieren();
        }

        partial void OnSuchtextChanged(string value)
        {
            Aktualisieren();
        }
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NachbestellenCommand))]
        [NotifyPropertyChangedFor(nameof(NachbestellenHinweis))]
        private LagerZeile? _ausgewaehlteZeile;

        public string NachbestellenHinweis => AusgewaehlteZeile is null ? "Bitte zuerst ein Teil auswählen." : "Neue Bestellung mit diesem Teil anlegen";
        public event System.Action<Komponente, int>? NachbestellenAngefordert;

        [RelayCommand(CanExecute = nameof(KannNachbestellen))]
        private void Nachbestellen()
        {
            if (AusgewaehlteZeile is not null)
            {
                NachbestellenAngefordert?.Invoke(AusgewaehlteZeile.Teil, AusgewaehlteZeile.Vorschlagsmenge);
            }
        }

        private bool KannNachbestellen() => AusgewaehlteZeile is not null;
        // Zeilen-Collection
        public ObservableCollection<LagerZeile> Zeilen { get; } = new ObservableCollection<LagerZeile>();

        // Zusammenfassungseigenschaften (über alle Zeilen)
        [ObservableProperty]
        private int _anzahlUnterMindestbestand;

        [ObservableProperty]
        private string _hinweisText = "";

        [ObservableProperty]
        private decimal _gesamtLagerwert;

        [ObservableProperty]
        private string _gesamtLagerwertText = "";

        // Lagerwert pro Typ
        public ObservableCollection<TypLagerwert> LagerwertJeTyp { get; } = new ObservableCollection<TypLagerwert>();

        // Ereignisse
        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<int?>>? ZahlAbfragen;
        public event Func<string, string, Task<(int Bestand, string Bemerkung)?>>? KorrekturAbfragen;

        // Hilfsmethode für Meldungen
        private async Task MeldungAnzeigenAsync(string title, string message)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(title, message);
            }
        }

        // Hauptlogik zum Aktualisieren
        public void Aktualisieren()
        {
            // Alle Zeilen (ungefiltert) erstellen
            var alleZeilen = new System.Collections.Generic.List<LagerZeile>();

            if (_cases is not null)
                foreach (var item in _cases)
                    alleZeilen.Add(new LagerZeile("Gehäuse", item));

            if (_cpus is not null)
                foreach (var item in _cpus)
                    alleZeilen.Add(new LagerZeile("CPU", item));

            if (_mainboards is not null)
                foreach (var item in _mainboards)
                    alleZeilen.Add(new LagerZeile("Mainboard", item));

            if (_rams is not null)
                foreach (var item in _rams)
                    alleZeilen.Add(new LagerZeile("RAM", item));

            if (_ssds is not null)
                foreach (var item in _ssds)
                    alleZeilen.Add(new LagerZeile("SSD", item));

            if (_netzteile is not null)
                foreach (var item in _netzteile)
                    alleZeilen.Add(new LagerZeile("Netzteil", item));

            // Filterung anwenden
            var angezeigteZeilen = alleZeilen.Where(z =>
            {
                // Typ-Filter
                if (GewaehlterTyp != "Alle" && z.Typ != GewaehlterTyp)
                    return false;

                // Suchtext-Filter (case-insensitive Contains in Typ + Bezeichnung)
                if (!string.IsNullOrEmpty(Suchtext))
                {
                    var suchbegriff = Suchtext.ToLower();
                    if (!z.Typ.ToLower().Contains(suchbegriff) &&
                        !z.Bezeichnung.ToLower().Contains(suchbegriff))
                        return false;
                }

                return true;
            }).ToList();

            // Zeilen-Collection aktualisieren
            Zeilen.Clear();
            foreach (var zeile in angezeigteZeilen)
            {
                Zeilen.Add(zeile);
            }

            // Auswahl zurücksetzen
            AusgewaehlteZeile = null;

            // Zusammenfassung über ALLE Zeilen (unfiltered) berechnen
            AnzahlUnterMindestbestand = alleZeilen.Count(z => z.UnterMindestbestand);
            HinweisText = AnzahlUnterMindestbestand > 0
                ? $"{AnzahlUnterMindestbestand} Teile unter Mindestbestand"
                : "Alle Bestände ausreichend";

            GesamtLagerwert = alleZeilen.Sum(z => z.Lagerwert);
            GesamtLagerwertText = $"Gesamt: {GesamtLagerwert:0.00} €";

            // Lagerwert pro Typ (inkl. Null-Werte) neu aufbauen
            LagerwertJeTyp.Clear();
            foreach (var typ in Typen.Where(t => t != "Alle"))
            {
                var sum = alleZeilen.Where(z => z.Typ == typ).Sum(z => z.Lagerwert);
                LagerwertJeTyp.Add(new TypLagerwert(typ, sum));
            }
        }

        // Command: Zubuchen
        [RelayCommand]
        private async Task Zubuchen()
        {
            if (AusgewaehlteZeile is null)
            {
                await MeldungAnzeigenAsync("Hinweis", "Bitte zuerst eine Zeile auswählen.");
                return;
            }

            var teil = AusgewaehlteZeile.Teil;
            var ergebnis = ZahlAbfragen == null ? null : await ZahlAbfragen("Bestand zubuchen", $"{teil}\nAktueller Bestand: {teil.Bestand}\nMenge, die zugebucht werden soll (positive Zahl).");

            if (ergebnis is null)
                return;

            var menge = ergebnis.Value;
            if (menge <= 0)
            {
                await MeldungAnzeigenAsync("Hinweis", "Menge muss positiv sein.");
                return;
            }

            try
            {
                PCVerwaltung.Lagerbuchung.Zubuchen(teil, menge, Lagergrund.Zubuchung);
            }
            catch (ArgumentException ex)
            {
                await MeldungAnzeigenAsync("Fehler", ex.Message);
                return;
            }

            Aktualisieren();
        }

        // Command: Korrigieren
        [RelayCommand]
        private async Task Korrigieren()
        {
            if (AusgewaehlteZeile is null)
            {
                await MeldungAnzeigenAsync("Hinweis", "Bitte zuerst eine Zeile auswählen.");
                return;
            }

            var teil = AusgewaehlteZeile.Teil;
            var ergebnis = KorrekturAbfragen == null ? null : await KorrekturAbfragen("Bestand korrigieren", $"{teil}\nAktueller Bestand: {teil.Bestand}\nNeuen Bestand und eine Bemerkung angeben.");

            if (ergebnis is null)
                return;

            try
            {
                PCVerwaltung.Lagerbuchung.Korrigieren(teil, ergebnis.Value.Bestand, ergebnis.Value.Bemerkung);
            }
            catch (ArgumentException ex)
            {
                await MeldungAnzeigenAsync("Fehler", ex.Message);
                return;
            }

            Aktualisieren();
        }

    /// <summary>
    /// Event zum Anfordern des Zielpfades für den CSV-Export.
    /// </summary>
    public event Func<string, Task<string?>>? CsvZielAnfordern;

    /// <summary>
    /// Asynchroner Befehl zum Exportieren der Daten in eine CSV-Datei.
    /// </summary>
    [RelayCommand]
    private async Task Exportieren()
    {
        // Prüfen, ob der Event-Handler gesetzt ist
        if (CsvZielAnfordern == null)
            return;

        // Zielpfad anfordern
        var ziel = await CsvZielAnfordern("Lager.csv");

        // Prüfen, ob ein Pfad gewählt wurde
        if (ziel == null)
            return;

        try
        {
            // Anzahl der Einträge ermitteln
            var anzahl = Zeilen.Count;

            CsvExport.Schreiben(Zeilen, CsvExport.LagerSpalten, ziel);

            await MeldungAnzeigenAsync("Export", $"{anzahl} Einträge nach '{ziel}' exportiert.");
        }
        catch (System.IO.IOException ex)
        {
            await MeldungAnzeigenAsync("Export fehlgeschlagen", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await MeldungAnzeigenAsync("Export fehlgeschlagen", ex.Message);
        }
    }
    }
}
