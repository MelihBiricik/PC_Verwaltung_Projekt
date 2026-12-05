using Avalonia.Controls;
using Avalonia;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung;

public partial class OffeneRechnungenView : UserControl
{
    private readonly OffeneRechnungenViewModel _viewModel;

    public OffeneRechnungenView()
    {
        InitializeComponent();
        _viewModel = new OffeneRechnungenViewModel(App.Rechnungen);
        DataContext = _viewModel;
        _viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
        _viewModel.CsvZielAnfordern += name => Dateiauswahl.CsvZielWaehlenAsync(this, name);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _viewModel.Verbinden();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _viewModel.Trennen();
    }
}
