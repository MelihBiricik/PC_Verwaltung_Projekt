using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// ViewModel zur Verwaltung von IP-Adressen.
    /// </summary>
    public partial class IpAdressenViewModel : ObservableValidator
    {
        // Eigenschaften
        [ObservableProperty]
        private string _routerAdresse = "";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Display(Name = "ein Präfix")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string _praefixText = "24";

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Display(Name = "eine Anzahl der PCs")]
        [CustomValidation(typeof(Eingabepruefung), nameof(Eingabepruefung.GanzzahlGroesserNullPruefen))]
        private string _anzahlText = "";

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
            // Validierung aller Eigenschaften
            ValidateAllProperties();
            if (HasErrors)
            {
                Adressen.Clear();
                HatAdressen = false;
                await MeldungZeigenAsync("Eingabefehler", GetErrors().First().ErrorMessage ?? "Ungültige Eingabe.");
                return;
            }

            // Parsen des Präfixes
            int praefix = Eingabepruefung.GanzzahlParsen(PraefixText);

            // Parsen der Anzahl der PCs
            int anzahl = Eingabepruefung.GanzzahlParsen(AnzahlText);

            try
            {
                // Netzwerk-Objekt erstellen
                var netzwerk = new Netzwerk(RouterAdresse, praefix);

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
            }
            catch (ArgumentException ex)
            {
                // Fehlerbehandlung bei ungültigen Eingaben
                Adressen.Clear();
                HatAdressen = false;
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
