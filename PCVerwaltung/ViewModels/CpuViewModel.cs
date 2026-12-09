using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class CpuViewModel : ObservableValidator
    {
        private CPU? bearbeiteterEintrag;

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
        [CustomValidation(typeof(CpuViewModel), nameof(TaktfrequenzPruefen))]
        private decimal? taktfrequenz = 0;

        [ObservableProperty]
        private SockelTyp sockel;

        public SockelTyp[] Sockelliste { get; } = Enum.GetValues<SockelTyp>();

        public CpuViewModel()
        {
            Sockel = Sockelliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<CPU>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(CPU eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            Taktfrequenz = (decimal)eintrag.Taktfrequenz;
            Sockel = eintrag.Sockel;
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

            try
            {
                var cpu = new CPU(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, (double)Taktfrequenz!.Value, Sockel, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("CPU", $"Gespeichert:\nHersteller: {cpu.Hersteller}\nModell: {cpu.Modell}\nEinkaufspreis: {cpu.EinkaufsPreis:0.00} €\nVerkaufspreis: {cpu.VerkaufsPreis:0.00} €\nTaktfrequenz: {cpu.Taktfrequenz:0.##} GHz\nSockel: {cpu.Sockel}");
                Lagerbuchung.BestandImFormularProtokollieren(cpu, bearbeiteterEintrag?.Bestand);
                Gespeichert?.Invoke(cpu);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("CPU", ex.Message);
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
            Taktfrequenz != 0 ||
            Sockel != Sockelliste[0] ||
            BestandText != "0" ||
            MindestbestandText != "0";

        [RelayCommand]
        private async Task VerwerfenAnfragen()
        {
            if (!HatEingaben || BestaetigungAnfordern == null)
                return;
            if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
                FelderZuruecksetzen();
        }

        private void FelderZuruecksetzen()
        {
            Hersteller = "";
            Modell = "";
            EinkaufsPreisText = "";
            VerkaufsPreisText = "";
            Taktfrequenz = 0;
            Sockel = Sockelliste[0];
            BestandText = "0";
            MindestbestandText = "0";
            bearbeiteterEintrag = null;
            ClearErrors();
            OnPropertyChanged(nameof(SpeichernText));
        }

        public static ValidationResult? TaktfrequenzPruefen(decimal? wert, ValidationContext kontext)
        {
            if (wert == null || wert <= 0)
            {
                return new ValidationResult("Bitte eine Taktfrequenz größer 0 angeben.");
            }
            return ValidationResult.Success;
        }
    }
}
