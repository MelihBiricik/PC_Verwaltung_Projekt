using Avalonia.Controls;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System;

namespace PCVerwaltung
{
    public partial class NetzteilView : UserControl
    {
        public event Action<Netzteil>? Gespeichert;

        private NetzteilViewModel viewModel = new();

        public NetzteilView()
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.Gespeichert += (netzteil) => Gespeichert?.Invoke(netzteil);
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        public void ZumBearbeitenLaden(Netzteil eintrag)
        {
            viewModel.ZumBearbeitenLaden(eintrag);
        }
    }
}
