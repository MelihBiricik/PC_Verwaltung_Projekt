using Avalonia.Controls;
using Avalonia;
using PCVerwaltung.Classes;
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
        _viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
    }

    /// <summary>
    /// Wählt einen Datensatz aus und scrollt zur Ansicht.
    /// </summary>
    public void Auswaehlen(object datensatz)
    {
        if (datensatz is Rechnung eintrag)
        {
            _viewModel.Auswaehlen(eintrag);
            Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (OffeneTabelle.SelectedItem is { } gewaehlt) OffeneTabelle.ScrollIntoView(gewaehlt, null); });
        }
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
