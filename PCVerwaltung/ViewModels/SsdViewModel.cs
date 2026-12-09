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
        [Display(Name = "Kapazität (GB)")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string kapazitaetGbText = "";

        [ObservableProperty]
        private SsdSchnittstelle schnittstelle;

        public SsdSchnittstelle[] Schnittstellenliste { get; } = Enum.GetValues<SsdSchnittstelle>();

        public SsdViewModel()
        {
            Schnittstelle = Schnittstellenliste[0];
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
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            KapazitaetGbText = eintrag.KapazitaetGb.ToString();
            Schnittstelle = eintrag.Schnittstelle;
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
            int kapazitaet = Eingabepruefung.GanzzahlParsen(KapazitaetGbText);

            try
            {
                var ssd = new SSD(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, kapazitaet, Schnittstelle, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("SSD", $"Gespeichert:\nHersteller: {ssd.Hersteller}\nModell: {ssd.Modell}\nEinkaufspreis: {ssd.EinkaufsPreis:0.00} €\nVerkaufspreis: {ssd.VerkaufsPreis:0.00} €\nKapazität: {ssd.KapazitaetGb} GB\nSchnittstelle: {ssd.Schnittstelle}");
                Lagerbuchung.BestandImFormularProtokollieren(ssd, bearbeiteterEintrag?.Bestand);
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

        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        public bool HatEingaben => bearbeiteterEintrag != null ||
                                   Hersteller != "" ||
                                   Modell != "" ||
                                   EinkaufsPreisText != "" ||
                                   VerkaufsPreisText != "" ||
                                   KapazitaetGbText != "" ||
                                   Schnittstelle != Schnittstellenliste[0] ||
                                   BestandText != "0" ||
                                   MindestbestandText != "0";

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
            KapazitaetGbText = "";
            Schnittstelle = Schnittstellenliste[0];
            ClearErrors();
            BestandText = "0";
            MindestbestandText = "0";
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
