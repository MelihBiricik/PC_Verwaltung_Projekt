using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Controls;
using PCVerwaltung.ViewModels;
using SkiaSharp;

namespace PCVerwaltung;

public partial class AuswertungenView : UserControl
{
    private readonly AuswertungenViewModel _viewModel;

    public AuswertungenView()
    {
        InitializeComponent();
        _viewModel = new AuswertungenViewModel(App.Rechnungen);
        DataContext = _viewModel;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _viewModel.Verbinden();
        FarbenAnwenden();
        ActualThemeVariantChanged += BeimThemaGeaendert;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _viewModel.Trennen();
        ActualThemeVariantChanged -= BeimThemaGeaendert;
    }

    private void FarbenAnwenden()
    {
        // Spaltenfarbe holen
        var saeule = this.TryFindResource("MaterialPrimaryMidBrush", ActualThemeVariant, out var brushObj)
            ? GetSkColorFromBrush(brushObj, SKColors.SteelBlue)
            : SKColors.SteelBlue;

        // Textfarbe holen
        var text = this.TryFindResource("MaterialBodyBrush", ActualThemeVariant, out var textObj)
            ? GetSkColorFromBrush(textObj, SKColors.Gray)
            : SKColors.Gray;

        _viewModel.FarbenSetzen(saeule, text);
    }

    private SKColor GetSkColorFromBrush(object? brushObj, SKColor fallbackColor)
    {
        if (brushObj is ISolidColorBrush solidBrush)
        {
            return new SKColor(solidBrush.Color.R, solidBrush.Color.G, solidBrush.Color.B, solidBrush.Color.A);
        }

        return fallbackColor;
    }

    private void BeimThemaGeaendert(object? sender, EventArgs e)
    {
        FarbenAnwenden();
    }
}
