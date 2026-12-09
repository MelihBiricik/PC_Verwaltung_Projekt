using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>Menge und Umsatz eines verkauften Teils.</summary>
    public record Teilumsatz(string Bezeichnung, int Menge, decimal Umsatz);

    /// <summary>
    /// Bietet statische Methoden zur Auswertung von Verkäufen und Komponenten.
    /// </summary>
    public static class Verkaufsauswertung
    {
        /// <summary>
        /// Teilt einen Betrag proportional zu den angegebenen Preisen auf.
        /// Alle Teile außer dem letzten werden gerundet, der letzte Teil erhält den Restbetrag.
        /// </summary>
        /// <param name="betrag">Der aufzuteilende Gesamtbetrag.</param>
        /// <param name="preise">Die Liste der Preise, die als Gewichtung dienen.</param>
        /// <returns>Ein Array mit den aufgeteilten Beträgen.</returns>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Preisliste leer ist.</exception>
        public static decimal[] Aufteilen(decimal betrag, IReadOnlyList<decimal> preise)
        {
            if (preise == null || preise.Count == 0)
            {
                throw new ArgumentException("Die Liste der Preise darf nicht leer sein.", nameof(preise));
            }

            decimal summe = preise.Sum();
            decimal[] result = new decimal[preise.Count];
            decimal verteilt = 0;

            for (int i = 0; i < preise.Count - 1; i++)
            {
                decimal anteil = summe == 0 ? 1m / preise.Count : preise[i] / summe;
                result[i] = Math.Round(betrag * anteil, 2);
                verteilt += result[i];
            }

            // Der letzte Teil erhält den Rundungsrest
            result[preise.Count - 1] = betrag - verteilt;

            return result;
        }

        /// <summary>
        /// Ermittelt die Top-Komponenten basierend auf den angegebenen Rechnungen und einem Zeitraum.
        /// </summary>
        /// <param name="rechnungen">Die zu analysierenden Rechnungen.</param>
        /// <param name="zeitraum">Der Zeitraum, der angewendet werden soll.</param>
        /// <param name="nachUmsatz">True, um nach Umsatz zu sortieren; False, um nach Menge zu sortieren.</param>
        /// <param name="anzahl">Die Anzahl der zurückzugebenden Top-Einträge.</param>
        /// <returns>Eine Liste von Teilumsätzen.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn eine Eingabe null ist.</exception>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Anzahl kleiner oder gleich 0 ist.</exception>
        public static List<Teilumsatz> TopTeile(IEnumerable<Rechnung> rechnungen, Zeitraum zeitraum, bool nachUmsatz, int anzahl = 10)
        {
            if (rechnungen == null)
                throw new ArgumentNullException(nameof(rechnungen));
            if (zeitraum == null)
                throw new ArgumentNullException(nameof(zeitraum));
            if (anzahl <= 0)
                throw new ArgumentException("Die Anzahl muss größer als 0 sein.", nameof(anzahl));

            var gefilterteRechnungen = zeitraum.Filtern(rechnungen);
            var komponentenDaten = new Dictionary<string, (int Menge, decimal Umsatz)>();

            foreach (var r in gefilterteRechnungen)
            {
                int sign = r.IstStorno ? -1 : 1;
                decimal betrag = r.Bruttosumme;

                if (r.PC == null)
                {
                    // Einzelne Artikel
                    foreach (var p in r.Artikelpositionen)
                    {
                        string key = $"{p.Komponente.Hersteller} {p.Komponente.Modell}";
                        if (!komponentenDaten.ContainsKey(key))
                            komponentenDaten[key] = (0, 0);

                        komponentenDaten[key] = (
                            komponentenDaten[key].Menge + sign * p.Menge,
                            komponentenDaten[key].Umsatz + sign * Math.Round(p.Summe * (1 - r.RabattProzent / 100m), 2)
                        );
                    }
                }
                else
                {
                    // PC-Komponenten
                    var parts = new Komponente[] { r.PC.Case, r.PC.Cpu, r.PC.Mainboard, r.PC.Ram, r.PC.Ssd, r.PC.Netzteil };
                    decimal[] shares = Aufteilen(betrag, parts.Select(p => p.VerkaufsPreis).ToArray());

                    for (int i = 0; i < parts.Length; i++)
                    {
                        var part = parts[i];
                        string key = $"{part.Hersteller} {part.Modell}";
                        if (!komponentenDaten.ContainsKey(key))
                            komponentenDaten[key] = (0, 0);

                        komponentenDaten[key] = (
                            komponentenDaten[key].Menge + sign * r.Anzahl,
                            komponentenDaten[key].Umsatz + shares[i]
                        );
                    }
                }
            }

            var result = komponentenDaten
                .Where(kvp => kvp.Value.Menge != 0 || kvp.Value.Umsatz != 0)
                .Select(kvp => new Teilumsatz(kvp.Key, kvp.Value.Menge, kvp.Value.Umsatz))
                .OrderByDescending(t => nachUmsatz ? t.Umsatz : t.Menge)
                .ThenBy(t => t.Bezeichnung)
                .Take(anzahl)
                .ToList();

            return result;
        }
    }
}
