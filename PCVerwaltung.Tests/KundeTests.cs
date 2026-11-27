using Xunit;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Tests;

public class KundeTests
{
    [Fact]
    public void GueltigerKunde_WirdErfolgreichErstellt()
    {
        // Arrange & Act
        var kunde = new Kunde("Muster", "12345", "Berlin");

        // Assert
        Assert.Equal("Muster", kunde.Nachname);
        Assert.Equal("12345", kunde.Plz);
        Assert.Equal("Berlin", kunde.Ort);
    }

    [Fact]
    public void PLZMit4Ziffern_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Kunde("Muster", "1234", "Berlin"));
    }

    [Fact]
    public void PLZMit6Ziffern_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Kunde("Muster", "123456", "Berlin"));
    }

    [Fact]
    public void PLZMitBuchstaben_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Kunde("Muster", "12a45", "Berlin"));
    }

    [Fact]
    public void LeererNachname_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Kunde("", "12345", "Berlin"));
    }

    [Fact]
    public void LeererOrt_WirftArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Kunde("Muster", "12345", ""));
    }

    [Fact]
    public void IdWirdBeibehalten()
    {
        // Arrange
        var guid = Guid.NewGuid();

        // Act
        var kunde = new Kunde("Muster", "12345", "Berlin", id: guid);

        // Assert
        Assert.Equal(guid, kunde.Id);
    }

    [Fact]
    public void WerteWerdenGetrimmt()
    {
        // Arrange & Act
        var kunde = new Kunde("  Muster  ", "  12345  ", "  Berlin  ");

        // Assert
        Assert.Equal("Muster", kunde.Nachname);
        Assert.Equal("12345", kunde.Plz);
        Assert.Equal("Berlin", kunde.Ort);
    }
}
