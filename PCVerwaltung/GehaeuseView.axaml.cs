using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;
using System.Globalization;

namespace PCVerwaltung
{
    public partial class GehaeuseView : UserControl
    {
        // Event, damit der Host (MainView) das Ergebnis bekommt
        public event Action<Case>? Saved;

        // Feld für den aktuellen Bearbeitungszustand
        private Case? bearbeiteterEintrag;

        public GehaeuseView()
        {
            InitializeComponent();
            cmbFormfaktor.ItemsSource = Enum.GetValues<Formfaktor>();
            cmbFormfaktor.SelectedItem = Formfaktor.ATX;
        }

        /// <summary>
        /// Lädt einen bestehenden Eintrag zum Bearbeiten.
        /// </summary>
        /// <param name="eintrag">Der zu bearbeitende Case-Eintrag.</param>
        public void ZumBearbeitenLaden(Case eintrag)
        {
            bearbeiteterEintrag = eintrag;

            txtHersteller.Text = eintrag.Hersteller;
            txtModell.Text = eintrag.Modell;
            txtPreis.Text = eintrag.Preis.ToString(CultureInfo.CurrentCulture);
            cmbFormfaktor.SelectedItem = eintrag.Formfaktor;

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

            if (!ok) return;

            Case data;
            try
            {
                data = new Case(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), preis, (Formfaktor)cmbFormfaktor.SelectedItem!, bearbeiteterEintrag?.Id);
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Gehäuse", ex.Message);
                return;
            }

            // Reihenfolge: Erfolgsmeldung zuerst, dann Event, dann Reset
            await Dialogs.ShowMessage(this, "Gehäuse",
                $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nFormfaktor: {data.Formfaktor}\nPreis: {data.Preis:0.00} €");

            Saved?.Invoke(data);

            ResetFields();
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e) => ResetFields();

        private void ResetFields()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtPreis.Text = "";
            cmbFormfaktor.SelectedIndex = 0;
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
            ClearError(cmbFormfaktor);
            ClearError(txtPreis);
        }
        #endregion
    }
}
