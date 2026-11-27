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
    public partial class KundeView : UserControl
    {
        public event Action<Kunde>? Gespeichert;

        public KundeView()
        {
            InitializeComponent();
        }

        private Kunde? bearbeiteterEintrag;

        /// <summary>
        /// Lädt einen bestehenden Kunden zum Bearbeiten.
        /// </summary>
        /// <param name="eintrag">Der zu bearbeitende Kunde.</param>
        public void ZumBearbeitenLaden(Kunde eintrag)
        {
            bearbeiteterEintrag = eintrag;

            txtNachname.Text = eintrag.Nachname;
            txtPlz.Text = eintrag.Plz;
            txtOrt.Text = eintrag.Ort;
            txtVorname.Text = eintrag.Vorname;
            txtStrasse.Text = eintrag.Strasse;
            txtEmail.Text = eintrag.Email;
            txtTelefon.Text = eintrag.Telefon;

            btnSpeichern.Content = "Änderungen speichern";
        }

        private async void BeimSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            FehlerAlleEntfernen();
            bool gueltig = true;

            if (string.IsNullOrWhiteSpace(txtNachname.Text))
            {
                FehlerSetzen(txtNachname, "Bitte Nachnamen angeben.");
                gueltig = false;
            }

            if (string.IsNullOrWhiteSpace(txtOrt.Text))
            {
                FehlerSetzen(txtOrt, "Bitte Ort angeben.");
                gueltig = false;
            }

            if (txtPlz.Text == null || txtPlz.Text.Length != 5 || !int.TryParse(txtPlz.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                FehlerSetzen(txtPlz, "Bitte eine 5-stellige PLZ angeben.");
                gueltig = false;
            }

            if (!gueltig) return;

            Kunde kunde;
            try
            {
                kunde = new Kunde(
                    txtNachname.Text!.Trim(),
                    txtPlz.Text!.Trim(),
                    txtOrt.Text!.Trim(),
                    txtVorname.Text!.Trim(),
                    txtStrasse.Text!.Trim(),
                    txtEmail.Text!.Trim(),
                    txtTelefon.Text!.Trim(),
                    bearbeiteterEintrag?.Id
                );
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Kunde", ex.Message);
                return;
            }

            await Dialogs.ShowMessage(this, "Kunde", "Kunde gespeichert.");

            Gespeichert?.Invoke(kunde);

            FelderZuruecksetzen();
        }

        private void BeimAbbrechenKlick(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtVorname.Text = "";
            txtNachname.Text = "";
            txtStrasse.Text = "";
            txtPlz.Text = "";
            txtOrt.Text = "";
            txtEmail.Text = "";
            txtTelefon.Text = "";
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
            FehlerEntfernen(txtVorname);
            FehlerEntfernen(txtNachname);
            FehlerEntfernen(txtStrasse);
            FehlerEntfernen(txtPlz);
            FehlerEntfernen(txtOrt);
            FehlerEntfernen(txtEmail);
            FehlerEntfernen(txtTelefon);
        }
        #endregion
    }
}
