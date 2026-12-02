using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Datenspeicher
{
    private static void BestellungenLaden()
    {
        const string dateiname = "bestellungen.json";
        try
        {
            var datensaetze = JsonSpeicher.Laden<BestellungDatensatz>(dateiname);
            if (datensaetze == null)
            {
                JsonSpeicher.Speichern(dateiname, App.Bestellungen.Select(BestellungDatensatz.AusModell));
                return;
            }
            Uebernehmen(App.Bestellungen, dateiname, datensaetze, d => d.ZuModell(App.Lieferanten, AlleKomponenten()));
            BestellzaehlerFortsetzen();
        }
        catch (JsonException)
        {
            BeschaedigteDateiBehandeln(App.Bestellungen, dateiname, BestellungDatensatz.AusModell);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
        }
    }

    private static IEnumerable<Komponente> AlleKomponenten()
    {
        return App.Cases.Cast<Komponente>()
            .Concat(App.CPUs).Concat(App.Mainboards).Concat(App.Rams).Concat(App.SSDs).Concat(App.Netzteile);
    }

    private static void BestellzaehlerFortsetzen()
    {
        int hoechste = 0;
        foreach (var bestellung in App.Bestellungen)
        {
            if (bestellung.Nummer != null)
            {
                var parts = bestellung.Nummer.Split('-');
                if (parts.Length > 0)
                {
                    if (int.TryParse(parts[^1], out int num))
                    {
                        if (num > hoechste) hoechste = num;
                    }
                }
            }
        }
        Bestellung.ZaehlerFortsetzen(hoechste);
    }

    public static void BestellungenSpeichern()
    {
        DateiSpeichern(App.Bestellungen, "bestellungen.json", BestellungDatensatz.AusModell);
    }
}
