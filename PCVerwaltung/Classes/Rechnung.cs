using System;
using System.Collections.Generic;
using System.Linq;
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
        /// Der PC, für den die Rechnung erstellt wurde (null bei Teile-Rechnungen).
        /// </summary>
        public PC? PC { get; }

        /// <summary>
        /// Die Artikelpositionen einer Teile-Rechnung (leer bei PC-Rechnungen).
        /// </summary>
        public IReadOnlyList<Artikelposition> Artikelpositionen { get; }

        /// <summary>
        /// Gibt an, ob diese Rechnung Einzelteile statt eines PCs abrechnet.
        /// </summary>
        public bool IstTeileRechnung => PC == null;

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
        /// Der Jahreszins in Prozent, 0 bei Barkauf.
        /// </summary>
        public decimal Jahreszins { get; }

        /// <summary>
        /// Die Laufzeit in Monaten, 0 bei Barkauf.
        /// </summary>
        public int LaufzeitMonate { get; }

        /// <summary>
        /// Das Fälligkeitsdatum (null bei Barzahlung).
        /// </summary>
        public DateTime? Faellig { get; }

        /// <summary>
        /// Die Nummer der stornierten Originalrechnung (null bei normalen Rechnungen).
        /// </summary>
        public string? StornoVon { get; }

        /// <summary>
        /// Das Datum, an dem die Rechnung bezahlt wurde (null, solange offen).
        /// </summary>
        public DateTime? BezahltAm { get; private set; }

        /// <summary>
        /// Gibt an, ob diese Rechnung eine Stornorechnung ist.
        /// </summary>
        public bool IstStorno => StornoVon != null;

        /// <summary>
        /// Summe der Einkaufspreise der verbauten Teile pro PC zum Rechnungszeitpunkt (null bei Teile-Rechnungen und alten Rechnungen ohne gespeicherten EK).
        /// </summary>
        public decimal? PcEinkaufsPreis { get; }

        /// <summary>
        /// Vorzeichen-Faktor für alle Beträge (-1 bei Stornorechnungen).
        /// </summary>
        private int Vorzeichen => IstStorno ? -1 : 1;

        /// <summary>
        /// Erstellt eine neue Rechnung.
        /// </summary>
        /// <param name="kunde">Der Kunde (Pflichtfeld).</param>
        /// <param name="pc">Der PC (Pflichtfeld).</param>
        /// <param name="finanzierung">Die Finanzierungsart.</param>
        /// <param name="anzahl">Die Anzahl der PCs (mindestens 1).</param>
        /// <param name="rabattProzent">Der Rabatt in Prozent (0 bis 100).</param>
        /// <param name="faellig">Das Fälligkeitsdatum oder null.</param>
        /// <param name="jahreszins">Der Jahreszins in Prozent (nur bei Finanzierung).</param>
        /// <param name="laufzeitMonate">Die Laufzeit in Monaten (nur bei Finanzierung).</param>
        public Rechnung(Kunde kunde, PC? pc, Finanzierung finanzierung, int anzahl = 1, decimal rabattProzent = 0, DateTime? faellig = null, decimal jahreszins = 0, int laufzeitMonate = 0, IEnumerable<Artikelposition>? artikelpositionen = null)
        {
            var artikelListe = (artikelpositionen ?? Array.Empty<Artikelposition>()).ToList();
            PflichtfelderPruefen(kunde, pc, artikelListe);
            AnzahlUndRabattPruefen(anzahl, rabattProzent);
            RankingPruefen(kunde, finanzierung);
            KonditionenPruefen(finanzierung, jahreszins, laufzeitMonate);
            Anzahl = anzahl;
            RabattProzent = rabattProzent;
            Faellig = faellig;
            Kunde = kunde;
            PC = pc;
            Finanzierung = finanzierung;
            Jahreszins = finanzierung == Finanzierung.Finanzierung ? jahreszins : 0;
            LaufzeitMonate = finanzierung == Finanzierung.Finanzierung ? laufzeitMonate : 0;

            Datum = DateTime.Today;
            int laufendeNummer = Interlocked.Increment(ref _zaehler);
            Rechnungsnummer = $"RE-{Datum.Year}-{laufendeNummer:D4}";

            PcEinkaufsPreis = pc == null ? null : EinkaufsPreisSumme(pc);
            Artikelpositionen = artikelListe.Select(a => a.EinkaufsPreis.HasValue ? a : a.MitEinkaufsPreis(a.Komponente.EinkaufsPreis)).ToList().AsReadOnly();
            Positionen = PositionenBauen(pc, Artikelpositionen, Vorzeichen).AsReadOnly();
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
        /// <param name="stornoVon">Die Nummer der stornierten Rechnung oder null.</param>
        /// <param name="jahreszins">Der Jahreszins in Prozent (nur bei Finanzierung).</param>
        /// <param name="laufzeitMonate">Die Laufzeit in Monaten (nur bei Finanzierung).</param>
        /// <param name="artikelpositionen">Die Artikelpositionen oder null.</param>
        public Rechnung(Kunde kunde, PC? pc, Finanzierung finanzierung, string rechnungsnummer, DateTime datum, int anzahl = 1, decimal rabattProzent = 0, DateTime? faellig = null, string? stornoVon = null, decimal jahreszins = 0, int laufzeitMonate = 0, IEnumerable<Artikelposition>? artikelpositionen = null, decimal? pcEinkaufsPreis = null)
        {
            var artikelListe = (artikelpositionen ?? Array.Empty<Artikelposition>()).ToList();
            PflichtfelderPruefen(kunde, pc, artikelListe);
            AnzahlUndRabattPruefen(anzahl, rabattProzent);
            KonditionenPruefen(finanzierung, jahreszins, laufzeitMonate);
            if (pcEinkaufsPreis < 0)
                throw new ArgumentException("Der Einkaufspreis des PCs darf nicht negativ sein.", nameof(pcEinkaufsPreis));
            Anzahl = anzahl;
            RabattProzent = rabattProzent;
            Faellig = faellig;
            NummerPruefen(rechnungsnummer);
            Kunde = kunde;
            PC = pc;
            Finanzierung = finanzierung;
            Jahreszins = finanzierung == Finanzierung.Finanzierung ? jahreszins : 0;
            LaufzeitMonate = finanzierung == Finanzierung.Finanzierung ? laufzeitMonate : 0;
            Rechnungsnummer = rechnungsnummer;
            Datum = datum;
            StornoVon = string.IsNullOrWhiteSpace(stornoVon) ? null : stornoVon;

            PcEinkaufsPreis = pc == null ? null : pcEinkaufsPreis;
            Artikelpositionen = artikelListe.AsReadOnly();
            Positionen = PositionenBauen(pc, Artikelpositionen, Vorzeichen).AsReadOnly();
        }

        /// <summary>
        /// Erstellt zu einer Rechnung die Stornorechnung (negative Beträge, neue Nummer, Datum heute).
        /// </summary>
        /// <param name="original">Die zu stornierende Rechnung.</param>
        public static Rechnung StornoErstellen(Rechnung original)
        {
            if (original == null)
            {
                throw new ArgumentException("Originalrechnung ist Pflicht.");
            }

            if (original.IstStorno)
            {
                throw new ArgumentException("Eine Stornorechnung kann nicht storniert werden.");
            }

            DateTime heute = DateTime.Today;
            int laufendeNummer = Interlocked.Increment(ref _zaehler);
            string nummer = $"RE-{heute.Year}-{laufendeNummer:D4}";
            return new Rechnung(original.Kunde, original.PC, original.Finanzierung, nummer, heute,
                original.Anzahl, original.RabattProzent, null, original.Rechnungsnummer, original.Jahreszins, original.LaufzeitMonate, original.Artikelpositionen, original.PcEinkaufsPreis);
        }

        /// <summary>
        /// Sucht die Stornorechnung zu einer Rechnung (null, wenn nicht storniert).
        /// </summary>
        public static Rechnung? StornoSuchen(Rechnung original, IEnumerable<Rechnung> alle)
        {
            foreach (var rechnung in alle)
            {
                if (rechnung.StornoVon == original.Rechnungsnummer)
                {
                    return rechnung;
                }
            }
            return null;
        }

        /// <summary>
        /// Prüft, ob die Rechnung storniert werden darf (kein Storno und noch nicht storniert).
        /// </summary>
        public static bool KannStorniertWerden(Rechnung rechnung, IEnumerable<Rechnung> alle)
        {
            return !rechnung.IstStorno && StornoSuchen(rechnung, alle) == null;
        }

        /// <summary>
        /// Markiert die Rechnung als bezahlt.
        /// </summary>
        public void AlsBezahltMarkieren(DateTime datum)
        {
            if (BezahltAm != null)
            {
                throw new ArgumentException("Die Rechnung ist bereits bezahlt.");
            }

            if (IstStorno)
            {
                throw new ArgumentException("Eine Stornorechnung kann nicht als bezahlt markiert werden.");
            }

            if (datum.Date < Datum.Date)
            {
                throw new ArgumentException("Bezahldatum darf nicht vor dem Rechnungsdatum liegen.");
            }

            BezahltAm = datum.Date;
        }

        /// <summary>
        /// Stellt das Bezahldatum beim Laden ohne Prüfung wieder her (Stornorechnungen bleiben unbezahlt).
        /// </summary>
        internal void BezahltAmWiederherstellen(DateTime datum)
        {
            if (IstStorno)
            {
                return;
            }

            BezahltAm = datum.Date;
        }

        /// <summary>
        /// Prüft, ob die Rechnung offen ist.
        /// </summary>
        public bool IstOffen(IEnumerable<Rechnung> alle)
        {
            return BezahltAm == null && KannStorniertWerden(this, alle);
        }

        /// <summary>
        /// Prüft, ob die Rechnung überfällig ist.
        /// </summary>
        public bool IstUeberfaellig(DateTime heute)
        {
            return Faellig.HasValue && BezahltAm == null && Faellig.Value.Date < heute.Date;
        }

        /// <summary>
        /// Die höchste Mahnstufe aus App.Mahnungen (0 = keine Mahnung), abgeleitet und nicht gespeichert.
        /// </summary>
        public int AktuelleMahnstufe => Mahnwesen.AktuelleStufe(this);

        /// <summary>
        /// Berechnet die Summe der Einkaufspreise aller Komponenten eines PCs (ohne Montagepauschale).
        /// </summary>
        /// <param name="pc">Der PC, dessen Komponenten geprüft werden.</param>
        /// <returns>Die Summe der Einkaufspreise.</returns>
        internal static decimal EinkaufsPreisSumme(PC pc)
        {
            return pc.Case.EinkaufsPreis
                 + pc.Cpu.EinkaufsPreis
                 + pc.Mainboard.EinkaufsPreis
                 + pc.Ram.EinkaufsPreis
                 + pc.Ssd.EinkaufsPreis
                 + pc.Netzteil.EinkaufsPreis;
        }

        private static void PflichtfelderPruefen(Kunde kunde, PC? pc, IReadOnlyList<Artikelposition> artikelpositionen)
        {
            if (kunde == null)
            {
                throw new ArgumentException("Kunde ist Pflicht.");
            }

            if (pc == null && artikelpositionen.Count == 0)
            {
                throw new ArgumentException("Eine Rechnung braucht einen PC oder mindestens eine Artikelposition.");
            }

            if (pc != null && artikelpositionen.Count > 0)
            {
                throw new ArgumentException("Eine Rechnung darf nicht gleichzeitig PC und Artikelpositionen enthalten.");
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

        /// <summary>
        /// Prüft bei neuen Rechnungen, dass Kunden mit Ranking LOW nur bar zahlen.
        /// </summary>
        private static void RankingPruefen(Kunde kunde, Finanzierung finanzierung)
        {
            if (finanzierung == Finanzierung.Finanzierung && kunde.Ranking == Ranking.LOW)
            {
                throw new ArgumentException("Kunden mit Ranking LOW dürfen nur bar zahlen.");
            }
        }

        /// <summary>
        /// Prüft die Bedingungen für die Finanzierung.
        /// </summary>
        private static void KonditionenPruefen(Finanzierung finanzierung, decimal jahreszins, int laufzeitMonate)
        {
            // Wenn Barkauf, keine Prüfung nötig
            if (finanzierung == Finanzierung.Barkauf)
            {
                return;
            }

            // Prüfung für Laufzeit
            if (laufzeitMonate < 1 || laufzeitMonate > 120)
            {
                throw new ArgumentException("Laufzeit muss zwischen 1 und 120 Monaten liegen.");
            }

            // Prüfung für Jahreszins
            if (jahreszins < 0 || jahreszins > 100)
            {
                throw new ArgumentException("Jahreszins muss zwischen 0 und 100 Prozent liegen.");
            }
        }

        /// <summary>
        /// Erstellt eine neue Rechnung.
        /// </summary>
        /// <param name="kunde">Der Kunde.</param>
        /// <param name="pc">Der PC.</param>
        /// <param name="finanzierung">Die Finanzierungsart.</param>
        /// <param name="firma">Die Firma.</param>
        /// <param name="anzahl">Die Anzahl der Geräte.</param>
        /// <param name="laufzeitMonate">Die Laufzeit in Monaten (optional).</param>
        /// <param name="faellig">Das Fälligkeitsdatum (optional).</param>
        /// <returns>Eine neue Rechnung.</returns>
        /// <exception cref="ArgumentException">Wird geworfen, wenn Firma oder Kunde null sind oder ungültige Werte übergeben werden.</exception>
        public static Rechnung Neu(Kunde kunde, PC? pc, Finanzierung finanzierung, Firma firma, int anzahl = 1, int? laufzeitMonate = null, DateTime? faellig = null, IEnumerable<Artikelposition>? artikelpositionen = null)
        {
            if (firma == null)
            {
                throw new ArgumentException("Firma ist Pflicht.");
            }

            if (kunde == null)
            {
                throw new ArgumentException("Kunde ist Pflicht.");
            }

            decimal rabatt;
            decimal jahreszins;
            int laufzeit;

            if (finanzierung == Finanzierung.Barkauf)
            {
                rabatt = firma.RabattFuer(kunde.Ranking);
                jahreszins = 0;
                laufzeit = 0;
            }
            else
            {
                rabatt = 0;
                jahreszins = firma.Jahreszins;
                laufzeit = laufzeitMonate ?? firma.LaufzeitMonate;
            }

            RankingPruefen(kunde, finanzierung);
            KonditionenPruefen(finanzierung, jahreszins, laufzeit);

            return new Rechnung(kunde, pc, finanzierung, anzahl, rabatt, faellig, jahreszins, laufzeit, artikelpositionen);
        }

        private static void NummerPruefen(string rechnungsnummer)
        {
            if (string.IsNullOrWhiteSpace(rechnungsnummer))
            {
                throw new ArgumentException("Rechnungsnummer ist Pflicht.");
            }
        }

        private static List<Rechnungsposition> PositionenBauen(PC? pc, IReadOnlyList<Artikelposition> artikelpositionen, int vorzeichen)
        {
            var positionenListe = new List<Rechnungsposition>();

            if (pc == null)
            {
                foreach (var artikelposition in artikelpositionen)
                {
                    positionenListe.Add(new Rechnungsposition(
                        $"{artikelposition.Menge} x {artikelposition.Komponente.Hersteller} {artikelposition.Komponente.Modell}",
                        artikelposition.Summe * vorzeichen,
                        vorzeichen < 0));
                }
            }
            else
            {
                positionenListe.Add(TeilPosition("Gehäuse", pc.Case.Hersteller, pc.Case.Modell, pc.Case.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(TeilPosition("CPU", pc.Cpu.Hersteller, pc.Cpu.Modell, pc.Cpu.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(TeilPosition("Mainboard", pc.Mainboard.Hersteller, pc.Mainboard.Modell, pc.Mainboard.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(TeilPosition("RAM", pc.Ram.Hersteller, pc.Ram.Modell, pc.Ram.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(TeilPosition("SSD", pc.Ssd.Hersteller, pc.Ssd.Modell, pc.Ssd.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(TeilPosition("Netzteil", pc.Netzteil.Hersteller, pc.Netzteil.Modell, pc.Netzteil.VerkaufsPreis * vorzeichen, vorzeichen));
                positionenListe.Add(new Rechnungsposition("Montagepauschale", pc.Montagepauschale * vorzeichen, vorzeichen < 0));
            }

            return positionenListe;
        }

        private static Rechnungsposition TeilPosition(string art, string hersteller, string modell, decimal preis, int vorzeichen)
        {
            return new Rechnungsposition($"{art}: {hersteller} {modell}", preis, vorzeichen < 0);
        }

        /// <summary>
        /// Gibt die Zwischensumme (Gesamtpreis mal Anzahl) zurück.
        /// </summary>
        public decimal Zwischensumme
        {
            get
            {
                if (PC != null)
                {
                    return PC.Gesamtpreis * Anzahl * Vorzeichen;
                }
                else
                {
                    decimal sum = 0;
                    foreach (var artikelposition in Artikelpositionen)
                    {
                        sum += artikelposition.Summe;
                    }
                    return sum * Vorzeichen;
                }
            }
        }

        /// <summary>
        /// Gibt den Rabattbetrag zurück.
        /// </summary>
        public decimal Rabattbetrag => Math.Round(Zwischensumme * RabattProzent / 100m, 2);

        /// <summary>
        /// Gibt den Rabatt-Text mit explizitem Vorzeichen zurück (bei Storno +, sonst -).
        /// </summary>
        public string RabattText
        {
            get
            {
                string zeichen = IstStorno ? "+" : "-";
                return $"Rabatt {RabattProzent:0.##} %: {zeichen}{Math.Abs(Rabattbetrag):0.00} €";
            }
        }

        /// <summary>
        /// Gibt die Bruttosumme zurück.
        /// </summary>
        public decimal Bruttosumme => Zwischensumme - Rabattbetrag;

        /// <summary>
        /// Gibt an, ob die Rechnung per Finanzierung (Raten) bezahlt wird.
        /// </summary>
        public bool IstFinanzierung => Finanzierung == PCVerwaltung.Classes.Finanzierung.Finanzierung;

        /// <summary>
        /// Gibt die monatliche Rate zurück (0 bei Barkauf oder Bruttosumme == 0).
        /// </summary>
        public decimal MonatlicheRate
        {
            get
            {
                if (!IstFinanzierung || Bruttosumme == 0) return 0m;
                return Vorzeichen * Ratenrechner.MonatlicheRate(Math.Abs(Bruttosumme), Jahreszins, LaufzeitMonate);
            }
        }

        /// <summary>
        /// Gibt den Endpreis inklusive Zinsen zurück (bei Barkauf die Bruttosumme oder 0 bei Bruttosumme == 0).
        /// </summary>
        public decimal Endpreis
        {
            get
            {
                if (!IstFinanzierung) return Bruttosumme;
                if (Bruttosumme == 0) return 0m;
                return Vorzeichen * Ratenrechner.Endpreis(Math.Abs(Bruttosumme), Jahreszins, LaufzeitMonate);
            }
        }

        /// <summary>
        /// Gibt den Zinsanteil des Endpreises zurück.
        /// </summary>
        public decimal Zinsanteil => Endpreis - Bruttosumme;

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

        /// <summary>Gibt den aktuellen Stand des Nummernzählers zurück.</summary>
        internal static int ZaehlerStand() => Volatile.Read(ref _zaehler);

        /// <summary>Setzt den Nummernzähler auf einen früheren Stand zurück (z. B. nach dem Erzeugen von Demo-Daten).</summary>
        internal static void ZaehlerWiederherstellen(int stand) => Volatile.Write(ref _zaehler, stand);
    }
}
