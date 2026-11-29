using Avalonia.Controls;
using Avalonia;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung;

public partial class UmsatzView : UserControl
{
    private readonly UmsatzViewModel _viewModel;

    public UmsatzView()
    {
        InitializeComponent();
        _viewModel = new UmsatzViewModel(App.Rechnungen);
        DataContext = _viewModel;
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
