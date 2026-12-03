using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    /// <summary>
    /// Lädt die Einstellungen aus der Datei einstellungen.json.
    /// Gibt Einstellungen.Standard zurück, wenn die Datei fehlt,
    /// das JSON ungültig ist oder ein Fehler auftritt.
    /// </summary>
    public static Einstellungen EinstellungenLaden()
    {
        const string dateiname = "einstellungen.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<EinstellungenDatensatz>(dateiname);
            // Wenn Datei fehlt (null), Liste leer, erstes Element null oder ungültiges JSON: Standardwerte zurückgeben
            if (datensaetze == null || datensaetze.Count == 0 || datensaetze[0] == null)
            {
                return Einstellungen.Standard;
            }
            return datensaetze[0].ZuModell();
        }
        catch (JsonException)
        {
            return Einstellungen.Standard;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
        {
            return Einstellungen.Standard;
        }
    }

    /// <summary>
    /// Speichert die Einstellungen in die Datei einstellungen.json.
    /// </summary>
    public static void EinstellungenSpeichern(Einstellungen einstellungen)
    {
        try
        {
            JsonSpeicher.Speichern("einstellungen.json", new[] { EinstellungenDatensatz.AusModell(einstellungen) });
        }
        catch (IOException ex)
        {
            var meldung = $"einstellungen.json konnte nicht gespeichert werden: {ex.Message}";
            Meldungen.Add(meldung);
            FehlerAufgetreten?.Invoke(meldung);
        }
        catch (UnauthorizedAccessException ex)
        {
            var meldung = $"einstellungen.json konnte nicht gespeichert werden: {ex.Message}";
            Meldungen.Add(meldung);
            FehlerAufgetreten?.Invoke(meldung);
        }
    }
}
