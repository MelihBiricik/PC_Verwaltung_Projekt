using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Eine Mahnung für eine Rechnung.
    /// </summary>
    public class Mahnung
    {
        /// <summary>
        /// Die zugehörige Rechnung.
        /// </summary>
        public Rechnung Rechnung { get; }

        /// <summary>
        /// Die Mahnstufe (1 bis 3).
        /// </summary>
        public int Stufe { get; }

        /// <summary>
        /// Das Datum der Mahnung.
        /// </summary>
        public DateTime Datum { get; }

        /// <summary>
        /// Die Mahngebühr.
        /// </summary>
        public decimal Gebuehr { get; }

        /// <summary>
        /// Die Verzugszinsen.
        /// </summary>
        public decimal Verzugszinsen { get; }

        /// <summary>
        /// Der offene Betrag.
        /// </summary>
        public decimal OffenerBetrag { get; }

        /// <summary>
        /// Der Gesamtbetrag (Offener Betrag + Gebühr + Verzugszinsen).
        /// </summary>
        public decimal Gesamtbetrag => OffenerBetrag + Gebuehr + Verzugszinsen;

        /// <summary>
        /// Pfad zur PDF-Datei der Mahnung.
        /// </summary>
        public string? PdfDatei { get; set; }

        /// <summary>
        /// Erstellt eine neue Mahnung.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <param name="stufe">Die Mahnstufe.</param>
        /// <param name="datum">Das Datum.</param>
        /// <param name="gebuehr">Die Mahngebühr.</param>
        /// <param name="verzugszinsen">Die Verzugszinsen.</param>
        /// <param name="offenerBetrag">Der offene Betrag.</param>
        /// <param name="pdfDatei">Optional der Pfad zur PDF-Datei.</param>
        public Mahnung(Rechnung rechnung, int stufe, DateTime datum, decimal gebuehr, decimal verzugszinsen, decimal offenerBetrag, string? pdfDatei = null)
        {
            if (rechnung == null)
            {
                throw new ArgumentException("Rechnung ist Pflicht.");
            }

            if (stufe < 1 || stufe > 3)
            {
                throw new ArgumentException("Die Mahnstufe muss zwischen 1 und 3 liegen.");
            }

            if (gebuehr < 0 || verzugszinsen < 0 || offenerBetrag < 0)
            {
                throw new ArgumentException("Beträge dürfen nicht negativ sein.");
            }

            Rechnung = rechnung;
            Stufe = stufe;
            Datum = datum.Date;
            Gebuehr = gebuehr;
            Verzugszinsen = verzugszinsen;
            OffenerBetrag = offenerBetrag;
            PdfDatei = pdfDatei;
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der Mahnung zurück.
        /// </summary>
        /// <returns>Die Zeichenfolgendarstellung.</returns>
        public override string ToString()
        {
            return $"{Rechnung.Rechnungsnummer} – Mahnstufe {Stufe} – {Gesamtbetrag:0.00} €";
        }
    }
}
