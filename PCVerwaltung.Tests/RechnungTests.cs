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
        var gehaeuse = new Case("NZXT", "H5", 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 90m, 650, Effizienz.Gold);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m);
    }

    private static Rechnung NeueRechnung()
    {
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), NeuerPc(), Finanzierung.Rechnung);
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
}
