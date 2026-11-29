using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// ViewModel zur Verwaltung von IP-Adressen.
    /// </summary>
    public partial class IpAdressenViewModel : ObservableObject
    {
        // Eigenschaften
        [ObservableProperty]
        private string _routerAdresse = "";

        private string _praefixText = "24";
        public string PraefixText
        {
            get => _praefixText;
            set => SetProperty(ref _praefixText, value);
        }

        private string _anzahlText = "";
        public string AnzahlText
        {
            get => _anzahlText;
            set => SetProperty(ref _anzahlText, value);
        }

        public ObservableCollection<string> Adressen { get; } = new();

        [ObservableProperty]
        private bool _hatAdressen;

        public string AdressenText => string.Join(Environment.NewLine, Adressen);

        // Events
        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, Task>? KopierenAnfordern;

        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        // Befehle
        [RelayCommand]
        private async Task Berechnen()
        {
            // Parsen des Präfixes
            if (!int.TryParse(PraefixText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int praefix))
            {
                await MeldungZeigenAsync("Eingabefehler", "Bitte ein gültiges Präfix (Ganzzahl) angeben.");
                return;
            }

            // Parsen der Anzahl der PCs
            if (!int.TryParse(AnzahlText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int anzahl))
            {
                await MeldungZeigenAsync("Eingabefehler", "Bitte eine gültige Anzahl der PCs (Ganzzahl) angeben.");
                return;
            }

            try
            {
                // Netzwerk-Objekt erstellen
                var netzwerk = new PCVerwaltung.Classes.Netzwerk(RouterAdresse, praefix);
                
                // Adressen generieren
                var liste = netzwerk.AdressenVergeben(anzahl);

                // Liste leeren und neue Adressen hinzufügen
                Adressen.Clear();
                foreach (var adresse in liste)
                {
                    Adressen.Add(adresse);
                }

                // Status aktualisieren
                HatAdressen = Adressen.Count > 0;
                OnPropertyChanged(nameof(AdressenText));
            }
            catch (ArgumentException ex)
            {
                // Fehlerbehandlung bei ungültigen Eingaben
                Adressen.Clear();
                HatAdressen = false;
                OnPropertyChanged(nameof(AdressenText));
                await MeldungZeigenAsync("Eingabefehler", ex.Message);
            }
        }

        [RelayCommand]
        private async Task Kopieren()
        {
            // Prüfen, ob Adressen vorhanden sind und das Event definiert ist
            if (HatAdressen && KopierenAnfordern != null)
            {
                await KopierenAnfordern(AdressenText);
            }
        }
    }
}
