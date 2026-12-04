using Darstellung = PCVerwaltung.Classes.Darstellung;
using Einstellungen = PCVerwaltung.Classes.Einstellungen;
using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PCVerwaltung.ViewModels
{
    public partial class EinstellungenViewModel : ObservableObject
    {
        // Readonly Felder für die Delegates
        private readonly string _datenordner;
        private readonly Action _demoLaden;
        private readonly Action _zuruecksetzen;
        private readonly Action<string> _ordnerOeffnen;

        // Get-Only Eigenschaft
        public string Datenordner => _datenordner;

        public bool IstHell { get => App.Einstellungen.Darstellung == Darstellung.Hell; set { if (value) DarstellungSetzen(Darstellung.Hell); } }
        public bool IstDunkel { get => App.Einstellungen.Darstellung == Darstellung.Dunkel; set { if (value) DarstellungSetzen(Darstellung.Dunkel); } }
        public bool IstSystem { get => App.Einstellungen.Darstellung == Darstellung.System; set { if (value) DarstellungSetzen(Darstellung.System); } }

        private void DarstellungSetzen(Darstellung darstellung)
        {
            App.Einstellungen = App.Einstellungen.MitDarstellung(darstellung);
            OnPropertyChanged(nameof(IstHell));
            OnPropertyChanged(nameof(IstDunkel));
            OnPropertyChanged(nameof(IstSystem));
        }

        // Events
        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        // Konstruktor
        public EinstellungenViewModel(string datenordner, Action demoLaden, Action zuruecksetzen, Action<string> ordnerOeffnen)
        {
            _datenordner = datenordner;
            _demoLaden = demoLaden;
            _zuruecksetzen = zuruecksetzen;
            _ordnerOeffnen = ordnerOeffnen;
        }

        // Private Hilfsmethoden
        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        private async Task<bool> BestaetigenAsync(string titel, string text)
        {
            return BestaetigungAnfordern != null && await BestaetigungAnfordern(titel, text);
        }

        // Befehle
        [RelayCommand]
        private async Task OrdnerOeffnen()
        {
            try
            {
                _ordnerOeffnen(_datenordner);
            }
            catch (Exception ex)
            {
                await MeldungZeigenAsync("Ordner öffnen", ex.Message);
            }
        }

        [RelayCommand]
        private async Task DemoDatenLaden()
        {
            if (!await BestaetigenAsync("Demo-Daten laden", "Der aktuelle Bestand wird durch Demo-Daten ersetzt. Fortfahren?"))
            {
                return;
            }

            try
            {
                _demoLaden();
            }
            catch (Exception ex)
            {
                await MeldungZeigenAsync("Demo-Daten laden", ex.Message);
                return;
            }

            await MeldungZeigenAsync("Demo-Daten laden", "Demo-Daten wurden geladen.");
        }

        [RelayCommand]
        private async Task AlleDatenZuruecksetzen()
        {
            if (!await BestaetigenAsync("Alle Daten zurücksetzen", "Alle Daten werden unwiderruflich gelöscht. Fortfahren?"))
            {
                return;
            }

            try
            {
                _zuruecksetzen();
            }
            catch (Exception ex)
            {
                await MeldungZeigenAsync("Alle Daten zurücksetzen", ex.Message);
                return;
            }

            await MeldungZeigenAsync("Alle Daten zurücksetzen", "Alle Daten wurden zurückgesetzt.");
        }
    }
}
