using System;

namespace PCVerwaltung.Classes
{
    public class Lagerwertstand
    {
        // Eigenschaft für das Datum (nur lesbar)
        public DateTime Datum { get; }

        // Eigenschaft für den Wert (nur lesbar)
        public decimal Wert { get; }

        // Konstruktor
        public Lagerwertstand(DateTime datum, decimal wert)
        {
            // Prüfen, ob der Wert negativ ist
            if (wert < 0)
            {
                throw new ArgumentException("Wert darf nicht negativ sein.");
            }

            // Datum auf den Tag beschränken
            Datum = datum.Date;
            Wert = wert;
        }

        // Überschreiben der ToString-Methode
        public override string ToString()
        {
            return $"{Datum:dd.MM.yyyy}: {Wert:N2} €";
        }
    }
}
