using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class CpuView : UserControl
    {
        // Event, damit der Host (MainView) die neue CPU bekommt
        public event Action<CPU>? Gespeichert;

        public CpuView()
        {
            InitializeComponent();
            cmbSockel.ItemsSource = Enum.GetValues<SockelTyp>();
            cmbSockel.SelectedIndex = 0;
        }

        private async void BeimSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            FehlerAlleEntfernen();

            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtModell.Text))
            {
                FehlerSetzen(txtModell, "Bitte Modell angeben.");
                ok = false;
            }

            if (numTaktfrequenz.Value is not decimal takt || takt <= 0)
            {
                FehlerSetzen(numTaktfrequenz, "Bitte eine Taktfrequenz größer 0 angeben.");
                ok = false;
            }

            if (cmbSockel.SelectedItem is not SockelTyp)
            {
                FehlerSetzen(cmbSockel, "Bitte Sockel wählen.");
                ok = false;
            }

            if (!ok) return;

            var cpu = new CPU(txtModell.Text!.Trim(), (double)numTaktfrequenz.Value!.Value, (SockelTyp)cmbSockel.SelectedItem!);

            Gespeichert?.Invoke(cpu);

            await Dialogs.ShowMessage(this, "CPU",
                $"Gespeichert:\nModell: {cpu.Modell}\nTaktfrequenz: {cpu.Taktfrequenz:0.##} GHz\nSockel: {cpu.Sockel}");

            FelderZuruecksetzen();
        }

        private void BeimAbbrechenKlick(object? sender, RoutedEventArgs e) => FelderZuruecksetzen();

        private void FelderZuruecksetzen()
        {
            txtModell.Text = "";
            numTaktfrequenz.Value = 0;
            cmbSockel.SelectedIndex = 0;
            FehlerAlleEntfernen();
        }

        #region Einfache-Validierungs-Helfer
        private static readonly IBrush FehlerPinsel = new SolidColorBrush(Color.FromRgb(220, 20, 60)); // Crimson

        private static void FehlerSetzen(TemplatedControl c, string meldung)
        {
            c.BorderBrush = FehlerPinsel;
            c.BorderThickness = new Thickness(1.5);
            ToolTip.SetTip(c, meldung);
        }

        private static void FehlerEntfernen(TemplatedControl c)
        {
            c.ClearValue(TemplatedControl.BorderBrushProperty);
            c.ClearValue(TemplatedControl.BorderThicknessProperty);
            c.ClearValue(ToolTip.TipProperty);
        }

        private void FehlerAlleEntfernen()
        {
            FehlerEntfernen(txtModell);
            FehlerEntfernen(numTaktfrequenz);
            FehlerEntfernen(cmbSockel);
        }
        #endregion
    }
}
