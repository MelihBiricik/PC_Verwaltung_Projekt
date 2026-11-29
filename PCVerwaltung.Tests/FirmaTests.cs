using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests;

public class FirmaTests
{
    [Fact]
    public void ValidFirmaErstellt_NamePlzUndDefaultZahlungsziel()
    {
        // Arrange & Act
        var firma = new Firma("Test GmbH", "Musterstraße 1", "10115", "Berlin");

        // Assert
        Assert.Equal("Test GmbH", firma.Name);
        Assert.Equal("Musterstraße 1", firma.Strasse);
        Assert.Equal("10115", firma.Plz);
        Assert.Equal(14, firma.ZahlungszielTage);
    }

    [Fact]
    public void LeererNameWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("", "Strasse", "12345", "Ort"));
    }

    [Fact]
    public void LeereStrasseWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "", "12345", "Ort"));
    }

    [Fact]
    public void LeererOrtWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "12345", ""));
    }

    [Fact]
    public void PLZMit4ZiffernWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "1234", "Ort"));
    }

    [Fact]
    public void PLZMitBuchstabenWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "ABCD", "Ort"));
    }

    [Fact]
    public void ZahlungszielMinus1WirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "12345", "Ort", -1));
    }

    [Fact]
    public void Zahlungsziel366WirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "12345", "Ort", 366));
    }

    [Fact]
    public void Zahlungsziel0IstOk()
    {
        var firma = new Firma("Name", "Strasse", "12345", "Ort", 0);
        Assert.Equal(0, firma.ZahlungszielTage);
    }

    [Fact]
    public void Zahlungsziel365IstOk()
    {
        var firma = new Firma("Name", "Strasse", "12345", "Ort", 365);
        Assert.Equal(365, firma.ZahlungszielTage);
    }

    [Fact]
    public void LeereIBANIstOk()
    {
        var firma = new Firma("Name", "Strasse", "12345", "Ort", 14, "", "", "", "", "");
        Assert.Equal("", firma.Iban);
    }

    [Fact]
    public void IBANMitLeerzeichenWirdGespeichertOhneLeerzeichen()
    {
        var ibanMitLeerzeichen = "DE89 3704 0044 0532 0130 00";
        var firma = new Firma("Name", "Strasse", "12345", "Ort", 14, "", ibanMitLeerzeichen, "", "", "");
        Assert.Equal("DE89370400440532013000", firma.Iban);
    }

    [Fact]
    public void IBANZuKurzWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "12345", "Ort", 14, "", "DE1234", "", "", ""));
    }

    [Fact]
    public void IBANMitZiffernAmAnfangWirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Firma("Name", "Strasse", "12345", "Ort", 14, "", "12345678901234567", "", "", ""));
    }

    [Fact]
    public void DatensatzRoundTripBehältFelder()
    {
        var firma = new Firma("Test GmbH", "Musterstraße 1", "10115", "Berlin", 30, "123456789", "DE89 3704 0044 0532 0130 00", "test@test.de", "0123456789");
        var datensatz = FirmaDatensatz.AusModell(firma);
        var zurueck = datensatz.ZuModell();

        Assert.Equal(firma.Name, zurueck.Name);
        Assert.Equal(firma.Strasse, zurueck.Strasse);
        Assert.Equal(firma.Plz, zurueck.Plz);
        Assert.Equal(firma.Ort, zurueck.Ort);
        Assert.Equal(firma.Steuernummer, zurueck.Steuernummer);
        Assert.Equal(firma.Iban, zurueck.Iban);
        Assert.Equal(firma.Bank, zurueck.Bank);
        Assert.Equal(firma.Email, zurueck.Email);
        Assert.Equal(firma.Telefon, zurueck.Telefon);
        Assert.Equal(firma.ZahlungszielTage, zurueck.ZahlungszielTage);
    }

    [Fact]
    public void NeuerDatensatzMitDefaultsHatZahlungsziel14()
    {
        var datensatz = new FirmaDatensatz("A GmbH", "Weg 1", "10115", "Berlin", null, null, null, null, null, null, null, null, null, null, null);
        Assert.Equal(14, datensatz.ZuModell().ZahlungszielTage);
    }
}
