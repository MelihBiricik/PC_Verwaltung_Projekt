using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class RechnungViewModel : ObservableObject
{
    // Felder und Properties für die Teileverwaltung
    private readonly TeileListe _teile = new();

    public ObservableCollection<TeilAuswahl> Teilauswahl => _teile.Teilauswahl;
    public ObservableCollection<Artikelposition> ArtikelPositionen => _teile.ArtikelPositionen;

    // Methode zum Setzen der Quelle für Teile
    public void TeileQuelleSetzen(Func<IEnumerable<Komponente>> quelle)
    {
        _teile.QuelleSetzen(quelle);
        TeileAktualisieren();
    }

    // Methode zum Aktualisieren der Teilauswahl
    public void TeileAktualisieren()
    {
        AusgewaehltesTeil = _teile.Aktualisieren(AusgewaehltesTeil);
    }

    // Observable Properties
    [ObservableProperty]
    private bool _istTeileModus;

    [ObservableProperty]
    private TeilAuswahl? _ausgewaehltesTeil;

    [ObservableProperty]
    private decimal? _teileMenge = 1;

    [ObservableProperty]
    private Artikelposition? _ausgewaehltePosition;

    // Gegenstück zu IstTeileModus für den RadioButton "PC"
    public bool IstPcModus
    {
        get => !IstTeileModus;
        set
        {
            if (value) IstTeileModus = false;
        }
    }

    // Change Handlers
    partial void OnIstTeileModusChanged(bool value)
    {
        OnPropertyChanged(nameof(IstPcModus));
        OnPropertyChanged(nameof(KannErstellen));
        OnPropertyChanged(nameof(ErstellenHinweis));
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

    // Commands
    [RelayCommand(CanExecute = nameof(KannPositionHinzufuegen))]
    private void PositionHinzufuegen()
    {
        int menge = (int)Math.Truncate(TeileMenge ?? 0);

        if (menge < 1) return;

        if (AusgewaehltesTeil == null) return;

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

    // Hilfs-Properties
    public decimal TeileSumme => _teile.Summe;
    public string TeileSummeText => _teile.SummeText;

    private void PositionenGeaendert()
    {
        OnPropertyChanged(nameof(TeileSumme));
        OnPropertyChanged(nameof(TeileSummeText));
        OnPropertyChanged(nameof(KannErstellen));
        OnPropertyChanged(nameof(ErstellenHinweis));
        VorschauAktualisieren();
    }

    public bool KannErstellen
    {
        get
        {
            if (IstTeileModus)
            {
                return AusgewaehlterKunde != null && ArtikelPositionen.Count > 0;
            }
            else
            {
                return AusgewaehlterKunde != null && AusgewaehlterPc != null;
            }
        }
    }

    public string ErstellenHinweis
    {
        get
        {
            if (KannErstellen) return "Speichern (Strg+S / Cmd+S)";
            if (!IstTeileModus) return "Erst Kunde und PC wählen";
            if (AusgewaehlterKunde == null) return "Erst einen Kunden wählen";
            return "Erst mindestens ein Teil hinzufügen";
        }
    }

    // Asynchrone Methode zum Erstellen der Rechnung aus den Positionen
    public async Task TeileErstellenAusPositionenAsync()
    {
        if (ArtikelPositionen.Count == 0)
        {
            await MeldungZeigenAsync("Auswahl unvollständig", "Bitte mindestens ein Teil hinzufügen.");
            return;
        }

        var alteRechnung = AusgewaehlteRechnung;
        await TeileRechnungErstellen(ArtikelPositionen.ToList());

        if (AusgewaehlteRechnung != alteRechnung)
        {
            _teile.Leeren();
            PositionenGeaendert();
            TeileAktualisieren();
        }
    }
}
