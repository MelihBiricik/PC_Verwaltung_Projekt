using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            Datum = DateTime.Today;
            int n = Interlocked.Increment(ref _zaehler);
            Rechnungsnummer = $"RE-{Datum.Year}-{n:D4}";

            // Erstellen der Positionen
            var positionenListe = new List<Rechnungsposition>();

            // 1. Gehäuse
            positionenListe.Add(new Rechnungsposition($"Gehäuse: {pc.Case.Hersteller} {pc.Case.Modell}", pc.Case.Preis));

            // 2. CPU
            positionenListe.Add(new Rechnungsposition($"CPU: {pc.Cpu.Hersteller} {pc.Cpu.Modell}", pc.Cpu.Preis));

            // 3. Mainboard
            positionenListe.Add(new Rechnungsposition($"Mainboard: {pc.Mainboard.Hersteller} {pc.Mainboard.Modell}", pc.Mainboard.Preis));

            // 4. RAM
            positionenListe.Add(new Rechnungsposition($"RAM: {pc.Ram.Hersteller} {pc.Ram.Modell}", pc.Ram.Preis));

            // 5. SSD
            positionenListe.Add(new Rechnungsposition($"SSD: {pc.Ssd.Hersteller} {pc.Ssd.Modell}", pc.Ssd.Preis));

            // 6. Netzteil
            positionenListe.Add(new Rechnungsposition($"Netzteil: {pc.Netzteil.Hersteller} {pc.Netzteil.Modell}", pc.Netzteil.Preis));

            // 7. Montagepauschale
            positionenListe.Add(new Rechnungsposition("Montagepauschale", pc.Montagepauschale));

            Positionen = positionenListe.AsReadOnly();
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
