using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{

    public partial class AlleListenViewModel : ObservableObject
    {
        #region Gefilterte Listen Felder

        private readonly GefilterteListe<Case> _caseListe = new(App.Cases, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<CPU> _cpuListe = new(App.CPUs, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<Mainboard> _mainboardListe = new(App.Mainboards, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<Ram> _ramListe = new(App.Rams, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<SSD> _ssdListe = new(App.SSDs, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<Netzteil> _netzteilListe = new(App.Netzteile, e => $"{e.Hersteller} {e.Modell}");
        private readonly GefilterteListe<PC> _pcListe = new(App.PCs, e => e.ToString());
        private readonly GefilterteListe<Kunde> _kundenListe = new(App.Kunden, e => $"{e.Vorname} {e.Nachname} {e.Ort}");

        #endregion

        #region Anzeige Properties

        public ObservableCollection<Case> Gehaeuse => _caseListe.Anzeige;
        public ObservableCollection<CPU> Cpus => _cpuListe.Anzeige;
        public ObservableCollection<Mainboard> Mainboards => _mainboardListe.Anzeige;
        public ObservableCollection<Ram> Rams => _ramListe.Anzeige;
        public ObservableCollection<SSD> Ssds => _ssdListe.Anzeige;
        public ObservableCollection<Netzteil> Netzteile => _netzteilListe.Anzeige;
        public ObservableCollection<PC> Pcs => _pcListe.Anzeige;
        public ObservableCollection<Kunde> Kunden => _kundenListe.Anzeige;

        #endregion

        #region Suchtext ObservableProperties

        [ObservableProperty]
        private string gehaeuseSuchtext = "";

        partial void OnGehaeuseSuchtextChanged(string value) => _caseListe.Suchtext = value;

        [ObservableProperty]
        private string cpuSuchtext = "";

        partial void OnCpuSuchtextChanged(string value) => _cpuListe.Suchtext = value;

        [ObservableProperty]
        private string mainboardSuchtext = "";

        partial void OnMainboardSuchtextChanged(string value) => _mainboardListe.Suchtext = value;

        [ObservableProperty]
        private string ramSuchtext = "";

        partial void OnRamSuchtextChanged(string value) => _ramListe.Suchtext = value;

        [ObservableProperty]
        private string ssdSuchtext = "";

        partial void OnSsdSuchtextChanged(string value) => _ssdListe.Suchtext = value;

        [ObservableProperty]
        private string netzteilSuchtext = "";

        partial void OnNetzteilSuchtextChanged(string value) => _netzteilListe.Suchtext = value;

        [ObservableProperty]
        private string pcSuchtext = "";

        partial void OnPcSuchtextChanged(string value) => _pcListe.Suchtext = value;

        [ObservableProperty]
        private string kundenSuchtext = "";

        partial void OnKundenSuchtextChanged(string value) => _kundenListe.Suchtext = value;

        #endregion

        #region Ausgewählte Einträge ObservableProperties

        [ObservableProperty]
        private Case? ausgewaehltesGehaeuse;

        [ObservableProperty]
        private CPU? ausgewaehlteCpu;

        [ObservableProperty]
        private Mainboard? ausgewaehltesMainboard;

        [ObservableProperty]
        private Ram? ausgewaehlterRam;

        [ObservableProperty]
        private SSD? ausgewaehlteSsd;

        [ObservableProperty]
        private Netzteil? ausgewaehltesNetzteil;

        [ObservableProperty]
        private PC? ausgewaehlterPc;

        [ObservableProperty]
        private Kunde? ausgewaehlterKunde;

        #endregion

        #region Events

        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;
        public event Action<object, Action<object>>? BearbeitenAngefordert;

        #endregion

        #region Hilfsmethoden

        /// <summary>Zeigt eine Meldung an, falls vorhanden.</summary>
        private async Task MeldungZeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        /// <summary>Fordert eine Bestätigung an, falls vorhanden.</summary>
        private async Task<bool> BestaetigenAsync(string titel, string text)
        {
            return BestaetigungAnfordern != null && await BestaetigungAnfordern(titel, text);
        }

        /// <summary>Löscht einen Eintrag nach Prüfung.</summary>
        private async Task EintragLoeschenAsync<T>(ObservableCollection<T> sammlung, T? eintrag) where T : class
        {
            if (eintrag is null)
            {
                await MeldungZeigenAsync("Löschen", "Bitte zuerst einen Eintrag auswählen.");
                return;
            }

            var verwendung = Verwendungspruefung.WoVerwendet(eintrag);
            if (verwendung.Count > 0)
            {
                await MeldungZeigenAsync("Löschen", "Kann nicht gelöscht werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
                return;
            }

            if (await BestaetigenAsync("Löschen", $"'{eintrag}' wirklich löschen?"))
            {
                sammlung.Remove(eintrag);
            }
        }

        /// <summary>Bearbeitet einen Eintrag nach Prüfung.</summary>
        private async Task EintragBearbeitenAsync<T>(ObservableCollection<T> sammlung, T? eintrag) where T : class
        {
            if (eintrag is null)
            {
                await MeldungZeigenAsync("Bearbeiten", "Bitte zuerst einen Eintrag auswählen.");
                return;
            }

            var verwendung = Verwendungspruefung.WoVerwendet(eintrag);
            if (verwendung.Count > 0)
            {
                await MeldungZeigenAsync("Bearbeiten", "Kann nicht bearbeitet werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
                return;
            }

            BearbeitenAngefordert?.Invoke(eintrag, neu => Listenhelfer.Ersetzen(sammlung, eintrag, (T)neu));
        }

        #endregion

        #region Loeschen-Befehle

        [RelayCommand]
        private async Task LoeschenGehaeuse() => await EintragLoeschenAsync(App.Cases, AusgewaehltesGehaeuse);

        [RelayCommand]
        private async Task LoeschenCpu() => await EintragLoeschenAsync(App.CPUs, AusgewaehlteCpu);

        [RelayCommand]
        private async Task LoeschenMainboard() => await EintragLoeschenAsync(App.Mainboards, AusgewaehltesMainboard);

        [RelayCommand]
        private async Task LoeschenRam() => await EintragLoeschenAsync(App.Rams, AusgewaehlterRam);

        [RelayCommand]
        private async Task LoeschenSsd() => await EintragLoeschenAsync(App.SSDs, AusgewaehlteSsd);

        [RelayCommand]
        private async Task LoeschenNetzteil() => await EintragLoeschenAsync(App.Netzteile, AusgewaehltesNetzteil);

        [RelayCommand]
        private async Task LoeschenPc() => await EintragLoeschenAsync(App.PCs, AusgewaehlterPc);

        [RelayCommand]
        private async Task LoeschenKunde() => await EintragLoeschenAsync(App.Kunden, AusgewaehlterKunde);

        #endregion

        #region Bearbeiten-Befehle

        [RelayCommand]
        private async Task BearbeitenGehaeuse() => await EintragBearbeitenAsync(App.Cases, AusgewaehltesGehaeuse);

        [RelayCommand]
        private async Task BearbeitenCpu() => await EintragBearbeitenAsync(App.CPUs, AusgewaehlteCpu);

        [RelayCommand]
        private async Task BearbeitenMainboard() => await EintragBearbeitenAsync(App.Mainboards, AusgewaehltesMainboard);

        [RelayCommand]
        private async Task BearbeitenRam() => await EintragBearbeitenAsync(App.Rams, AusgewaehlterRam);

        [RelayCommand]
        private async Task BearbeitenSsd() => await EintragBearbeitenAsync(App.SSDs, AusgewaehlteSsd);

        [RelayCommand]
        private async Task BearbeitenNetzteil() => await EintragBearbeitenAsync(App.Netzteile, AusgewaehltesNetzteil);

        [RelayCommand]
        private async Task BearbeitenKunde() => await EintragBearbeitenAsync(App.Kunden, AusgewaehlterKunde);

        #endregion

        #region Aufraeumen

        /// <summary>Beendet die Listen und verhindert Memory Leaks.</summary>
        public void Trennen()
        {
            _caseListe.Trennen();
            _cpuListe.Trennen();
            _mainboardListe.Trennen();
            _ramListe.Trennen();
            _ssdListe.Trennen();
            _netzteilListe.Trennen();
            _pcListe.Trennen();
            _kundenListe.Trennen();
        }

        #endregion
    }
}
