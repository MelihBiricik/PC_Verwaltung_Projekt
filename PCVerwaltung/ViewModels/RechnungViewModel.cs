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
        private readonly ObservableCollection<Rechnung> _quelle;

        // Konstruktor
        public RechnungViewModel(
            ObservableCollection<Rechnung> rechnungen,
            ObservableCollection<Kunde> kunden,
            ObservableCollection<PC> pcs,
            Func<int> zahlungszielTage)
        {
            _quelle = rechnungen;
            Kunden = kunden;
            PCs = pcs;
            _zahlungszielTage = zahlungszielTage;
            Rechnungen = new ObservableCollection<Rechnung>();
            ListeAktualisieren();
        }

        // Eigenschaften
        public ObservableCollection<Kunde> Kunden { get; }
        public ObservableCollection<PC> PCs { get; }
        public ObservableCollection<Rechnung> Rechnungen { get; }
        public IEnumerable<Finanzierung> Zahlungsarten => Enum.GetValues<Finanzierung>();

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
        private Finanzierung _ausgewaehlteZahlungsart = Finanzierung.Rechnung;

        [ObservableProperty]
        private decimal? _anzahl = 1;

        [ObservableProperty]
        private decimal? _rabatt = 0;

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

        // Partial Methoden für Derived Properties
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
        public string ZahlungsartText => AusgewaehlteRechnung != null ? $"Zahlungsart: {AusgewaehlteRechnung.Finanzierung}" : "";

        // Commands
        [RelayCommand]
        private async Task Erstellen()
        {
            if (AusgewaehlterKunde == null || AusgewaehlterPc == null)
            {
                await MeldungZeigenAsync("Auswahl unvollständig", "Bitte Kunde und PC auswählen.");
                return;
            }

            try
            {
                int anzahl = (int)(Anzahl ?? 1);
                decimal rabatt = Rabatt ?? 0;
                DateTime? faellig = AusgewaehlteZahlungsart == Finanzierung.Bar 
                    ? null 
                    : DateTime.Today.AddDays(_zahlungszielTage());

                var r = new Rechnung(
                    AusgewaehlterKunde, 
                    AusgewaehlterPc, 
                    AusgewaehlteZahlungsart, 
                    anzahl, 
                    rabatt, 
                    faellig);

                _quelle.Add(r);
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
            if (AusgewaehlteRechnung == null || !KannStornieren) return;

            bool ja = await BestaetigenAsync(
                "Stornieren", 
                $"Rechnung {AusgewaehlteRechnung.Rechnungsnummer} wirklich stornieren? Es wird eine Stornorechnung erstellt.");

            if (!ja) return;

            try
            {
                var storno = Rechnung.StornoErstellen(AusgewaehlteRechnung);
                _quelle.Add(storno);
                ListeAktualisieren();
                AusgewaehlteRechnung = storno;
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
            }
        }
    }
}
