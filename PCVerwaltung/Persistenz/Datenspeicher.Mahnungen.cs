using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void MahnungenLaden()
    {
        const string dateiname = "mahnungen.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<MahnungDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Mahnungen.Select(MahnungDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Mahnungen, dateiname, datensaetze, d => d.ZuModell(App.Rechnungen));
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Mahnungen, dateiname, MahnungDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    public static void MahnungenSpeichern()
    {
        DateiSpeichern(App.Mahnungen, "mahnungen.json", MahnungDatensatz.AusModell);
    }
}
