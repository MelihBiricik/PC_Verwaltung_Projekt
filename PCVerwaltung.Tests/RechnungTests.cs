using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests;

// Der Rechnungszähler ist statisch, daher laufen diese Tests nicht parallel.
[Collection("Rechnungszaehler")]
public class RechnungTests
{
    // Kompatibles Set mit Teilepreis 590 und Montagepauschale 50 => Brutto 640.
    private static PC NeuerPc()
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
    }

    private static Rechnung NeueRechnung()
    {
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), NeuerPc(), Finanzierung.Barkauf);
    }

    private static int LaufendeNummer(Rechnung rechnung)
    {
        return int.Parse(rechnung.Rechnungsnummer[^4..]);
    }

    [Fact]
    public void Rechnung_HatSiebenPositionen()
    {
        Assert.Equal(7, NeueRechnung().Positionen.Count);
    }

    [Fact]
    public void Mehrwertsteuer_IstBruttoMal19Durch119Gerundet()
    {
        var rechnung = NeueRechnung();
        Assert.Equal(640m, rechnung.Bruttosumme);
        Assert.Equal(Math.Round(640m * 19m / 119m, 2), rechnung.Mehrwertsteuer);
    }

    [Fact]
    public void Nettosumme_IstBruttoMinusMehrwertsteuer()
    {
        var rechnung = NeueRechnung();
        Assert.Equal(rechnung.Bruttosumme - rechnung.Mehrwertsteuer, rechnung.Nettosumme);
    }

    [Fact]
    public void ZaehlerFortsetzen_ErhoehtDenZaehler()
    {
        int nummer = LaufendeNummer(NeueRechnung());
        Rechnung.ZaehlerFortsetzen(nummer + 100);
        Assert.Equal(nummer + 101, LaufendeNummer(NeueRechnung()));
    }

    [Fact]
    public void ZaehlerFortsetzen_MitKleinererNummer_AendertNichts()
    {
        int nummer = LaufendeNummer(NeueRechnung());
        Rechnung.ZaehlerFortsetzen(1);
        Assert.Equal(nummer + 1, LaufendeNummer(NeueRechnung()));
    }

    private static Rechnung NeueRechnung(int anzahl, decimal rabatt, DateTime? faellig = null)
    {
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), NeuerPc(), Finanzierung.Barkauf, anzahl, rabatt, faellig);
    }

    [Fact]
    public void Standardwerte_SindAnzahl1KeinRabattKeinFaellig()
    {
        var rechnung = NeueRechnung();
        Assert.Equal(1, rechnung.Anzahl);
        Assert.Equal(0m, rechnung.RabattProzent);
        Assert.Null(rechnung.Faellig);
        Assert.Equal(0m, rechnung.Rabattbetrag);
    }

    [Fact]
    public void Anzahl3_VervielfachtZwischensummeUndBrutto()
    {
        var rechnung = NeueRechnung(3, 0m);
        Assert.Equal(1920m, rechnung.Zwischensumme);
        Assert.Equal(1920m, rechnung.Bruttosumme);
    }

    [Fact]
    public void Rabatt10Prozent_ReduziertBrutto()
    {
        var rechnung = NeueRechnung(2, 10m);
        Assert.Equal(128m, rechnung.Rabattbetrag);
        Assert.Equal(1152m, rechnung.Bruttosumme);
        Assert.Equal(Math.Round(1152m * 19m / 119m, 2), rechnung.Mehrwertsteuer);
    }

    [Fact]
    public void Akzeptanzbeispiel_ZweiPcZu1000EuroMit10ProzentRabatt()
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 410m, "Test-PC");
        var rechnung = new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf, 2, 10m);
        Assert.Equal(2000m, rechnung.Zwischensumme);
        Assert.Equal(200m, rechnung.Rabattbetrag);
        Assert.Equal(1800.00m, rechnung.Bruttosumme);
        Assert.Equal(287.39m, rechnung.Mehrwertsteuer);
        Assert.Equal(1512.61m, rechnung.Nettosumme);
    }

    [Fact]
    public void Rabattbetrag_WirdAufZweiStellenGerundet()
    {
        var rechnung = NeueRechnung(1, 12.345m);
        Assert.Equal(Math.Round(640m * 12.345m / 100m, 2), rechnung.Rabattbetrag);
    }

    [Fact]
    public void Faellig_WirdGespeichert()
    {
        var datum = new DateTime(2026, 6, 30);
        Assert.Equal(datum, NeueRechnung(1, 0m, datum).Faellig);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 0)]
    [InlineData(1, 101)]
    [InlineData(1, -1)]
    public void UngueltigeWerte_WerfenArgumentException(int anzahl, int rabatt)
    {
        Assert.Throws<ArgumentException>(() => NeueRechnung(anzahl, rabatt));
    }
}
