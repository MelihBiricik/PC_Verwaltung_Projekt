using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void FirmaLaden()
    {
        const string dateiname = "firma.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<FirmaDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, new[] { FirmaDatensatz.AusModell(App.Firma) });
                return;
            }
            if (datensaetze.Count == 0 || datensaetze[0] == null)
            {
                Meldungen.Add("firma.json enthielt keine Firmendaten; Beispieldaten werden verwendet.");
                JsonSpeicher.Speichern(dateiname, new[] { FirmaDatensatz.AusModell(App.Firma) });
                return;
            }
            try
            {
                App.FirmaOhneSpeichern(datensaetze[0].ZuModell());
            }
            catch (ArgumentException)
            {
                Meldungen.Add("Ungültige Firmendaten in firma.json; Beispieldaten werden verwendet.");
                JsonSpeicher.Speichern(dateiname, new[] { FirmaDatensatz.AusModell(App.Firma) });
            }
        }
        catch (JsonException)
        {
            try
            {
                JsonSpeicher.DefekteDateiUmbenennen(dateiname);
                JsonSpeicher.Speichern(dateiname, new[] { FirmaDatensatz.AusModell(App.Firma) });
                Meldungen.Add("firma.json war beschädigt (jetzt .defekt); Beispieldaten werden verwendet.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Meldungen.Add($"firma.json ist beschädigt und konnte nicht ersetzt werden: {ex.Message}");
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    public static void FirmaSpeichern(Firma firma)
    {
        try
        {
            JsonSpeicher.Speichern("firma.json", new[] { FirmaDatensatz.AusModell(firma) });
        }
        catch (IOException ex)
        {
            var meldung = $"firma.json konnte nicht gespeichert werden: {ex.Message}";
            Meldungen.Add(meldung);
            FehlerAufgetreten?.Invoke(meldung);
        }
        catch (UnauthorizedAccessException ex)
        {
            var meldung = $"firma.json konnte nicht gespeichert werden: {ex.Message}";
            Meldungen.Add(meldung);
            FehlerAufgetreten?.Invoke(meldung);
        }
    }
}
