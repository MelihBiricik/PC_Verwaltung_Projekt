using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class BestellungView : UserControl
    {
        public event Action<Bestellung>? Gespeichert;

        private BestellungViewModel viewModel = new();

        public BestellungView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (bestellung) => Gespeichert?.Invoke(bestellung);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void MitTeilVorbelegen(Komponente teil, int menge)
        {
            viewModel.MitTeilVorbelegen(teil, menge);
        }
    }
}
