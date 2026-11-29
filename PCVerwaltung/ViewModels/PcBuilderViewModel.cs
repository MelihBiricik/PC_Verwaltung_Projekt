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
        private readonly ObservableCollection<Case> _gehaeuseListe;
        private readonly ObservableCollection<CPU> _cpuListe;
        private readonly ObservableCollection<Mainboard> _mainboardListe;
        private readonly ObservableCollection<Ram> _ramListe;
        private readonly ObservableCollection<SSD> _ssdListe;
        private readonly ObservableCollection<Netzteil> _netzteilListe;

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
            _gehaeuseListe = gehaeuseListe;
            _cpuListe = cpuListe;
            _mainboardListe = mainboardListe;
            _ramListe = ramListe;
            _ssdListe = ssdListe;
            _netzteilListe = netzteilListe;

            // Vorauswahl des ersten Elements jeder Liste, falls vorhanden
            if (_gehaeuseListe.Count > 0) AusgewaehltesGehaeuse = _gehaeuseListe[0];
            if (_cpuListe.Count > 0) AusgewaehlteCpu = _cpuListe[0];
            if (_mainboardListe.Count > 0) AusgewaehltesMainboard = _mainboardListe[0];
            if (_ramListe.Count > 0) AusgewaehlterRam = _ramListe[0];
            if (_ssdListe.Count > 0) AusgewaehlteSsd = _ssdListe[0];
            if (_netzteilListe.Count > 0) AusgewaehltesNetzteil = _netzteilListe[0];
        }

        // Öffentliche Eigenschaften für die Listen
        public ObservableCollection<PC> PcListe { get; }
        public ObservableCollection<Case> GehaeuseListe => _gehaeuseListe;
        public ObservableCollection<CPU> CpuListe => _cpuListe;
        public ObservableCollection<Mainboard> MainboardListe => _mainboardListe;
        public ObservableCollection<Ram> RamListe => _ramListe;
        public ObservableCollection<SSD> SsdListe => _ssdListe;
        public ObservableCollection<Netzteil> NetzteilListe => _netzteilListe;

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

                decimal summe = AusgewaehltesGehaeuse.Preis + AusgewaehlteCpu.Preis + AusgewaehltesMainboard.Preis +
                                AusgewaehlterRam.Preis + AusgewaehlteSsd.Preis + AusgewaehltesNetzteil.Preis + pauschale;

                return $"Gesamtpreis: {summe:F2} €";
            }
        }

        /// <summary>
        /// Versucht, den Text in eine Dezimalzahl zu parsen.
        /// </summary>
        private bool PauschaleParsen(out decimal pauschale)
        {
            if (string.IsNullOrWhiteSpace(MontagepauschaleText))
            {
                pauschale = 0;
                return true;
            }
            return decimal.TryParse(MontagepauschaleText, NumberStyles.Number, CultureInfo.CurrentCulture, out pauschale);
        }

        // Events
        public event Action<PC>? Gespeichert;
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
                    pauschale);

                PcListe.Add(pc);
                Gespeichert?.Invoke(pc);
                await MeldungZeigenAsync("Gespeichert", "PC wurde erfolgreich hinzugefügt.");
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Inkompatibel", ex.Message);
            }
        }
    }
}
