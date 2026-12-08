using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class AngebotsumwandlungTests
    {
        private static CPU NeueCpu(int bestand, decimal verkauf = 200m) => new CPU("AMD", "5600X", 0m, verkauf, 3.7, SockelTyp.AM4, null, bestand);
        private static Kunde NeuerKunde() => new Kunde("Muster", "12345", "Berlin");

        [Fact]
        public void Umwandeln_ZuWenigBestand_WirftArgumentException()
        {
            // Arrange
            var kunde = NeuerKunde();
            var cpu = NeueCpu(1); // Bestand 1
            var position = new Artikelposition(cpu, 2, 200m); // Menge 2
            var positionen = new[] { position };
            var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 0, 0, 0, positionen);

            var rechnungen = new List<Rechnung>();

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => Angebotsumwandlung.Umwandeln(angebot, rechnungen, 14));
            Assert.Contains("Nicht genug Bestand", ex.Message);

            // Assert Angebot bleibt Offen
            Assert.Equal(Angebotsstatus.Offen, angebot.Status);

            // Assert Rechnungen leer
            Assert.Empty(rechnungen);

            // Assert cpu.Bestand bleibt 1
            Assert.Equal(1, cpu.Bestand);
        }

        [Fact]
        public void Umwandeln_NutztAktuellePreise()
        {
            // Arrange
            var kunde = NeuerKunde();
            var cpu = NeueCpu(5, 200m); // Bestand 5, Verkaufspreis 200m
            var position = new Artikelposition(cpu, 2, 100m); // Einzelpreis 100m, Menge 2
            var positionen = new[] { position };
            var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 0, 0, 0, positionen);

            var rechnungen = new List<Rechnung>();

            // Act
            Angebotsumwandlung.Umwandeln(angebot, rechnungen, 14);

            // Assert
            Assert.Single(rechnungen);
            var rechnung = rechnungen[0];
            Assert.Equal(400m, rechnung.Bruttosumme);
            Assert.Equal(3, cpu.Bestand);
            Assert.Equal(Angebotsstatus.Angenommen, angebot.Status);
            Assert.Equal(rechnung.Rechnungsnummer, angebot.RechnungsnummerUmgewandelt);
            Assert.Contains(rechnung, rechnungen);
        }

        [Theory]
        [InlineData(Angebotsstatus.Abgelaufen)]
        [InlineData(Angebotsstatus.Abgelehnt)]
        [InlineData(Angebotsstatus.Angenommen)]
        public void Umwandeln_StatusAbgelaufenAbgelehntAngenommen_WirftArgumentException(Angebotsstatus status)
        {
            // Arrange
            var kunde = NeuerKunde();
            var cpu = NeueCpu(10); // Bestand 10
            var position = new Artikelposition(cpu, 2, 200m);
            var positionen = new[] { position };
            var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, "AN-2020-0001", new DateTime(2020, 1, 1), status == Angebotsstatus.Abgelaufen ? Angebotsstatus.Offen : status, status == Angebotsstatus.Angenommen ? "RE-2020-0001" : null, 1, 0, 0, 0, positionen);

            var rechnungen = new List<Rechnung>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => Angebotsumwandlung.Umwandeln(angebot, rechnungen, 14));

            // Assert Bestand unveraendert
            Assert.Equal(10, cpu.Bestand);
        }

        [Fact]
        public void NeuerBetrag_Rabatt10Prozent_Ergibt360()
        {
            // Arrange
            var kunde = NeuerKunde();
            var cpu = NeueCpu(5, 200m);
            var position = new Artikelposition(cpu, 2, 200m);
            var positionen = new[] { position };
            var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 10m, 0m, 0, positionen); // Rabatt 10m

            // Act
            var result = Angebotsumwandlung.NeuerBetrag(angebot);

            // Assert
            Assert.Equal(360m, result);
        }
    }
}
