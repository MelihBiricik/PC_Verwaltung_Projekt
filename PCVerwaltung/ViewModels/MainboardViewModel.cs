using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class MainboardViewModel : ObservableValidator
    {
        private Mainboard? bearbeiteterEintrag;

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
        [Display(Name = "Anzahl RAM-Steckplätze")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string ramSteckplaetzeText = "";

        [ObservableProperty]
        private Formfaktor formfaktor;

        [ObservableProperty]
        private SockelTyp sockel;

        [ObservableProperty]
        private RamTyp ramTyp;

        public Formfaktor[] Formfaktorliste { get; } = Enum.GetValues<Formfaktor>();
        public SockelTyp[] Sockelliste { get; } = Enum.GetValues<SockelTyp>();
        public RamTyp[] RamTypliste { get; } = Enum.GetValues<RamTyp>();

        public MainboardViewModel()
        {
            Formfaktor = Formfaktorliste[0];
            Sockel = Sockelliste[0];
            RamTyp = RamTypliste[0];
        }

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Mainboard>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Mainboard eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Hersteller = eintrag.Hersteller;
            Modell = eintrag.Modell;
            EinkaufsPreisText = eintrag.EinkaufsPreis.ToString(CultureInfo.CurrentCulture);
            VerkaufsPreisText = eintrag.VerkaufsPreis.ToString(CultureInfo.CurrentCulture);
            RamSteckplaetzeText = eintrag.RamSteckplaetze.ToString();
            BestandText = eintrag.Bestand.ToString();
            MindestbestandText = eintrag.Mindestbestand.ToString();
            Formfaktor = eintrag.Formfaktor;
            Sockel = eintrag.Sockel;
            RamTyp = eintrag.RamTyp;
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
            int ramSteckplaetze = Eingabepruefung.GanzzahlParsen(RamSteckplaetzeText);

            try
            {
                var mainboard = new Mainboard(Hersteller.Trim(), Modell.Trim(), einkaufsPreis, verkaufsPreis, Formfaktor, Sockel, RamTyp, ramSteckplaetze, bearbeiteterEintrag?.Id, Eingabepruefung.GanzzahlParsen(BestandText), Eingabepruefung.GanzzahlParsen(MindestbestandText));
                await MeldungZeigenAsync("Mainboard", $"Gespeichert:\nHersteller: {mainboard.Hersteller}\nModell: {mainboard.Modell}\nFormfaktor: {mainboard.Formfaktor}\nSockel: {mainboard.Sockel}\nRAM-Typ: {mainboard.RamTyp}\nRAM-Steckplätze: {mainboard.RamSteckplaetze}\nEinkaufspreis: {mainboard.EinkaufsPreis:0.00} €\nVerkaufspreis: {mainboard.VerkaufsPreis:0.00} €");
                Lagerbuchung.BestandImFormularProtokollieren(mainboard, bearbeiteterEintrag?.Bestand);
                Gespeichert?.Invoke(mainboard);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Mainboard", ex.Message);
            }
        }

        [RelayCommand]
        private void Abbrechen()
        {
            FelderZuruecksetzen();
        }

        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        public bool HatEingaben =>
            // Prüft, ob ein Eintrag bearbeitet wird oder Eingaben geändert wurden
            bearbeiteterEintrag != null ||
            Hersteller != "" ||
            Modell != "" ||
            EinkaufsPreisText != "" ||
            VerkaufsPreisText != "" ||
            RamSteckplaetzeText != "" ||
            BestandText != "0" ||
            MindestbestandText != "0" ||
            Formfaktor != Formfaktorliste[0] ||
            Sockel != Sockelliste[0] ||
            RamTyp != RamTypliste[0];

        [RelayCommand]
        private async Task VerwerfenAnfragen()
        {
            // Nur ausführen, wenn Eingaben vorhanden oder Bearbeitung aktiv ist
            if (!HatEingaben || BestaetigungAnfordern == null) return;
            // Bestätigung anfordern
            if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
                FelderZuruecksetzen();
        }

        private void FelderZuruecksetzen()
        {
            Hersteller = "";
            Modell = "";
            EinkaufsPreisText = "";
            VerkaufsPreisText = "";
            RamSteckplaetzeText = "";
            BestandText = "0";
            MindestbestandText = "0";
            Formfaktor = Formfaktorliste[0];
            Sockel = Sockelliste[0];
            RamTyp = RamTypliste[0];
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
