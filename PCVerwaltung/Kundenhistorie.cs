using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Darstellt eine Rechnung zusammen mit ihrem Status für die Kundenhistorie.
    /// </summary>
    public record HistorienRechnung(Rechnung Rechnung, string Status)
    {
        /// <summary>
        /// Die Rechnungsnummer als String.
        /// </summary>
        public string Rechnungsnummer => Rechnung.Rechnungsnummer;

        /// <summary>
        /// Das Rechnungsdatum als Text im Format dd.MM.yyyy.
        /// </summary>
        public string DatumText => Rechnung.Datum.ToString("dd.MM.yyyy");

        /// <summary>
        /// Der Endpreis der Rechnung.
        /// </summary>
        public decimal Betrag => Rechnung.Endpreis;

        /// <summary>
        /// Der Endpreis als Text im Format 0.00 €.
        /// </summary>
        public string BetragText => $"{Betrag:0.00} €";
    }

    /// <summary>
    /// Bietet statische Methoden zur Verwaltung der Kundenhistorie.
    /// </summary>
    public static class Kundenhistorie
    {
        /// <summary>
        /// Gibt alle Rechnungen eines Kunden zurück, sortiert nach Datum und Rechnungsnummer absteigend.
        /// </summary>
        /// <param name="kunde">Der Kunde, dessen Rechnungen zurückgegeben werden sollen.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <returns>Eine Liste der Rechnungen des Kunden, sortiert neueste zuerst.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null sind.</exception>
        public static List<Rechnung> RechnungenVon(Kunde kunde, IEnumerable<Rechnung> alle)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));

            return alle
                .Where(r => r.Kunde != null && r.Kunde.Id == kunde.Id)
                .OrderByDescending(r => r.Datum)
                .ThenByDescending(r => r.Rechnungsnummer)
                .ToList();
        }

        /// <summary>
        /// Ermittelt den Status einer Rechnung.
        /// </summary>
        /// <param name="r">Die zu prüfende Rechnung.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <returns>Der Status der Rechnung.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn alle null ist.</exception>
        public static string Status(Rechnung r, IEnumerable<Rechnung> alle, DateTime heute)
        {
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));

            if (r.IstStorno)
                return "Storno";
            else if (!Rechnung.KannStorniertWerden(r, alle))
                return "Storniert";
            else if (r.BezahltAm != null)
                return "Bezahlt";
            else if (r.IstUeberfaellig(heute))
                return "Überfällig";
            else
                return "Offen";
        }

        /// <summary>
        /// Erstellt eine Liste von HistorienRechnungen für einen Kunden.
        /// </summary>
        /// <param name="kunde">Der Kunde, für den die Historie erstellt werden soll.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <returns>Eine Liste von HistorienRechnungen.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null sind.</exception>
        public static List<HistorienRechnung> Zeilen(Kunde kunde, IEnumerable<Rechnung> alle, DateTime heute)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));

            return RechnungenVon(kunde, alle)
                .Select(r => new HistorienRechnung(r, Status(r, alle, heute)))
                .ToList();
        }

        /// <summary>
        /// Berechnet den Gesamtumsatz eines Kunden (Bruttosumme aller Rechnungen, wobei Stornos negativ wirken).
        /// </summary>
        /// <param name="kunde">Der Kunde, für den der Umsatz berechnet werden soll.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <returns>Der Gesamtumsatz des Kunden.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null sind.</exception>
        public static decimal Gesamtumsatz(Kunde kunde, IEnumerable<Rechnung> alle)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));

            return alle
                .Where(r => r.Kunde != null && r.Kunde.Id == kunde.Id)
                .Sum(r => r.Bruttosumme);
        }

        /// <summary>
        /// Berechnet den offenen Betrag eines Kunden (Summe der Endpreise der offenen Rechnungen).
        /// </summary>
        /// <param name="kunde">Der Kunde, für den der offene Betrag berechnet werden soll.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <returns>Der offene Betrag des Kunden.</returns>
        /// <remarks>Summiert bewusst den Endpreis (inkl. Finanzierungszinsen), also das, was der Kunde noch zahlen muss;
        /// der Gesamtumsatz nutzt dagegen die Bruttosumme wie die Umsatzauswertung.</remarks>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null sind.</exception>
        public static decimal OffenerBetrag(Kunde kunde, IEnumerable<Rechnung> alle)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));

            return alle
                .Where(r => r.Kunde != null && r.Kunde.Id == kunde.Id && r.IstOffen(alle))
                .Sum(r => r.Endpreis);
        }

        /// <summary>
        /// Gibt eine Liste der von einem Kunden gekauften PCs zurück (distinct, nicht storniert).
        /// </summary>
        /// <param name="kunde">Der Kunde, für den die PCs ermittelt werden sollen.</param>
        /// <param name="alle">Alle verfügbaren Rechnungen.</param>
        /// <returns>Eine Liste der gekauften PCs.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null sind.</exception>
        public static List<PC> GekauftePcs(Kunde kunde, IEnumerable<Rechnung> alle)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (alle == null)
                throw new ArgumentNullException(nameof(alle));
            return alle
                .Where(r => r.Kunde != null && r.Kunde.Id == kunde.Id && !r.IstStorno && r.PC != null && Rechnung.KannStorniertWerden(r, alle))
                .Select(r => r.PC)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Gibt alle Angebote eines bestimmten Kunden zurück.
        /// </summary>
        /// <param name="kunde">Der Kunde, dessen Angebote zurückgegeben werden sollen.</param>
        /// <param name="alle">Alle Angebote.</param>
        /// <returns>Liste der Angebote des Kunden, sortiert nach Datum und Angebotsnummer absteigend.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null ist.</exception>
        public static List<Angebot> AngeboteVon(Kunde kunde, IEnumerable<Angebot> alle)
        {
            if (kunde == null) throw new ArgumentNullException(nameof(kunde));
            if (alle == null) throw new ArgumentNullException(nameof(alle));

            return alle
                .Where(a => a.Kunde != null && a.Kunde.Id == kunde.Id)
                .OrderByDescending(a => a.Datum)
                .ThenByDescending(a => a.Angebotsnummer)
                .ToList();
        }

        /// <summary>
        /// Gibt alle Mahnungen eines bestimmten Kunden zurück.
        /// </summary>
        /// <param name="kunde">Der Kunde, dessen Mahnungen zurückgegeben werden sollen.</param>
        /// <param name="alle">Alle Mahnungen.</param>
        /// <returns>Liste der Mahnungen des Kunden, sortiert nach Datum und Stufe absteigend.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn kunde oder alle null ist.</exception>
        public static List<Mahnung> MahnungenAn(Kunde kunde, IEnumerable<Mahnung> alle)
        {
            if (kunde == null) throw new ArgumentNullException(nameof(kunde));
            if (alle == null) throw new ArgumentNullException(nameof(alle));

            return alle
                .Where(m => m.Rechnung != null && m.Rechnung.Kunde != null && m.Rechnung.Kunde.Id == kunde.Id)
                .OrderByDescending(m => m.Datum)
                .ThenByDescending(m => m.Stufe)
                .ToList();
        }
    }
}
