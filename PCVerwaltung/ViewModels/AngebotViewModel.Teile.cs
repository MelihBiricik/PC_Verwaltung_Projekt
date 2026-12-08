using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class AngebotViewModel : ObservableObject
{
    private readonly TeileListe _teile = new();
    [ObservableProperty] private bool _istTeileModus;
    [ObservableProperty] private TeilAuswahl? _ausgewaehltesTeil;
    [ObservableProperty] private decimal? _teileMenge = 1;
    [ObservableProperty] private Artikelposition? _ausgewaehltePosition;

    public ObservableCollection<TeilAuswahl> Teilauswahl => _teile.Teilauswahl;
    public ObservableCollection<Artikelposition> ArtikelPositionen => _teile.ArtikelPositionen;

    public bool IstPcModus
    {
        get => !IstTeileModus;
        set
        {
            if (value)
                IstTeileModus = false;
        }
    }

    public decimal TeileSumme => _teile.Summe;
    public string TeileSummeText => _teile.SummeText;

    public void TeileQuelleSetzen(Func<IEnumerable<Komponente>> quelle)
    {
        _teile.QuelleSetzen(quelle);
        TeileAktualisieren();
    }

    public void TeileAktualisieren()
    {
        AusgewaehltesTeil = _teile.Aktualisieren(AusgewaehltesTeil);
    }

    private void PositionenGeaendert()
    {
        OnPropertyChanged(nameof(TeileSumme));
        OnPropertyChanged(nameof(TeileSummeText));
        VorschauAktualisieren();
    }

    public void TeileZuruecksetzen()
    {
        _teile.Leeren();
        PositionenGeaendert();
        TeileAktualisieren();
    }

    [RelayCommand(CanExecute = nameof(KannPositionHinzufuegen))]
    private void PositionHinzufuegen()
    {
        int menge = (int)Math.Truncate(TeileMenge ?? 0);
        if (menge < 1 || AusgewaehltesTeil == null)
            return;

        _teile.Hinzufuegen(AusgewaehltesTeil.Teil, menge);
        PositionenGeaendert();
    }

    private bool KannPositionHinzufuegen() => AusgewaehltesTeil != null && (TeileMenge ?? 0) >= 1;

    [RelayCommand(CanExecute = nameof(KannPositionEntfernen))]
    private void PositionEntfernen()
    {
        if (AusgewaehltePosition != null)
        {
            _teile.Entfernen(AusgewaehltePosition);
            PositionenGeaendert();
        }
    }

    private bool KannPositionEntfernen() => AusgewaehltePosition != null;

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
