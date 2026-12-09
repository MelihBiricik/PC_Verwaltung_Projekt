using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class KundeView : UserControl
    {
        public event Action<Kunde>? Gespeichert;

        private KundeViewModel viewModel = new();

        public KundeView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (kunde) => Gespeichert?.Invoke(kunde);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Kunde eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
