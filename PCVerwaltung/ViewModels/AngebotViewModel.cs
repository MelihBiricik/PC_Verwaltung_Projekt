using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class AngebotViewModel : ObservableObject
{
    private readonly ObservableCollection<Angebot> _quelle;
    private readonly Func<Firma> _firma;
    private readonly Func<int> _gueltigkeitTage;

    public event Func<string, string, Task>? MeldungAnzeigen;

    public ObservableCollection<Kunde> Kunden { get; }
    public ObservableCollection<PC> PCs { get; }
    public ObservableCollection<Angebot> Angebote { get; }

    public AngebotViewModel(ObservableCollection<Angebot> angebote, ObservableCollection<Kunde> kunden, ObservableCollection<PC> pcs, Func<Firma> firma, Func<int> gueltigkeitTage)
    {
        _quelle = angebote;
        Kunden = kunden;
        PCs = pcs;
        _firma = firma;
        _gueltigkeitTage = gueltigkeitTage;
        Angebote = new();
        LaufzeitMonate = _firma().LaufzeitMonate;
        ListeAktualisieren();
    }

    private async Task MeldungZeigenAsync(string titel, string nachricht)
    {
        if (MeldungAnzeigen != null)
            await MeldungAnzeigen(titel, nachricht);
    }

    [ObservableProperty]
    private Kunde? _ausgewaehlterKunde;

    [ObservableProperty]
    private PC? _ausgewaehlterPc;

    [ObservableProperty]
    private Finanzierung _ausgewaehlteZahlungsart = Finanzierung.Barkauf;

    [ObservableProperty]
    private decimal? _anzahl = 1;

    [ObservableProperty]
    private decimal? _laufzeitMonate;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KannPdfSpeichern))]
    private Angebot? _ausgewaehltesAngebot;

    public bool KannPdfSpeichern => AusgewaehltesAngebot != null;

    public bool IstBarkauf
    {
        get => AusgewaehlteZahlungsart == Finanzierung.Barkauf;
        set
        {
            if (value)
                AusgewaehlteZahlungsart = Finanzierung.Barkauf;
        }
    }

    public bool IstFinanzierungGewaehlt
    {
        get => AusgewaehlteZahlungsart == Finanzierung.Finanzierung;
        set
        {
            if (value)
                AusgewaehlteZahlungsart = Finanzierung.Finanzierung;
        }
    }

    public bool FinanzierungGesperrt => AusgewaehlterKunde?.Ranking == Ranking.LOW;

    public string FinanzierungHinweis => "Kunden mit Ranking LOW dürfen nur bar zahlen.";

    public bool VorschauBarkaufSichtbar => IstBarkauf;

    public bool VorschauFinanzierungSichtbar => IstFinanzierungGewaehlt;

    private decimal VorschauBetrag => IstTeileModus ? TeileSumme : (AusgewaehlterPc?.Gesamtpreis ?? 0m) * Math.Truncate(Anzahl ?? 1m);

    private decimal VorschauRabattProzent => AusgewaehlterKunde == null ? 0m : _firma().RabattFuer(AusgewaehlterKunde.Ranking);

    private decimal VorschauLaufzeit => LaufzeitMonate ?? _firma().LaufzeitMonate;

    private Preisvorschau Vorschau => new(VorschauBetrag, VorschauRabattProzent, _firma().Jahreszins, VorschauLaufzeit);

    public string VorschauBarkaufpreisText => Vorschau.BarkaufpreisText;
    public string VorschauRabattText => Vorschau.RabattText;
    public string VorschauKundenpreisText => Vorschau.KundenpreisText;
    public string VorschauZinssatzText => Vorschau.ZinssatzText;
    public string VorschauRateText => Vorschau.RateText;
    public string VorschauEndpreisText => Vorschau.EndpreisText;

    public void VorschauAktualisieren()
    {
        OnPropertyChanged(nameof(IstBarkauf));
        OnPropertyChanged(nameof(IstFinanzierungGewaehlt));
        OnPropertyChanged(nameof(FinanzierungGesperrt));
        OnPropertyChanged(nameof(VorschauBarkaufSichtbar));
        OnPropertyChanged(nameof(VorschauFinanzierungSichtbar));
        OnPropertyChanged(nameof(VorschauBarkaufpreisText));
        OnPropertyChanged(nameof(VorschauRabattText));
        OnPropertyChanged(nameof(VorschauKundenpreisText));
        OnPropertyChanged(nameof(VorschauZinssatzText));
        OnPropertyChanged(nameof(VorschauRateText));
        OnPropertyChanged(nameof(VorschauEndpreisText));
        OnPropertyChanged(nameof(KannErstellen));
        OnPropertyChanged(nameof(ErstellenHinweis));
    }

    partial void OnAusgewaehlterKundeChanged(Kunde? value)
    {
        VorschauAktualisieren();
        if (value?.Ranking == Ranking.LOW && AusgewaehlteZahlungsart == Finanzierung.Finanzierung)
            AusgewaehlteZahlungsart = Finanzierung.Barkauf;
    }

    partial void OnAusgewaehlterPcChanged(PC? value)
    {
        VorschauAktualisieren();
    }

    partial void OnAusgewaehlteZahlungsartChanged(Finanzierung value)
    {
        VorschauAktualisieren();
    }

    partial void OnAnzahlChanged(decimal? value)
    {
        VorschauAktualisieren();
    }

    partial void OnLaufzeitMonateChanged(decimal? value)
    {
        VorschauAktualisieren();
    }

    private void ListeAktualisieren()
    {
        var sortierte = _quelle.OrderByDescending(x => x.Datum).ThenByDescending(x => x.Angebotsnummer).ToList();
        Angebote.Clear();
        foreach (var angebot in sortierte)
        {
            Angebote.Add(angebot);
        }
    }
}
