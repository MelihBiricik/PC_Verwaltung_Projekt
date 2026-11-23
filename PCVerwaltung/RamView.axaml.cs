using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class RamView : UserControl
    {
        public event Action<Ram>? Gespeichert;

        public RamView()
        {
            InitializeComponent();
            cmbTyp.ItemsSource = Enum.GetValues<RamTyp>();
            cmbTyp.SelectedItem = RamTyp.DDR4;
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

            if (cmbTyp.SelectedItem == null)
            {
                SetError(cmbTyp, "Bitte Typ angeben.");
                ok = false;
            }

            if (!ok) return;

            var data = new Ram(txtHersteller.Text!.Trim(), txtModell.Text!.Trim(), kapazitaetGb, (RamTyp)cmbTyp.SelectedItem!, taktMhz);

            Gespeichert?.Invoke(data);

            await Dialogs.ShowMessage(this, "RAM",
                $"Gespeichert:\nHersteller: {data.Hersteller}\nModell: {data.Modell}\nKapazität: {data.KapazitaetGb} GB\nTyp: {data.Typ}\nTakt: {data.TaktMhz} MHz");

            ResetFields();
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e) => ResetFields();

        private void ResetFields()
        {
            txtHersteller.Text = "";
            txtModell.Text = "";
            txtKapazitaetGb.Text = "";
            cmbTyp.SelectedIndex = 0;
            txtTaktMhz.Text = "";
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
            ClearError(txtKapazitaetGb);
            ClearError(cmbTyp);
            ClearError(txtTaktMhz);
        }
        #endregion
    }
}
