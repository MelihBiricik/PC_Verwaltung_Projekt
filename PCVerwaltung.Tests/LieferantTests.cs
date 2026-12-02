using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using PCVerwaltung;

namespace PCVerwaltung.Tests;

public class LieferantTests
{
    [Fact]
    public void GueltigerLieferant_WirdErfolgreichErstellt()
    {
        // Arrange & Act
        var lieferant = new Lieferant("Firma", "12345", "Berlin");

        // Assert
        Assert.Equal("Firma", lieferant.Name);
        Assert.Equal("12345", lieferant.Plz);
        Assert.Equal("Berlin", lieferant.Ort);
    }

    [Fact]
    public void LeererName_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("", "12345", "Berlin"));
    }

    [Fact]
    public void LeererOrt_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "12345", ""));
    }

    [Fact]
    public void PLZMit4Ziffern_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "1234", "Berlin"));
    }

    [Fact]
    public void PLZMitBuchstaben_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "12a45", "Berlin"));
    }

    [Fact]
    public void EmailOhneAt_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "12345", "Berlin", email: "ohne-at"));
    }

    [Fact]
    public void EmailAInB_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "12345", "Berlin", email: "a@b"));
    }

    [Fact]
    public void EmailMitLeerzeichen_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Lieferant("Firma", "12345", "Berlin", email: "a b@c.de"));
    }

    [Fact]
    public void LeereEmailIstErlaubt()
    {
        // Arrange & Act
        var lieferant = new Lieferant("Firma", "12345", "Berlin", email: "");

        // Assert
        Assert.Equal("", lieferant.Email);
    }

    [Fact]
    public void GueltigeEmail_WirdAkzeptiert()
    {
        // Arrange & Act
        var lieferant = new Lieferant("Firma", "12345", "Berlin", email: "info@firma.de");

        // Assert
        Assert.Equal("info@firma.de", lieferant.Email);
    }

    [Fact]
    public void WerteWerdenGetrimmt()
    {
        // Arrange & Act
        var lieferant = new Lieferant("  Firma  ", "  12345  ", "  Berlin  ");

        // Assert
        Assert.Equal("Firma", lieferant.Name);
        Assert.Equal("12345", lieferant.Plz);
        Assert.Equal("Berlin", lieferant.Ort);
    }

    [Fact]
    public void ToString_GibtFirmaPLZOrtZurueck()
    {
        // Arrange & Act
        var lieferant = new Lieferant("Firma", "12345", "Berlin");

        // Assert
        Assert.Equal("Firma, 12345 Berlin", lieferant.ToString());
    }

    [Fact]
    public void IdWirdBeibehalten()
    {
        // Arrange
        var guid = Guid.NewGuid();

        // Act
        var lieferant = new Lieferant("Firma", "12345", "Berlin", id: guid);

        // Assert
        Assert.Equal(guid, lieferant.Id);
    }

    [Fact]
    public void ModelRoundtripBehaeltIdUndAlleFelder()
    {
        // Arrange
        var original = new Lieferant("Firma", "12345", "Berlin", strasse: "Musterstr. 1", email: "info@test.de", telefon: "0123456789", id: Guid.NewGuid());

        // Act
        var datensatz = LieferantDatensatz.AusModell(original);
        var roundtrip = datensatz.ZuModell();

        // Assert
        Assert.Equal(original.Id, roundtrip.Id);
        Assert.Equal(original.Name, roundtrip.Name);
        Assert.Equal(original.Plz, roundtrip.Plz);
        Assert.Equal(original.Ort, roundtrip.Ort);
        Assert.Equal(original.Strasse, roundtrip.Strasse);
        Assert.Equal(original.Email, roundtrip.Email);
        Assert.Equal(original.Telefon, roundtrip.Telefon);
    }

    [Fact]
    public void VerwendungspruefungIstLeer()
    {
        // Arrange
        var lieferant = new Lieferant("Firma", "12345", "Berlin");

        // Act
        var verwendungen = Verwendungspruefung.WoVerwendet(lieferant);

        // Assert
        Assert.Empty(verwendungen);
    }
}
