using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt eine Bestellung dar.
    /// </summary>
    public class Bestellung
    {
        /// <summary>
        /// Zähler für die Bestellnummern.
        /// </summary>
        private static int _zaehler;

        /// <summary>
        /// Setzt den Zähler für die Bestellnummern auf einen höheren Wert fort.
        /// </summary>
        /// <param name="letzteNummer">Die letzte verwendete Bestellnummer.</param>
        public static void ZaehlerFortsetzen(int letzteNummer)
        {
            int aktuell;
            do
            {
                aktuell = Volatile.Read(ref _zaehler);
                if (aktuell >= letzteNummer)
                {
                    return;
                }
            } while (Interlocked.CompareExchange(ref _zaehler, letzteNummer, aktuell) != aktuell);
        }

        /// <summary>Gibt den aktuellen Stand des Nummernzählers zurück.</summary>
        internal static int ZaehlerStand() => Volatile.Read(ref _zaehler);

        /// <summary>Setzt den Nummernzähler auf einen früheren Stand zurück (z. B. nach dem Erzeugen von Demo-Daten).</summary>
        internal static void ZaehlerWiederherstellen(int stand) => Volatile.Write(ref _zaehler, stand);

        /// <summary>
        /// Die Bestellnummer.
        /// </summary>
        public string Nummer { get; }

        /// <summary>
        /// Das Datum der Bestellung.
        /// </summary>
        public DateTime Datum { get; }

        /// <summary>
        /// Der Lieferant.
        /// </summary>
        public Lieferant Lieferant { get; }

        /// <summary>
        /// Die Positionen der Bestellung.
        /// </summary>
        public IReadOnlyList<Bestellposition> Positionen { get; }

        /// <summary>
        /// Der Status der Bestellung.
        /// </summary>
        public Bestellstatus Status { get; private set; }

        /// <summary>
        /// Das Datum der Lieferung.
        /// </summary>
        public DateTime? GeliefertAm { get; private set; }

        /// <summary>
        /// Gibt den Gesamtbetrag der Bestellung zurück.
        /// </summary>
        public decimal Gesamtbetrag => Positionen.Sum(p => p.Summe);

        /// <summary>
        /// Überprüft die Pflichtfelder.
        /// </summary>
        private static void Pruefen(Lieferant lieferant, IEnumerable<Bestellposition> positionen, string? nummer = null)
        {
            if (lieferant == null)
                throw new ArgumentException("Lieferant ist Pflicht.");

            if (positionen == null || !positionen.Any())
                throw new ArgumentException("Eine Bestellung braucht mindestens eine Position.");

            if (nummer != null && string.IsNullOrWhiteSpace(nummer))
                throw new ArgumentException("Bestellnummer ist Pflicht.");
        }

        /// <summary>
        /// Erstellt eine neue Bestellung.
        /// </summary>
        /// <param name="lieferant">Der Lieferant.</param>
        /// <param name="positionen">Die Positionen der Bestellung.</param>
        public Bestellung(Lieferant lieferant, IEnumerable<Bestellposition> positionen)
        {
            Pruefen(lieferant, positionen);
            this.Lieferant = lieferant;
            this.Positionen = positionen.ToList();
            this.Datum = DateTime.Today;
            this.Nummer = $"B-{Interlocked.Increment(ref _zaehler):D4}";
            this.Status = Bestellstatus.Bestellt;
        }

        /// <summary>
        /// Lädt eine Bestellung aus der Datenbank.
        /// </summary>
        /// <param name="nummer">Die Bestellnummer.</param>
        /// <param name="datum">Das Datum.</param>
        /// <param name="lieferant">Der Lieferant.</param>
        /// <param name="positionen">Die Positionen.</param>
        /// <param name="status">Der Status.</param>
        /// <param name="geliefertAm">Das Lieferdatum.</param>
        public Bestellung(string nummer, DateTime datum, Lieferant lieferant, IEnumerable<Bestellposition> positionen, Bestellstatus status, DateTime? geliefertAm)
        {
            Pruefen(lieferant, positionen, nummer);
            this.Nummer = nummer;
            this.Datum = datum;
            this.Lieferant = lieferant;
            this.Positionen = positionen.ToList();
            this.Status = status;
            this.GeliefertAm = geliefertAm;
        }

        /// <summary>
        /// Liefert die Bestellung aus.
        /// </summary>
        public void Liefern()
        {
            if (Status != Bestellstatus.Bestellt)
                throw new InvalidOperationException("Nur offene Bestellungen können geliefert werden.");

            foreach (var position in Positionen)
            {
                Lagerbuchung.Zubuchen(position.Komponente, position.Menge, Lagergrund.Wareneingang, Nummer);
                position.Komponente.EinkaufspreisAendern(position.Einkaufspreis);
            }

            Status = Bestellstatus.Geliefert;
            GeliefertAm = DateTime.Today;
        }

        /// <summary>
        /// Storniert die Bestellung.
        /// </summary>
        public void Stornieren()
        {
            if (Status != Bestellstatus.Bestellt)
                throw new InvalidOperationException("Nur offene Bestellungen können storniert werden.");

            Status = Bestellstatus.Storniert;
        }

        /// <summary>
        /// Gibt eine Zeichenfolge zurück, die die Bestellung darstellt.
        /// </summary>
        public override string ToString()
        {
            return $"{Nummer} – {Lieferant.Name} – {Gesamtbetrag:0.00} €";
        }
    }
}
