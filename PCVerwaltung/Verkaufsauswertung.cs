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
            decimal[] ergebnis = new decimal[preise.Count];
            decimal verteilt = 0;

            for (int i = 0; i < preise.Count - 1; i++)
            {
                decimal anteil = summe == 0 ? 1m / preise.Count : preise[i] / summe;
                ergebnis[i] = Math.Round(betrag * anteil, 2);
                verteilt += ergebnis[i];
            }

            // Der letzte Teil erhält den Rundungsrest
            ergebnis[preise.Count - 1] = betrag - verteilt;

            return ergebnis;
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
            var komponentenDaten = new Dictionary<Guid, (string Bezeichnung, int Menge, decimal Umsatz)>();

            foreach (var rechnung in gefilterteRechnungen)
            {
                int vorzeichen = rechnung.IstStorno ? -1 : 1;
                decimal betrag = rechnung.Bruttosumme;

                if (rechnung.PC == null)
                {
                    // Einzelne Artikel
                    foreach (var position in rechnung.Artikelpositionen)
                    {
                        Hinzufuegen(komponentenDaten, position.Komponente, vorzeichen * position.Menge, vorzeichen * Math.Round(position.Summe * (1 - rechnung.RabattProzent / 100m), 2));
                    }
                }
                else
                {
                    // PC-Komponenten
                    var teile = new Komponente[] { rechnung.PC.Case, rechnung.PC.Cpu, rechnung.PC.Mainboard, rechnung.PC.Ram, rechnung.PC.Ssd, rechnung.PC.Netzteil };
                    decimal[] anteile = Aufteilen(betrag, teile.Select(teil => teil.VerkaufsPreis).ToArray());

                    for (int i = 0; i < teile.Length; i++)
                    {
                        var teil = teile[i];
                        // Die Montagepauschale ist im Bruttobetrag enthalten und wird proportional auf die sechs Teile verteilt; der Umsatz ist brutto nach Rabatt.
                        Hinzufuegen(komponentenDaten, teil, vorzeichen * rechnung.Anzahl, anteile[i]);
                    }
                }
            }

            var ergebnis = komponentenDaten
                .Where(eintrag => eintrag.Value.Menge != 0 || eintrag.Value.Umsatz != 0)
                .Select(eintrag => new Teilumsatz(eintrag.Value.Bezeichnung, eintrag.Value.Menge, eintrag.Value.Umsatz))
                .OrderByDescending(t => nachUmsatz ? t.Umsatz : t.Menge)
                .ThenBy(teilumsatz => teilumsatz.Bezeichnung)
                .Take(anzahl)
                .ToList();

            return ergebnis;
        }

        /// <summary>Addiert Menge und Umsatz zum Eintrag des Teils (legt ihn bei Bedarf an).</summary>
        private static void Hinzufuegen(Dictionary<Guid, (string Bezeichnung, int Menge, decimal Umsatz)> daten, Komponente teil, int menge, decimal umsatz)
        {
            var eintrag = daten.TryGetValue(teil.Id, out var vorhanden)
                ? vorhanden
                : ($"{teil.Hersteller} {teil.Modell}", 0, 0m);
            daten[teil.Id] = (eintrag.Item1, eintrag.Item2 + menge, eintrag.Item3 + umsatz);
        }
    }
}
