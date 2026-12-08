using Avalonia;
using Avalonia.Controls;
using PCVerwaltung.Classes;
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
        _viewModel.CsvZielAnfordern += name => Dateiauswahl.CsvZielWaehlenAsync(this, name);
        _viewModel.ZahlAbfragen += (titel, text) => Dialogs.ZahlAbfragen(this, titel, text);
        _viewModel.KorrekturAbfragen += (titel, text) => Dialogs.KorrekturAbfragen(this, titel, text);
        _viewModel.NachbestellenAngefordert += BeiNachbestellenAngefordert;
        LagerTabelle.LoadingRow += BeimLadenDerZeile;
        BewegungenTabelle.LoadingRow += BeimLadenDerBewegung;
    }

    /// <summary>
    /// Wählt das angegebene Teil aus und scrollt zu ihm.
    /// </summary>
    public void Auswaehlen(object datensatz)
    {
        if (datensatz is Komponente eintrag)
        {
            _viewModel.Auswaehlen(eintrag);
            Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (LagerTabelle.SelectedItem is { } gewaehlt) LagerTabelle.ScrollIntoView(gewaehlt, null); });
        }
    }

    /// <summary>Öffnet eine neue Bestellung, die mit dem Teil und der Menge vorbelegt ist.</summary>
    private void BeiNachbestellenAngefordert(Komponente teil, int menge)
    {
        if (TopLevel.GetTopLevel(this) is not MainView hauptfenster)
            return;

        var ansicht = new BestellungView();
        ansicht.Gespeichert += bestellung => App.Bestellungen.Add(bestellung);
        ansicht.MitTeilVorbelegen(teil, menge);
        hauptfenster.FormularOeffnen(ansicht);
    }

    /// <summary>Hebt Zeilen unter dem Mindestbestand hervor.</summary>
    private static void BeimLadenDerZeile(object? sender, DataGridRowEventArgs e)
    {
        e.Row.Classes.Set("unter", (e.Row.DataContext as LagerZeile)?.UnterMindestbestand == true);
    }

    /// <summary>Färbt Zugänge und Abgänge über Style-Klassen.</summary>
    private static void BeimLadenDerBewegung(object? sender, DataGridRowEventArgs e)
    {
        var menge = (e.Row.DataContext as Lagerbewegung)?.Menge ?? 0;
        e.Row.Classes.Set("zugang", menge > 0);
        e.Row.Classes.Set("abgang", menge < 0);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _viewModel.Trennen();
    }
}
