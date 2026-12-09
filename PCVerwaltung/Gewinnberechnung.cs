using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Stellt eine einzelne Zeile der Gewinnberechnung dar.
    /// </summary>
    public record Gewinnzeile(string Nummer, DateTime Datum, string Kunde, decimal Verkaufspreis, decimal Einkaufspreis, decimal Gewinn, decimal Marge, bool IstGeschaetzt)
    {
        /// <summary>
        /// Gibt das Datum im Format dd.MM.yyyy zurück.
        /// </summary>
        public string DatumText => Datum.ToString("dd.MM.yyyy");

        /// <summary>
        /// Gibt den Verkaufspreis im Format N2 € zurück.
        /// </summary>
        public string VerkaufText => Verkaufspreis.ToString("N2") + " €";

        /// <summary>
        /// Gibt den Einkaufspreis zurück, mit Präfix '≈ ' wenn geschätzt.
        /// </summary>
        public string EinkaufText => IstGeschaetzt ? "≈ " + Einkaufspreis.ToString("N2") + " €" : Einkaufspreis.ToString("N2") + " €";

        /// <summary>
        /// Gibt den Gewinn zurück, mit Präfix '≈ ' wenn geschätzt.
        /// </summary>
        public string GewinnText => IstGeschaetzt ? "≈ " + Gewinn.ToString("N2") + " €" : Gewinn.ToString("N2") + " €";

        /// <summary>
        /// Gibt die Marge im Format N1 % zurück.
        /// </summary>
        public string MargeText => Marge.ToString("N1") + " %";

        /// <summary>
        /// Gibt einen Hinweis zurück, wenn der Wert geschätzt ist.
        /// </summary>
        public string Hinweis => IstGeschaetzt ? "Geschätzter Wert: Einkaufspreis wurde bei dieser Rechnung nicht gespeichert" : "";
    }

    /// <summary>
    /// Stellt den Gewinn eines Monats dar.
    /// </summary>
    public record Monatsgewinn(int Jahr, int Monat, decimal Gewinn)
    {
        /// <summary>
        /// Gibt den Monatsnamen im Format MM/JJJJ zurück.
        /// </summary>
        public string Monatsname => $"{Monat:00}/{Jahr}";
    }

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

        /// <summary>
        /// Berechnet die Marge als prozentualer Anteil des Gewinns am Verkaufspreis.
        /// </summary>
        /// <param name="verkaufspreis">Der Verkaufspreis.</param>
        /// <param name="gewinn">Der Gewinn.</param>
        /// <returns>Die Marge als Prozentwert gerundet auf 2 Nachkommastellen, oder 0, wenn der Verkaufspreis 0 ist.</returns>
        public static decimal Marge(decimal verkaufspreis, decimal gewinn)
        {
            if (verkaufspreis == 0) return 0;
            return Math.Round(gewinn / verkaufspreis * 100, 2);
        }

        /// <summary>
        /// Erstellt eine Gewinnzeile aus einer Rechnung.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <returns>Die Gewinnzeile.</returns>
        public static Gewinnzeile Zeile(Rechnung rechnung)
        {
            decimal gewinn = Gewinn(rechnung);
            return new Gewinnzeile(
                rechnung.Rechnungsnummer,
                rechnung.Datum,
                rechnung.Kunde.Vorname + " " + rechnung.Kunde.Nachname,
                rechnung.Nettosumme,
                Einkaufskosten(rechnung),
                gewinn,
                Marge(rechnung.Nettosumme, gewinn),
                IstGeschaetzt(rechnung)
            );
        }

        /// <summary>
        /// Erstellt eine Liste von Gewinnzeilen aus einer Auflistung von Rechnungen.
        /// </summary>
        /// <param name="rechnungen">Die Rechnungen.</param>
        /// <returns>Eine sortierte Liste von Gewinnzeilen.</returns>
        public static List<Gewinnzeile> Zeilen(IEnumerable<Rechnung> rechnungen)
        {
            return rechnungen
                .Select(Zeile)
                .OrderByDescending(r => r.Datum)
                .ThenBy(r => r.Nummer)
                .ToList();
        }

        /// <summary>
        /// Gruppiert Rechnungen nach Monaten und summiert die Gewinne.
        /// </summary>
        /// <param name="rechnungen">Die Rechnungen.</param>
        /// <returns>Eine chronologisch aufsteigende Liste von Monatsgewinnen.</returns>
        public static List<Monatsgewinn> NachMonat(IEnumerable<Rechnung> rechnungen)
        {
            return rechnungen
                .GroupBy(r => new { r.Datum.Year, r.Datum.Month })
                .Select(g => new Monatsgewinn(g.Key.Year, g.Key.Month, g.Sum(r => Gewinn(r))))
                .OrderBy(m => m.Jahr)
                .ThenBy(m => m.Monat)
                .ToList();
        }
    }
}
