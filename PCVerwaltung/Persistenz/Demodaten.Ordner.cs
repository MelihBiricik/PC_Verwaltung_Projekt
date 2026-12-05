using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public static partial class Demodaten
{
    /// <summary>Der Unterordner mit den bereitgestellten Demo-Daten.</summary>
    public static string DemoOrdner => Path.Combine(JsonSpeicher.Ordner, "Demo");

    private static readonly string[] DemoDateien =
    {
        "gehaeuse.json", "cpus.json", "mainboards.json", "rams.json", "ssds.json", "netzteile.json",
        "kunden.json", "pcs.json", "firma.json", "rechnungen.json", "lagerbewegungen.json",
        "lieferanten.json", "bestellungen.json"
    };

    /// <summary>Schreibt die Demo-Daten aus <see cref="Erzeugen"/> neu in den Demo-Unterordner.</summary>
    public static void DemoOrdnerSchreiben()
    {
        // Beim Erzeugen laufen die Nummernzähler hoch; die echten Nummern dürfen davon nicht betroffen sein.
        int rechnungsStand = Rechnung.ZaehlerStand();
        int bestellStand = Bestellung.ZaehlerStand();
        int angebotStand = Angebot.ZaehlerStand();
        var bestand = Erzeugen();
        Rechnung.ZaehlerWiederherstellen(rechnungsStand);
        Bestellung.ZaehlerWiederherstellen(bestellStand);
        Angebot.ZaehlerWiederherstellen(angebotStand);
        string ordner = DemoOrdner;
        JsonSpeicher.Speichern("gehaeuse.json", bestand.Cases.Select(GehaeuseDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("cpus.json", bestand.CPUs.Select(CpuDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("mainboards.json", bestand.Mainboards.Select(MainboardDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("rams.json", bestand.Rams.Select(RamDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("ssds.json", bestand.SSDs.Select(SsdDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("netzteile.json", bestand.Netzteile.Select(NetzteilDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("kunden.json", bestand.Kunden.Select(KundeDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("pcs.json", bestand.PCs.Select(PcDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("rechnungen.json", bestand.Rechnungen.Select(RechnungDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("lagerbewegungen.json", bestand.Lagerbewegungen.Select(LagerbewegungDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("lieferanten.json", bestand.Lieferanten.Select(LieferantDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("bestellungen.json", bestand.Bestellungen.Select(BestellungDatensatz.AusModell), ordner);
        JsonSpeicher.Speichern("angebote.json", System.Array.Empty<AngebotDatensatz>(), ordner);
        JsonSpeicher.Speichern("lagerwerte.json", System.Array.Empty<LagerwertstandDatensatz>(), ordner);
        JsonSpeicher.Speichern("firma.json", new[] { FirmaDatensatz.AusModell(bestand.Firma) }, ordner);
    }

    /// <summary>Prüft, ob alle Demo-Dateien vorhanden und lesbares JSON sind.</summary>
    public static bool DemoOrdnerGueltig()
    {
        try
        {
            return DemoDateien.All(d =>
            {
                string pfad = Path.Combine(DemoOrdner, d);
                if (!File.Exists(pfad)) return false;
                using var _ = JsonDocument.Parse(File.ReadAllText(pfad));
                return true;
            });
        }
        catch (System.Exception ex) when (ex is JsonException or IOException or System.UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Erzeugt den Demo-Unterordner neu, wenn er fehlt oder defekt ist.</summary>
    public static void DemoOrdnerSicherstellen()
    {
        if (!DemoOrdnerGueltig())
            DemoOrdnerSchreiben();
    }

    /// <summary>Prüft, ob alle Datenlisten leer sind (ohne Lagerbewegungen).</summary>
    public static bool AlleListenLeer() =>
        App.Cases.Count == 0 && App.CPUs.Count == 0 && App.Mainboards.Count == 0 && App.Rams.Count == 0 &&
        App.SSDs.Count == 0 && App.Netzteile.Count == 0 && App.Kunden.Count == 0 && App.Lieferanten.Count == 0 &&
        App.PCs.Count == 0 && App.Rechnungen.Count == 0 && App.Bestellungen.Count == 0;

    /// <summary>Gibt an, ob die Demo-Frage gestellt werden muss: noch nicht beantwortet und alle Listen leer.</summary>
    public static bool ErstenStartFragen(Einstellungen einstellungen) =>
        !einstellungen.ErsterStartBeantwortet && AlleListenLeer();
}
