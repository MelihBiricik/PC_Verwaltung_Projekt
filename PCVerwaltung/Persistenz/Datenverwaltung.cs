using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Statische Klasse für die Verwaltung von Daten im Persistenz-Layer.
    /// </summary>
    public static class Datenverwaltung
    {
        /// <summary>
        /// Lädt Demodaten und speichert die Firma.
        /// </summary>
        public static void DemoDatenLaden()
        {
            Demodaten.Laden();
            Datenspeicher.FirmaSpeichern(App.Firma);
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
            App.Rechnungen.Clear();
            App.Lagerbewegungen.Clear();
            App.Firma = new Firma("PC-Verwaltung GmbH", "Musterstraße 1", "10115", "Berlin", 14);
        }
    }
}
