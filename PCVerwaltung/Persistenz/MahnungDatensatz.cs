using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>Datensatz zum Speichern einer Mahnung als JSON; verweist über die Rechnungsnummer auf die Rechnung.</summary>
    public sealed record MahnungDatensatz(string RechnungsNummer, int Stufe, DateTime Datum, decimal Gebuehr, decimal Verzugszinsen, decimal OffenerBetrag, string? PdfDatei)
    {
        /// <summary>Erstellt einen Datensatz aus einem Mahnung-Objekt.</summary>
        public static MahnungDatensatz AusModell(Mahnung m)
        {
            return new MahnungDatensatz(
                m.Rechnung.Rechnungsnummer,
                m.Stufe,
                m.Datum,
                m.Gebuehr,
                m.Verzugszinsen,
                m.OffenerBetrag,
                m.PdfDatei
            );
        }

        /// <summary>Erstellt ein Mahnung-Objekt aus diesem Datensatz.</summary>
        public Mahnung ZuModell(IEnumerable<Rechnung> rechnungen)
        {
            var rechnung = rechnungen.FirstOrDefault(r => r.Rechnungsnummer == RechnungsNummer);
            if (rechnung == null)
            {
                throw new ArgumentException("Die Rechnung zur Mahnung wurde nicht gefunden.");
            }

            return new Mahnung(
                rechnung,
                Stufe,
                Datum,
                Gebuehr,
                Verzugszinsen,
                OffenerBetrag,
                PdfDatei
            );
        }
    }
}
