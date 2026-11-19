using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class GehaeuseView : UserControl
    {
        // Event, damit der Host (MainView) das Ergebnis bekommt
        public event Action<Case>? Saved;

        public GehaeuseView()
        {
            InitializeComponent();
            cmbFormfaktor.ItemsSource = Enum.GetValues<Formfaktor>();
            cmbFormfaktor.SelectedItem = Formfaktor.ATX;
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

            if (!ok) return;

            var data = new Case(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), (Formfaktor)cmbFormfaktor.SelectedItem!);

            Saved?.Invoke(data);

            await Dialogs.ShowMessage(this, "Gehäuse",
                $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nFormfaktor: {data.Formfaktor}");

            ResetFields();
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e) => ResetFields();

        private void ResetFields()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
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
        }
        #endregion
    }
}
