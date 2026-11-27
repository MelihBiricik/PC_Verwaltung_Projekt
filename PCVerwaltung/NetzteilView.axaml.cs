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

        private Netzteil? bearbeiteterEintrag;

        public NetzteilView()
        {
            InitializeComponent();
            cmbZertifizierung.ItemsSource = Enum.GetValues<Effizienz>();
            cmbZertifizierung.SelectedItem = Effizienz.Bronze;
        }

        private async void BeimSpeichernKlicken(object? sender, RoutedEventArgs e)
        {
            AlleFehlerLoeschen();

            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtHersteller.Text))
            {
                FehlerSetzen(txtHersteller, "Bitte Hersteller angeben.");
                ok = false;
            }

            if (string.IsNullOrWhiteSpace(txtModell.Text))
            {
                FehlerSetzen(txtModell, "Bitte Modell angeben.");
                ok = false;
            }

            if (!decimal.TryParse(txtPreis.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var preis))
            {
                FehlerSetzen(txtPreis, "Bitte einen gültigen Preis angeben.");
                ok = false;
            }

            if (!int.TryParse(txtLeistungWatt.Text, out int leistungWatt) || leistungWatt <= 0)
            {
                FehlerSetzen(txtLeistungWatt, "Bitte Leistung (Watt) angeben.");
                ok = false;
            }

            if (cmbZertifizierung.SelectedItem == null)
            {
                FehlerSetzen(cmbZertifizierung, "Bitte Zertifizierung angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var data = new Netzteil(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, leistungWatt, (Effizienz)cmbZertifizierung.SelectedItem!, bearbeiteterEintrag?.Id);

                await Dialogs.ShowMessage(this, "Netzteil",
                    $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nPreis: {data.Preis:0.00} €\nLeistung: {data.LeistungWatt} W\nZertifizierung: {data.Zertifizierung}");

                Gespeichert?.Invoke(data);

                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Netzteil", ex.Message);
                return;
            }
        }

        private void BeimAbbrechenKlicken(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtPreis.Text = "";
            txtLeistungWatt.Text = "";
            cmbZertifizierung.SelectedIndex = 0;
            AlleFehlerLoeschen();
        }

        /// <summary>
        /// Lädt ein Netzteil in die Bearbeitungsansicht.
        /// </summary>
        /// <param name="eintrag">Das zu bearbeitende Netzteil.</param>
        public void ZumBearbeitenLaden(Netzteil eintrag)
        {
            bearbeiteterEintrag = eintrag;
            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            txtLeistungWatt.Text = eintrag.LeistungWatt.ToString();
            cmbZertifizierung.SelectedItem = eintrag.Zertifizierung;
            btnSpeichern.Content = "Änderungen speichern";
        }

        #region Simple-Validation-Helpers
        private static readonly IBrush FehlerPinsel = new SolidColorBrush(Color.FromRgb(220, 20, 60)); // Crimson

        private static void FehlerSetzen(TemplatedControl c, string msg)
        {
            c.BorderBrush = FehlerPinsel;
            c.BorderThickness = new Thickness(1.5);
            ToolTip.SetTip(c, msg);
        }

        private static void FehlerLoeschen(TemplatedControl c)
        {
            c.ClearValue(TemplatedControl.BorderBrushProperty);
            c.ClearValue(TemplatedControl.BorderThicknessProperty);
            c.ClearValue(ToolTip.TipProperty);
        }

        private void AlleFehlerLoeschen()
        {
            FehlerLoeschen(txtHersteller);
            FehlerLoeschen(txtModell);
            FehlerLoeschen(txtPreis);
            FehlerLoeschen(txtLeistungWatt);
            FehlerLoeschen(cmbZertifizierung);
        }
        #endregion
    }
}
