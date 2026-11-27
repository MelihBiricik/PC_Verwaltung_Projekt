using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using System;
using System.Globalization;

namespace PCVerwaltung
{
    public partial class PcBuilderView : UserControl
    {
        public PcBuilderView()
        {
            InitializeComponent();
            // DataContext wird vom App-Objekt bereitgestellt
            DataContext = App.Data;
            // Gesamtpreis beim Initialisieren berechnen
            GesamtpreisAktualisieren();
        }

        /// <summary>
        /// Aktualisiert den Gesamtpreis basierend auf den gewählten Komponenten und der Montagepauschale.
        /// </summary>
        private void GesamtpreisAktualisieren()
        {
            // Sicherheitscheck, um NullReferenceExceptions während des Initialisierens zu vermeiden
            if (CmbCase == null || CmbMainboard == null || CmbCpu == null || CmbRam == null || CmbSsd == null || CmbNetzteil == null || TxtMontagepauschale == null || TxtGesamtpreis == null)
            {
                return;
            }

            // Komponenten aus den Comboboxen auslesen
            var caseItem = CmbCase.SelectedItem as Case;
            var mbItem = CmbMainboard.SelectedItem as Mainboard;
            var cpuItem = CmbCpu.SelectedItem as CPU;
            var ramItem = CmbRam.SelectedItem as Ram;
            var ssdItem = CmbSsd.SelectedItem as SSD;
            var psuItem = CmbNetzteil.SelectedItem as Netzteil;

            // Wenn eine Komponente nicht ausgewählt ist, nichts tun
            if (caseItem == null || mbItem == null || cpuItem == null || ramItem == null || ssdItem == null || psuItem == null)
            {
                return;
            }

            // Montagepauschale parsen (CurrentCulture, leerer Text = 0)
            decimal pauschale = 0;
            string? pauschaleText = TxtMontagepauschale.Text;
            if (!string.IsNullOrWhiteSpace(pauschaleText))
            {
                if (!decimal.TryParse(pauschaleText, NumberStyles.Any, CultureInfo.CurrentCulture, out pauschale))
                {
                    // Ungültige Eingabe, keine Aktualisierung
                    return;
                }
            }

            // Gesamtpreis berechnen (Summe der Preise + Pauschale)
            decimal gesamtPreis = caseItem.Preis + mbItem.Preis + cpuItem.Preis + ramItem.Preis + ssdItem.Preis + psuItem.Preis + pauschale;

            // TextBlock aktualisieren
            TxtGesamtpreis.Text = $"Gesamtpreis: {gesamtPreis:F2} €";
        }

        /// <summary>
        /// Handler für Änderungen an den Auswahl-Comboboxen.
        /// </summary>
        private void BeiAuswahlGeaendert(object? sender, SelectionChangedEventArgs e)
        {
            GesamtpreisAktualisieren();
        }

        /// <summary>
        /// Handler für Änderungen am Textfeld für die Montagepauschale.
        /// </summary>
        private void BeiPauschaleGeaendert(object? sender, TextChangedEventArgs e)
        {
            GesamtpreisAktualisieren();
        }

        /// <summary>
        /// Handler für den Speichern-Button.
        /// </summary>
        private async void OnSaveClick(object? sender, RoutedEventArgs e)
        {
            // Alle sechs Komponenten auslesen
            var selCase = CmbCase.SelectedItem as Case;
            var selMb = CmbMainboard.SelectedItem as Mainboard;
            var selCpu = CmbCpu.SelectedItem as CPU;
            var selRam = CmbRam.SelectedItem as Ram;
            var selSsd = CmbSsd.SelectedItem as SSD;
            var selNetzteil = CmbNetzteil.SelectedItem as Netzteil;

            // Prüfen, ob alle Komponenten ausgewählt sind
            if (selCase is null || selMb is null || selCpu is null || selRam is null || selSsd is null || selNetzteil is null)
            {
                await Dialogs.ShowMessage(this, "Auswahl unvollständig", "Bitte alle Komponenten auswählen.");
                return;
            }

            // Montagepauschale parsen
            decimal pauschale = 0;
            string? pauschaleText = TxtMontagepauschale.Text;
            if (!string.IsNullOrWhiteSpace(pauschaleText))
            {
                if (!decimal.TryParse(pauschaleText, NumberStyles.Any, CultureInfo.CurrentCulture, out pauschale))
                {
                    await Dialogs.ShowMessage(this, "Montagepauschale ungültig", "Bitte eine gültige Zahl eingeben.");
                    return;
                }
            }

            // PC erstellen und speichern
            try
            {
                var pc = new PC(selCase, selCpu, selMb, selRam, selSsd, selNetzteil, pauschale);
                App.PCs.Add(pc);
                await Dialogs.ShowMessage(this, "Gespeichert", "PC wurde erfolgreich hinzugefügt.");
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Inkompatibel", ex.Message);
            }
        }
    }
}
