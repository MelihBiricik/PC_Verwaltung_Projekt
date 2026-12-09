using System;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class NetzteilViewModel : ObservableValidator
    {
        private Netzteil? bearbeiteterEintrag;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Hersteller angeben.")]
        private string hersteller = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Modell angeben.")]
        private string modell = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.PreisPruefen))]
        private string einkaufsPreisText = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.PreisPruefen))]
        private string verkaufsPreisText = "";
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.BestandPruefen))]
        private string bestandText = "0";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.BestandPruefen))]
        private string mindestbestandText = "0";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Display(Name = "Leistung (Watt)")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string leistungWattText = "";

        [ObservableProperty]
        private Effizienz zertifizierung;

        public Effizienz[] Zertifizierungsliste { get; } = Enum.GetValues<Effizienz>();

        public NetzteilViewModel()
        {
            Zertifizierung = Zertifizierungsliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Netzteil>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Netzteil eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            LeistungWattText = eintrag.LeistungWatt.ToString(CultureInfo.CurrentCulture);
            Zertifizierung = eintrag.Zertifizierung;
            BestandText = eintrag.Bestand.ToString();
            MindestbestandText = eintrag.Mindestbestand.ToString();
            OnPropertyChanged(nameof(SpeichernText));
        }

        [RelayCommand]
        private async Task Speichern()
        {
            ValidateAllProperties();
            if (HasErrors)
            {
                return;
            }

            decimal einkaufsPreis = Eingabepruefung.PreisParsen(EinkaufsPreisText);
            decimal verkaufsPreis = Eingabepruefung.PreisParsen(VerkaufsPreisText);
            int leistungWatt = Eingabepruefung.GanzzahlParsen(LeistungWattText);

            try
            {
                var netzteil = new Netzteil(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, leistungWatt, Zertifizierung, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("Netzteil", $"Gespeichert:\nHersteller: {netzteil.Hersteller}\nModell: {netzteil.Modell}\nEinkaufspreis: {netzteil.EinkaufsPreis:0.00} €\nVerkaufspreis: {netzteil.VerkaufsPreis:0.00} €\nLeistung: {netzteil.LeistungWatt} W\nZertifizierung: {netzteil.Zertifizierung}");
                Lagerbuchung.BestandImFormularProtokollieren(netzteil, bearbeiteterEintrag?.Bestand);
                Gespeichert?.Invoke(netzteil);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Netzteil", ex.Message);
            }
        }

        [RelayCommand]
        private void Abbrechen()
        {
            FelderZuruecksetzen();
        }

        // Event für Bestätigungsdialog
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        // Prüft, ob Eingaben vorhanden sind oder ein Eintrag bearbeitet wird
        public bool HatEingaben => bearbeiteterEintrag != null ||
                                   Hersteller != "" ||
                                   Modell != "" ||
                                   EinkaufsPreisText != "" ||
                                   VerkaufsPreisText != "" ||
                                   LeistungWattText != "" ||
                                   Zertifizierung != Zertifizierungsliste[0] ||
                                   BestandText != "0" ||
                                   MindestbestandText != "0";

        // Befehl zum Verwerfen der Eingaben
        [RelayCommand]
        private async Task VerwerfenAnfragen()
        {
            if (!HatEingaben || BestaetigungAnfordern == null) return;
            if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
                FelderZuruecksetzen();
        }

        private void FelderZuruecksetzen()
        {
            Hersteller = "";
            Modell = "";
            EinkaufsPreisText = "";
            VerkaufsPreisText = "";
            LeistungWattText = "";
            Zertifizierung = Zertifizierungsliste[0];
            ClearErrors();
            BestandText = "0";
            MindestbestandText = "0";
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
