using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Demodaten
    {
        /// <summary>
        /// Erstellt Demo-Rechnungen und bucht diese.
        /// </summary>
        private static void RechnungenErzeugen(DemoBestand b)
        {
            DateTime heute = DateTime.Today;

            // R1: Kunde 0, PC 0, Barkauf, Nr 1, bezahlt
            Rechnung r1 = new Rechnung(
                kunde: b.Kunden[0],
                pc: b.PCs[0],
                finanzierung: Finanzierung.Barkauf,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-45), 1),
                datum: heute.AddDays(-45),
                rabattProzent: 14m,
                faellig: heute.AddDays(-31)
            );
            r1.AlsBezahltMarkieren(heute.AddDays(-40));
            b.Rechnungen.Add(r1);
            RechnungBuchen(b, r1);

            // R2: Kunde 1, PC 1, Finanzierung, Nr 2, unbezahlt
            Rechnung r2 = new Rechnung(
                kunde: b.Kunden[1],
                pc: b.PCs[1],
                finanzierung: Finanzierung.Finanzierung,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-30), 2),
                datum: heute.AddDays(-30),
                faellig: heute.AddDays(-16),
                jahreszins: 5.9m,
                laufzeitMonate: 24
            );
            b.Rechnungen.Add(r2);
            RechnungBuchen(b, r2);

            // R3: Teilerechnung, Kunde 3, PC null, unbezahlt
            var artikelPos3 = new List<Artikelposition>
            {
                new Artikelposition(b.Rams[0], 2, b.Rams[0].VerkaufsPreis),
                new Artikelposition(b.SSDs[2], 1, b.SSDs[2].VerkaufsPreis)
            };
            Rechnung r3 = new Rechnung(
                kunde: b.Kunden[3],
                pc: null,
                finanzierung: Finanzierung.Barkauf,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-10), 3),
                datum: heute.AddDays(-10),
                rabattProzent: 5m,
                faellig: heute.AddDays(4),
                artikelpositionen: artikelPos3
            );
            b.Rechnungen.Add(r3);
            RechnungBuchen(b, r3);

            // R4: Kunde 0, PC 2, Barkauf, Nr 4, unbezahlt
            Rechnung r4 = new Rechnung(
                kunde: b.Kunden[0],
                pc: b.PCs[2],
                finanzierung: Finanzierung.Barkauf,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-25), 4),
                datum: heute.AddDays(-25),
                rabattProzent: 14m,
                faellig: heute.AddDays(-11)
            );
            b.Rechnungen.Add(r4);
            RechnungBuchen(b, r4);

            // R5: Storno von R4, Kunde 0, PC 2, Barkauf, Nr 5, unbezahlt
            Rechnung r5 = new Rechnung(
                kunde: b.Kunden[0],
                pc: b.PCs[2],
                finanzierung: Finanzierung.Barkauf,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-20), 5),
                datum: heute.AddDays(-20),
                faellig: null,
                stornoVon: r4.Rechnungsnummer,
                rabattProzent: 14m
            );
            b.Rechnungen.Add(r5);
            RechnungBuchen(b, r5);

            // R6: Teilerechnung, Kunde 1, PC null, Nr 6, bezahlt
            var artikelPos6 = new List<Artikelposition>
            {
                new Artikelposition(b.CPUs[2], 1, b.CPUs[2].VerkaufsPreis),
                new Artikelposition(b.Netzteile[3], 2, b.Netzteile[3].VerkaufsPreis)
            };
            Rechnung r6 = new Rechnung(
                kunde: b.Kunden[1],
                pc: null,
                finanzierung: Finanzierung.Barkauf,
                rechnungsnummer: Rechnungsnummer(heute.AddDays(-8), 6),
                datum: heute.AddDays(-8),
                rabattProzent: 5m,
                faellig: heute.AddDays(6),
                artikelpositionen: artikelPos6
            );
            r6.AlsBezahltMarkieren(heute.AddDays(-5));
            b.Rechnungen.Add(r6);
            RechnungBuchen(b, r6);
        }

        /// <summary>
        /// Bucht die Komponenten einer Rechnung in das Lager.
        /// </summary>
        private static void RechnungBuchen(DemoBestand b, Rechnung rechnung)
        {
            int vorzeichen = rechnung.IstStorno ? 1 : -1;
            Lagergrund grund = rechnung.IstStorno ? Lagergrund.Storno : Lagergrund.Rechnung;

            if (rechnung.PC != null)
            {
                Buchen(b, rechnung.PC.Case, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                Buchen(b, rechnung.PC.Cpu, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                Buchen(b, rechnung.PC.Mainboard, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                Buchen(b, rechnung.PC.Ram, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                Buchen(b, rechnung.PC.Ssd, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                Buchen(b, rechnung.PC.Netzteil, vorzeichen * rechnung.Anzahl, grund, rechnung.Datum, rechnung.Rechnungsnummer);
            }
            else
            {
                foreach (var position in rechnung.Artikelpositionen)
                {
                    Buchen(b, position.Komponente, vorzeichen * position.Menge, grund, rechnung.Datum, rechnung.Rechnungsnummer);
                }
            }
        }

        private static string Rechnungsnummer(DateTime datum, int laufendeNummer) => $"RE-{datum.Year}-{laufendeNummer:D4}";
    }
}
