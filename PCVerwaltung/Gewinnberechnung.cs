using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Klasse zur Berechnung von Einkaufskosten, Gewinnen und Schätzstatus von Rechnungen.
    /// </summary>
    public static class Gewinnberechnung
    {
        /// <summary>
        /// Berechnet die Einkaufskosten einer Rechnung unter Berücksichtigung von Stornos und PC-/Teile-Rechnungen.
        /// </summary>
        /// <param name="rechnung">Die Rechnung, für die die Kosten berechnet werden.</param>
        /// <returns>Die berechneten Einkaufskosten.</returns>
        public static decimal Einkaufskosten(Rechnung rechnung)
        {
            decimal vorzeichen = rechnung.IstStorno ? -1m : 1m;

            if (rechnung.PC != null)
            {
                // Falls kein direkter PC-Einkaufspreis hinterlegt ist, wird die Summe der Komponenten verwendet
                decimal preis = rechnung.PcEinkaufsPreis ?? Rechnung.EinkaufsPreisSumme(rechnung.PC);
                return preis * rechnung.Anzahl * vorzeichen;
            }
            else
            {
                // Summe über alle Artikelpositionen: (Einkaufspreis der Position oder Komponente) * Menge
                return rechnung.Artikelpositionen.Sum(a => (a.EinkaufsPreis ?? a.Komponente.EinkaufsPreis) * a.Menge) * vorzeichen;
            }
        }

        /// <summary>
        /// Ermittelt, ob die Einkaufskosten als geschätzt (d.h. nicht exakt bestimmt) markiert sind.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <returns>True, wenn geschätzt, sonst False.</returns>
        public static bool IstGeschaetzt(Rechnung rechnung)
        {
            if (rechnung.PC != null)
            {
                return rechnung.PcEinkaufsPreis == null;
            }
            else
            {
                return rechnung.Artikelpositionen.Any(a => a.EinkaufsPreis == null);
            }
        }

        /// <summary>
        /// Berechnet den Gewinn einer Rechnung als Differenz zwischen Nettosumme und Einkaufskosten.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <returns>Der berechnete Gewinn.</returns>
        public static decimal Gewinn(Rechnung rechnung)
        {
            return rechnung.Nettosumme - Einkaufskosten(rechnung);
        }
    }
}
