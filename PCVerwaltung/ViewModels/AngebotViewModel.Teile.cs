using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class AngebotViewModel : ObservableObject
{

    // Felder
    private Func<IEnumerable<Komponente>> _teileQuelle = () => Array.Empty<Komponente>();
    [ObservableProperty] private bool _istTeileModus;
    [ObservableProperty] private TeilAuswahl? _ausgewaehltesTeil;
    [ObservableProperty] private decimal? _teileMenge = 1;
    [ObservableProperty] private Artikelposition? _ausgewaehltePosition;

    // Sammlungen
    public ObservableCollection<TeilAuswahl> Teilauswahl { get; } = new();
    public ObservableCollection<Artikelposition> ArtikelPositionen { get; } = new();

    // Eigenschaften
    public bool IstPcModus
    {
        get => !IstTeileModus;
        set
        {
            if (value)
                IstTeileModus = false;
        }
    }

    public decimal TeileSumme => ArtikelPositionen.Sum(p => p.Summe);
    public string TeileSummeText => $"Zwischensumme: {TeileSumme:0.00} €";

    // Methoden
    public void TeileQuelleSetzen(Func<IEnumerable<Komponente>> quelle)
    {
        _teileQuelle = quelle;
        TeileAktualisieren();
    }

    public void TeileAktualisieren()
    {
        var gemerktesTeil = AusgewaehltesTeil?.Teil;
        Teilauswahl.Clear();
        foreach (var auswahl in _teileQuelle().Select(t => new TeilAuswahl(t)).OrderBy(a => a.Anzeige))
        {
            Teilauswahl.Add(auswahl);
        }
        AusgewaehltesTeil = Teilauswahl.FirstOrDefault(t => t.Teil == gemerktesTeil);
    }

    private void PositionenGeaendert()
    {
        OnPropertyChanged(nameof(TeileSumme));
        OnPropertyChanged(nameof(TeileSummeText));
        VorschauAktualisieren();
    }

    public void TeileZuruecksetzen()
    {
        ArtikelPositionen.Clear();
        PositionenGeaendert();
        TeileAktualisieren();
    }

    // Befehle
    [RelayCommand(CanExecute = nameof(KannPositionHinzufuegen))]
    private void PositionHinzufuegen()
    {
        int menge = (int)Math.Truncate(TeileMenge ?? 0);
        if (menge < 1 || AusgewaehltesTeil == null)
            return;

        Positionsliste.Hinzufuegen(ArtikelPositionen, AusgewaehltesTeil.Teil, menge);
        PositionenGeaendert();
    }

    private bool KannPositionHinzufuegen() => AusgewaehltesTeil != null && (TeileMenge ?? 0) >= 1;

    [RelayCommand(CanExecute = nameof(KannPositionEntfernen))]
    private void PositionEntfernen()
    {
        if (AusgewaehltePosition != null)
        {
            ArtikelPositionen.Remove(AusgewaehltePosition);
            PositionenGeaendert();
        }
    }

    private bool KannPositionEntfernen() => AusgewaehltePosition != null;

    // Handler für Eigenschaftsänderungen
    partial void OnIstTeileModusChanged(bool value)
    {
        OnPropertyChanged(nameof(IstPcModus));
        VorschauAktualisieren();
    }

    partial void OnAusgewaehltesTeilChanged(TeilAuswahl? value)
    {
        PositionHinzufuegenCommand.NotifyCanExecuteChanged();
    }

    partial void OnTeileMengeChanged(decimal? value)
    {
        PositionHinzufuegenCommand.NotifyCanExecuteChanged();
    }

    partial void OnAusgewaehltePositionChanged(Artikelposition? value)
    {
        PositionEntfernenCommand.NotifyCanExecuteChanged();
    }
}
