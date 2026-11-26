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
    public partial class NetzteilView : UserControl
    {
        public event Action<Netzteil>? Gespeichert;

        public NetzteilView()
        {
            InitializeComponent();
            cmbZertifizierung.ItemsSource = Enum.GetValues<Effizienz>();
            cmbZertifizierung.SelectedItem = Effizienz.Bronze;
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

            if (!int.TryParse(txtLeistungWatt.Text, out int leistungWatt) || leistungWatt <= 0)
            {
                SetError(txtLeistungWatt, "Bitte Leistung (Watt) angeben.");
                ok = false;
            }

            if (cmbZertifizierung.SelectedItem == null)
            {
                SetError(cmbZertifizierung, "Bitte Zertifizierung angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var data = new Netzteil(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, leistungWatt, (Effizienz)cmbZertifizierung.SelectedItem!);

                Gespeichert?.Invoke(data);

                await Dialogs.ShowMessage(this, "Netzteil",
                    $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nPreis: {data.Preis:0.00} €\nLeistung: {data.LeistungWatt} W\nZertifizierung: {data.Zertifizierung}");

                ResetFields();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Netzteil", ex.Message);
                return;
            }
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e) => ResetFields();

        private void ResetFields()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtPreis.Text = "";
            txtLeistungWatt.Text = "";
            cmbZertifizierung.SelectedIndex = 0;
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
            ClearError(txtLeistungWatt);
            ClearError(cmbZertifizierung);
        }
        #endregion
    }
}
