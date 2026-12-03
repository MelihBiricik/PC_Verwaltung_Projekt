using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung;

public partial class StartView : UserControl
{
    private readonly StartViewModel _viewModel;

    /// <param name="oeffnen">Öffnet eine Ansicht im Hauptfenster (wird erst beim Klick aufgerufen).</param>
    public StartView(Action<Ansicht> oeffnen)
    {
        InitializeComponent();
        _viewModel = new StartViewModel(oeffnen);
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

    private void BeimBeendenKlicken(object? sender, RoutedEventArgs e)
    {
        // Schließt das besitzende Fenster
        (TopLevel.GetTopLevel(this) as Window)?.Close();
    }
}
