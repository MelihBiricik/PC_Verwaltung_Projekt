using PCVerwaltung.Classes;
using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PCVerwaltung.ViewModels
{
    public partial class GehaeuseViewModel : ObservableValidator
    {
        private Case? bearbeiteterEintrag;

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
        private Formfaktor formfaktor;

        public Formfaktor[] Formfaktorliste { get; } = Enum.GetValues<Formfaktor>();

        public GehaeuseViewModel()
        {
            Formfaktor = Formfaktorliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Case>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Case eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            Formfaktor = eintrag.Formfaktor;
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
                var gehaeuse = new Case(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, Formfaktor, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("Gehäuse", $"Gespeichert:\nHersteller: {gehaeuse.Hersteller}\nModell: {gehaeuse.Modell}\nFormfaktor: {gehaeuse.Formfaktor}\nEinkaufspreis: {gehaeuse.EinkaufsPreis:0.00} €\nVerkaufspreis: {gehaeuse.VerkaufsPreis:0.00} €");
                Lagerbuchung.BestandImFormularProtokollieren(gehaeuse, bearbeiteterEintrag?.Bestand);
                Gespeichert?.Invoke(gehaeuse);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Gehäuse", ex.Message);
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
            EinkaufsPreisText = "";
            VerkaufsPreisText = "";
            Formfaktor = Formfaktorliste[0];
            BestandText = "0";
            MindestbestandText = "0";
            bearbeiteterEintrag = null;
            ClearErrors();
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
