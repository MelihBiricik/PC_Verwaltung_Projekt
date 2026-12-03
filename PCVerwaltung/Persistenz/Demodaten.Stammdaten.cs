using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Demodaten
    {
        /// <summary>
        /// Füllt den Demo-Bestand mit Stammdaten.
        /// </summary>
        /// <param name="bestand">Der zu füllende Demo-Bestand.</param>
        private static void StammdatenFuellen(DemoBestand bestand)
        {
            // Aufruf der Hilfsmethoden zum Befüllen der Listen
            GehaeuseCpusMainboardsFuellen(bestand);
            SpeicherteileFuellen(bestand);
            KundenFuellen(bestand);
            LieferantenFuellen(bestand);
            PcsFuellen(bestand);

            // Erzeugen der Firma
            bestand.Firma = FirmaErzeugen();
        }

        /// <summary>
        /// Füllt die Liste der Kunden mit Demo-Daten.
        /// </summary>
        private static void KundenFuellen(DemoBestand bestand)
        {
            bestand.Kunden.Add(new Kunde("Müller", "10115", "Berlin", "Anna", "Hauptstraße 1", "anna.mueller@example.de", "030 123456", Ranking.PRIME));
            bestand.Kunden.Add(new Kunde("Schmidt", "80331", "München", "Jonas", "Marienplatz 5", "jonas.schmidt@example.de", "089 654321", Ranking.STANDARD));
            bestand.Kunden.Add(new Kunde("Weber", "20095", "Hamburg", "Lea", "Mönckebergstraße 12", "lea.weber@example.de", "040 111222", Ranking.LOW));
            bestand.Kunden.Add(new Kunde("Fischer", "50667", "Köln", "Paul", "Domstraße 3", "paul.fischer@example.de", "0221 333444", Ranking.STANDARD));
        }

        /// <summary>
        /// Füllt die Liste der Lieferanten mit Demo-Daten.
        /// </summary>
        private static void LieferantenFuellen(DemoBestand bestand)
        {
            bestand.Lieferanten.Add(new Lieferant("Nordhardware Großhandel GmbH", "20457", "Hamburg", "Speicherstraße 10", "einkauf@nordhardware.example.de", "040 5550100"));
            bestand.Lieferanten.Add(new Lieferant("Bytelager Süd AG", "70173", "Stuttgart", "Königstraße 22", "bestellung@bytelager.example.de", "0711 5550200"));
            bestand.Lieferanten.Add(new Lieferant("Rheinkomponenten KG", "40213", "Düsseldorf", "Rheinuferstraße 7", "vertrieb@rheinkomponenten.example.de", "0211 5550300"));
        }

        /// <summary>
        /// Erzeugt eine Demo-Firma.
        /// </summary>
        private static Firma FirmaErzeugen()
        {
            return new Firma("PC-Verwaltung GmbH", "Musterstraße 1", "10115", "Berlin", 14, "12/345/67890", "DE00 0000 0000 0000 0000 00", "Musterbank", "info@pc-verwaltung.example.de", "030 5550000");
        }

        /// <summary>
        /// Füllt die Liste der PCs mit Demo-Daten.
        /// </summary>
        private static void PcsFuellen(DemoBestand bestand)
        {
            bestand.PCs.Add(new PC(bestand.Cases[0], bestand.CPUs[0], bestand.Mainboards[0], bestand.Rams[2], bestand.SSDs[0], bestand.Netzteile[0], 49.90m, "Büro-PC"));
            bestand.PCs.Add(new PC(bestand.Cases[1], bestand.CPUs[1], bestand.Mainboards[1], bestand.Rams[3], bestand.SSDs[1], bestand.Netzteile[1], 0m, "Gaming-PC"));
            bestand.PCs.Add(new PC(bestand.Cases[2], bestand.CPUs[2], bestand.Mainboards[2], bestand.Rams[0], bestand.SSDs[2], bestand.Netzteile[2], 0m, "Workstation"));
            bestand.PCs.Add(new PC(bestand.Cases[3], bestand.CPUs[3], bestand.Mainboards[4], bestand.Rams[4], bestand.SSDs[3], bestand.Netzteile[3], 0m, "Home-Office-PC"));
            bestand.PCs.Add(new PC(bestand.Cases[4], bestand.CPUs[0], bestand.Mainboards[3], bestand.Rams[2], bestand.SSDs[4], bestand.Netzteile[4], 0m, "Einsteiger-PC"));
        }
    }
}
