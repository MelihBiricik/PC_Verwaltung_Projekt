using PCVerwaltung.Classes;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Enthält eine Liste aller Entitäten für Demo-Zwecke.
/// </summary>
public sealed class DemoBestand
{
    /// <summary>
    /// Liste aller Fälle.
    /// </summary>
    public List<Case> Cases { get; } = new();

    /// <summary>
    /// Liste aller CPUs.
    /// </summary>
    public List<CPU> CPUs { get; } = new();

    /// <summary>
    /// Liste aller Hauptplatinen.
    /// </summary>
    public List<Mainboard> Mainboards { get; } = new();

    /// <summary>
    /// Liste aller RAMs.
    /// </summary>
    public List<Ram> Rams { get; } = new();

    /// <summary>
    /// Liste aller SSDs.
    /// </summary>
    public List<SSD> SSDs { get; } = new();

    /// <summary>
    /// Liste aller Netzteil.
    /// </summary>
    public List<Netzteil> Netzteile { get; } = new();

    /// <summary>
    /// Liste aller Kunden.
    /// </summary>
    public List<Kunde> Kunden { get; } = new();

    /// <summary>
    /// Liste aller Lieferanten.
    /// </summary>
    public List<Lieferant> Lieferanten { get; } = new();

    /// <summary>
    /// Liste aller PCs.
    /// </summary>
    public List<PC> PCs { get; } = new();

    /// <summary>
    /// Liste aller Bestellungen.
    /// </summary>
    public List<Bestellung> Bestellungen { get; } = new();

    /// <summary>
    /// Liste aller Rechnungen.
    /// </summary>
    public List<Rechnung> Rechnungen { get; } = new();

    /// <summary>
    /// Liste aller Lagerbewegungen.
    /// </summary>
    public List<Lagerbewegung> Lagerbewegungen { get; } = new();

    /// <summary>
    /// Die Firma, die für die Demo verwendet wird.
    /// </summary>
    public Firma Firma { get; set; } = null!;
}

/// <summary>
/// Statische Klasse zum Erstellen und Laden von Demo-Daten.
/// </summary>
public static partial class Demodaten
{
    /// <summary>
    /// Erstellt einen neuen Demo-Bestand und füllt ihn mit Daten.
    /// </summary>
    /// <returns>Der gefüllte Demo-Bestand.</returns>
    public static DemoBestand Erzeugen()
    {
        var bestand = new DemoBestand();
        StammdatenFuellen(bestand);
        BelegeFuellen(bestand);
        return bestand;
    }

    /// <summary>
    /// Prüft, ob es sich um den allerersten Start handelt, indem geprüft wird, ob die Initialisierungsdateien existieren.
    /// </summary>
    /// <returns>True, wenn keine der Dateien cpus.json, kunden.json oder pcs.json existiert.</returns>
    public static bool IstErsterStart()
    {
        string ordner = JsonSpeicher.Ordner;
        return !File.Exists(Path.Combine(ordner, "cpus.json")) &&
               !File.Exists(Path.Combine(ordner, "kunden.json")) &&
               !File.Exists(Path.Combine(ordner, "pcs.json"));
    }

    /// <summary>
    /// Lädt die Demo-Daten in die statischen ObservableCollections der App.
    /// </summary>
    public static void Laden()
    {
        var b = Erzeugen();

        // Hilfsmethode zum Kopieren von Listen in ObservableCollections
        void Uebernehmen<T>(ObservableCollection<T> ziel, IEnumerable<T> quelle)
        {
            ziel.Clear();
            foreach (var item in quelle)
            {
                ziel.Add(item);
            }
        }

        // Kopieren der Listen
        Uebernehmen(App.Cases, b.Cases);
        Uebernehmen(App.CPUs, b.CPUs);
        Uebernehmen(App.Mainboards, b.Mainboards);
        Uebernehmen(App.Rams, b.Rams);
        Uebernehmen(App.SSDs, b.SSDs);
        Uebernehmen(App.Netzteile, b.Netzteile);
        Uebernehmen(App.Kunden, b.Kunden);
        Uebernehmen(App.Lieferanten, b.Lieferanten);
        Uebernehmen(App.PCs, b.PCs);
        Uebernehmen(App.Bestellungen, b.Bestellungen);
        Uebernehmen(App.Rechnungen, b.Rechnungen);
        Uebernehmen(App.Lagerbewegungen, b.Lagerbewegungen);

        // Firma setzen und Zähler fortsetzen
        App.FirmaOhneSpeichern(b.Firma);
        Rechnung.ZaehlerFortsetzen(6);
        Bestellung.ZaehlerFortsetzen(3);
    }
}
