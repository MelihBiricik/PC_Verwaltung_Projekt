using System.Collections.ObjectModel;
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
    }
}
