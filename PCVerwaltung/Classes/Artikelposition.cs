using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt eine Position einer Teile-Rechnung dar (Einzelteil mit Menge und Einzelpreis).
    /// </summary>
    public class Artikelposition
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
        /// Der Verkaufspreis pro Einheit zum Zeitpunkt der Rechnung.
        /// </summary>
        public decimal Einzelpreis { get; }

        /// <summary>
        /// Der Einkaufspreis pro Stück zum Zeitpunkt der Rechnung (null bei alten Daten).
        /// </summary>
        public decimal? EinkaufsPreis { get; }

        /// <summary>
        /// Erstellt eine neue Artikelposition.
        /// </summary>
        /// <param name="komponente">Die Komponente (Pflicht).</param>
        /// <param name="menge">Die Menge der Komponenten (muss größer als 0 sein).</param>
        /// <param name="einzelpreis">Der Verkaufspreis (darf nicht negativ sein).</param>
        /// <param name="einkaufsPreis">Der Einkaufspreis pro Stück zum Zeitpunkt der Rechnung (null bei alten Daten).</param>
        /// <exception cref="ArgumentException">Wird geworfen bei ungültigen Eingaben.</exception>
        public Artikelposition(Komponente komponente, int menge, decimal einzelpreis, decimal? einkaufsPreis = null)
        {
            if (komponente == null)
            {
                throw new ArgumentException("Komponente ist Pflicht.");
            }

            if (menge <= 0)
            {
                throw new ArgumentException("Menge muss größer als 0 sein.");
            }

            if (einzelpreis < 0)
            {
                throw new ArgumentException("Einzelpreis darf nicht negativ sein.");
            }

            if (einkaufsPreis.HasValue && einkaufsPreis < 0)
            {
                throw new ArgumentException("Einkaufspreis darf nicht negativ sein.");
            }

            Komponente = komponente;
            Menge = menge;
            Einzelpreis = einzelpreis;
            EinkaufsPreis = einkaufsPreis;
        }

        /// <summary>
        /// Berechnet die Gesamtkosten dieser Position.
        /// </summary>
        public decimal Summe => Menge * Einzelpreis;

        /// <summary>
        /// Erstellt eine neue Artikelposition mit dem angegebenen Einkaufspreis.
        /// </summary>
        /// <param name="einkaufsPreis">Der Einkaufspreis pro Stück.</param>
        /// <returns>Eine neue Artikelposition mit gleicher Komponente, Menge und Einzelpreis.</returns>
        public Artikelposition MitEinkaufsPreis(decimal einkaufsPreis)
        {
            return new Artikelposition(this.Komponente, this.Menge, this.Einzelpreis, einkaufsPreis);
        }

        /// <summary>
        /// Gibt eine lesbare Darstellung der Artikelposition zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Menge} x {Komponente.Hersteller} {Komponente.Modell}";
        }
    }
}
