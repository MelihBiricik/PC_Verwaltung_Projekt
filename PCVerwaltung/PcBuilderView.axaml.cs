using Avalonia.Controls;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class PcBuilderView : UserControl
    {
        private PcBuilderViewModel viewModel;

        public PcBuilderView()
        {
            InitializeComponent();
            viewModel = new PcBuilderViewModel(App.Cases, App.CPUs, App.Mainboards, App.Rams, App.SSDs, App.Netzteile, App.PCs);
            DataContext = viewModel;
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
        }
    }
}
