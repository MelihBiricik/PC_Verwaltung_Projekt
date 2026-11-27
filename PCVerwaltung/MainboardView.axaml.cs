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
    public partial class MainboardView : UserControl
    {
        public event Action<Mainboard>? Gespeichert;

        private Mainboard? bearbeiteterEintrag;

        public MainboardView()
        {
            InitializeComponent();
            cmbFormfaktor.ItemsSource = Enum.GetValues<Formfaktor>();
            cmbFormfaktor.SelectedIndex = 0;
            cmbSockel.ItemsSource = Enum.GetValues<SockelTyp>();
            cmbSockel.SelectedIndex = 0;
            cmbRamTyp.ItemsSource = Enum.GetValues<RamTyp>();
            cmbRamTyp.SelectedIndex = 0;
        }

        /// <summary>Lädt einen bestehenden Eintrag zum Bearbeiten ins Formular.</summary>
        public void ZumBearbeitenLaden(Mainboard eintrag)
        {
            bearbeiteterEintrag = eintrag;
            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            cmbFormfaktor.SelectedItem = eintrag.Formfaktor;
            cmbSockel.SelectedItem = eintrag.Sockel;
            cmbRamTyp.SelectedItem = eintrag.RamTyp;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            txtRamSteckplaetze.Text = eintrag.RamSteckplaetze.ToString();
            btnSpeichern.Content = "Änderungen speichern";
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

            if (cmbRamTyp.SelectedItem == null)
            {
                FehlerSetzen(cmbRamTyp, "Bitte RAM-Typ wählen.");
                ok = false;
            }

            if (!int.TryParse(txtRamSteckplaetze.Text, out int ramSteckplaetze) || ramSteckplaetze <= 0)
            {
                FehlerSetzen(txtRamSteckplaetze, "Bitte Anzahl RAM-Steckplätze angeben.");
                ok = false;
            }

            if (!decimal.TryParse(txtPreis.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var preis))
            {
                FehlerSetzen(txtPreis, "Bitte einen gültigen Preis angeben.");
                ok = false;
            }

            if (!ok) return;

            try
            {
                var mainboard = new Mainboard(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, (Formfaktor)cmbFormfaktor.SelectedItem!, (SockelTyp)cmbSockel.SelectedItem!, (RamTyp)cmbRamTyp.SelectedItem!, ramSteckplaetze, bearbeiteterEintrag?.Id);

                await Dialogs.ShowMessage(this, "Mainboard", $"Gespeichert:\nHersteller: {mainboard.Hersteller}\nModell: {mainboard.Modell}\nFormfaktor: {mainboard.Formfaktor}\nSockel: {mainboard.Sockel}\nRAM-Typ: {mainboard.RamTyp}\nRAM-Steckplätze: {mainboard.RamSteckplaetze}\nPreis: {mainboard.Preis:0.00} €");

                Gespeichert?.Invoke(mainboard);

                FelderZuruecksetzen();
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Mainboard", ex.Message);
                return;
            }
        }

        private void BeimAbbrechenKlick(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            cmbFormfaktor.SelectedIndex = 0;
            cmbSockel.SelectedIndex = 0;
            cmbRamTyp.SelectedIndex = 0;
            txtPreis.Text = "";
            txtRamSteckplaetze.Text = "";
            bearbeiteterEintrag = null;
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
            FehlerEntfernen(cmbRamTyp);
            FehlerEntfernen(txtPreis);
            FehlerEntfernen(txtRamSteckplaetze);
        }
        #endregion
    }
}
