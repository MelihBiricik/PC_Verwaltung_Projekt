using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// ViewModel zur Verwaltung des PC-Bau-Prozesses.
    /// </summary>
    public partial class PcBuilderViewModel : ObservableObject
    {
        /// <summary>
        /// Initialisiert eine neue Instanz der PcBuilderViewModel-Klasse.
        /// </summary>
        public PcBuilderViewModel(
            ObservableCollection<Case> gehaeuseListe,
            ObservableCollection<CPU> cpuListe,
            ObservableCollection<Mainboard> mainboardListe,
            ObservableCollection<Ram> ramListe,
            ObservableCollection<SSD> ssdListe,
            ObservableCollection<Netzteil> netzteilListe,
            ObservableCollection<PC> pcListe)
        {
            PcListe = pcListe;
            GehaeuseListe = gehaeuseListe;
            CpuListe = cpuListe;
            MainboardListe = mainboardListe;
            RamListe = ramListe;
            SsdListe = ssdListe;
            NetzteilListe = netzteilListe;

            // Vorauswahl des ersten Elements jeder Liste, falls vorhanden
            if (GehaeuseListe.Count > 0) AusgewaehltesGehaeuse = GehaeuseListe[0];
            if (CpuListe.Count > 0) AusgewaehlteCpu = CpuListe[0];
            if (MainboardListe.Count > 0) AusgewaehltesMainboard = MainboardListe[0];
            if (RamListe.Count > 0) AusgewaehlterRam = RamListe[0];
            if (SsdListe.Count > 0) AusgewaehlteSsd = SsdListe[0];
            if (NetzteilListe.Count > 0) AusgewaehltesNetzteil = NetzteilListe[0];
        }

        // Öffentliche Eigenschaften für die Listen
        public ObservableCollection<PC> PcListe { get; }
        public ObservableCollection<Case> GehaeuseListe { get; }
        public ObservableCollection<CPU> CpuListe { get; }
        public ObservableCollection<Mainboard> MainboardListe { get; }
        public ObservableCollection<Ram> RamListe { get; }
        public ObservableCollection<SSD> SsdListe { get; }
        public ObservableCollection<Netzteil> NetzteilListe { get; }

        // Observable Properties
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private Case? _ausgewaehltesGehaeuse;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private CPU? _ausgewaehlteCpu;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private Mainboard? _ausgewaehltesMainboard;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private Ram? _ausgewaehlterRam;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private SSD? _ausgewaehlteSsd;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private Netzteil? _ausgewaehltesNetzteil;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(GesamtpreisText))]
        private string _montagepauschaleText = "0";

        [ObservableProperty]
        private string _pcName = "";

        /// <summary>
        /// Gibt den Gesamtpreis der ausgewählten Komponenten inklusive Montagepauschale zurück.
        /// </summary>
        public string GesamtpreisText
        {
            get
            {
                // Prüfen, ob alle Komponenten ausgewählt sind
                if (AusgewaehltesGehaeuse == null || AusgewaehlteCpu == null || AusgewaehltesMainboard == null ||
                    AusgewaehlterRam == null || AusgewaehlteSsd == null || AusgewaehltesNetzteil == null)
                {
                    return "";
                }

                // Prüfen, ob die Pauschale gültig ist
                if (!PauschaleParsen(out decimal pauschale))
                {
                    return "";
                }

                decimal summe = AusgewaehltesGehaeuse.VerkaufsPreis + AusgewaehlteCpu.VerkaufsPreis + AusgewaehltesMainboard.VerkaufsPreis +
                                AusgewaehlterRam.VerkaufsPreis + AusgewaehlteSsd.VerkaufsPreis + AusgewaehltesNetzteil.VerkaufsPreis + pauschale;

                return $"Gesamtpreis: {summe:F2} €";
            }
        }

        /// <summary>
        /// Montagepauschale parsen, leer = 0.
        /// </summary>
        private bool PauschaleParsen(out decimal pauschale)
        {
            if (string.IsNullOrWhiteSpace(MontagepauschaleText))
            {
                pauschale = 0;
                return true;
            }
            return decimal.TryParse(MontagepauschaleText, NumberStyles.Any, CultureInfo.CurrentCulture, out pauschale);
        }

        // Events
        public event Func<string, string, Task>? MeldungAnzeigen;

        /// <summary>
        /// Zeigt eine Meldung an, falls das Meldungs-Event definiert ist.
        /// </summary>
        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        // Commands
        /// <summary>
        /// Befehl zum Speichern des konfigurierten PCs.
        /// </summary>
        [RelayCommand]
        private async Task Speichern()
        {
            // Prüfen auf unvollständige Auswahl
            if (AusgewaehltesGehaeuse == null || AusgewaehlteCpu == null || AusgewaehltesMainboard == null ||
                AusgewaehlterRam == null || AusgewaehlteSsd == null || AusgewaehltesNetzteil == null)
            {
                await MeldungZeigenAsync("Auswahl unvollständig", "Bitte alle Komponenten auswählen.");
                return;
            }

            // Prüfen des Namens
            if (string.IsNullOrWhiteSpace(PcName))
            {
                await MeldungZeigenAsync("Name fehlt", "Bitte einen Namen für den PC eingeben.");
                return;
            }

            // Prüfen der Pauschale
            if (!PauschaleParsen(out decimal pauschale))
            {
                await MeldungZeigenAsync("Montagepauschale ungültig", "Bitte eine gültige Zahl eingeben.");
                return;
            }

            try
            {
                // Erstellen des PC-Objekts
                var pc = new PC(
                    AusgewaehltesGehaeuse,
                    AusgewaehlteCpu,
                    AusgewaehltesMainboard,
                    AusgewaehlterRam,
                    AusgewaehlteSsd,
                    AusgewaehltesNetzteil,
                    pauschale,
                    PcName);

                PcListe.Add(pc);
                PcName = "";
                await MeldungZeigenAsync("Gespeichert", "PC wurde erfolgreich hinzugefügt.");
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Inkompatibel", ex.Message);
            }
        }
    }
}
