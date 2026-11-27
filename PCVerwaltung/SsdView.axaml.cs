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

        private SSD? bearbeiteterEintrag;

        public SsdView()
        {
            InitializeComponent();
            cmbSchnittstelle.ItemsSource = Enum.GetValues<SsdSchnittstelle>();
            cmbSchnittstelle.SelectedItem = SsdSchnittstelle.SATA;
        }

        /// <summary>
        /// Lädt die Daten eines bestehenden SSD-Eintrags in die Eingabefelder zum Bearbeiten.
        /// </summary>
        /// <param name="eintrag">Der zu bearbeitende SSD-Eintrag.</param>
        public void ZumBearbeitenLaden(SSD eintrag)
        {
            bearbeiteterEintrag = eintrag;
            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            txtKapazitaetGb.Text = eintrag.KapazitaetGb.ToString();
            cmbSchnittstelle.SelectedItem = eintrag.Schnittstelle;
            btnSpeichern.Content = "Änderungen speichern";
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

            if (!int.TryParse(txtKapazitaetGb.Text, out int kapazitaetGb) || kapazitaetGb <= 0)
            {
                FehlerSetzen(txtKapazitaetGb, "Bitte Kapazität (GB) angeben.");
                ok = false;
            }

            if (cmbSchnittstelle.SelectedItem == null)
            {
                FehlerSetzen(cmbSchnittstelle, "Bitte Schnittstelle angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var data = new SSD(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, kapazitaetGb, (SsdSchnittstelle)cmbSchnittstelle.SelectedItem!, bearbeiteterEintrag?.Id);

                await Dialogs.ShowMessage(this, "SSD",
                    $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nPreis: {data.Preis:0.00} €\nKapazität: {data.KapazitaetGb} GB\nSchnittstelle: {data.Schnittstelle}");

                Gespeichert?.Invoke(data);

                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "SSD", ex.Message);
                return;
            }
        }

        private void BeimAbbrechenKlicken(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtPreis.Text = "";
            txtKapazitaetGb.Text = "";
            cmbSchnittstelle.SelectedIndex = 0;
            AlleFehlerLoeschen();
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
            FehlerLoeschen(txtKapazitaetGb);
            FehlerLoeschen(cmbSchnittstelle);
        }
        #endregion
    }
}
