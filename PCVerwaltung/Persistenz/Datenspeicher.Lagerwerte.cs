using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void LagerwerteLaden()
    {
        const string dateiname = "lagerwerte.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<LagerwertstandDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Lagerwerte.Select(LagerwertstandDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Lagerwerte, dateiname, datensaetze, d => d.ZuModell());
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Lagerwerte, dateiname, LagerwertstandDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    public static void LagerwerteSpeichern() => DateiSpeichern(App.Lagerwerte, "lagerwerte.json", LagerwertstandDatensatz.AusModell);
}
