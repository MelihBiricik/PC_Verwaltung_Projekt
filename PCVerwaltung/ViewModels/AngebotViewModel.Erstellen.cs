using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class AngebotViewModel : ObservableObject
{
    public bool KannErstellen => IstTeileModus 
        ? AusgewaehlterKunde != null && ArtikelPositionen.Count > 0 
        : AusgewaehlterKunde != null && AusgewaehlterPc != null;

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

    [RelayCommand]
    private async Task Erstellen()
    {
        if (AusgewaehlterKunde == null || (!IstTeileModus && AusgewaehlterPc == null))
        {
            await MeldungZeigenAsync(
                "Auswahl unvollständig", 
                IstTeileModus ? "Bitte einen Kunden auswählen." : "Bitte Kunde und PC auswählen.");
            return;
        }

        if (IstTeileModus && ArtikelPositionen.Count == 0)
        {
            await MeldungZeigenAsync("Auswahl unvollständig", "Bitte mindestens ein Teil hinzufügen.");
            return;
        }

        try
        {
            bool barkauf = AusgewaehlteZahlungsart == Finanzierung.Barkauf;
            decimal rabatt = barkauf ? _firma().RabattFuer(AusgewaehlterKunde.Ranking) : 0m;
            decimal zins = barkauf ? 0m : _firma().Jahreszins;
            int laufzeit = barkauf ? 0 : (int)Math.Truncate(LaufzeitMonate ?? _firma().LaufzeitMonate);

            if (AusgewaehlterKunde.Ranking == Ranking.LOW && !barkauf)
                throw new ArgumentException("Kunden mit Ranking LOW dürfen nur bar zahlen.");

            int anzahl = IstTeileModus ? 1 : (int)Math.Truncate(Anzahl ?? 1m);
            PC? pc = IstTeileModus ? null : AusgewaehlterPc;
            var positionen = IstTeileModus ? ArtikelPositionen.ToList() : null;

            var angebot = new Angebot(
                AusgewaehlterKunde, 
                pc, 
                AusgewaehlteZahlungsart, 
                anzahl, 
                rabatt, 
                zins, 
                laufzeit, 
                positionen, 
                _gueltigkeitTage());

            _quelle.Add(angebot); // keine Lagerbewegung
            ListeAktualisieren();
            AusgewaehltesAngebot = angebot;

            if (IstTeileModus) TeileZuruecksetzen();
        }
        catch (ArgumentException ex)
        {
            await MeldungZeigenAsync("Fehler", ex.Message);
        }
    }
}
