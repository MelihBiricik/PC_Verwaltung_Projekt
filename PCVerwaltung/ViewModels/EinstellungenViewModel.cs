using System.IO;
using PCVerwaltung.Classes;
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

        // Verzugszinsprozent-Eigenschaft mit Validierung (0 bis 20)
        public decimal VerzugszinsProzent
        {
            get => App.Einstellungen.VerzugszinsProzent;
            set
            {
                if (value < 0 || value > 20)
                {
                    OnPropertyChanged(nameof(VerzugszinsProzent));
                    return;
                }
                App.Einstellungen = App.Einstellungen.MitVerzugszinsProzent(value);
                OnPropertyChanged(nameof(VerzugszinsProzent));
            }
        }

        // Gültigkeit von Angeboten in Tagen (mindestens 1, ganze Zahl)
        public decimal AngebotGueltigkeitTage
        {
            get => App.Einstellungen.AngebotGueltigkeitTage;
            set
            {
                if (value < 1 || value != Math.Truncate(value) || value > 3650)
                {
                    OnPropertyChanged(nameof(AngebotGueltigkeitTage));
                    return;
                }
                App.Einstellungen = App.Einstellungen.MitAngebotGueltigkeitTage((int)value);
                OnPropertyChanged(nameof(AngebotGueltigkeitTage));
            }
        }

        public bool IstMahnlaufFragen { get => App.Einstellungen.Mahnlauf == Mahnlaufmodus.Fragen; set { if (value) MahnlaufSetzen(Mahnlaufmodus.Fragen); } }
        public bool IstMahnlaufAutomatisch { get => App.Einstellungen.Mahnlauf == Mahnlaufmodus.Automatisch; set { if (value) MahnlaufSetzen(Mahnlaufmodus.Automatisch); } }
        public bool IstMahnlaufAus { get => App.Einstellungen.Mahnlauf == Mahnlaufmodus.Aus; set { if (value) MahnlaufSetzen(Mahnlaufmodus.Aus); } }

        private void MahnlaufSetzen(Mahnlaufmodus modus)
        {
            App.Einstellungen = App.Einstellungen.MitMahnlauf(modus);
            OnPropertyChanged(nameof(IstMahnlaufFragen));
            OnPropertyChanged(nameof(IstMahnlaufAutomatisch));
            OnPropertyChanged(nameof(IstMahnlaufAus));
        }

        // Events
        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;
        public event Func<Task<string?>>? ExportOrdnerAnfordern; // Liefert den Zielordner des Exports oder null bei Abbruch
        // Liefert den Zielpfad der ZIP-Datei oder null bei Abbruch
        public event Func<Task<string?>>? BackupZielAnfordern;
        // Liefert den Pfad der ZIP-Datei oder null bei Abbruch
        public event Func<Task<string?>>? BackupQuelleAnfordern;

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

        /// <summary>Deutsche Meldung: Prüffehler des Backups direkt, Datei- und Rechtefehler mit allgemeinem Text.</summary>
        private static string BackupFehlertext(Exception ex) => ex is InvalidDataException
            ? ex.Message
            : $"Auf die Datei konnte nicht zugegriffen werden (fehlende Rechte oder kein Speicherplatz). Details: {ex.Message}";

        [RelayCommand]
        private async Task BackupErstellen()
        {
            if (BackupZielAnfordern == null)
            {
                return;
            }

            string? ziel = await BackupZielAnfordern();
            if (ziel == null)
            {
                return;
            }

            try
            {
                Persistenz.Datensicherung.BackupErstellen(ziel);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                await MeldungZeigenAsync("Backup erstellen", BackupFehlertext(ex));
                return;
            }

            await MeldungZeigenAsync("Backup erstellen", "Das Backup wurde erstellt.");
        }

        [RelayCommand]
        private async Task BackupWiederherstellen()
        {
            if (BackupQuelleAnfordern == null)
            {
                return;
            }

            string? quelle = await BackupQuelleAnfordern();
            if (quelle == null)
            {
                return;
            }

            if (!await BestaetigenAsync("Backup wiederherstellen", "Die aktuellen Daten werden durch das Backup ersetzt. Vorher wird ein Sicherheits-Backup im Ordner Backups angelegt. Fortfahren?"))
            {
                return;
            }

            try
            {
                Persistenz.Datensicherung.BackupWiederherstellen(quelle);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                await MeldungZeigenAsync("Backup wiederherstellen", BackupFehlertext(ex));
                return;
            }

            await MeldungZeigenAsync("Backup wiederherstellen", "Das Backup wurde wiederhergestellt.");
        }

        [RelayCommand]
        private async Task AllesExportieren()
        {
            if (ExportOrdnerAnfordern == null) return;
            string? ordner = await ExportOrdnerAnfordern();
            if (ordner == null) return;

            string pfad;
            try
            {
                pfad = CsvExport.AllesExportieren(ordner);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                await MeldungZeigenAsync("Alles exportieren", "Der Export ist fehlgeschlagen: " + ex.Message);
                return;
            }

            await MeldungZeigenAsync("Alles exportieren", $"Der Export wurde in den Ordner '{pfad}' geschrieben.");
        }
    }
}
