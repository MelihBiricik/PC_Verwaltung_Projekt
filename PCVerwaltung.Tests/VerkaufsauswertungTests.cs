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
            var gehaeuse = new Case("NZXT", "H5", 0m, caseP, Formfaktor.ATX);
            var prozessor = new CPU("AMD", cpuModell, 0m, cpuP, 3.7, SockelTyp.AM4);
            var hauptplatine = new Mainboard("MSI", "B550", 0m, mbP, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var arbeitsspeicher = new Ram("Corsair", "Vengeance", 0m, ramP, 16, RamTyp.DDR4, 3200, 2);
            var festplatte = new SSD("Samsung", "980", 0m, ssdP, 1000, SsdSchnittstelle.NVMe);
            var stromversorgung = new Netzteil("be quiet!", "Pure Power", 0m, netzteilP, 650, Effizienz.Gold);
            return new PC(gehaeuse, prozessor, hauptplatine, arbeitsspeicher, festplatte, stromversorgung, 50m, "Test-PC");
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
            var ergebnis = Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(new decimal[] { 10, 20, 30, 40 }, ergebnis);
        }

        [Fact]
        public void Aufteilen_GibtSumme100Zuruck()
        {
            // Arrange
            decimal betrag = 100m;
            var preise = new decimal[] { 1, 1, 1 };

            // Act
            var ergebnis = Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(100m, ergebnis.Sum());
        }

        [Fact]
        public void Aufteilen_GibtGleicheAnteileBeiNullPreisenZuruck()
        {
            // Arrange
            decimal betrag = 90m;
            var preise = new decimal[] { 0, 0, 0, 0, 0, 0 };

            // Act
            var ergebnis = Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(15m, ergebnis[0]);
        }

        [Fact]
        public void Aufteilen_WirftArgumentExceptionBeiLeererListe()
        {
            // Arrange
            decimal betrag = 100m;
            var preise = new List<decimal>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => Verkaufsauswertung.Aufteilen(betrag, preise));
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
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false);

            // Assert
            Assert.Equal(6, ergebnis.Count);
            Assert.Equal(expectedUmsatzSum, ergebnis.Sum(eintrag => eintrag.Umsatz));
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
            var ergebnisNachUmsatz = Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, true);
            var ergebnisOhneUmsatz = Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false);

            // Assert
            Assert.Equal("AMD B", ergebnisNachUmsatz[0].Bezeichnung);
            Assert.Equal("AMD A", ergebnisOhneUmsatz[0].Bezeichnung);
        }

        [Fact]
        public void TopTeile_ZusammenfasstGleicheInstanzAusPcUndArtikelposition()
        {
            // Arrange
            var pc = NeuerPc(100, 200, 150, 80, 60, 50);
            var rechnungPc = NeueRechnung(pc, 1, 0);

            var cpu = pc.Cpu;
            var pos = new Artikelposition(cpu, 1, 200);
            var rechnungTeile = NeueRechnung(null, 1, 0, new[] { pos });

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnungPc, rechnungTeile }, zeitraum, false);

            // Assert
            var cpuEintrag = ergebnis.FirstOrDefault(eintrag => eintrag.Bezeichnung == "AMD 5600X");
            Assert.NotNull(cpuEintrag);
            Assert.Equal(2, cpuEintrag.Menge);
        }

        [Fact]
        public void TopTeile_FuehrtGleichnamigeVerschiedeneTeileNichtZusammen()
        {
            // Arrange
            var cpuA = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);
            var cpuB = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);

            var rechnungA = NeueRechnung(null, 1, 0, new[] { new Artikelposition(cpuA, 1, 100) });
            var rechnungB = NeueRechnung(null, 1, 0, new[] { new Artikelposition(cpuB, 1, 100) });

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnungA, rechnungB }, zeitraum, false);

            // Assert
            Assert.Equal(2, ergebnis.Count());
            Assert.All(ergebnis, e => Assert.Equal(1, e.Menge));
        }

        [Fact]
        public void Aufteilen_GibtExakteAnteileProportionalZurPreisen()
        {
            // Arrange
            var preise = new[] { 100m, 200m, 300m, 400m, 500m, 600m };
            var betrag = 2150m;

            // Act
            var ergebnis = Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            var expected = new[] { 102.38m, 204.76m, 307.14m, 409.52m, 511.90m, 614.30m };
            Assert.Equal(expected, ergebnis);
            Assert.Equal(betrag, ergebnis.Sum());
        }

        [Fact]
        public void Aufteilen_TeiltBeiNullPreisenGleichmaessig()
        {
            // Arrange
            var preise = new[] { 0m, 0m, 0m, 0m, 0m, 0m };
            var betrag = 100m;

            // Act
            var ergebnis = Verkaufsauswertung.Aufteilen(betrag, preise);

            // Assert
            Assert.Equal(6, ergebnis.Length);
            Assert.Equal(16.67m, ergebnis[0]);
            Assert.Equal(16.67m, ergebnis[1]);
            Assert.Equal(16.67m, ergebnis[2]);
            Assert.Equal(16.67m, ergebnis[3]);
            Assert.Equal(16.67m, ergebnis[4]);
            Assert.Equal(16.65m, ergebnis[5]);
            Assert.Equal(betrag, ergebnis.Sum());
        }

        [Fact]
        public void TopTeile_PcAnteileEntsprechenAufteilen()
        {
            // Arrange
            var pc = NeuerPc(100, 200, 300, 400, 500, 600);
            var rechnung = NeueRechnung(pc, 1, 0);

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, true);

            // Assert
            var totalUmsatz = ergebnis.Sum(e => e.Umsatz);
            Assert.Equal(2150m, totalUmsatz);

            var cpuEintrag = ergebnis.FirstOrDefault(e => e.Bezeichnung == "AMD 5600X");
            Assert.NotNull(cpuEintrag);
            Assert.Equal(204.76m, cpuEintrag.Umsatz);
        }

        [Fact]
        public void TopTeile_BeruecksichtigtNurRechnungenImZeitraum()
        {
            // Arrange
            var cpuA = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);
            var cpuB = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);
            var cpuC = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);

            var posA = new Artikelposition(cpuA, 1, 100);
            var posB = new Artikelposition(cpuB, 1, 100);
            var posC = new Artikelposition(cpuC, 1, 100);

            var rechnungA = NeueRechnung(null, 1, 0, new[] { posA });
            var rechnungB = NeueRechnung(null, 1, 0, new[] { posB });
            var rechnungC = new Rechnung(Kunde, null, Finanzierung.Barkauf, "RE-2026-0002", new DateTime(2026, 1, 5), 1, 0m, null, null, 0, 0, new[] { posC });

            var zeitraum = new Zeitraum(new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnungA, rechnungB, rechnungC }, zeitraum, false);

            // Assert
            Assert.Equal(2, ergebnis.Count());
        }

        [Fact]
        public void TopTeile_BerechnetArtikelUmsatzNachRabatt()
        {
            // Arrange
            var cpu = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);
            var pos = new Artikelposition(cpu, 2, 100);
            var rechnung = NeueRechnung(null, 1, 10, new[] { pos });

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false);

            // Assert
            var cpuEintrag = ergebnis.FirstOrDefault(e => e.Bezeichnung == "AMD 5600X");
            Assert.NotNull(cpuEintrag);
            Assert.Equal(180m, cpuEintrag.Umsatz);
            Assert.Equal(2, cpuEintrag.Menge);
        }

        [Fact]
        public void TopTeile_ZiehtStornoBeiArtikelpositionenAb()
        {
            // Arrange
            var cpuA = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);
            var cpuB = new CPU("AMD", "5600X", 0, 100, 1, SockelTyp.AM4);

            var posA = new Artikelposition(cpuA, 3, 100);
            var rechnungA = NeueRechnung(null, 1, 0, new[] { posA });
            var rechnungStorno = Rechnung.StornoErstellen(rechnungA);

            var posB = new Artikelposition(cpuB, 1, 50);
            var rechnungB = NeueRechnung(null, 1, 0, new[] { posB });

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnungA, rechnungStorno, rechnungB }, zeitraum, false);

            // Assert
            Assert.Single(ergebnis);
            Assert.Equal("AMD 5600X", ergebnis.First().Bezeichnung);
            Assert.Equal(1, ergebnis.First().Menge);
        }

        [Fact]
        public void TopTeile_GibtMaximalZehnEintraegeSortiertNachMengeZurueck()
        {
            // Arrange
            var rechnungen = new List<Rechnung>();
            for (int i = 0; i < 12; i++)
            {
                var cpu = new CPU("AMD", "5600X", 0, 10, 1, SockelTyp.AM4);
                var pos = new Artikelposition(cpu, i + 1, 10);
                rechnungen.Add(NeueRechnung(null, 1, 0, new[] { pos }));
            }

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(rechnungen, zeitraum, false);

            // Assert
            Assert.Equal(10, ergebnis.Count());
            Assert.Equal(12, ergebnis.First().Menge);
            Assert.Equal(11, ergebnis.Skip(1).First().Menge);
            Assert.Equal(3, ergebnis.Last().Menge);
        }

        [Fact]
        public void TopTeile_GibtMaximalZehnEintraegeSortiertNachUmsatzZurueck()
        {
            // Arrange
            var rechnungen = new List<Rechnung>();
            for (int i = 0; i < 12; i++)
            {
                var cpu = new CPU("AMD", "5600X", 0, 10 * (i + 1), 1, SockelTyp.AM4);
                var pos = new Artikelposition(cpu, 1, 10 * (i + 1));
                rechnungen.Add(NeueRechnung(null, 1, 0, new[] { pos }));
            }

            var zeitraum = new Zeitraum(null, null);

            // Act
            var ergebnis = Verkaufsauswertung.TopTeile(rechnungen, zeitraum, true);

            // Assert
            Assert.Equal(10, ergebnis.Count());
            Assert.Equal(120m, ergebnis.First().Umsatz);
            Assert.Equal(110m, ergebnis.Skip(1).First().Umsatz);
            Assert.Equal(30m, ergebnis.Last().Umsatz);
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
            var ergebnis = Verkaufsauswertung.TopTeile(new[] { rechnung, storno }, zeitraum, false);

            // Assert
            Assert.Empty(ergebnis);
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
            var ergebnis = Verkaufsauswertung.TopTeile(rechnungen, zeitraum, false);

            // Assert
            Assert.Equal(10, ergebnis.Count);
        }

        [Fact]
        public void TopTeile_WirftArgumentExceptionBeiAnzahlNull()
        {
            // Arrange
            var zeitraum = new Zeitraum(null, null);
            var rechnung = NeueRechnung(NeuerPc(100, 200, 150, 80, 60, 50), 1, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => Verkaufsauswertung.TopTeile(new[] { rechnung }, zeitraum, false, 0));
        }
    }
}
