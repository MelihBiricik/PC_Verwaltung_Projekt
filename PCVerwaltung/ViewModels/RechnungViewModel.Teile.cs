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
    private Func<IEnumerable<Komponente>> _teileQuelle = () => Array.Empty<Komponente>();

    public ObservableCollection<TeilAuswahl> Teilauswahl { get; } = new();
    public ObservableCollection<Artikelposition> ArtikelPositionen { get; } = new();

    // Methode zum Setzen der Quelle für Teile
    public void TeileQuelleSetzen(Func<IEnumerable<Komponente>> quelle)
    {
        _teileQuelle = quelle;
        TeileAktualisieren();
    }

    // Methode zum Aktualisieren der Teilauswahl
    public void TeileAktualisieren()
    {
        var gemerktesTeil = AusgewaehltesTeil?.Teil;
        Teilauswahl.Clear();

        var neueListe = _teileQuelle().Select(t => new TeilAuswahl(t)).OrderBy(a => a.Anzeige).ToList();
        foreach (var auswahl in neueListe)
        {
            Teilauswahl.Add(auswahl);
        }

        AusgewaehltesTeil = Teilauswahl.FirstOrDefault(t => t.Teil == gemerktesTeil);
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

        var index = -1;
        for (int i = 0; i < ArtikelPositionen.Count; i++)
        {
            if (ReferenceEquals(ArtikelPositionen[i].Komponente, AusgewaehltesTeil.Teil))
            {
                index = i;
                break;
            }
        }

        if (index >= 0)
        {
            var altePos = ArtikelPositionen[index];
            var neuePos = new Artikelposition(altePos.Komponente, altePos.Menge + menge, altePos.Einzelpreis);
            ArtikelPositionen[index] = neuePos;
        }
        else
        {
            ArtikelPositionen.Add(new Artikelposition(AusgewaehltesTeil.Teil, menge, AusgewaehltesTeil.Teil.VerkaufsPreis));
        }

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

    // Hilfs-Properties
    public decimal TeileSumme => ArtikelPositionen.Sum(p => p.Summe);
    public string TeileSummeText => $"Zwischensumme: {TeileSumme:0.00} €";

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
            if (KannErstellen) return "";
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
            ArtikelPositionen.Clear();
            PositionenGeaendert();
            TeileAktualisieren();
        }
    }
}
