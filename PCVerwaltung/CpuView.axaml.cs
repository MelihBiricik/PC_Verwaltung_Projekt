using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class CpuView : UserControl
    {
        public event Action<CPU>? Gespeichert;

        private CpuViewModel viewModel = new();

        public CpuView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (cpu) => Gespeichert?.Invoke(cpu);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(CPU eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
