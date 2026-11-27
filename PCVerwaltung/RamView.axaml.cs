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
    public partial class RamView : UserControl
    {
        public event Action<Ram>? Gespeichert;

        private Ram? bearbeiteterEintrag;

        public RamView()
        {
            InitializeComponent();
            cmbTyp.ItemsSource = Enum.GetValues<RamTyp>();
            cmbTyp.SelectedItem = RamTyp.DDR4;
        }

        /// <summary>
        /// Lädt einen RAM-Eintrag zum Bearbeiten in die Steuerelemente.
        /// </summary>
        /// <param name="eintrag">Der zu bearbeitende RAM-Eintrag.</param>
        public void ZumBearbeitenLaden(Ram eintrag)
        {
            bearbeiteterEintrag = eintrag;
            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            txtKapazitaetGb.Text = eintrag.KapazitaetGb.ToString();
            cmbTyp.SelectedItem = eintrag.Typ;
            txtTaktMhz.Text = eintrag.TaktMhz.ToString();
            txtAnzahlModule.Text = eintrag.AnzahlModule.ToString();
            btnSpeichern.Content = "Änderungen speichern";
        }

        private async void OnSaveClick(object? sender, RoutedEventArgs e)
        {
            ClearAllErrors();

            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtHersteller.Text))
            {
                SetError(txtHersteller, "Bitte Hersteller angeben.");
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(txtModell.Text))
            {
                SetError(txtModell, "Bitte Modell angeben.");
                ok = false;
            }

            if (!decimal.TryParse(txtPreis.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var preis))
            {
                SetError(txtPreis, "Bitte einen gültigen Preis angeben.");
                ok = false;
            }

            if (!int.TryParse(txtKapazitaetGb.Text, out int kapazitaetGb) || kapazitaetGb <= 0)
            {
                SetError(txtKapazitaetGb, "Bitte Kapazität (GB) angeben.");
                ok = false;
            }

            if (!int.TryParse(txtTaktMhz.Text, out int taktMhz) || taktMhz <= 0)
            {
                SetError(txtTaktMhz, "Bitte Takt (MHz) angeben.");
                ok = false;
            }

            if (!int.TryParse(txtAnzahlModule.Text, out int anzahlModule) || anzahlModule <= 0)
            {
                SetError(txtAnzahlModule, "Bitte Anzahl Module angeben.");
                ok = false;
            }

            if (cmbTyp.SelectedItem == null)
            {
                SetError(cmbTyp, "Bitte Typ angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var data = new Ram(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, kapazitaetGb, (RamTyp)cmbTyp.SelectedItem!, taktMhz, anzahlModule, bearbeiteterEintrag?.Id);

                await Dialogs.ShowMessage(this, "RAM",
                    $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nPreis: {data.Preis:0.00} €\nKapazität: {data.KapazitaetGb} GB\nTyp: {data.Typ}\nTakt: {data.TaktMhz} MHz\nModule: {data.AnzahlModule}");

                Gespeichert?.Invoke(data);

                ResetFields();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "RAM", ex.Message);
                return;
            }
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e) => ResetFields();

        private void ResetFields()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtPreis.Text = "";
            txtKapazitaetGb.Text = "";
            cmbTyp.SelectedIndex = 0;
            txtTaktMhz.Text = "";
            txtAnzahlModule.Text = "";
            bearbeiteterEintrag = null;
            ClearAllErrors();
        }

        #region Simple-Validation-Helpers
        private static readonly IBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(220, 20, 60)); // Crimson

        private static void SetError(TemplatedControl c, string msg)
        {
            c.BorderBrush = ErrorBrush;
            c.BorderThickness = new Thickness(1.5);
            ToolTip.SetTip(c, msg);
        }

        private static void ClearError(TemplatedControl c)
        {
            c.ClearValue(TemplatedControl.BorderBrushProperty);
            c.ClearValue(TemplatedControl.BorderThicknessProperty);
            c.ClearValue(ToolTip.TipProperty);
        }

        private void ClearAllErrors()
        {
            ClearError(txtHersteller);
            ClearError(txtModell);
            ClearError(txtPreis);
            ClearError(txtKapazitaetGb);
            ClearError(cmbTyp);
            ClearError(txtTaktMhz);
            ClearError(txtAnzahlModule);
        }
        #endregion
    }
}
