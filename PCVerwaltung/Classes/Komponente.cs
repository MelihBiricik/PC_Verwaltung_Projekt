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
        /// Preis der Komponente.
        /// </summary>
        public decimal Preis { get; }

        /// <summary>
        /// Initialisiert eine neue Instanz der Komponenten-Klasse.
        /// </summary>
        /// <param name="hersteller">Der Hersteller der Komponente.</param>
        /// <param name="modell">Das Modell der Komponente.</param>
        /// <param name="preis">Der Preis der Komponente.</param>
        /// <param name="id">Optionale Kennung (beim Laden aus einer Datei), sonst wird eine neue erzeugt.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn Hersteller oder Modell leer sind oder Preis ungültig ist.</exception>
        protected Komponente(string hersteller, string modell, decimal preis, Guid? id = null)
        {
            if (string.IsNullOrWhiteSpace(hersteller))
            {
                throw new ArgumentException("Hersteller ist Pflicht.");
            }

            if (string.IsNullOrWhiteSpace(modell))
            {
                throw new ArgumentException("Modell ist Pflicht.");
            }

            if (preis <= 0)
            {
                throw new ArgumentException("Preis muss größer als 0 sein.");
            }

            Id = id ?? Guid.NewGuid();
            Hersteller = hersteller.Trim();
            Modell = modell.Trim();
            Preis = preis;
        }
    }
}
