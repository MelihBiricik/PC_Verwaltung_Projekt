using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using System.Collections.Generic;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class StornoTests
{
    private static Rechnung NeueRechnung()
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf, 2, 10m);
    }

    [Fact]
    public void Storno_HatNegativeBetraege()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);

        Assert.True(s.Zwischensumme < 0);
        Assert.True(s.Rabattbetrag < 0);
        Assert.True(s.Bruttosumme < 0);
        Assert.True(s.Nettosumme < 0);
        Assert.True(s.Mehrwertsteuer < 0);
        Assert.All(s.Positionen, p => Assert.True(p.Preis <= 0));
        Assert.True(s.IstStorno);
        Assert.Equal(orig.Rechnungsnummer, s.StornoVon);
        Assert.Null(s.Faellig);
    }

    [Fact]
    public void Rechnungsposition_OhneErlaubnis_NegativerPreis_WirftArgumentException()
    {
        Assert.Throws<System.ArgumentException>(() => new Rechnungsposition("CPU: AMD 5600X", -200m, false));
    }

    [Fact]
    public void RabattText_ZeigtVorzeichenExplizit()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);
        Assert.StartsWith("Rabatt 10 %: -", orig.RabattText);
        Assert.StartsWith("Rabatt 10 %: +", s.RabattText);
    }

    [Fact]
    public void Summe_OriginalPlusStorno_IstNull()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);

        Assert.Equal(0m, orig.Bruttosumme + s.Bruttosumme);
        Assert.Equal(0m, orig.Nettosumme + s.Nettosumme);
        Assert.Equal(0m, orig.Mehrwertsteuer + s.Mehrwertsteuer);
    }

    [Fact]
    public void Storno_EinesStornos_Wirft()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);

        Assert.Throws<ArgumentException>(() => Rechnung.StornoErstellen(s));
    }

    [Fact]
    public void KannStorniertWerden()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);

        Assert.True(Rechnung.KannStorniertWerden(orig, new List<Rechnung> { orig }));
        Assert.False(Rechnung.KannStorniertWerden(orig, new List<Rechnung> { orig, s }));
        Assert.False(Rechnung.KannStorniertWerden(s, new List<Rechnung> { orig, s }));
    }

    [Fact]
    public void Datensatz_Rundlauf()
    {
        var orig = NeueRechnung();
        var s = Rechnung.StornoErstellen(orig);

        var dsOrig = RechnungDatensatz.AusModell(orig);
        var dsS = RechnungDatensatz.AusModell(s);

        Assert.Equal(orig.Rechnungsnummer, dsS.StornoVon);
        Assert.Null(dsOrig.StornoVon);
    }

    [Fact]
    public void Rechnungsposition_NegativePreisWirft()
    {
        Assert.Throws<ArgumentException>(() => new Rechnungsposition("X", -1m));
    }

    [Fact]
    public void Rechnungsposition_NegativePreisMitStornoFlagWirftNicht()
    {
        var position = new Rechnungsposition("X", -1m, true);
        Assert.Equal(-1m, position.Preis);
    }
}
