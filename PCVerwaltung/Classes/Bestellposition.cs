using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt eine Position in einer Bestellung dar.
    /// </summary>
    public class Bestellposition
    {
        /// <summary>
        /// Die zugeordnete Komponente.
        /// </summary>
        public Komponente Komponente { get; }

        /// <summary>
        /// Die Anzahl der Komponenten.
        /// </summary>
        public int Menge { get; }

        /// <summary>
        /// Der Einkaufspreis pro Einheit.
        /// </summary>
        public decimal Einkaufspreis { get; }

        /// <summary>
        /// Erstellt eine neue Bestellposition.
        /// </summary>
        /// <param name="komponente">Die Komponente (Pflicht).</param>
        /// <param name="menge">Die Menge der Komponenten (muss größer als 0 sein).</param>
        /// <param name="einkaufspreis">Der Einkaufspreis (muss größer als 0 sein).</param>
        /// <exception cref="ArgumentException">Wird geworfen bei ungültigen Eingaben.</exception>
        public Bestellposition(Komponente komponente, int menge, decimal einkaufspreis)
        {
            if (komponente == null)
            {
                throw new ArgumentException("Komponente ist Pflicht.");
            }

            if (menge <= 0)
            {
                throw new ArgumentException("Menge muss größer als 0 sein.");
            }

            if (einkaufspreis <= 0)
            {
                throw new ArgumentException("Einkaufspreis muss größer als 0 sein.");
            }

            Komponente = komponente;
            Menge = menge;
            Einkaufspreis = einkaufspreis;
        }

        /// <summary>
        /// Berechnet die Gesamtkosten dieser Position.
        /// </summary>
        public decimal Summe => Menge * Einkaufspreis;

        /// <summary>
        /// Gibt eine lesbare Darstellung der Bestellposition zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Menge} x {Komponente.Hersteller} {Komponente.Modell}";
        }
    }
}
