using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PCVerwaltung
{
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();
            // Optional: Startansicht
            ContentHost.Content = new AllListsView();
        }

        /// <summary>
        /// Öffnet ein Formular in ContentHost.
        /// </summary>
        /// <param name="ansicht">Die anzuzeigende UserControl.</param>
        public void FormularOeffnen(UserControl ansicht) => ContentHost.Content = ansicht;

        /// <summary>
        /// Öffnet die Übersicht aller Listen.
        /// </summary>
        public void AlleListenOeffnen() => ContentHost.Content = new AllListsView();

        private void OnMenuGehaeuse(object? sender, RoutedEventArgs e)
        {
            var view = new GehaeuseView();
            view.Gespeichert += data =>
            {
                // TODO: hier weiterverarbeiten (DB speichern, Liste refreshen, etc.)
                App.Cases.Add(data);
            };
            ContentHost.Content = view;
        }

        private void OnMenuPcSystemAssemble(object? sender, RoutedEventArgs e) => ContentHost.Content = new PcBuilderView();
        private void OnMenuGenerateInvoice(object? sender, RoutedEventArgs e) => ContentHost.Content = new InvoiceView();
        private void BeimMenueFirmendaten(object? sender, RoutedEventArgs e) => ContentHost.Content = new FirmendatenView();
        private void BeimMenueUmsatz(object? sender, RoutedEventArgs e) => ContentHost.Content = new UmsatzView();
        private void OnMenuMainboard(object? sender, RoutedEventArgs e)
        {
            var view = new MainboardView();
            view.Gespeichert += board => App.Mainboards.Add(board);
            ContentHost.Content = view;
        }
        private void OnMenuCpu(object? sender, RoutedEventArgs e)
        {
            var view = new CpuView();
            view.Gespeichert += cpu => App.CPUs.Add(cpu);
            ContentHost.Content = view;
        }

        private void OnMenuRam(object? sender, RoutedEventArgs e)
        {
            var view = new RamView();
            view.Gespeichert += data => App.Rams.Add(data);
            ContentHost.Content = view;
        }

        private void OnMenuSsd(object? sender, RoutedEventArgs e)
        {
            var view = new SsdView();
            view.Gespeichert += data => App.SSDs.Add(data);
            ContentHost.Content = view;
        }

        private void OnMenuNetzteil(object? sender, RoutedEventArgs e)
        {
            var view = new NetzteilView();
            view.Gespeichert += data => App.Netzteile.Add(data);
            ContentHost.Content = view;
        }

        private void OnMenuAllLists(object? sender, RoutedEventArgs e) => AlleListenOeffnen();

        // Kunden > Einpflegen
        private void BeimMenueKundeEinpflegen(object? sender, RoutedEventArgs e)
        {
            var ansicht = new KundeView();
            ansicht.Gespeichert += kunde => App.Kunden.Add(kunde);
            ContentHost.Content = ansicht;
        }

        // Kunden > Bearbeiten: Funktion noch nicht implementiert
        private async void BeimMenueKundeBearbeiten(object? sender, RoutedEventArgs e)
        {
            await Dialogs.ShowMessage(this, "Kunden", "Noch nicht verfügbar.");
        }
    }
}
