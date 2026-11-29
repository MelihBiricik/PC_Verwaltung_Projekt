using Avalonia.Controls;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class FirmendatenView : UserControl
    {
        public FirmendatenView()
        {
            InitializeComponent();
            var viewModel = new FirmendatenViewModel(App.Firma, firma => App.Firma = firma);
            DataContext = viewModel;
            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
        }
    }
}
