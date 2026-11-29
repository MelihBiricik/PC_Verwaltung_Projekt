using Xunit;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Tests;

public class KomponentenTests
{
    #region CPU Tests

    [Fact]
    public void CPU_LeererHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new CPU("", "5600X", 0m, 199m, 3.7, SockelTyp.AM4));
    }

    [Fact]
    public void CPU_WhitespaceHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new CPU("   ", "5600X", 0m, 199m, 3.7, SockelTyp.AM4));
    }

    [Fact]
    public void CPU_LeeresModell_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new CPU("AMD", "", 0m, 199m, 3.7, SockelTyp.AM4));
    }

    [Fact]
    public void CPU_PreisNull_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new CPU("AMD", "5600X", 0m, 0m, 3.7, SockelTyp.AM4));
    }

    [Fact]
    public void CPU_NegativerPreis_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new CPU("AMD", "5600X", 0m, -50m, 3.7, SockelTyp.AM4));
    }

    [Fact]
    public void CPU_MitId_IdWirdBeibehalten()
    {
        var id = Guid.NewGuid();
        var cpu = new CPU("AMD", "5600X", 0m, 199m, 3.7, SockelTyp.AM4, id);
        Assert.Equal(id, cpu.Id);
    }

    [Fact]
    public void CPU_OhneId_IdIstNichtGuidEmpty()
    {
        var cpu = new CPU("AMD", "5600X", 0m, 199m, 3.7, SockelTyp.AM4);
        Assert.NotEqual(Guid.Empty, cpu.Id);
    }

    [Fact]
    public void CPU_GueltigeInstanz_ErfolgreichErstellt()
    {
        var cpu = new CPU("AMD", "5600X", 0m, 199m, 3.7, SockelTyp.AM4);
        Assert.Equal("AMD", cpu.Hersteller);
        Assert.Equal("5600X", cpu.Modell);
        Assert.Equal(199m, cpu.VerkaufsPreis);
        Assert.Equal(3.7, cpu.Taktfrequenz);
        Assert.Equal(SockelTyp.AM4, cpu.Sockel);
    }

    #endregion

    #region Case Tests

    [Fact]
    public void Case_LeererHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Case("", "H5", 0m, 99m, Formfaktor.ATX));
    }

    [Fact]
    public void Case_WhitespaceHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Case("   ", "H5", 0m, 99m, Formfaktor.ATX));
    }

    [Fact]
    public void Case_LeeresModell_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Case("NZXT", "", 0m, 99m, Formfaktor.ATX));
    }

    [Fact]
    public void Case_PreisNull_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Case("NZXT", "H5", 0m, 0m, Formfaktor.ATX));
    }

    [Fact]
    public void Case_NegativerPreis_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Case("NZXT", "H5", 0m, -50m, Formfaktor.ATX));
    }

    [Fact]
    public void Case_MitId_IdWirdBeibehalten()
    {
        var id = Guid.NewGuid();
        var pcCase = new Case("NZXT", "H5", 0m, 99m, Formfaktor.ATX, id);
        Assert.Equal(id, pcCase.Id);
    }

    [Fact]
    public void Case_OhneId_IdIstNichtGuidEmpty()
    {
        var pcCase = new Case("NZXT", "H5", 0m, 99m, Formfaktor.ATX);
        Assert.NotEqual(Guid.Empty, pcCase.Id);
    }

    [Fact]
    public void Case_GueltigeInstanz_ErfolgreichErstellt()
    {
        var pcCase = new Case("NZXT", "H5", 0m, 99m, Formfaktor.ATX);
        Assert.Equal("NZXT", pcCase.Hersteller);
        Assert.Equal("H5", pcCase.Modell);
        Assert.Equal(99m, pcCase.VerkaufsPreis);
        Assert.Equal(Formfaktor.ATX, pcCase.Formfaktor);
    }

    #endregion

    #region Ram Tests

    [Fact]
    public void Ram_LeererHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 2));
    }

    [Fact]
    public void Ram_WhitespaceHersteller_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("   ", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 2));
    }

    [Fact]
    public void Ram_LeeresModell_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("Corsair", "", 0m, 89m, 16, RamTyp.DDR4, 3200, 2));
    }

    [Fact]
    public void Ram_PreisNull_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("Corsair", "Vengeance", 0m, 0m, 16, RamTyp.DDR4, 3200, 2));
    }

    [Fact]
    public void Ram_NegativerPreis_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("Corsair", "Vengeance", 0m, -50m, 16, RamTyp.DDR4, 3200, 2));
    }

    [Fact]
    public void Ram_MitId_IdWirdBeibehalten()
    {
        var id = Guid.NewGuid();
        var ram = new Ram("Corsair", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 2, id);
        Assert.Equal(id, ram.Id);
    }

    [Fact]
    public void Ram_OhneId_IdIstNichtGuidEmpty()
    {
        var ram = new Ram("Corsair", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 2);
        Assert.NotEqual(Guid.Empty, ram.Id);
    }

    [Fact]
    public void Ram_GueltigeInstanz_ErfolgreichErstellt()
    {
        var ram = new Ram("Corsair", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 2);
        Assert.Equal("Corsair", ram.Hersteller);
        Assert.Equal("Vengeance", ram.Modell);
        Assert.Equal(89m, ram.VerkaufsPreis);
        Assert.Equal(16, ram.KapazitaetGb);
        Assert.Equal(RamTyp.DDR4, ram.Typ);
        Assert.Equal(3200, ram.TaktMhz);
    }

    #endregion
}
