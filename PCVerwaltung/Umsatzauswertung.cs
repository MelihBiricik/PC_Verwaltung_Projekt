using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Stellt Daten über den Umsatz eines Monats dar.
    /// </summary>
    public record Monatsumsatz(int Jahr, int Monat, int AnzahlRechnungen, decimal SummeNetto, decimal SummeMwSt, decimal SummeBrutto)
    {
        /// <summary>
        /// Gibt den Monatsnamen im Format "MM/JJJJ" zurück.
        /// </summary>
        public string Monatsname => $"{Monat:00}/{Jahr}";

        /// <summary>
        /// Gibt eine lesbare Darstellung des Umsatzes zurück.
        /// </summary>
        public override string ToString() => $"{Monatsname}: {AnzahlRechnungen} Rechnung(en), Brutto {SummeBrutto:0.00} €";
    }

    /// <summary>
    /// Bietet statische Methoden zur Auswertung von Rechnungsdaten.
    /// </summary>
    public static class Umsatzauswertung
    {
        /// <summary>
        /// Gruppiert Rechnungen nach Monaten und berechnet die Umsatzdaten.
        /// </summary>
        /// <param name="rechnungen">Die zu gruppierenden Rechnungen.</param>
        /// <returns>Eine Liste von Monatsumsätzen, sortiert nach dem neuesten Monat zuerst.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn die Eingabesammlung null ist.</exception>
        public static List<Monatsumsatz> NachMonatGruppieren(IEnumerable<Rechnung> rechnungen)
        {
            if (rechnungen == null)
                throw new ArgumentNullException(nameof(rechnungen));

            return rechnungen
                .GroupBy(r => new { r.Datum.Year, r.Datum.Month })
                .Select(g => new Monatsumsatz(
                    g.Key.Year,
                    g.Key.Month,
                    g.Count(),
                    g.Sum(r => r.Nettosumme),
                    g.Sum(r => r.Mehrwertsteuer),
                    g.Sum(r => r.Bruttosumme)
                ))
                .OrderByDescending(m => m.Jahr)
                .ThenByDescending(m => m.Monat)
                .ToList();
        }

        /// <summary>
        /// Berechnet die Gesamtsumme aller Monatsumsätze.
        /// </summary>
        /// <param name="monate">Die zu summierenden Monatsumsätze.</param>
        /// <returns>Ein Monatsumsatz mit Jahr 0 und Monat 0 sowie den aufsummierten Werten.</returns>
        public static Monatsumsatz Gesamtsumme(IEnumerable<Monatsumsatz> monate)
        {
            return monate.Aggregate(
                new Monatsumsatz(0, 0, 0, 0, 0, 0),
                (sum, m) => new Monatsumsatz(
                    0,
                    0,
                    sum.AnzahlRechnungen + m.AnzahlRechnungen,
                    sum.SummeNetto + m.SummeNetto,
                    sum.SummeMwSt + m.SummeMwSt,
                    sum.SummeBrutto + m.SummeBrutto
                )
            );
        }
    }
}
