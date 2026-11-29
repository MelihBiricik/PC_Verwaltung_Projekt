using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class KundeViewModel : ObservableValidator
    {
        private Kunde? bearbeiteterEintrag;

        [ObservableProperty]
        private string vorname = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Nachnamen angeben.")]
        private string nachname = "";

        [ObservableProperty]
        private string strasse = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [CustomValidation(typeof(KundeViewModel), nameof(PlzPruefen))]
        private string plz = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Ort angeben.")]
        private string ort = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string telefon = "";

        public string SpeichernText => bearbeiteterEintrag == null ? "Speichern" : "Änderungen speichern";

        public event Action<Kunde>? Gespeichert;
        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        public void ZumBearbeitenLaden(Kunde eintrag)
        {
            ClearErrors();
            bearbeiteterEintrag = eintrag;
            Vorname = eintrag.Vorname;
            Nachname = eintrag.Nachname;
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
                var kunde = new Kunde(
                    Nachname.Trim(),
                    Plz.Trim(),
                    Ort.Trim(),
                    Vorname.Trim(),
                    Strasse.Trim(),
                    Email.Trim(),
                    Telefon.Trim(),
                    bearbeiteterEintrag?.Id
                );
                await MeldungZeigenAsync("Kunde", "Kunde gespeichert.");
                Gespeichert?.Invoke(kunde);
                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Kunde", ex.Message);
            }
        }

        [RelayCommand]
        private void Abbrechen()
        {
            FelderZuruecksetzen();
        }

        private void FelderZuruecksetzen()
        {
            Vorname = "";
            Nachname = "";
            Strasse = "";
            Plz = "";
            Ort = "";
            Email = "";
            Telefon = "";
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }

        public static ValidationResult? PlzPruefen(string? wert, ValidationContext ctx)
        {
            if (wert == null || wert.Length != 5 || !wert.All(c => c >= '0' && c <= '9'))
            {
                return new ValidationResult("Bitte eine 5-stellige PLZ angeben.");
            }

            return ValidationResult.Success;
        }
    }
}
