using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class LieferantView : UserControl
    {
        public event Action<Lieferant>? Gespeichert;

        private LieferantViewModel viewModel = new();

        public LieferantView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (lieferant) => Gespeichert?.Invoke(lieferant);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Lieferant eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
