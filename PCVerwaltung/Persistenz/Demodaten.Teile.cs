using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Demodaten
    {
        private static void GehaeuseCpusMainboardsFuellen(DemoBestand bestand)
        {
            // Gehäuse füllen
            bestand.Cases.Add(new Case("Fractal Design", "Meshify 2", 95.92m, 119.90m, Formfaktor.ATX, mindestbestand: 5));
            bestand.Cases.Add(new Case("Cooler Master", "NR400", 71.92m, 89.90m, Formfaktor.MicroATX, mindestbestand: 5));
            bestand.Cases.Add(new Case("NZXT", "H1", 143.92m, 179.90m, Formfaktor.MiniITX, mindestbestand: 5));
            bestand.Cases.Add(new Case("be quiet!", "Pure Base 500DX", 103.92m, 129.90m, Formfaktor.ATX, mindestbestand: 5));
            bestand.Cases.Add(new Case("Lian Li", "O11 Dynamic", 95.92m, 119.90m, Formfaktor.ATX, mindestbestand: 5));

            // CPUs füllen
            bestand.CPUs.Add(new CPU("AMD", "Ryzen 7 7800X3D", 383.92m, 479.90m, 4.2, SockelTyp.AM5, mindestbestand: 5));
            bestand.CPUs.Add(new CPU("Intel", "Core i5-13600K", 287.92m, 359.90m, 3.5, SockelTyp.LGA1700, mindestbestand: 5));
            bestand.CPUs.Add(new CPU("AMD", "Ryzen 5 5600", 135.92m, 169.90m, 3.5, SockelTyp.AM4, mindestbestand: 5));
            bestand.CPUs.Add(new CPU("Intel", "Core i7-12700F", 239.92m, 299.90m, 2.1, SockelTyp.LGA1700, mindestbestand: 5));
            bestand.CPUs.Add(new CPU("AMD", "Ryzen 7 5700G", 183.92m, 229.90m, 3.8, SockelTyp.AM4, mindestbestand: 5));

            // Mainboards füllen
            bestand.Mainboards.Add(new Mainboard("ASUS", "TUF GAMING B650-PLUS", 119.92m, 149.90m, Formfaktor.ATX, SockelTyp.AM5, RamTyp.DDR5, 4, mindestbestand: 5));
            bestand.Mainboards.Add(new Mainboard("MSI", "PRO B760M-A", 95.92m, 119.90m, Formfaktor.MicroATX, SockelTyp.LGA1700, RamTyp.DDR5, 4, mindestbestand: 5));
            bestand.Mainboards.Add(new Mainboard("Gigabyte", "B550I AORUS PRO AX", 79.92m, 99.90m, Formfaktor.MiniITX, SockelTyp.AM4, RamTyp.DDR4, 2, mindestbestand: 5));
            bestand.Mainboards.Add(new Mainboard("ASRock", "B650M Pro RS", 103.92m, 129.90m, Formfaktor.MicroATX, SockelTyp.AM5, RamTyp.DDR5, 4, mindestbestand: 5));
            bestand.Mainboards.Add(new Mainboard("ASUS", "ROG Strix Z690-A", 199.92m, 249.90m, Formfaktor.ATX, SockelTyp.LGA1700, RamTyp.DDR5, 4, mindestbestand: 5));
        }
    }
}
