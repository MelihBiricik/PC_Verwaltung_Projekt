using Avalonia;
using Avalonia.Controls;
using PCVerwaltung.ViewModels;
using System.Threading.Tasks;

namespace PCVerwaltung
{
    public partial class IpAdressenView : UserControl
    {
        private readonly IpAdressenViewModel _viewModel = new();

        public IpAdressenView()
        {
            InitializeComponent();
            DataContext = _viewModel;

            _viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            _viewModel.KopierenAnfordern += async text =>
            {
                var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
                if (clipboard != null)
                    await clipboard.SetTextAsync(text);
            };
        }
    }
}
