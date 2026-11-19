using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class PcBuilderView : UserControl
    {
        public PcBuilderView()
        {
            InitializeComponent();
            // App stellt Cases, CPUs, Mainboards, PCs bereit
            DataContext = App.Data;
        }

        private async void OnSaveClick(object? sender, RoutedEventArgs e)
        {
            var selCase = CmbCase.SelectedItem as Case;
            var selMb = CmbMainboard.SelectedItem as Mainboard;
            var selCpu = CmbCpu.SelectedItem as CPU;

            if (selCase is null || selMb is null || selCpu is null)
            {
                await Dialogs.ShowMessage(this, "Auswahl unvollständig",
                                          "Bitte Gehäuse, Mainboard und CPU auswählen.");
                return;
            }

            // Einfache Kompatibilitätsprüfung (Case ↔ Mainboard Formfaktor)
            bool fits = selCase.Formfaktor switch
            {
                Formfaktor.ATX => true,
                Formfaktor.MicroATX => selMb.Formfaktor == Formfaktor.MicroATX || selMb.Formfaktor == Formfaktor.MiniITX,
                Formfaktor.MiniITX => selMb.Formfaktor == Formfaktor.MiniITX,
                _ => false
            };

            if (!fits)
            {
                await Dialogs.ShowMessage(this, "Inkompatibel",
                    $"Formfaktor nicht kompatibel:\nGehäuse {selCase.Formfaktor} ↔ Board {selMb.Formfaktor}");
                return;
            }

            // Optional: CPU↔Mainboard-Sockel prüfen, falls CPU.Sockel existiert
            var cpuSockelProp = typeof(CPU).GetProperty("Sockel");
            if (cpuSockelProp != null)
            {
                var cpuSockel = cpuSockelProp.GetValue(selCpu);
                if (!Equals(cpuSockel, selMb.Sockel))
                {
                    await Dialogs.ShowMessage(this, "Inkompatibel",
                        $"Sockel nicht kompatibel:\nCPU {cpuSockel} ↔ Board {selMb.Sockel}");
                    return;
                }
            }

            // Speichern – ObservableCollection aktualisiert die Liste automatisch
            App.PCs.Add(new PC(selCase, selCpu, selMb));

            await Dialogs.ShowMessage(this, "Gespeichert", "PC zur Liste hinzugefügt.");
        }
    }
}
