using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Statische Klasse für die Verwaltung von Daten im Persistenz-Layer.
    /// </summary>
    public static class Datenverwaltung
    {
        /// <summary>
        /// Lädt die Demodaten aus dem Demo-Unterordner (bei Bedarf neu erzeugt) und ersetzt den Bestand.
        /// </summary>
        public static void DemoDatenLaden()
        {
            Demodaten.DemoOrdnerSicherstellen();
            Datenspeicher.AusOrdnerLaden(Demodaten.DemoOrdner);
        }

        /// <summary>
        /// Setzt alle Daten und die Firma zurück.
        /// </summary>
        public static void AlleDatenZuruecksetzen()
        {
            App.Cases.Clear();
            App.CPUs.Clear();
            App.Mainboards.Clear();
            App.Rams.Clear();
            App.SSDs.Clear();
            App.Netzteile.Clear();
            App.Kunden.Clear();
            App.Lieferanten.Clear();
            App.PCs.Clear();
            App.Bestellungen.Clear();
            App.Mahnungen.Clear();
            App.Angebote.Clear();
            App.Lagerwerte.Clear();
            App.Rechnungen.Clear();
            App.Lagerbewegungen.Clear();
            App.Firma = new Firma("PC-Verwaltung GmbH", "Musterstraße 1", "10115", "Berlin", 14);
        }
    }
}
