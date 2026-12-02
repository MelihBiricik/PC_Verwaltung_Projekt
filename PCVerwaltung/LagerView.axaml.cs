using Avalonia;
using Avalonia.Controls;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung;

public partial class LagerView : UserControl
{
    private readonly LagerViewModel _viewModel;

    public LagerView()
    {
        InitializeComponent();
        _viewModel = new LagerViewModel();
        DataContext = _viewModel;
        _viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
        _viewModel.ZahlAbfragen += (titel, text) => Dialogs.ZahlAbfragen(this, titel, text);
        _viewModel.KorrekturAbfragen += (titel, text) => Dialogs.KorrekturAbfragen(this, titel, text);
        LagerTabelle.LoadingRow += BeimLadenDerZeile;
    }

    /// <summary>Hebt Zeilen unter dem Mindestbestand hervor.</summary>
    private static void BeimLadenDerZeile(object? sender, DataGridRowEventArgs e)
    {
        e.Row.Classes.Set("unter", (e.Row.DataContext as LagerZeile)?.UnterMindestbestand == true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _viewModel.Trennen();
    }
}
