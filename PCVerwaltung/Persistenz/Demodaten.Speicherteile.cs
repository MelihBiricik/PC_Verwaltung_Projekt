using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Enthält Hilfsmethoden zum Befüllen von Demo-Datenbeständen.
/// </summary>
public static partial class Demodaten
{
    /// <summary>
    /// Füllt die Listen für RAM, SSDs und Netzteile mit Demo-Objekten.
    /// </summary>
    /// <param name="bestand">Der zu füllende Demo-Bestand.</param>
    private static void SpeicherteileFuellen(DemoBestand bestand)
    {
        // RAM hinzufügen
        bestand.Rams.Add(new Ram(
            "Corsair",
            "Vengeance LPX",
            39.92m,
            49.90m,
            16,
            RamTyp.DDR4,
            3200,
            2,
            mindestbestand: 5));

        bestand.Rams.Add(new Ram(
            "G.Skill",
            "Ripjaws V",
            71.92m,
            89.90m,
            32,
            RamTyp.DDR4,
            3600,
            2,
            mindestbestand: 5));

        bestand.Rams.Add(new Ram(
            "Kingston",
            "Fury Beast",
            79.92m,
            99.90m,
            16,
            RamTyp.DDR5,
            5600,
            2,
            mindestbestand: 5));

        bestand.Rams.Add(new Ram(
            "Crucial",
            "Pro",
            95.92m,
            119.90m,
            32,
            RamTyp.DDR5,
            6000,
            2,
            mindestbestand: 5));

        bestand.Rams.Add(new Ram(
            "Corsair",
            "Dominator",
            199.92m,
            249.90m,
            64,
            RamTyp.DDR5,
            6400,
            2,
            mindestbestand: 5));

        // SSDs hinzufügen
        bestand.SSDs.Add(new SSD(
            "Samsung",
            "980 Pro",
            95.92m,
            119.90m,
            1000,
            SsdSchnittstelle.NVMe,
            mindestbestand: 5));

        bestand.SSDs.Add(new SSD(
            "Western Digital",
            "Black SN850X",
            119.92m,
            149.90m,
            1000,
            SsdSchnittstelle.NVMe,
            mindestbestand: 5));

        bestand.SSDs.Add(new SSD(
            "Crucial",
            "P3 Plus",
            55.92m,
            69.90m,
            500,
            SsdSchnittstelle.SATA,
            mindestbestand: 5));

        bestand.SSDs.Add(new SSD(
            "Kingston",
            "KC3000",
            159.92m,
            199.90m,
            2000,
            SsdSchnittstelle.NVMe,
            mindestbestand: 5));

        bestand.SSDs.Add(new SSD(
            "ADATA",
            "XPG S11 Pro",
            71.92m,
            89.90m,
            1000,
            SsdSchnittstelle.NVMe,
            mindestbestand: 5));

        // Netzteile hinzufügen
        bestand.Netzteile.Add(new Netzteil(
            "be quiet!",
            "Pure Power 12 M",
            79.92m,
            99.90m,
            750,
            Effizienz.Gold,
            mindestbestand: 5));

        bestand.Netzteile.Add(new Netzteil(
            "Corsair",
            "RM750e",
            95.92m,
            119.90m,
            750,
            Effizienz.Gold,
            mindestbestand: 5));

        bestand.Netzteile.Add(new Netzteil(
            "Seasonic",
            "Focus GX-750",
            103.92m,
            129.90m,
            750,
            Effizienz.Gold,
            mindestbestand: 5));

        bestand.Netzteile.Add(new Netzteil(
            "MSI",
            "Mag A750BN",
            63.92m,
            79.90m,
            750,
            Effizienz.Bronze,
            mindestbestand: 5));

        bestand.Netzteile.Add(new Netzteil(
            "Cooler Master",
            "V750 Gold",
            87.92m,
            109.90m,
            750,
            Effizienz.Gold,
            mindestbestand: 5));
    }
}
