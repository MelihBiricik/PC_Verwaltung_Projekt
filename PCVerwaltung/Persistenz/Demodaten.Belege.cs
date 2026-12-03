using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Demodaten
    {
        /// <summary>
        /// Füllt die Demo-Daten mit Anfangsbeständen und Belegen.
        /// </summary>
        private static void BelegeFuellen(DemoBestand b)
        {
            // Aufruf in der angegebenen Reihenfolge
            AnfangsbestaendeBuchen(b);
            BestellungenErzeugen(b);
            RechnungenErzeugen(b); // definiert an anderer Stelle

            // Sortieren der Lagerbewegungen nach Datum
            var sortiert = b.Lagerbewegungen.OrderBy(x => x.Datum).ToList();
            b.Lagerbewegungen.Clear();
            b.Lagerbewegungen.AddRange(sortiert);
        }

        /// <summary>
        /// Bucht eine Änderung am Bestand.
        /// </summary>
        private static void Buchen(DemoBestand b, Komponente teil, int menge, Lagergrund grund, DateTime datum, string? referenz)
        {
            if (menge > 0)
            {
                teil.Zubuchen(menge);
            }
            else
            {
                teil.Entnehmen(-menge);
            }

            b.Lagerbewegungen.Add(new Lagerbewegung(datum, teil.Id, teil.ToString() ?? "", menge, grund, referenz));
        }

        /// <summary>
        /// Bucht die Anfangsbestände für alle Komponenten.
        /// </summary>
        private static void AnfangsbestaendeBuchen(DemoBestand b)
        {
            DateTime datum = DateTime.Today.AddDays(-90);

            // Alle Komponenten in einer flachen Liste zusammenfassen
            var alle = b.Cases.Cast<Komponente>()
                              .Concat(b.CPUs)
                              .Concat(b.Mainboards)
                              .Concat(b.Rams)
                              .Concat(b.SSDs)
                              .Concat(b.Netzteile);

            foreach (var teil in alle)
            {
                // Standardmenge ist 12, außer bei den Ausnahmen
                int menge = 12;
                if (ReferenceEquals(teil, b.Rams[4]))
                {
                    menge = 4;
                }
                else if (ReferenceEquals(teil, b.Cases[2]))
                {
                    menge = 3;
                }
                else if (ReferenceEquals(teil, b.CPUs[2]))
                {
                    menge = 5;
                }

                Buchen(b, teil, menge, Lagergrund.Anfangsbestand, datum, null);
            }
        }

        /// <summary>
        /// Erzeugt Demo-Bestellungen.
        /// </summary>
        private static void BestellungenErzeugen(DemoBestand b)
        {
            DateTime heute = DateTime.Today;

            // Bestellung 1: B-0001
            var positionen1 = new List<Bestellposition>
            {
                new Bestellposition(b.Rams[0], 10, 38.00m),
                new Bestellposition(b.SSDs[2], 6, 54.00m)
            };

            Bestellung bestellung1 = new Bestellung(
                "B-0001",
                heute.AddDays(-40),
                b.Lieferanten[0],
                positionen1,
                Bestellstatus.Geliefert,
                heute.AddDays(-35)
            );

            b.Bestellungen.Add(bestellung1);

            // Wareneingang buchen
            foreach (var position in positionen1)
            {
                Buchen(b, position.Komponente, position.Menge, Lagergrund.Wareneingang, heute.AddDays(-35), "B-0001");
            }

            // Bestellung 2: B-0002
            var positionen2 = new List<Bestellposition>
            {
                new Bestellposition(b.Cases[2], 5, 140.00m),
                new Bestellposition(b.Rams[4], 4, 195.00m)
            };

            Bestellung bestellung2 = new Bestellung(
                "B-0002",
                heute.AddDays(-3),
                b.Lieferanten[1],
                positionen2,
                Bestellstatus.Bestellt,
                null
            );

            b.Bestellungen.Add(bestellung2);

            // Bestellung 3: B-0003
            var positionen3 = new List<Bestellposition>
            {
                new Bestellposition(b.Netzteile[3], 10, 60.00m)
            };

            Bestellung bestellung3 = new Bestellung(
                "B-0003",
                heute.AddDays(-20),
                b.Lieferanten[2],
                positionen3,
                Bestellstatus.Storniert,
                null
            );

            b.Bestellungen.Add(bestellung3);
        }
    }
}
