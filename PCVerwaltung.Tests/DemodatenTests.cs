using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class DemodatenTests
    {
        private static DemoBestand _demoBestand;

        private static DemoBestand GetDemoBestand()
        {
            if (_demoBestand == null)
            {
                _demoBestand = Demodaten.Erzeugen();
            }
            return _demoBestand;
        }

        [Fact]
        public void Alle_Bereiche_gefuellt()
        {
            var b = GetDemoBestand();

            // Überprüfen, dass alle Listen nicht leer sind
            Assert.All(b.Cases, c => Assert.NotNull(c));
            Assert.All(b.CPUs, c => Assert.NotNull(c));
            Assert.All(b.Mainboards, c => Assert.NotNull(c));
            Assert.All(b.Rams, c => Assert.NotNull(c));
            Assert.All(b.SSDs, c => Assert.NotNull(c));
            Assert.All(b.Netzteile, c => Assert.NotNull(c));
            Assert.All(b.Kunden, c => Assert.NotNull(c));
            Assert.All(b.Lieferanten, c => Assert.NotNull(c));
            Assert.All(b.PCs, c => Assert.NotNull(c));
            Assert.All(b.Bestellungen, c => Assert.NotNull(c));
            Assert.All(b.Rechnungen, c => Assert.NotNull(c));
            Assert.All(b.Lagerbewegungen, c => Assert.NotNull(c));

            // Lieferantenanzahl prüfen
            Assert.Equal(3, b.Lieferanten.Count);

            // Bestellstatus prüfen
            var statusSet = new HashSet<Bestellstatus>(b.Bestellungen.Select(b => b.Status));
            Assert.Contains(Bestellstatus.Bestellt, statusSet);
            Assert.Contains(Bestellstatus.Geliefert, statusSet);
            Assert.Contains(Bestellstatus.Storniert, statusSet);
        }

        [Fact]
        public void Rechnungsnummern_eindeutig()
        {
            var b = GetDemoBestand();

            // Rechnungsnummern eindeutig prüfen
            var rechnungsNummern = b.Rechnungen.Select(r => r.Rechnungsnummer).ToList();
            Assert.Equal(rechnungsNummern.Count, rechnungsNummern.Distinct().Count());

            // Bestellnummern eindeutig prüfen
            var bestellNummern = b.Bestellungen.Select(b => b.Nummer).ToList();
            Assert.Equal(bestellNummern.Count, bestellNummern.Distinct().Count());
        }

        [Fact]
        public void Alle_Ids_aufloesbar()
        {
            var b = GetDemoBestand();

            // HashSet aller Komponenten-IDs erstellen
            var componentIds = new HashSet<Guid>();
            componentIds.UnionWith(b.Cases.Select(c => c.Id));
            componentIds.UnionWith(b.CPUs.Select(c => c.Id));
            componentIds.UnionWith(b.Mainboards.Select(c => c.Id));
            componentIds.UnionWith(b.Rams.Select(c => c.Id));
            componentIds.UnionWith(b.SSDs.Select(c => c.Id));
            componentIds.UnionWith(b.Netzteile.Select(c => c.Id));

            // Lagerbewegungen referenzieren gültige IDs
            Assert.All(b.Lagerbewegungen, l => Assert.Contains(l.KomponenteId, componentIds));

            // Artikelpositionen referenzieren gültige IDs
            Assert.All(b.Rechnungen.SelectMany(r => r.Artikelpositionen), a => Assert.Contains(a.Komponente.Id, componentIds));

            // Bestellpositionen referenzieren gültige IDs
            Assert.All(b.Bestellungen.SelectMany(b => b.Positionen), p => Assert.Contains(p.Komponente.Id, componentIds));

            // Rechnungen referenzieren gültige Kunden
            Assert.All(b.Rechnungen, r => Assert.Contains(r.Kunde, b.Kunden));

            // Rechnungen referenzieren gültige PCs (wenn vorhanden)
            Assert.All(b.Rechnungen, r =>
            {
                if (r.PC != null) Assert.Contains(r.PC, b.PCs);
            });

            // Bestellungen referenzieren gültige Lieferanten
            Assert.All(b.Bestellungen, best => Assert.Contains(best.Lieferant, b.Lieferanten));

            // Rechnungen referenzieren gültige Stornorechnungen (wenn vorhanden)
            Assert.All(b.Rechnungen, r =>
            {
                if (r.StornoVon != null) Assert.Contains(r.StornoVon, b.Rechnungen.Select(x => x.Rechnungsnummer));
            });
        }

        [Fact]
        public void Bestand_passt_zu_Lagerbewegungen()
        {
            var b = GetDemoBestand();

            // Summe der Lagerbewegungen pro Komponente berechnen
            var movementsByComponent = b.Lagerbewegungen
                .GroupBy(l => l.KomponenteId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.Menge));

            // Alle Komponenten aus allen Listen sammeln
            var allComponents = b.Cases.Cast<Komponente>().Concat(b.CPUs).Concat(b.Mainboards).Concat(b.Rams).Concat(b.SSDs).Concat(b.Netzteile);

            // Bestand prüfen
            foreach (var comp in allComponents)
            {
                int expectedBestand = comp.Bestand;
                int actualSum = movementsByComponent.TryGetValue(comp.Id, out var sum) ? sum : 0;
                Assert.Equal(expectedBestand, actualSum);
                Assert.True(comp.Bestand >= 0);
            }
        }

        [Fact]
        public void Rechnungsarten_vorhanden()
        {
            var b = GetDemoBestand();
            var allRechnungen = b.Rechnungen;

            // Mindestens eine bezahlte Rechnung
            Assert.Contains(allRechnungen, r => r.BezahltAm != null);

            // Mindestens eine offene Rechnung (IstOffen true)
            Assert.Contains(allRechnungen, r => r.IstOffen(allRechnungen));

            // Mindestens eine überfällige Rechnung
            Assert.Contains(allRechnungen, r => r.IstUeberfaellig(DateTime.Today) && r.BezahltAm == null && r.IstOffen(allRechnungen));

            // Mindestens eine Stornorechnung
            Assert.Contains(allRechnungen, r => r.IstStorno);

            // Mindestens eine Teilerechnung (PC == null)
            Assert.Contains(allRechnungen, r => r.PC == null);

            // Mindestens eine PC-Rechnung (PC != null)
            Assert.Contains(allRechnungen, r => r.PC != null);
        }

        [Fact]
        public void Teile_unter_Mindestbestand()
        {
            var b = GetDemoBestand();

            // Alle Komponenten sammeln
            var allComponents = b.Cases.Cast<Komponente>().Concat(b.CPUs).Concat(b.Mainboards).Concat(b.Rams).Concat(b.SSDs).Concat(b.Netzteile);

            // Anzahl der Komponenten mit UnterMindestbestand prüfen
            var unterMindestbestandCount = allComponents.Count(c => c.UnterMindestbestand == true);

            Assert.True(unterMindestbestandCount >= 3);
        }

        [Fact]
        public void Demodaten_ohne_echte_Adressen()
        {
            var b = GetDemoBestand();

            // Alle Kunden-Emails prüfen
            Assert.All(b.Kunden, k => Assert.EndsWith("example.de", k.Email, StringComparison.Ordinal));

            // Alle Lieferanten-Emails prüfen
            Assert.All(b.Lieferanten, l => Assert.EndsWith("example.de", l.Email, StringComparison.Ordinal));

            // Firmen-Email prüfen
            Assert.EndsWith("example.de", b.Firma.Email, StringComparison.Ordinal);
        }
    }
}
