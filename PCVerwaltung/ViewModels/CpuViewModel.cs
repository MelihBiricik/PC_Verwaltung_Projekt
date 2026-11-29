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
        [Required(ErrorMessage = "Bitte einen gültigen Preis angeben.")]
        [CustomValidation(typeof(CpuViewModel), nameof(PreisPruefen))]
        private string preisText = "";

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

        private CPU? bearbeiteterEintrag;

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
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            PreisText = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            Taktfrequenz = (decimal)eintrag.Taktfrequenz;
            Sockel = eintrag.Sockel;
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

            if (!decimal.TryParse(PreisText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal preis))
            {
                await MeldungZeigenAsync("CPU", "Bitte einen gültigen Preis angeben.");
                return;
            }

            try
            {
                var cpu = new CPU(Hersteller.Trim(), Modell.Trim(), preis, (double)Taktfrequenz!.Value, Sockel, bearbeiteterEintrag?.Id);
                await MeldungZeigenAsync("CPU", $"Gespeichert:\nHersteller: {cpu.Hersteller}\nModell: {cpu.Modell}\nPreis: {cpu.Preis:0.00} €\nTaktfrequenz: {cpu.Taktfrequenz:0.##} GHz\nSockel: {cpu.Sockel}");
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

        private void FelderZuruecksetzen()
        {
            Hersteller = "";
            Modell = "";
            PreisText = "";
            Taktfrequenz = 0;
            Sockel = Sockelliste[0];
            bearbeiteterEintrag = null;
            ClearErrors();
            OnPropertyChanged(nameof(SpeichernText));
        }

        public static ValidationResult? PreisPruefen(string? wert, ValidationContext ctx)
        {
            if (!decimal.TryParse(wert, NumberStyles.Number, CultureInfo.CurrentCulture, out _))
            {
                return new ValidationResult("Bitte einen gültigen Preis angeben.");
            }
            return ValidationResult.Success;
        }

        public static ValidationResult? TaktfrequenzPruefen(decimal? wert, ValidationContext ctx)
        {
            if (wert == null || wert <= 0)
            {
                return new ValidationResult("Bitte eine Taktfrequenz größer 0 angeben.");
            }
            return ValidationResult.Success;
        }
    }
}
