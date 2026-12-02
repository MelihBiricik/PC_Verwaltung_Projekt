using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void LagerbewegungenLaden()
    {
        const string dateiname = "lagerbewegungen.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<LagerbewegungDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Lagerbewegungen.Select(LagerbewegungDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Lagerbewegungen, dateiname, datensaetze, d => d.ZuModell());
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Lagerbewegungen, dateiname, LagerbewegungDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }
}
