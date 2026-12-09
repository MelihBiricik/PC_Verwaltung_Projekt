using System;
using System.IO;
using System.Text.Json;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Lädt und speichert den Nummernkreis aus einer JSON-Datei.
/// </summary>
public static partial class Datenspeicher
{
    /// <summary>
    /// Lädt den Nummernkreis aus der Datei 'zaehler.json'.
    /// </summary>
    internal static void NummernkreisLaden()
    {
        const string dateiname = "zaehler.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<NummernkreisDatensatz>(dateiname);
            if (datensaetze != null && datensaetze.Count > 0 && datensaetze[0] != null)
            {
                datensaetze[0].ZaehlerFortsetzen();
            }
        }
        catch (JsonException)
        {
            // defekte Datei ignorieren, Zaehler kommen dann aus den vorhandenen Belegen
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    /// <summary>
    /// Speichert den aktuellen Nummernkreis in die Datei 'zaehler.json'.
    /// </summary>
    internal static void NummernkreisSpeichern()
    {
        if (_speichernPausiert)
            return;

        try
        {
            JsonSpeicher.Speichern("zaehler.json", new[] { NummernkreisDatensatz.AusZaehlern() });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            var meldung = $"zaehler.json konnte nicht gespeichert werden: {ex.Message}";
            Meldungen.Add(meldung);
            FehlerAufgetreten?.Invoke(meldung);
        }
    }
}
