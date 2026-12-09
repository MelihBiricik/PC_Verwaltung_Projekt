using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class LieferantViewModel : ObservableValidator
    {
        private Lieferant? bearbeiteterEintrag;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Namen angeben.")]
        private string name = "";

        [ObservableProperty]
        private string strasse = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.PlzPruefen))]
        private string plz = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Ort angeben.")]
        private string ort = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.EmailPruefen))]
        private string email = "";

        [ObservableProperty]
        private string telefon = "";

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Lieferant>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Lieferant eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Name = eintrag.Name;
            Strasse = eintrag.Strasse;
            Plz = eintrag.Plz;
            Ort = eintrag.Ort;
            Email = eintrag.Email;
            Telefon = eintrag.Telefon;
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

            try
            {
                var lieferant = new Lieferant(
                    Name.Trim(),
                    Plz.Trim(),
                    Ort.Trim(),
                    Strasse.Trim(),
                    Email.Trim(),
                    Telefon.Trim(),
                    bearbeiteterEintrag?.Id
                );
                await MeldungZeigenAsync("Lieferant", "Lieferant gespeichert.");
                Gespeichert?.Invoke(lieferant);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Lieferant", ex.Message);
            }
        }

        [RelayCommand]
        private void Abbrechen()
        {
            FelderZuruecksetzen();
        }

        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        public bool HatEingaben => bearbeiteterEintrag != null || Name != "" || Strasse != "" || Plz != "" || Ort != "" || Email != "" || Telefon != ""; // Hat Eingaben

        [RelayCommand]
        private async Task VerwerfenAnfragen() // Eingaben verwerfen
        {
            if (!HatEingaben || BestaetigungAnfordern == null) return;
            if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
                FelderZuruecksetzen();
        }

        private void FelderZuruecksetzen()
        {
            Name = "";
            Strasse = "";
            Plz = "";
            Ort = "";
            Email = "";
            Telefon = "";
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
