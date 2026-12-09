using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
                {
    public partial class RechnungViewModel : ObservableObject
    {
        // Felder
        private readonly Func<int> _zahlungszielTage;
        private readonly Func<Firma> _firma;
        private readonly ObservableCollection<Rechnung> _quelle;
        private readonly Action _komponentenSpeichern;

        // Konstruktor
        public RechnungViewModel(
            ObservableCollection<Rechnung> rechnungen,
            ObservableCollection<Kunde> kunden,
            ObservableCollection<PC> pcs,
            Func<int> zahlungszielTage,
            Func<Firma>? firma = null,
            Action? komponentenSpeichern = null)
        {
            _quelle = rechnungen;
            Kunden = kunden;
            PCs = pcs;
            _zahlungszielTage = zahlungszielTage;
            _firma = firma ?? (() => App.Firma);
            _komponentenSpeichern = komponentenSpeichern ?? PCVerwaltung.Persistenz.Datenspeicher.KomponentenSpeichern;
            Rechnungen = new ObservableCollection<Rechnung>();
            LaufzeitMonate = _firma().LaufzeitMonate;
            ListeAktualisieren();
            _quelle.CollectionChanged += (_, _) => ListeAktualisieren();
        }

        // Eigenschaften
        public ObservableCollection<Kunde> Kunden { get; }
        public ObservableCollection<PC> PCs { get; }
        public ObservableCollection<Rechnung> Rechnungen { get; }

        // Events
        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        // Hilfsmethoden für Events
        private async Task MeldungZeigenAsync(string titel, string nachricht)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, nachricht);
            }
        }

        private async Task<bool> BestaetigenAsync(string titel, string nachricht)
        {
            if (BestaetigungAnfordern != null)
            {
                return await BestaetigungAnfordern(titel, nachricht);
            }
            return false;
        }

        // Observable Properties
        [ObservableProperty]
        private Kunde? _ausgewaehlterKunde;

        [ObservableProperty]
        private PC? _ausgewaehlterPc;

        [ObservableProperty]
        private Finanzierung _ausgewaehlteZahlungsart = Finanzierung.Barkauf;

        [ObservableProperty]
        private decimal? _anzahl = 1;

        // Laufzeit in Monaten; wird im Konstruktor mit der Firmen-Vorgabe vorbelegt, null = Firmen-Vorgabe
        [ObservableProperty]
        private decimal? _laufzeitMonate;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(StornierenCommand))]
        private Rechnung? _ausgewaehlteRechnung;

        // Private Methode zum Aktualisieren der Liste
        private void ListeAktualisieren()
        {
            var sortierteRechnungen = _quelle.OrderByDescending(r => r.Datum).ThenByDescending(r => r.Rechnungsnummer).ToList();
            Rechnungen.Clear();
            foreach (var r in sortierteRechnungen)
            {
                Rechnungen.Add(r);
            }
        }

        /// <summary>
        /// Setzt die ausgewählte Rechnung.
        /// </summary>
        /// <param name="rechnung">Die auszuwählende Rechnung.</param>
        public void Auswaehlen(Rechnung rechnung)
        {
            AusgewaehlteRechnung = Rechnungen.FirstOrDefault(r => r == rechnung);
        }

        // Teilmethoden für abgeleitete Eigenschaften
        partial void OnAusgewaehlteRechnungChanged(Rechnung? value)
        {
            OnPropertyChanged(nameof(RechnungSichtbar));
            OnPropertyChanged(nameof(KannPdfSpeichern));
            OnPropertyChanged(nameof(KannStornieren));
            OnPropertyChanged(nameof(NummerText));
            OnPropertyChanged(nameof(DatumText));
            OnPropertyChanged(nameof(StornoHinweis));
            OnPropertyChanged(nameof(StornoHinweisSichtbar));
            OnPropertyChanged(nameof(KundeText));
            OnPropertyChanged(nameof(Positionen));
            OnPropertyChanged(nameof(ZwischensummeText));
            OnPropertyChanged(nameof(RabattSichtbar));
            OnPropertyChanged(nameof(RabattText));
            OnPropertyChanged(nameof(FaelligSichtbar));
            OnPropertyChanged(nameof(FaelligText));
            OnPropertyChanged(nameof(NettoText));
            OnPropertyChanged(nameof(MwstText));
            OnPropertyChanged(nameof(BruttoText));
            OnPropertyChanged(nameof(ZahlungsartText));
        }

        // Derived Properties
        public bool RechnungSichtbar => AusgewaehlteRechnung != null;
        public bool KannPdfSpeichern => AusgewaehlteRechnung != null;
        public bool KannStornieren => AusgewaehlteRechnung != null && Rechnung.KannStorniertWerden(AusgewaehlteRechnung, _quelle);

        public string NummerText => AusgewaehlteRechnung != null ? $"Rechnungsnummer: {AusgewaehlteRechnung.Rechnungsnummer}" : "";
        public string DatumText => AusgewaehlteRechnung != null ? $"Datum: {AusgewaehlteRechnung.Datum:dd.MM.yyyy}" : "";
        public string StornoHinweis
        {
            get
            {
                if (AusgewaehlteRechnung == null) return "";
                if (AusgewaehlteRechnung.IstStorno) return $"Storno zu {AusgewaehlteRechnung.StornoVon}";
                if (Rechnung.StornoSuchen(AusgewaehlteRechnung, _quelle) is Rechnung s) return $"storniert durch {s.Rechnungsnummer}";
                return "";
            }
        }
        public bool StornoHinweisSichtbar => StornoHinweis.Length > 0;

        public string KundeText
        {
            get
            {
                if (AusgewaehlteRechnung?.Kunde is not Kunde k) return "";
                var lines = new List<string>
                {
                    $"{k.Vorname} {k.Nachname}".Trim(),
                    k.Strasse,
                    $"{k.Plz} {k.Ort}".Trim()
                };
                return string.Join(Environment.NewLine, lines.Where(s => !string.IsNullOrWhiteSpace(s)));
            }
        }

        public IEnumerable<Rechnungsposition> Positionen => AusgewaehlteRechnung?.Positionen ?? Array.Empty<Rechnungsposition>();
        public string ZwischensummeText => AusgewaehlteRechnung != null ? $"Zwischensumme ({AusgewaehlteRechnung.Anzahl} ×): {AusgewaehlteRechnung.Zwischensumme:0.00} €" : "";
        public bool RabattSichtbar => AusgewaehlteRechnung?.RabattProzent > 0;
        public string RabattText => AusgewaehlteRechnung != null ? AusgewaehlteRechnung.RabattText : "";
        public bool FaelligSichtbar => AusgewaehlteRechnung?.Faellig.HasValue ?? false;
        public string FaelligText => AusgewaehlteRechnung != null && AusgewaehlteRechnung.Faellig.HasValue ? $"Zahlbar bis {AusgewaehlteRechnung.Faellig:dd.MM.yyyy}" : "";
        public string NettoText => AusgewaehlteRechnung != null ? $"Netto: {AusgewaehlteRechnung.Nettosumme:0.00} €" : "";
        public string MwstText => AusgewaehlteRechnung != null ? $"MwSt 19 %: {AusgewaehlteRechnung.Mehrwertsteuer:0.00} €" : "";
        public string BruttoText => AusgewaehlteRechnung != null ? $"Brutto: {AusgewaehlteRechnung.Bruttosumme:0.00} €" : "";
        public string ZahlungsartText => AusgewaehlteRechnung != null ? ZahlungsartBeschreiben(AusgewaehlteRechnung) : "";

        private static string ZahlungsartBeschreiben(Rechnung r)
        {
            if (!r.IstFinanzierung)
            {
                return $"Zahlungsart: {r.Finanzierung}";
            }
            return $"Zahlungsart: {r.Finanzierung} ({r.LaufzeitMonate} Monate à {r.MonatlicheRate:0.00} €, Zins {r.Jahreszins:0.##} %, Endpreis {r.Endpreis:0.00} €)";
        }

        // Eigenschaften für Zahlungsart-Logik
        public bool IstBarkauf
        {
            get => AusgewaehlteZahlungsart == Finanzierung.Barkauf;
            set
            {
                if (value)
                    AusgewaehlteZahlungsart = Finanzierung.Barkauf;
            }
        }

        public bool IstFinanzierungGewaehlt
        {
            get => AusgewaehlteZahlungsart == Finanzierung.Finanzierung;
            set
            {
                if (value)
                    AusgewaehlteZahlungsart = Finanzierung.Finanzierung;
            }
        }

        // Kennzeichen für Finanzierungseinschränkungen
        public bool FinanzierungGesperrt => AusgewaehlterKunde?.Ranking == Ranking.LOW;
        public string FinanzierungHinweis => "Kunden mit Ranking LOW dürfen nur bar zahlen.";

        public bool VorschauBarkaufSichtbar => IstBarkauf;
        public bool VorschauFinanzierungSichtbar => IstFinanzierungGewaehlt;

        // Berechnungslogik für Vorschau
        private decimal VorschauBetrag => IstTeileModus ? TeileSumme : (AusgewaehlterPc?.Gesamtpreis ?? 0m) * Math.Truncate(Anzahl ?? 1m);
        private decimal VorschauRabattProzent => AusgewaehlterKunde == null ? 0m : _firma().RabattFuer(AusgewaehlterKunde.Ranking);
        private decimal VorschauLaufzeit => Math.Truncate(LaufzeitMonate ?? _firma().LaufzeitMonate);
        private Preisvorschau Vorschau => new(VorschauBetrag, VorschauRabattProzent, _firma().Jahreszins, VorschauLaufzeit);

        // Text-Properties für Vorschau
        public string VorschauBarkaufpreisText => Vorschau.BarkaufpreisText;
        public string VorschauRabattText => Vorschau.RabattText;
        public string VorschauKundenpreisText => Vorschau.KundenpreisText;
        public string VorschauZinssatzText => Vorschau.ZinssatzText;
        public string VorschauRateText => Vorschau.RateText;
        public string VorschauEndpreisText => Vorschau.EndpreisText;
        // Methode zur Aktualisierung der Vorschau
        private void VorschauAktualisieren()
        {
            OnPropertyChanged(nameof(IstBarkauf));
            OnPropertyChanged(nameof(IstFinanzierungGewaehlt));
            OnPropertyChanged(nameof(FinanzierungGesperrt));
            OnPropertyChanged(nameof(VorschauBarkaufSichtbar));
            OnPropertyChanged(nameof(VorschauFinanzierungSichtbar));
            OnPropertyChanged(nameof(VorschauBarkaufpreisText));
            OnPropertyChanged(nameof(VorschauRabattText));
            OnPropertyChanged(nameof(VorschauKundenpreisText));
            OnPropertyChanged(nameof(VorschauZinssatzText));
            OnPropertyChanged(nameof(VorschauRateText));
            OnPropertyChanged(nameof(VorschauEndpreisText));
            OnPropertyChanged(nameof(KannErstellen));
            OnPropertyChanged(nameof(ErstellenHinweis));
        }

        // Teilmethoden für beobachtbare Eigenschaften
        partial void OnAusgewaehlterKundeChanged(Kunde? value)
        {
            VorschauAktualisieren();
            // Wenn der Kunde das Ranking LOW hat und Finanzierung gewählt ist, auf Barkauf umschalten
            if (value?.Ranking == Ranking.LOW && AusgewaehlteZahlungsart == Finanzierung.Finanzierung)
            {
                AusgewaehlteZahlungsart = Finanzierung.Barkauf;
            }
        }

        partial void OnAusgewaehlterPcChanged(PC? value)
        {
            VorschauAktualisieren();
        }

        partial void OnAusgewaehlteZahlungsartChanged(Finanzierung value)
        {
            VorschauAktualisieren();
        }

        partial void OnAnzahlChanged(decimal? value)
        {
            VorschauAktualisieren();
        }

        partial void OnLaufzeitMonateChanged(decimal? value)
        {
            VorschauAktualisieren();
        }

        // Commands
        [RelayCommand]
        private async Task Erstellen()
        {
            if (IstTeileModus) { await TeileErstellenAusPositionenAsync(); return; }
            if (AusgewaehlterKunde == null || AusgewaehlterPc == null)
            {
                await MeldungZeigenAsync("Auswahl unvollständig", "Bitte Kunde und PC auswählen.");
                return;
            }

            try
            {
                int anzahl = (int)(Anzahl ?? 1);
                DateTime? faellig = AusgewaehlteZahlungsart == Finanzierung.Barkauf
                    ? null
                    : DateTime.Today.AddDays(_zahlungszielTage());

                int? laufzeit = LaufzeitMonate.HasValue ? (int)LaufzeitMonate.Value : null;
                var r = Rechnung.Neu(AusgewaehlterKunde, AusgewaehlterPc, AusgewaehlteZahlungsart, _firma(), anzahl, laufzeit, faellig);

                var fehlmengen = Lagerpruefung.Fehlmengen(AusgewaehlterPc, anzahl);
                if (fehlmengen.Count > 0)
                {
                    await MeldungZeigenAsync("Bestand reicht nicht", "Nicht genug Bestand:" + Environment.NewLine + string.Join(Environment.NewLine, fehlmengen));
                    return;
                }

                _quelle.Add(r);

                foreach (var teil in Lagerpruefung.Teile(AusgewaehlterPc))
                {
                    Lagerbuchung.Entnehmen(teil, anzahl, Lagergrund.Rechnung, r.Rechnungsnummer, null, false);
                }
                _komponentenSpeichern();

                ListeAktualisieren();
                AusgewaehlteRechnung = r;
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
            }
        }

        public async Task TeileRechnungErstellen(IEnumerable<Artikelposition> positionen)
        {
            // Prüfen, ob ein Kunde ausgewählt wurde
            if (AusgewaehlterKunde == null)
            {
                await MeldungZeigenAsync("Auswahl unvollständig", "Bitte einen Kunden auswählen.");
                return;
            }

            try
            {
                var liste = positionen.ToList();
                var fehlmengen = Lagerpruefung.Fehlmengen(liste);

                // Berechnet die Fehlmengen und baut die Rechnung auf; gebucht wird erst nach der Bestandsprüfung
                DateTime? faellig = AusgewaehlteZahlungsart == Finanzierung.Barkauf ? null : DateTime.Today.AddDays(_zahlungszielTage());
                int? laufzeit = LaufzeitMonate.HasValue ? (int)LaufzeitMonate.Value : null;
                var r = Rechnung.Neu(AusgewaehlterKunde, null, AusgewaehlteZahlungsart, _firma(), 1, laufzeit, faellig, liste);

                // Prüfung auf Fehlmengen
                if (fehlmengen.Count > 0)
                {
                    await MeldungZeigenAsync("Bestand reicht nicht", "Nicht genug Bestand:" + Environment.NewLine + string.Join(Environment.NewLine, fehlmengen));
                    return; // Nicht gebucht, nichts hinzugefügt
                }

                // Buchungen durchführen
                _quelle.Add(r);
                foreach (var position in liste)
                {
                    Lagerbuchung.Entnehmen(position.Komponente, position.Menge, Lagergrund.Rechnung, r.Rechnungsnummer, null, false);
                }

                _komponentenSpeichern();
                ListeAktualisieren();
                AusgewaehlteRechnung = r;
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
            }
        }

        [RelayCommand(CanExecute = nameof(KannStornieren))]
        private async Task Stornieren()
        {
            if (AusgewaehlteRechnung == null) return;

            bool ja = await BestaetigenAsync(
                "Stornieren",
                $"Rechnung {AusgewaehlteRechnung.Rechnungsnummer} wirklich stornieren? Es wird eine Stornorechnung erstellt.");

            if (!ja) return;

            try
            {
                var storno = Rechnung.StornoErstellen(AusgewaehlteRechnung);
                _quelle.Add(storno);
                if (AusgewaehlteRechnung.PC != null)
                {
                    foreach (var teil in Lagerpruefung.Teile(AusgewaehlteRechnung.PC))
                    {
                        Lagerbuchung.Zubuchen(teil, AusgewaehlteRechnung.Anzahl, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
                    }
                }
                else
                {
                    foreach (var position in AusgewaehlteRechnung.Artikelpositionen)
                    {
                        Lagerbuchung.Zubuchen(position.Komponente, position.Menge, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
                    }
                }
                _komponentenSpeichern();
                ListeAktualisieren();
                AusgewaehlteRechnung = storno;
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
            }
        }
        [RelayCommand]
        private async Task Loeschen()
        {
            if (AusgewaehlteRechnung is null) return;
            var rechnung = AusgewaehlteRechnung;
            bool ja = await BestaetigenAsync("Rechnung löschen", Belegloeschung.BestaetigungsTextRechnung(rechnung));
            if (!ja) return;
            try
            {
                Belegloeschung.RechnungLoeschen(rechnung);
            }
            catch (InvalidOperationException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
                return;
            }
            AusgewaehlteRechnung = null;
            ListeAktualisieren();
        }
    }
                }
