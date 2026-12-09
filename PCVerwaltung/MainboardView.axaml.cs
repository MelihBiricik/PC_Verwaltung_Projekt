using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class MainboardView : UserControl
    {
        public event Action<Mainboard>? Gespeichert;

        private MainboardViewModel viewModel = new();

        public MainboardView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (mb) => Gespeichert?.Invoke(mb);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Mainboard eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
