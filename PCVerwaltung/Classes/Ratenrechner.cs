using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Statische Klasse für die Berechnung von Raten, Endpreisen und Zinsanteilen.
    /// </summary>
    public static class Ratenrechner
    {
        /// <summary>
        /// Berechnet die monatliche Rate für einen Kredit unter Berücksichtigung des Zinses.
        /// </summary>
        /// <param name="betrag">Kreditbetrag als Decimal</param>
        /// <param name="jahreszinsProzent">Jahreszinssatz in Prozent als Decimal</param>
        /// <param name="laufzeitMonate">Laufzeit in Monaten als Integer</param>
        /// <returns>Berechnete monatliche Rate gerundet auf zwei Dezimalstellen</returns>
        /// <exception cref="ArgumentException">Wird geworfen, wenn Laufzeit kleiner 1 ist oder Zins negativ ist.</exception>
        public static decimal MonatlicheRate(decimal betrag, decimal jahreszinsProzent, int laufzeitMonate)
        {
            if (laufzeitMonate < 1)
            {
                throw new ArgumentException("Die Laufzeit muss mindestens 1 Monat betragen.", nameof(laufzeitMonate));
            }

            if (jahreszinsProzent < 0)
            {
                throw new ArgumentException("Der Jahreszinssatz darf nicht negativ sein.", nameof(jahreszinsProzent));
            }

            decimal i = jahreszinsProzent / 100m / 12m;

            if (i == 0)
            {
                return Math.Round(betrag / laufzeitMonate, 2);
            }
            else
            {
                        double powerBase = (double)(1 + i);
                double powerTermDouble = Math.Pow(powerBase, -(double)laufzeitMonate);
                decimal powerTerm = (decimal)powerTermDouble;

                return Math.Round(betrag * i / (1 - powerTerm), 2);
            }
        }

        /// <summary>
        /// Berechnet den Endpreis (Gesamtrechnungsbetrag) für einen Kredit.
        /// </summary>
        /// <param name="betrag">Kreditbetrag als Decimal</param>
        /// <param name="jahreszinsProzent">Jahreszinssatz in Prozent als Decimal</param>
        /// <param name="laufzeitMonate">Laufzeit in Monaten als Integer</param>
        /// <returns>Berechneter Endpreis gerundet auf zwei Dezimalstellen</returns>
        public static decimal Endpreis(decimal betrag, decimal jahreszinsProzent, int laufzeitMonate)
        {
            return MonatlicheRate(betrag, jahreszinsProzent, laufzeitMonate) * laufzeitMonate;
        }

        /// <summary>
        /// Berechnet den Zinsanteil der gesamten Rückzahlung.
        /// </summary>
        /// <param name="betrag">Kreditbetrag als Decimal</param>
        /// <param name="jahreszinsProzent">Jahreszinssatz in Prozent als Decimal</param>
        /// <param name="laufzeitMonate">Laufzeit in Monaten als Integer</param>
        /// <returns>Zinsanteil als Decimal</returns>
        public static decimal Zinsanteil(decimal betrag, decimal jahreszinsProzent, int laufzeitMonate)
        {
            return Endpreis(betrag, jahreszinsProzent, laufzeitMonate) - betrag;
        }
    }
}
