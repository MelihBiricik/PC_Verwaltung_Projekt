using System;
using System.Collections.Generic;
using System.Threading;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt eine Rechnung für einen PC dar.
    /// </summary>
    public class Rechnung
    {
        /// <summary>
        /// Zähler für die Rechnungsnummern.
        /// </summary>
        private static int _zaehler;

        /// <summary>
        /// Die eindeutige Nummer der Rechnung.
        /// </summary>
        public string Rechnungsnummer { get; }

        /// <summary>
        /// Das Datum der Rechnungserstellung.
        /// </summary>
        public DateTime Datum { get; }

        /// <summary>
        /// Der Kunde, für den die Rechnung erstellt wurde.
        /// </summary>
        public Kunde Kunde { get; }

        /// <summary>
        /// Der PC, für den die Rechnung erstellt wurde.
        /// </summary>
        public PC PC { get; }

        /// <summary>
        /// Die Finanzierungsart.
        /// </summary>
        public Finanzierung Finanzierung { get; }

        /// <summary>
        /// Die Positionen der Rechnung.
        /// </summary>
        public IReadOnlyList<Rechnungsposition> Positionen { get; }

        /// <summary>
        /// Erstellt eine neue Rechnung.
        /// </summary>
        /// <param name="kunde">Der Kunde (Pflichtfeld).</param>
        /// <param name="pc">Der PC (Pflichtfeld).</param>
        /// <param name="finanzierung">Die Finanzierungsart.</param>
        public Rechnung(Kunde kunde, PC pc, Finanzierung finanzierung)
        {
            if (kunde == null)
            {
                throw new ArgumentException("Kunde ist Pflicht.");
            }

            if (pc == null)
            {
                throw new ArgumentException("PC ist Pflicht.");
            }

            Kunde = kunde;
            PC = pc;
            Finanzierung = finanzierung;

            Datum = DateTime.Today;
            int laufendeNummer = Interlocked.Increment(ref _zaehler);
            Rechnungsnummer = $"RE-{Datum.Year}-{laufendeNummer:D4}";

            // Erstellen der Positionen
            var positionenListe = new List<Rechnungsposition>();

            positionenListe.Add(TeilPosition("Gehäuse", pc.Case.Hersteller, pc.Case.Modell, pc.Case.Preis));
            positionenListe.Add(TeilPosition("CPU", pc.Cpu.Hersteller, pc.Cpu.Modell, pc.Cpu.Preis));
            positionenListe.Add(TeilPosition("Mainboard", pc.Mainboard.Hersteller, pc.Mainboard.Modell, pc.Mainboard.Preis));
            positionenListe.Add(TeilPosition("RAM", pc.Ram.Hersteller, pc.Ram.Modell, pc.Ram.Preis));
            positionenListe.Add(TeilPosition("SSD", pc.Ssd.Hersteller, pc.Ssd.Modell, pc.Ssd.Preis));
            positionenListe.Add(TeilPosition("Netzteil", pc.Netzteil.Hersteller, pc.Netzteil.Modell, pc.Netzteil.Preis));
            positionenListe.Add(new Rechnungsposition("Montagepauschale", pc.Montagepauschale));

            Positionen = positionenListe.AsReadOnly();
        }

        private static Rechnungsposition TeilPosition(string art, string hersteller, string modell, decimal preis)
        {
            return new Rechnungsposition($"{art}: {hersteller} {modell}", preis);
        }

        /// <summary>
        /// Gibt die Bruttosumme zurück.
        /// </summary>
        public decimal Bruttosumme => PC.Gesamtpreis;

        /// <summary>
        /// Berechnet die Mehrwertsteuer.
        /// </summary>
        public decimal Mehrwertsteuer => Math.Round(Bruttosumme * 19m / 119m, 2);

        /// <summary>
        /// Berechnet die Nettosumme.
        /// </summary>
        public decimal Nettosumme => Bruttosumme - Mehrwertsteuer;

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der Rechnung zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Rechnungsnummer} – {Kunde.Nachname} – {Bruttosumme:0.00} €";
        }
    }
}
