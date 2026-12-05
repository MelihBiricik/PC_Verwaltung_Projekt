using Avalonia.Controls;
using Avalonia;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class BestellungenListeView : UserControl
    {
        private readonly BestellungenListeViewModel _viewModel;

        public BestellungenListeView()
        {
            InitializeComponent();
            _viewModel = new BestellungenListeViewModel();
            DataContext = _viewModel;

            // Events abonnieren
            _viewModel.MeldungAnzeigen += async (titel, text) => await Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += async (titel, text) => await Dialogs.Bestaetigen(this, titel, text);
            _viewModel.CsvZielAnfordern += name => Dateiauswahl.CsvZielWaehlenAsync(this, name);
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _viewModel.Trennen();
        }
    }
}
