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

    private void FarbenAnwenden() => FarbenAnwenden(this, _viewModel);

    /// <summary>Überträgt die Theme-Farben auf die Diagramme des ViewModels (auch für das Dashboard).</summary>
    public static void FarbenAnwenden(Control steuerelement, AuswertungenViewModel viewModel)
    {
        // Spaltenfarbe holen
        var saeule = steuerelement.TryFindResource("MaterialPrimaryMidBrush", steuerelement.ActualThemeVariant, out var brushObj)
            ? SkFarbeAusBrush(brushObj, SKColors.SteelBlue)
            : SKColors.SteelBlue;

        // Textfarbe holen
        var text = steuerelement.TryFindResource("MaterialBodyBrush", steuerelement.ActualThemeVariant, out var textObj)
            ? SkFarbeAusBrush(textObj, SKColors.Gray)
            : SKColors.Gray;

        viewModel.FarbenSetzen(saeule, text);
    }

    private static SKColor SkFarbeAusBrush(object? brushObj, SKColor fallbackColor)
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
