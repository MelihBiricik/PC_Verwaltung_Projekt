using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;
using System;
using System.Globalization;

namespace PCVerwaltung
{
    public partial class CpuView : UserControl
    {
        public event Action<CPU>? Gespeichert;

        public CpuView()
        {
            InitializeComponent();
            cmbSockel.ItemsSource = Enum.GetValues<SockelTyp>();
            cmbSockel.SelectedIndex = 0;
        }

        private CPU? bearbeiteterEintrag;

        /// <summary>
        /// Lädt einen CPU-Eintrag zum Bearbeiten vor.
        /// </summary>
        /// <param name="eintrag">Der zu bearbeitende CPU-Eintrag.</param>
        public void ZumBearbeitenLaden(CPU eintrag)
        {
            bearbeiteterEintrag = eintrag;
            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            numTaktfrequenz.Value = (decimal)eintrag.Taktfrequenz;
            cmbSockel.SelectedItem = eintrag.Sockel;
            btnSpeichern.Content = "Änderungen speichern";
        }

        private async void BeimSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            FehlerAlleEntfernen();
            bool gueltig = true;

            if (string.IsNullOrWhiteSpace(txtHersteller.Text))
            {
                FehlerSetzen(txtHersteller, "Bitte Hersteller angeben.");
                gueltig = false;
            }

            if (string.IsNullOrWhiteSpace(txtModell.Text))
            {
                FehlerSetzen(txtModell, "Bitte Modell angeben.");
                gueltig = false;
            }

            if (numTaktfrequenz.Value == null || numTaktfrequenz.Value <= 0)
            {
                FehlerSetzen(numTaktfrequenz, "Bitte eine Taktfrequenz größer 0 angeben.");
                gueltig = false;
            }

            decimal preis = 0;
            if (!decimal.TryParse(txtPreis.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out preis))
            {
                FehlerSetzen(txtPreis, "Bitte einen gültigen Preis angeben.");
                gueltig = false;
            }

            if (!gueltig) return;

            CPU cpu;
            try
            {
                cpu = new CPU(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, (double)numTaktfrequenz.Value!.Value, (SockelTyp)cmbSockel.SelectedItem!, bearbeiteterEintrag?.Id);
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "CPU", ex.Message);
                return;
            }

            await Dialogs.ShowMessage(this, "CPU", $"Gespeichert:\nHersteller: {cpu.Hersteller}\nModell: {cpu.Modell}\nPreis: {cpu.Preis:0.00} €\nTaktfrequenz: {cpu.Taktfrequenz:0.##} GHz\nSockel: {cpu.Sockel}");

            Gespeichert?.Invoke(cpu);

            FelderZuruecksetzen();
        }

        private void BeimAbbrechenKlick(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtModell.Text = "";
            txtHersteller.Text = "";
            txtPreis.Text = "";
            numTaktfrequenz.Value = 0;
            cmbSockel.SelectedIndex = 0;
            FehlerAlleEntfernen();
        }

        #region Validierungs-Helfer
        private static readonly IBrush FehlerBrush = new SolidColorBrush(Color.FromRgb(220, 20, 60));

        private static void FehlerSetzen(TemplatedControl c, string msg)
        {
            c.BorderBrush = FehlerBrush;
            c.BorderThickness = new Thickness(1.5);
            ToolTip.SetTip(c, msg);
        }

        private static void FehlerEntfernen(TemplatedControl c)
        {
            c.ClearValue(TemplatedControl.BorderBrushProperty);
            c.ClearValue(TemplatedControl.BorderThicknessProperty);
            c.ClearValue(ToolTip.TipProperty);
        }

        private void FehlerAlleEntfernen()
        {
            FehlerEntfernen(txtModell);
            FehlerEntfernen(numTaktfrequenz);
            FehlerEntfernen(cmbSockel);
            FehlerEntfernen(txtHersteller);
            FehlerEntfernen(txtPreis);
        }
        #endregion
    }
}
