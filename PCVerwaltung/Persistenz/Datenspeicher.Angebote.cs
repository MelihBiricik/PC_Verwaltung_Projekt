using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void AngeboteLaden()
    {
        const string dateiname = "angebote.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<AngebotDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Angebote.Select(AngebotDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Angebote, dateiname, datensaetze, d => d.ZuModell(App.Kunden, App.PCs, AlleKomponenten()));
            AngebotszaehlerFortsetzen();
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Angebote, dateiname, AngebotDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    private static void AngebotszaehlerFortsetzen()
    {
        int hoechste = 0;
        foreach (var angebot in App.Angebote)
        {
            var teile = angebot.Angebotsnummer.Split('-');
            if (teile.Length > 1 && int.TryParse(teile[^1], out int nummer))
            {
                if (nummer > hoechste)
                {
                    hoechste = nummer;
                }
            }
        }
        Angebot.ZaehlerFortsetzen(hoechste);
    }

    public static void AngeboteSpeichern()
    {
        DateiSpeichern(App.Angebote, "angebote.json", AngebotDatensatz.AusModell);
    }
}
