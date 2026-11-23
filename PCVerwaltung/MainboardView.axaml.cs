using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;
using System;

namespace PCVerwaltung
{
    public partial class MainboardView : UserControl
    {
        public event Action<Mainboard>? Gespeichert;

        public MainboardView()
        {
            InitializeComponent();
            cmbFormfaktor.ItemsSource = Enum.GetValues<Formfaktor>();
            cmbFormfaktor.SelectedIndex = 0;
            cmbSockel.ItemsSource = Enum.GetValues<SockelTyp>();
            cmbSockel.SelectedIndex = 0;
        }

        private async void BeimSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            FehlerAlleEntfernen();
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

            if (cmbFormfaktor.SelectedItem == null)
            {
                FehlerSetzen(cmbFormfaktor, "Bitte Formfaktor wählen.");
                ok = false;
            }

            if (cmbSockel.SelectedItem == null)
            {
                FehlerSetzen(cmbSockel, "Bitte Sockel wählen.");
                ok = false;
            }

            if (!ok) return;

            var mainboard = new Mainboard(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), (Formfaktor)cmbFormfaktor.SelectedItem!, (SockelTyp)cmbSockel.SelectedItem!);
            Gespeichert?.Invoke(mainboard);

            await Dialogs.ShowMessage(this, "Mainboard", $"Gespeichert:\nHersteller: {mainboard.Hersteller}\nModell: {mainboard.Modell}\nFormfaktor: {mainboard.Formfaktor}\nSockel: {mainboard.Sockel}");

            FelderZuruecksetzen();
        }

        private void BeimAbbrechenKlick(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            cmbFormfaktor.SelectedIndex = 0;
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
            FehlerEntfernen(txtHersteller);
            FehlerEntfernen(txtModell);
            FehlerEntfernen(cmbFormfaktor);
            FehlerEntfernen(cmbSockel);
        }
        #endregion
    }
}
