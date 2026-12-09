using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class SsdView : UserControl
    {
        public event Action<SSD>? Gespeichert;

        private SsdViewModel viewModel = new();

        public SsdView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (ssd) => Gespeichert?.Invoke(ssd);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(SSD eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
