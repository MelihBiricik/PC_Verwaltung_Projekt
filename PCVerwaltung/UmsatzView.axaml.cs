using Avalonia.Controls;
using Avalonia;
using System.Collections.Specialized;

namespace PCVerwaltung;

public partial class UmsatzView : UserControl
{
    public UmsatzView()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        App.Rechnungen.CollectionChanged += BeiRechnungenGeaendert;
        Aktualisieren();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        App.Rechnungen.CollectionChanged -= BeiRechnungenGeaendert;
    }

    private void BeiRechnungenGeaendert(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Aktualisieren();
    }

    private void Aktualisieren()
    {
        var monate = Umsatzauswertung.NachMonatGruppieren(App.Rechnungen);
        DgUmsatz.ItemsSource = monate;
        TxtHinweis.IsVisible = monate.Count == 0;
        DgUmsatz.IsVisible = monate.Count > 0;
        TxtGesamt.IsVisible = monate.Count > 0;

        var gesamt = Umsatzauswertung.Gesamtsumme(monate);
        TxtGesamt.Text = $"Gesamt: {gesamt.AnzahlRechnungen} Rechnung(en), Netto {gesamt.SummeNetto:0.00} €, MwSt {gesamt.SummeMwSt:0.00} €, Brutto {gesamt.SummeBrutto:0.00} €";
    }
}
