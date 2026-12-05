using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void RechnungenLaden()
    {
        const string dateiname = "rechnungen.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<RechnungDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Rechnungen.Select(RechnungDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Rechnungen, dateiname, datensaetze, RechnungAusDatensatz);
            RechnungszaehlerFortsetzen();
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Rechnungen, dateiname, RechnungDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    internal static Rechnung RechnungAusDatensatz(RechnungDatensatz d)
    {
        // Altdaten ohne gespeicherte Laufzeit: Vorgabe der Firma
        bool laufzeitFehlt = d.LaufzeitMonate <= 0;
        int laufzeit = laufzeitFehlt ? App.Firma.LaufzeitMonate : d.LaufzeitMonate;
        decimal jahreszins = laufzeitFehlt && d.Finanzierung == Finanzierung.Finanzierung ? App.Firma.Jahreszins : d.Jahreszins;
        var kunde = App.Kunden.FirstOrDefault(k => k.Id == d.KundeId);
        PC? pc = d.PcId.HasValue ? App.PCs.FirstOrDefault(p => p.Id == d.PcId.Value) : null;
        var artikelpositionen = (d.Artikelpositionen ?? new List<ArtikelpositionDatensatz>()).Select(a => a.ZuModell(AlleKomponenten())).ToList();
        if (kunde == null || (d.PcId.HasValue && pc == null))
        {
            throw new ArgumentException("Kunde oder PC nicht gefunden.");
        }
        Rechnung rechnung = new Rechnung(kunde, pc, d.Finanzierung, d.Rechnungsnummer, d.Datum, d.Anzahl < 1 ? 1 : d.Anzahl, d.RabattProzent, d.Faellig, d.StornoVon, jahreszins, laufzeit, artikelpositionen, d.PcEinkaufsPreis);
        if (d.BezahltAm.HasValue)
        {
            rechnung.BezahltAmWiederherstellen(d.BezahltAm.Value);
        }
        return rechnung;
    }

    private static void RechnungszaehlerFortsetzen()
    {
        int hoechste = 0;
        foreach (var rechnung in App.Rechnungen)
        {
            var teile = rechnung.Rechnungsnummer.Split('-');
            if (teile.Length > 1 && int.TryParse(teile[^1], out int nummer))
            {
                if (nummer > hoechste)
                {
                    hoechste = nummer;
                }
            }
        }
        Rechnung.ZaehlerFortsetzen(hoechste);
    }
}
