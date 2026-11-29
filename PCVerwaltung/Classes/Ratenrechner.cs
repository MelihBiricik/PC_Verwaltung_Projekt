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
        /// <exception cref="ArgumentException">Wird geworfen, wenn Laufzeit kleiner 1 ist, Zins negativ ist oder Betrag nicht groesser als 0 ist.</exception>
        public static decimal MonatlicheRate(decimal betrag, decimal jahreszinsProzent, int laufzeitMonate)
        {
            if (betrag <= 0)
            {
                throw new ArgumentException("Der Betrag muss groesser als 0 sein.", nameof(betrag));
            }

            if (laufzeitMonate < 1)
            {
                throw new ArgumentException("Die Laufzeit muss mindestens 1 Monat betragen.", nameof(laufzeitMonate));
            }

            if (jahreszinsProzent < 0)
            {
                throw new ArgumentException("Der Jahreszinssatz darf nicht negativ sein.", nameof(jahreszinsProzent));
            }

            decimal monatszins = jahreszinsProzent / 100m / 12m;

            if (monatszins == 0)
            {
                return Math.Round(betrag / laufzeitMonate, 2);
            }

            decimal faktor = 1m;
            for (int monat = 0; monat < laufzeitMonate; monat++)
            {
                faktor *= (1 + monatszins);
            }

            return Math.Round(betrag * monatszins * faktor / (faktor - 1), 2);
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
