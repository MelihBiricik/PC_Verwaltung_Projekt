using System;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class FirmendatenViewModel : ObservableObject
    {
        private readonly Action<Firma> _speichern;

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string strasse = "";

        [ObservableProperty]
        private string plz = "";

        [ObservableProperty]
        private string ort = "";

        [ObservableProperty]
        private string steuernummer = "";

        [ObservableProperty]
        private string iban = "";

        [ObservableProperty]
        private string bank = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string telefon = "";

        [ObservableProperty]
        private string zahlungsziel = "";

        public event Func<string, string, Task>? MeldungAnzeigen;

        public FirmendatenViewModel(Firma firma, Action<Firma> speichern)
        {
            _speichern = speichern;
            FelderBefuellen(firma);
        }

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        [RelayCommand]
        private async Task Speichern()
        {
            if (!int.TryParse(Zahlungsziel, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tage))
            {
                await MeldungZeigenAsync("Firmendaten", "Bitte ein Zahlungsziel in ganzen Tagen angeben.");
                return;
            }

            try
            {
                var firma = new Firma(Name, Strasse, Plz, Ort, tage, Steuernummer, Iban, Bank, Email, Telefon);
                _speichern(firma);
                FelderBefuellen(firma);
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Firmendaten", ex.Message);
                return;
            }

            await MeldungZeigenAsync("Firmendaten", "Firmendaten gespeichert.");
        }

        private void FelderBefuellen(Firma firma)
        {
            Name = firma.Name ?? "";
            Strasse = firma.Strasse ?? "";
            Plz = firma.Plz ?? "";
            Ort = firma.Ort ?? "";
            Steuernummer = firma.Steuernummer ?? "";
            Iban = firma.Iban ?? "";
            Bank = firma.Bank ?? "";
            Email = firma.Email ?? "";
            Telefon = firma.Telefon ?? "";
            Zahlungsziel = firma.ZahlungszielTage.ToString(CultureInfo.InvariantCulture);
        }
    }
}
