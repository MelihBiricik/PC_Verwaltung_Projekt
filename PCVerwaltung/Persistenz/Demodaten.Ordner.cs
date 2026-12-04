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
        var b = Erzeugen();
        Rechnung.ZaehlerWiederherstellen(rechnungsStand);
        Bestellung.ZaehlerWiederherstellen(bestellStand);
        string o = DemoOrdner;
        JsonSpeicher.Speichern("gehaeuse.json", b.Cases.Select(GehaeuseDatensatz.AusModell), o);
        JsonSpeicher.Speichern("cpus.json", b.CPUs.Select(CpuDatensatz.AusModell), o);
        JsonSpeicher.Speichern("mainboards.json", b.Mainboards.Select(MainboardDatensatz.AusModell), o);
        JsonSpeicher.Speichern("rams.json", b.Rams.Select(RamDatensatz.AusModell), o);
        JsonSpeicher.Speichern("ssds.json", b.SSDs.Select(SsdDatensatz.AusModell), o);
        JsonSpeicher.Speichern("netzteile.json", b.Netzteile.Select(NetzteilDatensatz.AusModell), o);
        JsonSpeicher.Speichern("kunden.json", b.Kunden.Select(KundeDatensatz.AusModell), o);
        JsonSpeicher.Speichern("pcs.json", b.PCs.Select(PcDatensatz.AusModell), o);
        JsonSpeicher.Speichern("rechnungen.json", b.Rechnungen.Select(RechnungDatensatz.AusModell), o);
        JsonSpeicher.Speichern("lagerbewegungen.json", b.Lagerbewegungen.Select(LagerbewegungDatensatz.AusModell), o);
        JsonSpeicher.Speichern("lieferanten.json", b.Lieferanten.Select(LieferantDatensatz.AusModell), o);
        JsonSpeicher.Speichern("bestellungen.json", b.Bestellungen.Select(BestellungDatensatz.AusModell), o);
        JsonSpeicher.Speichern("firma.json", new[] { FirmaDatensatz.AusModell(b.Firma) }, o);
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
