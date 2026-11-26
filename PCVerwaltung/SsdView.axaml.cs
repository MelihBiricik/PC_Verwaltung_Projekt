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
    public partial class SsdView : UserControl
    {
        public event Action<SSD>? Gespeichert;

        public SsdView()
        {
            InitializeComponent();
            cmbSchnittstelle.ItemsSource = Enum.GetValues<SsdSchnittstelle>();
            cmbSchnittstelle.SelectedItem = SsdSchnittstelle.SATA;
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

            if (cmbSchnittstelle.SelectedItem == null)
            {
                SetError(cmbSchnittstelle, "Bitte Schnittstelle angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var data = new SSD(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, kapazitaetGb, (SsdSchnittstelle)cmbSchnittstelle.SelectedItem!);

                Gespeichert?.Invoke(data);

                await Dialogs.ShowMessage(this, "SSD",
                    $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nPreis: {data.Preis:0.00} €\nKapazität: {data.KapazitaetGb} GB\nSchnittstelle: {data.Schnittstelle}");

                ResetFields();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "SSD", ex.Message);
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
            cmbSchnittstelle.SelectedIndex = 0;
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
            ClearError(cmbSchnittstelle);
        }
        #endregion
    }
}
