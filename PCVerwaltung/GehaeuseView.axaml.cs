using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class GehaeuseView : UserControl
    {
        public event Action<Case>? Gespeichert;

        private GehaeuseViewModel viewModel = new();

        public GehaeuseView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (c) => Gespeichert?.Invoke(c);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Case eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
