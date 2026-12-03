using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using System.Collections.Specialized;
using System.Linq;

namespace PCVerwaltung;

public partial class StartView : UserControl
{
    public StartView()
    {
        InitializeComponent();
    }

    private StartViewModel? _viewModel;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (DataContext is MainViewModel haupt)
        {
            _viewModel = new StartViewModel(
                ansicht => haupt.OeffnenCommand.Execute(ansicht),
                App.Rechnungen,
                App.Bestellungen,
                App.Lagerbewegungen,
                () => App.Cases.Cast<Komponente>().Concat(App.CPUs).Concat(App.Mainboards).Concat(App.Rams).Concat(App.SSDs).Concat(App.Netzteile),
                new INotifyCollectionChanged[] { App.Cases, App.CPUs, App.Mainboards, App.Rams, App.SSDs, App.Netzteile }
            );
            DataContext = _viewModel;
            _viewModel.Verbinden();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _viewModel?.Trennen();
    }

    private void BeimBeendenKlicken(object? sender, RoutedEventArgs e)
    {
        // Schließt das besitzende Fenster
        (TopLevel.GetTopLevel(this) as Window)?.Close();
    }
}
