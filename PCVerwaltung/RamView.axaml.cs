using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class RamView : UserControl
    {
        public event Action<Ram>? Gespeichert;

        private RamViewModel viewModel = new();

        public RamView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (ram) => Gespeichert?.Invoke(ram);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Ram eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
