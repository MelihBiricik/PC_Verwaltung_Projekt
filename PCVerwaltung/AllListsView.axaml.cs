using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class AllListsView : UserControl
    {
        public AllListsView()
        {
            InitializeComponent();
            DataContext = App.Data;
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            ListenEinrichten();
            SuchtexteUebernehmen();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ListenTrennen();
        }

        /// <summary>Trennt alle gefilterten Listen von den App-Collections.</summary>
        private void ListenTrennen()
        {
            _gehaeuse?.Trennen();
            _cpus?.Trennen();
            _mainboards?.Trennen();
            _rams?.Trennen();
            _ssds?.Trennen();
            _netzteile?.Trennen();
            _pcs?.Trennen();
            _kunden?.Trennen();
        }

        private GefilterteListe<Case> _gehaeuse = null!;
        private GefilterteListe<CPU> _cpus = null!;
        private GefilterteListe<Mainboard> _mainboards = null!;
        private GefilterteListe<Ram> _rams = null!;
        private GefilterteListe<SSD> _ssds = null!;
        private GefilterteListe<Netzteil> _netzteile = null!;
        private GefilterteListe<PC> _pcs = null!;
        private GefilterteListe<Kunde> _kunden = null!;

        /// <summary>Erstellt je Tabelle eine gefilterte Anzeige-Liste; die Collections in App bleiben unverändert.</summary>
        private void ListenEinrichten()
        {
            ListenTrennen();
            _gehaeuse = Verbinden(GehaeuseTabelle, App.Cases, e => $"{e.Hersteller} {e.Modell}");
            _cpus = Verbinden(CpuTabelle, App.CPUs, e => $"{e.Hersteller} {e.Modell}");
            _mainboards = Verbinden(MainboardTabelle, App.Mainboards, e => $"{e.Hersteller} {e.Modell}");
            _rams = Verbinden(RamTabelle, App.Rams, e => $"{e.Hersteller} {e.Modell}");
            _ssds = Verbinden(SsdTabelle, App.SSDs, e => $"{e.Hersteller} {e.Modell}");
            _netzteile = Verbinden(NetzteilTabelle, App.Netzteile, e => $"{e.Hersteller} {e.Modell}");
            _pcs = Verbinden(PcTabelle, App.PCs, e => e.ToString());
            _kunden = Verbinden(KundenTabelle, App.Kunden, e => $"{e.Vorname} {e.Nachname} {e.Ort}");
        }

        private static GefilterteListe<T> Verbinden<T>(DataGrid tabelle, ObservableCollection<T> quelle, Func<T, string> suchtextWaehler) where T : class
        {
            var liste = new GefilterteListe<T>(quelle, suchtextWaehler);
            tabelle.ItemsSource = liste.Anzeige;
            return liste;
        }

        private void BeimSuchtextGeaendert(object? sender, TextChangedEventArgs e)
            => SuchtexteUebernehmen();

        private void SuchtexteUebernehmen()
        {
            _gehaeuse.Suchtext = GehaeuseSuche.Text ?? "";
            _cpus.Suchtext = CpuSuche.Text ?? "";
            _mainboards.Suchtext = MainboardSuche.Text ?? "";
            _rams.Suchtext = RamSuche.Text ?? "";
            _ssds.Suchtext = SsdSuche.Text ?? "";
            _netzteile.Suchtext = NetzteilSuche.Text ?? "";
            _pcs.Suchtext = PcSuche.Text ?? "";
            _kunden.Suchtext = KundenSuche.Text ?? "";
        }

        private async void BeimLoeschenGehaeuseKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.Cases, GehaeuseTabelle.SelectedItem as Case);

        private async void BeimLoeschenCpuKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.CPUs, CpuTabelle.SelectedItem as CPU);

        private async void BeimLoeschenMainboardKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.Mainboards, MainboardTabelle.SelectedItem as Mainboard);

        private async void BeimLoeschenRamKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.Rams, RamTabelle.SelectedItem as Ram);

        private async void BeimLoeschenSsdKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.SSDs, SsdTabelle.SelectedItem as SSD);

        private async void BeimLoeschenNetzteilKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.Netzteile, NetzteilTabelle.SelectedItem as Netzteil);

        private async void BeimLoeschenPcKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.PCs, PcTabelle.SelectedItem as PC);

        private async void BeimLoeschenKundeKlicken(object? sender, RoutedEventArgs e)
            => await EintragLoeschen(App.Kunden, KundenTabelle.SelectedItem as Kunde);

        private async void BeimBearbeitenGehaeuseKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.Cases, GehaeuseTabelle.SelectedItem as Case, (eintrag, ersetzen) => { var ansicht = new GehaeuseView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenCpuKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.CPUs, CpuTabelle.SelectedItem as CPU, (eintrag, ersetzen) => { var ansicht = new CpuView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenMainboardKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.Mainboards, MainboardTabelle.SelectedItem as Mainboard, (eintrag, ersetzen) => { var ansicht = new MainboardView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenRamKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.Rams, RamTabelle.SelectedItem as Ram, (eintrag, ersetzen) => { var ansicht = new RamView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenSsdKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.SSDs, SsdTabelle.SelectedItem as SSD, (eintrag, ersetzen) => { var ansicht = new SsdView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenNetzteilKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.Netzteile, NetzteilTabelle.SelectedItem as Netzteil, (eintrag, ersetzen) => { var ansicht = new NetzteilView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        private async void BeimBearbeitenKundeKlicken(object? sender, RoutedEventArgs e)
            => await EintragBearbeiten(App.Kunden, KundenTabelle.SelectedItem as Kunde, (eintrag, ersetzen) => { var ansicht = new KundeView(); ansicht.ZumBearbeitenLaden(eintrag); ansicht.Gespeichert += ersetzen; return ansicht; });

        /// <summary>Löscht einen Eintrag, wenn er nicht verwendet wird und der Benutzer zustimmt.</summary>
        private async Task EintragLoeschen<T>(ObservableCollection<T> sammlung, T? eintrag) where T : class
        {
            if (eintrag == null)
            {
                await Dialogs.ShowMessage(this, "Löschen", "Bitte zuerst einen Eintrag auswählen.");
                return;
            }

            var verwendung = Verwendungspruefung.WoVerwendet(eintrag);
            if (verwendung.Count > 0)
            {
                await Dialogs.ShowMessage(this, "Löschen",
                    "Kann nicht gelöscht werden, wird verwendet in:" + Environment.NewLine
                    + string.Join(Environment.NewLine, verwendung));
                return;
            }

            bool ja = await Dialogs.Bestaetigen(this, "Löschen", $"'{eintrag}' wirklich löschen?");
            if (ja)
                sammlung.Remove(eintrag);
        }

        /// <summary>Bearbeitet einen Eintrag, wenn er nicht verwendet wird.</summary>
        private async Task EintragBearbeiten<T>(ObservableCollection<T> sammlung, T? eintrag, Func<T, Action<T>, UserControl> formularErstellen) where T : class
        {
            if (eintrag == null)
            {
                await Dialogs.ShowMessage(this, "Bearbeiten", "Bitte zuerst einen Eintrag auswählen.");
                return;
            }

            var verwendung = Verwendungspruefung.WoVerwendet(eintrag);
            if (verwendung.Count > 0)
            {
                await Dialogs.ShowMessage(this, "Bearbeiten", "Kann nicht bearbeitet werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
                return;
            }

            var hauptfenster = TopLevel.GetTopLevel(this) as MainView;
            if (hauptfenster == null) return;

            Action<T> ersetzen = neu => { Listenhelfer.Ersetzen(sammlung, eintrag, neu); hauptfenster.AlleListenOeffnen(); };
            hauptfenster.FormularOeffnen(formularErstellen(eintrag, ersetzen));
        }
    }
}
