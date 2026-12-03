using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Enthält die berechneten Werte für die Dashboard-Kacheln.
    /// </summary>
    /// <param name="OffeneRechnungenAnzahl">Die Anzahl der offenen Rechnungen.</param>
    /// <param name="OffeneRechnungenSumme">Die Summe der offenen Rechnungen.</param>
    /// <param name="UmsatzDiesenMonat">Der Brutto-Umsatz des aktuellen Monats.</param>
    /// <param name="TeileUnterMindestbestand">Die Anzahl der Teile unter Mindestbestand.</param>
    /// <param name="OffeneBestellungenAnzahl">Die Anzahl der offenen Bestellungen.</param>
    /// <param name="OffeneBestellungenSumme">Die Summe der offenen Bestellungen.</param>
    public sealed record Kachelwerte(
        int OffeneRechnungenAnzahl,
        decimal OffeneRechnungenSumme,
        decimal UmsatzDiesenMonat,
        int TeileUnterMindestbestand,
        int OffeneBestellungenAnzahl,
        decimal OffeneBestellungenSumme);

    /// <summary>
    /// Statische Hilfsklasse für die Berechnung der Kachelwerte.
    /// </summary>
    public static class KachelwerteBerechnung
    {
        /// <summary>
        /// Berechnet die Werte für die Dashboard-Kacheln basierend auf den übergebenen Daten.
        /// </summary>
        /// <param name="rechnungen">Die Liste der Rechnungen.</param>
        /// <param name="bestellungen">Die Liste der Bestellungen.</param>
        /// <param name="teile">Die Liste der Komponenten.</param>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <returns>Ein Objekt mit den berechneten Werten.</returns>
        /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn eines der Argumente null ist.</exception>
        public static Kachelwerte Berechnen(
            IReadOnlyCollection<Rechnung> rechnungen,
            IEnumerable<Bestellung> bestellungen,
            IEnumerable<Komponente> teile,
            DateTime heute)
        {
            if (rechnungen == null) throw new ArgumentNullException(nameof(rechnungen));
            if (bestellungen == null) throw new ArgumentNullException(nameof(bestellungen));
            if (teile == null) throw new ArgumentNullException(nameof(teile));

            // Offene Rechnungen: Anzahl und Summe
            var offeneRechnungen = rechnungen.Where(r => r.IstOffen(rechnungen)).ToList();
            var offeneRechnungenAnzahl = offeneRechnungen.Count();
            var offeneRechnungenSumme = offeneRechnungen.Sum(r => r.Endpreis);

            // Umsatz diesen Monat
            var umsatzMonat = Umsatzauswertung.NachMonatGruppieren(rechnungen)
                .FirstOrDefault(m => m.Jahr == heute.Year && m.Monat == heute.Month)?.SummeBrutto ?? 0;

            // Teile unter Mindestbestand
            var teileUnterMindestbestand = teile.Count(t => t.UnterMindestbestand);

            // Offene Bestellungen (Status == Bestellstatus.Bestellt)
            var bestellungenBestellt = bestellungen.Where(b => b.Status == Bestellstatus.Bestellt).ToList();
            var offeneBestellungenAnzahl = bestellungenBestellt.Count();
            var offeneBestellungenSumme = bestellungenBestellt.Sum(b => b.Gesamtbetrag);

            return new Kachelwerte(
                offeneRechnungenAnzahl,
                offeneRechnungenSumme,
                umsatzMonat,
                teileUnterMindestbestand,
                offeneBestellungenAnzahl,
                offeneBestellungenSumme);
        }
    }
}
