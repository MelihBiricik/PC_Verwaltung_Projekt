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
        public decimal EinkaufsPreis { get; private set; }

        /// <summary>
        /// Verkaufspreis der Komponente.
        /// </summary>
        public decimal VerkaufsPreis { get; }

        /// <summary>
        /// Aktueller Bestand der Komponente.
        /// </summary>
        public int Bestand { get; private set; }

        /// <summary>
        /// Mindestbestand; 0 = keine Warnung
        /// </summary>
        public int Mindestbestand { get; }

        /// <summary>
        /// True, wenn der aktuelle Bestand unter dem Mindestbestand liegt (und Mindestbestand > 0).
        /// </summary>
        public bool UnterMindestbestand => Mindestbestand > 0 && Bestand < Mindestbestand;

        /// <summary>
        /// Initialisiert eine neue Instanz der Komponenten-Klasse.
        /// </summary>
        /// <param name="hersteller">Der Hersteller der Komponente.</param>
        /// <param name="modell">Das Modell der Komponente.</param>
        /// <param name="einkaufsPreis">Der Einkaufspreis der Komponente.</param>
        /// <param name="verkaufsPreis">Der Verkaufspreis der Komponente.</param>
        /// <param name="id">Optionale Kennung (beim Laden aus einer Datei), sonst wird eine neue erzeugt.</param>
        /// <param name="bestand">Der anfängliche Bestand (Standardwert 0).</param>
        /// <param name="mindestbestand">Der Mindestbestand (Standardwert 0).</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn Hersteller oder Modell leer sind, Einkaufspreis oder Verkaufspreis ungültig ist, Bestand negativ ist oder Mindestbestand negativ ist.</exception>
        protected Komponente(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, Guid? id = null, int bestand = 0, int mindestbestand = 0)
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

            if (bestand < 0)
            {
                throw new ArgumentException("Bestand darf nicht negativ sein.");
            }

            if (mindestbestand < 0)
            {
                throw new ArgumentException("Mindestbestand darf nicht negativ sein.");
            }

            Id = id ?? Guid.NewGuid();
            Hersteller = hersteller.Trim();
            Modell = modell.Trim();
            EinkaufsPreis = einkaufsPreis;
            VerkaufsPreis = verkaufsPreis;
            Bestand = bestand;
            Mindestbestand = mindestbestand;
        }

        /// <summary>
        /// Entnimmt eine Menge von der Komponente.
        /// </summary>
        /// <param name="menge">Die zu entnehmende Menge.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Menge ungültig ist oder nicht genug Bestand vorhanden ist.</exception>
        public void Entnehmen(int menge)
        {
            if (menge <= 0)
            {
                throw new ArgumentException("Menge muss größer als 0 sein.");
            }

            if (menge > Bestand)
            {
                throw new ArgumentException("Nicht genug Bestand vorhanden.");
            }

            Bestand -= menge;
        }

        /// <summary>
        /// Ändert den Einkaufspreis der Komponente.
        /// </summary>
        /// <param name="neuerPreis">Der neue Einkaufspreis.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn der Preis ungültig ist.</exception>
        public void EinkaufspreisAendern(decimal neuerPreis)
        {
            if (neuerPreis <= 0)
            {
                throw new ArgumentException("Einkaufspreis muss größer als 0 sein.");
            }

            EinkaufsPreis = neuerPreis;
        }

        /// <summary>
        /// Bucht eine Menge zur Komponente hinzu.
        /// </summary>
        /// <param name="menge">Die hinzuzubuchende Menge.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Menge ungültig ist.</exception>
        public void Zubuchen(int menge)
        {
            if (menge <= 0)
            {
                throw new ArgumentException("Menge muss größer als 0 sein.");
            }

            Bestand += menge;
        }
    }
}
