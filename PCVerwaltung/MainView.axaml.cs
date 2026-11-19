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

        private void OnMenuGehaeuse(object? sender, RoutedEventArgs e)
        {
            var view = new GehaeuseView();
            view.Saved += data =>
            {
                // TODO: hier weiterverarbeiten (DB speichern, Liste refreshen, etc.)
                App.Cases.Add(data);
            };
            ContentHost.Content = view;
        }

        private void OnMenuPcSystemAssemble(object? sender, RoutedEventArgs e) => ContentHost.Content = new PcBuilderView();
        private void OnMenuGenerateInvoice(object? sender, RoutedEventArgs e) => ContentHost.Content = new PcBuilderView();
        private void OnMenuMainboard(object? sender, RoutedEventArgs e) => ContentHost.Content = new MainboardView();
        private void OnMenuCpu(object? sender, RoutedEventArgs e) => ContentHost.Content = new CpuView();
        private void OnMenuRam(object? sender, RoutedEventArgs e) => ContentHost.Content = new RamView();
        private void OnMenuAllLists(object? sender, RoutedEventArgs e) => ContentHost.Content = new AllListsView();
    }
}
