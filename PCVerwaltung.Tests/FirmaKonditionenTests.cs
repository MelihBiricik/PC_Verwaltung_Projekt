using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests
{
    public class FirmaKonditionenTests
    {
        [Fact]
        public void Defaults_Sind_Korrekt_Definiert()
        {
            // Arrange & Act
            var firma = new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin");

            // Assert
            Assert.Equal(14, firma.RabattPrime);
            Assert.Equal(5, firma.RabattStandard);
            Assert.Equal(0, firma.RabattLow);
            Assert.Equal(5.9m, firma.Jahreszins);
            Assert.Equal(24, firma.LaufzeitMonate);
        }

        [Theory]
        [InlineData(Ranking.PRIME, 14)]
        [InlineData(Ranking.STANDARD, 5)]
        [InlineData(Ranking.LOW, 0)]
        public void RabattFuer_Gibt_Rabatt_Fuer_Ranking_Zuruck(Ranking ranking, decimal expectedRabatt)
        {
            // Arrange
            var firma = new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin", rabattPrime: 14, rabattStandard: 5, rabattLow: 0);

            // Act
            var actual = firma.RabattFuer(ranking);

            // Assert
            Assert.Equal(expectedRabatt, actual);
        }

        [Fact]
        public void Konstruktor_WirftBeiUngueltigenKonditionen()
        {
            const string n = "Test GmbH", s = "Musterstrasse 1", p = "10115", o = "Berlin";

            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, rabattPrime: 120));
            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, rabattStandard: -1));
            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, rabattLow: 101));
            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, jahreszins: 31));
            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, laufzeitMonate: 0));
            Assert.Throws<ArgumentException>(() => new Firma(n, s, p, o, laufzeitMonate: 121));
        }

        [Fact]
        public void Konstruktor_AkzeptiertGrenzwerte()
        {
            var obergrenze = new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin", rabattPrime: 100, rabattStandard: 100, rabattLow: 100, jahreszins: 30, laufzeitMonate: 120);
            var untergrenze = new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin", rabattPrime: 0, rabattStandard: 0, rabattLow: 0, jahreszins: 0, laufzeitMonate: 1);

            Assert.Equal(120, obergrenze.LaufzeitMonate);
            Assert.Equal(1, untergrenze.LaufzeitMonate);
        }

        [Fact]
        public void FirmaDatensatz_Roundtrip_Behaelt_Custom_Werte()
        {
            // Arrange
            var firma = new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin", rabattPrime: 14, rabattStandard: 5, rabattLow: 0, jahreszins: 5.9m, laufzeitMonate: 24);

            // Act
            var datensatz = FirmaDatensatz.AusModell(firma);
            var firmaZuruck = datensatz.ZuModell();

            // Assert
            Assert.Equal(firma.RabattPrime, firmaZuruck.RabattPrime);
            Assert.Equal(firma.RabattStandard, firmaZuruck.RabattStandard);
            Assert.Equal(firma.RabattLow, firmaZuruck.RabattLow);
            Assert.Equal(firma.Jahreszins, firmaZuruck.Jahreszins);
            Assert.Equal(firma.LaufzeitMonate, firmaZuruck.LaufzeitMonate);
        }

        [Fact]
        public void Laden_Alten_Datensatz_Gibt_Defaults_Zuruck()
        {
            // Arrange
            var datensatz = new FirmaDatensatz("A GmbH", "Weg 1", "10115", "Berlin", null, null, null, null, null, null, null, null, null, null, null);

            // Act
            var firma = datensatz.ZuModell();

            // Assert
            Assert.Equal(14, firma.RabattPrime);
            Assert.Equal(5, firma.RabattStandard);
            Assert.Equal(0, firma.RabattLow);
            Assert.Equal(5.9m, firma.Jahreszins);
            Assert.Equal(24, firma.LaufzeitMonate);
        }
    }
}
