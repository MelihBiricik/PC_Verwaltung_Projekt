using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Abstrakte Basisklasse für PC-Komponenten.
    /// </summary>
    public abstract class Komponente
    {
        /// <summary>
        /// Eindeutige Kennung der Komponente.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Hersteller der Komponente.
        /// </summary>
        public string Hersteller { get; }

        /// <summary>
        /// Modellbezeichnung der Komponente.
        /// </summary>
        public string Modell { get; }

        /// <summary>
        /// Einkaufspreis der Komponente.
        /// </summary>
        public decimal EinkaufsPreis { get; }

        /// <summary>
        /// Verkaufspreis der Komponente.
        /// </summary>
        public decimal VerkaufsPreis { get; }

        /// <summary>
        /// Initialisiert eine neue Instanz der Komponenten-Klasse.
        /// </summary>
        /// <param name="hersteller">Der Hersteller der Komponente.</param>
        /// <param name="modell">Das Modell der Komponente.</param>
        /// <param name="einkaufsPreis">Der Einkaufspreis der Komponente.</param>
        /// <param name="verkaufsPreis">Der Verkaufspreis der Komponente.</param>
        /// <param name="id">Optionale Kennung (beim Laden aus einer Datei), sonst wird eine neue erzeugt.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn Hersteller oder Modell leer sind, Einkaufspreis oder Verkaufspreis ungültig ist.</exception>
        protected Komponente(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, Guid? id = null)
        {
            if (string.IsNullOrWhiteSpace(hersteller))
            {
                throw new ArgumentException("Hersteller ist Pflicht.");
            }

            if (string.IsNullOrWhiteSpace(modell))
            {
                throw new ArgumentException("Modell ist Pflicht.");
            }

            if (einkaufsPreis < 0)
            {
                throw new ArgumentException("Einkaufspreis darf nicht negativ sein.");
            }

            if (verkaufsPreis <= 0)
            {
                throw new ArgumentException("Verkaufspreis muss größer als 0 sein.");
            }

            Id = id ?? Guid.NewGuid();
            Hersteller = hersteller.Trim();
            Modell = modell.Trim();
            EinkaufsPreis = einkaufsPreis;
            VerkaufsPreis = verkaufsPreis;
        }
    }
}
