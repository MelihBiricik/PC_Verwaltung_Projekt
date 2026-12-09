using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class RamViewModel : ObservableValidator
    {
        private Ram? bearbeiteterEintrag;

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
        [NotifyDataErrorInfo]
        [Display(Name = "Takt (MHz)")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string taktMhzText = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Display(Name = "Anzahl Module")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string anzahlModuleText = "";

        [ObservableProperty]
        private RamTyp typ;

        public RamTyp[] Typliste { get; } = Enum.GetValues<RamTyp>();

        public RamViewModel()
        {
            Typ = Typliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Ram>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Ram eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            KapazitaetGbText = eintrag.KapazitaetGb.ToString();
            TaktMhzText = eintrag.TaktMhz.ToString();
            AnzahlModuleText = eintrag.AnzahlModule.ToString();
            Typ = eintrag.Typ;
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
            int kapazitaetGb = Eingabepruefung.GanzzahlParsen(KapazitaetGbText);
            int taktMhz = Eingabepruefung.GanzzahlParsen(TaktMhzText);
            int anzahlModule = Eingabepruefung.GanzzahlParsen(AnzahlModuleText);

            try
            {
                var ram = new Ram(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, kapazitaetGb, Typ, taktMhz, anzahlModule, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("RAM", $"Gespeichert:\nHersteller: {ram.Hersteller}\nModell: {ram.Modell}\nEinkaufspreis: {ram.EinkaufsPreis:0.00} €\nVerkaufspreis: {ram.VerkaufsPreis:0.00} €\nKapazität: {ram.KapazitaetGb} GB\nTyp: {ram.Typ}\nTakt: {ram.TaktMhz} MHz\nModule: {ram.AnzahlModule}");
                Lagerbuchung.BestandImFormularProtokollieren(ram, bearbeiteterEintrag?.Bestand);
                Gespeichert?.Invoke(ram);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("RAM", ex.Message);
            }
        }

        [RelayCommand]
        private void Abbrechen()
        {
            FelderZuruecksetzen();
        }

        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        // Gibt an, ob Eingaben vorhanden sind oder der Eintrag bearbeitet wird.
        public bool HatEingaben
            => bearbeiteterEintrag != null ||
               Hersteller != "" ||
               Modell != "" ||
               EinkaufsPreisText != "" ||
               VerkaufsPreisText != "" ||
               KapazitaetGbText != "" ||
               TaktMhzText != "" ||
               AnzahlModuleText != "" ||
               Typ != Typliste[0] ||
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
            TaktMhzText = "";
            AnzahlModuleText = "";
            Typ = Typliste[0];
            ClearErrors();
            BestandText = "0";
            MindestbestandText = "0";
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
