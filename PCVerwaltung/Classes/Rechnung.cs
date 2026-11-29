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
        /// Wie oft die PC-Konfiguration berechnet wird.
        /// </summary>
        public int Anzahl { get; }

        /// <summary>
        /// Der Rabatt in Prozent auf die ganze Rechnung.
        /// </summary>
        public decimal RabattProzent { get; }

        /// <summary>
        /// Das Fälligkeitsdatum (null bei Barzahlung).
        /// </summary>
        public DateTime? Faellig { get; }

        /// <summary>
        /// Erstellt eine neue Rechnung.
        /// </summary>
        /// <param name="kunde">Der Kunde (Pflichtfeld).</param>
        /// <param name="pc">Der PC (Pflichtfeld).</param>
        /// <param name="finanzierung">Die Finanzierungsart.</param>
        /// <param name="anzahl">Die Anzahl der PCs (mindestens 1).</param>
        /// <param name="rabattProzent">Der Rabatt in Prozent (0 bis 100).</param>
        /// <param name="faellig">Das Fälligkeitsdatum oder null.</param>
        public Rechnung(Kunde kunde, PC pc, Finanzierung finanzierung, int anzahl = 1, decimal rabattProzent = 0, DateTime? faellig = null)
        {
            PflichtfelderPruefen(kunde, pc);
            AnzahlUndRabattPruefen(anzahl, rabattProzent);
            Anzahl = anzahl;
            RabattProzent = rabattProzent;
            Faellig = faellig;
            Kunde = kunde;
            PC = pc;
            Finanzierung = finanzierung;

            Datum = DateTime.Today;
            int laufendeNummer = Interlocked.Increment(ref _zaehler);
            Rechnungsnummer = $"RE-{Datum.Year}-{laufendeNummer:D4}";

            Positionen = PositionenBauen(pc).AsReadOnly();
        }

        /// <summary>
        /// Erstellt eine neue Rechnung mit angegebener Nummer und dem angegebenen Datum.
        /// </summary>
        /// <param name="kunde">Der Kunde (Pflichtfeld).</param>
        /// <param name="pc">Der PC (Pflichtfeld).</param>
        /// <param name="finanzierung">Die Finanzierungsart.</param>
        /// <param name="rechnungsnummer">Die Rechnungsnummer (Pflichtfeld).</param>
        /// <param name="datum">Das Datum der Rechnungserstellung.</param>
        /// <param name="anzahl">Die Anzahl der PCs (mindestens 1).</param>
        /// <param name="rabattProzent">Der Rabatt in Prozent (0 bis 100).</param>
        /// <param name="faellig">Das Fälligkeitsdatum oder null.</param>
        public Rechnung(Kunde kunde, PC pc, Finanzierung finanzierung, string rechnungsnummer, DateTime datum, int anzahl = 1, decimal rabattProzent = 0, DateTime? faellig = null)
        {
            PflichtfelderPruefen(kunde, pc);
            AnzahlUndRabattPruefen(anzahl, rabattProzent);
            Anzahl = anzahl;
            RabattProzent = rabattProzent;
            Faellig = faellig;
            NummerPruefen(rechnungsnummer);
            Kunde = kunde;
            PC = pc;
            Finanzierung = finanzierung;
            Rechnungsnummer = rechnungsnummer;
            Datum = datum;

            Positionen = PositionenBauen(pc).AsReadOnly();
        }

        private static void PflichtfelderPruefen(Kunde kunde, PC pc)
        {
            if (kunde == null)
            {
                throw new ArgumentException("Kunde ist Pflicht.");
            }

            if (pc == null)
            {
                throw new ArgumentException("PC ist Pflicht.");
            }
        }

        private static void AnzahlUndRabattPruefen(int anzahl, decimal rabattProzent)
        {
            if (anzahl < 1)
            {
                throw new ArgumentException("Anzahl muss mindestens 1 sein.");
            }

            if (rabattProzent < 0 || rabattProzent > 100)
            {
                throw new ArgumentException("Rabatt muss zwischen 0 und 100 Prozent liegen.");
            }
        }

        private static void NummerPruefen(string rechnungsnummer)
        {
            if (string.IsNullOrWhiteSpace(rechnungsnummer))
            {
                throw new ArgumentException("Rechnungsnummer ist Pflicht.");
            }
        }

        private static List<Rechnungsposition> PositionenBauen(PC pc)
        {
            var positionenListe = new List<Rechnungsposition>
            {
                TeilPosition("Gehäuse", pc.Case.Hersteller, pc.Case.Modell, pc.Case.Preis),
                TeilPosition("CPU", pc.Cpu.Hersteller, pc.Cpu.Modell, pc.Cpu.Preis),
                TeilPosition("Mainboard", pc.Mainboard.Hersteller, pc.Mainboard.Modell, pc.Mainboard.Preis),
                TeilPosition("RAM", pc.Ram.Hersteller, pc.Ram.Modell, pc.Ram.Preis),
                TeilPosition("SSD", pc.Ssd.Hersteller, pc.Ssd.Modell, pc.Ssd.Preis),
                TeilPosition("Netzteil", pc.Netzteil.Hersteller, pc.Netzteil.Modell, pc.Netzteil.Preis),
                new Rechnungsposition("Montagepauschale", pc.Montagepauschale)
            };
            return positionenListe;
        }

        private static Rechnungsposition TeilPosition(string art, string hersteller, string modell, decimal preis)
        {
            return new Rechnungsposition($"{art}: {hersteller} {modell}", preis);
        }

        /// <summary>
        /// Gibt die Zwischensumme (Gesamtpreis mal Anzahl) zurück.
        /// </summary>
        public decimal Zwischensumme => PC.Gesamtpreis * Anzahl;

        /// <summary>
        /// Gibt den Rabattbetrag zurück.
        /// </summary>
        public decimal Rabattbetrag => Math.Round(Zwischensumme * RabattProzent / 100m, 2);

        /// <summary>
        /// Gibt die Bruttosumme zurück.
        /// </summary>
        public decimal Bruttosumme => Zwischensumme - Rabattbetrag;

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

        /// <summary>
        /// Setzt den Zähler für die Rechnungsnummern auf einen höheren Wert fort.
        /// </summary>
        /// <param name="letzteNummer">Die letzte verwendete Rechnungsnummer.</param>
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
    }
}
