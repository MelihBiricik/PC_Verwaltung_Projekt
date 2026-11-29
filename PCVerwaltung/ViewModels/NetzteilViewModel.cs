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
        private string preisText = "";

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
            PreisText = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            LeistungWattText = eintrag.LeistungWatt.ToString(CultureInfo.CurrentCulture);
            Zertifizierung = eintrag.Zertifizierung;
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

            decimal preis = Eingabepruefung.PreisParsen(PreisText);
            int leistungWatt = Eingabepruefung.GanzzahlParsen(LeistungWattText);

            try
            {
                var netzteil = new Netzteil(Hersteller.Trim(), Modell.Trim(), preis, leistungWatt, Zertifizierung, bearbeiteterEintrag?.Id);
                await MeldungZeigenAsync("Netzteil", $"Gespeichert:\nHersteller: {netzteil.Hersteller}\nModell: {netzteil.Modell}\nPreis: {netzteil.Preis:0.00} €\nLeistung: {netzteil.LeistungWatt} W\nZertifizierung: {netzteil.Zertifizierung}");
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

        private void FelderZuruecksetzen()
        {
            Hersteller = "";
            Modell = "";
            PreisText = "";
            LeistungWattText = "";
            Zertifizierung = Zertifizierungsliste[0];
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
