using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class SsdViewModel : ObservableValidator
    {
        private SSD? bearbeiteterEintrag;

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
        [Display(Name = "Kapazität (GB)")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string kapazitaetGbText = "";

        [ObservableProperty]
        private SsdSchnittstelle schnittstelle;

        public SsdSchnittstelle[] Schnittstellenliste { get; } = Enum.GetValues<SsdSchnittstelle>();

        public SsdViewModel()
        {
            schnittstelle = Schnittstellenliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<SSD>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(SSD eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            PreisText = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            KapazitaetGbText = eintrag.KapazitaetGb.ToString();
            Schnittstelle = eintrag.Schnittstelle;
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
            int kapazitaet = Eingabepruefung.GanzzahlParsen(KapazitaetGbText);

            try
            {
                var ssd = new SSD(Hersteller.Trim(), Modell.Trim(), preis, kapazitaet, Schnittstelle, bearbeiteterEintrag?.Id);
                await MeldungZeigenAsync("SSD", $"Gespeichert:\nHersteller: {ssd.Hersteller}\nModell: {ssd.Modell}\nPreis: {ssd.Preis:0.00} €\nKapazität: {ssd.KapazitaetGb} GB\nSchnittstelle: {ssd.Schnittstelle}");
                Gespeichert?.Invoke(ssd);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("SSD", ex.Message);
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
            KapazitaetGbText = "";
            Schnittstelle = Schnittstellenliste[0];
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
