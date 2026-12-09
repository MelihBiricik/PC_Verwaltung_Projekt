using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class VerkaufsauswertungTests
    {
        private static readonly Kunde Kunde = new Kunde("Muster", "12345", "Berlin");

        private static PC NeuerPc(decimal caseP, decimal cpuP, decimal mbP, decimal ramP, decimal ssdP, decimal netzteilP, string cpuModell = "5600X")
        {
            var caseObj = new Case("NZXT", "H5", 0m, caseP, Formfaktor.ATX);
            var cpuObj = new CPU("AMD", cpuModell, 0m, cpuP, 3.7, SockelTyp.AM4);
            var mbObj = new Mainboard("MSI", "B550", 0m, mbP, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ramObj = new Ram("Corsair", "Vengeance", 0m, ramP, 16, RamTyp.DDR4, 3200, 2);
            var ssdObj = new SSD("Samsung", "980", 0m, ssdP, 1000, SsdSchnittstelle.NVMe);
            var netzteilObj = new Netzteil("be quiet!", "Pure Power", 0m, netzteilP, 650, Effizienz.Gold);
            return new PC(caseObj, cpuObj, mbObj, ramObj, ssdObj, netzteilObj, 50m, "Test-PC");
        }

        private static Rechnung NeueRechnung(PC? pc, int anzahl = 1, decimal rabatt = 0, IEnumerable<Artikelposition>? teile = null)
        {
            return new Rechnung(Kunde, pc, Finanzierung.Barkauf, "RE-2026-0001", new DateTime(2026, 5, 10), anzahl, rabatt, null, null, 0, 0, teile);
        }

        [Fact]
        public void Aufteilen_GibtProportionaleAnteileZuruck()
        {
            // Arrange
            decimal betrag = 100m;
            var preise = new decimal[] { 10, 20, 30, 40 };

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(new decimal[] { 10, 20, 30, 40 }, result);
        }

        [Fact]
        public void Aufteilen_GibtSumme100Zuruck()
        {
            // Arrange
            decimal betrag = 100m;
            var preise = new decimal[] { 1, 1, 1 };

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(100m, result.Sum());
        }

        [Fact]
        public void Aufteilen_GibtGleicheAnteileBeiNullPreisenZuruck()
        {
            // Arrange
            decimal betrag = 90m;
            var preise = new decimal[] { 0, 0, 0, 0, 0, 0 };

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(15m, result[0]);
        }

        [Fact]
        public void Aufteilen_WirftArgumentExceptionBeiLeererListe()
        {
            // Arrange
            decimal betrag = 100m;
            var preise = new List<decimal>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => PCVerwaltung.Verkaufsauswertung.Aufteilen(betrag, preise));
        }

        [Fact]
        public void TopTeile_GibtUmsatzVerteilungBeiPcRechnungZuruck()
        {
            // Arrange
            var pc = NeuerPc(100, 200, 150, 80, 60, 50);
            var rechnung = NeueRechnung(pc, 2, 10);
            var zeitraum = new Zeitraum(null, null);
            var expectedUmsatzSum = rechnung.Bruttosumme;

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false);

            // Assert
            Assert.Equal(6, result.Count);
            Assert.Equal(expectedUmsatzSum, result.Sum(r => r.Umsatz));
        }

        [Fact]
        public void TopTeile_SortiertNachUmsatzWennNachUmsatzTrue()
        {
            // Arrange
            var cpuA = new CPU("AMD", "A", 0, 10, 1, SockelTyp.AM4);
            var cpuB = new CPU("AMD", "B", 0, 500, 1, SockelTyp.AM4);
            var posA = new Artikelposition(cpuA, 5, 10);
            var posB = new Artikelposition(cpuB, 1, 500);
            var rechnung = NeueRechnung(null, 1, 0, new[] { posA, posB });
            var zeitraum = new Zeitraum(null, null);

            // Act
            var resultNachUmsatz = PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, true);
            var resultOhneUmsatz = PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false);

            // Assert
            Assert.Equal("AMD B", resultNachUmsatz[0].Bezeichnung);
            Assert.Equal("AMD A", resultOhneUmsatz[0].Bezeichnung);
        }

        [Fact]
        public void TopTeile_ZusammenfasstGleicheKomponenten()
        {
            // Arrange
            var pc = NeuerPc(100, 200, 150, 80, 60, 50);
            var rechnungPc = NeueRechnung(pc, 1, 0);

            var cpu = new CPU("AMD", "5600X", 0, 200, 1, SockelTyp.AM4);
            var pos = new Artikelposition(cpu, 1, 200);
            var rechnungTeile = NeueRechnung(null, 1, 0, new[] { pos });

            var zeitraum = new Zeitraum(null, null);

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnungPc, rechnungTeile }, zeitraum, false);

            // Assert
            var cpuEntry = result.FirstOrDefault(r => r.Bezeichnung == "AMD 5600X");
            Assert.NotNull(cpuEntry);
            Assert.Equal(2, cpuEntry.Menge); // 1 from PC + 1 from parts
        }

        [Fact]
        public void TopTeile_GibtLeereListeBeiStornoZuruck()
        {
            // Arrange
            var pc = NeuerPc(100, 200, 150, 80, 60, 50);
            var rechnung = NeueRechnung(pc, 1, 0);
            var storno = Rechnung.StornoErstellen(rechnung);
            var zeitraum = new Zeitraum(null, null);

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnung, storno }, zeitraum, false);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void TopTeile_GibtMaxAnzahlZuruck()
        {
            // Arrange
            var zeitraum = new Zeitraum(null, null);
            var rechnungen = new List<Rechnung>();
            for (int i = 0; i < 12; i++)
            {
                var cpu = new CPU("AMD", $"CPU{i}", 0, 100, 1, SockelTyp.AM4);
                var pos = new Artikelposition(cpu, 1, 100);
                rechnungen.Add(NeueRechnung(null, 1, 0, new[] { pos }));
            }

            // Act
            var result = PCVerwaltung.Verkaufsauswertung.TopTeile(rechnungen, zeitraum, false);

            // Assert
            Assert.Equal(10, result.Count);
        }

        [Fact]
        public void TopTeile_WirftArgumentExceptionBeiAnzahlNull()
        {
            // Arrange
            var zeitraum = new Zeitraum(null, null);
            var rechnung = NeueRechnung(NeuerPc(100, 200, 150, 80, 60, 50), 1, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => PCVerwaltung.Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false, 0));
        }
    }
}
