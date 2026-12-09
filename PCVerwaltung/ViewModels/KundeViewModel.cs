using System;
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
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.PlzPruefen))]
        private string plz = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Bitte Ort angeben.")]
        private string ort = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string telefon = "";

        [ObservableProperty]
        private Ranking ranking = Ranking.STANDARD;

        public Ranking[] Rankingliste { get; } = Enum.GetValues<Ranking>();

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
            Ranking = eintrag.Ranking;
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
                    Ranking,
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

        // Event für Bestätigungsdialoge
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        // Prüft, ob Eingaben vorhanden sind
        public bool HatEingaben => bearbeiteterEintrag != null ||
                                   Vorname != "" ||
                                   Nachname != "" ||
                                   Strasse != "" ||
                                   Plz != "" ||
                                   Ort != "" ||
                                   Email != "" ||
                                   Telefon != "" ||
                                   Ranking != Ranking.STANDARD;

        // Befehl zum Verwerfen von Eingaben
        [RelayCommand]
        private async Task VerwerfenAnfragen()
        {
            if (!HatEingaben || BestaetigungAnfordern == null) return;

            if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
            {
                FelderZuruecksetzen();
            }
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
            Ranking = Ranking.STANDARD;
            ClearErrors();
            bearbeiteterEintrag = null;
            OnPropertyChanged(nameof(SpeichernText));
        }
    }
}
