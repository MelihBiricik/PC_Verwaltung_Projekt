using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void LieferantenLaden()
    {
        const string dateiname = "lieferanten.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<LieferantDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Lieferanten.Select(LieferantDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Lieferanten, dateiname, datensaetze, d => d.ZuModell());
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Lieferanten, dateiname, LieferantDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }
}
