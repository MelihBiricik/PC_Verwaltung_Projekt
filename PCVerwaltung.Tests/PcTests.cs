using Xunit;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Tests;

public class PcTests
{
    // Privater Helfer für ein kompatibles Set (AM4, DDR4, ATX-Gehäuse+ATX-Board)
    private static PC ErstelleKompatiblesSet(decimal montagepauschale = 0)
    {
        var caseItem = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        return new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, montagepauschale, "Test-PC");
    }

    [Fact]
    public void KompatiblerPC_Ok()
    {
        // Arrange & Act
        var pc = ErstelleKompatiblesSet();

        // Assert
        Assert.NotNull(pc);
    }

    [Fact]
    public void CpuSockelAM5VsBoardAM4_WirftArgumentException()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM5", 0m, 200m, 3.5, SockelTyp.AM5);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC"));
    }

    [Fact]
    public void RamDDR5VsBoardDDR4_WirftException()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR5", 0m, 80m, 16, RamTyp.DDR5, 4800, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC"));
    }

    [Fact]
    public void GehaeuseMiniITXMitBoardATX_WirftException()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "MiniITX", 0m, 100m, Formfaktor.MiniITX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC"));
    }

    [Fact]
    public void GehaeuseMicroATXMitBoardATX_WirftException()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "MicroATX", 0m, 100m, Formfaktor.MicroATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC"));
    }

    [Fact]
    public void GehaeuseMicroATXMitBoardMiniITX_Ok()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "MicroATX", 0m, 100m, Formfaktor.MicroATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "MiniITX", 0m, 150m, Formfaktor.MiniITX, SockelTyp.AM4, RamTyp.DDR4, 2);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act
        var pc = new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC");

        // Assert
        Assert.NotNull(pc);
    }

    [Fact]
    public void TeilepreisIst690()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act
        var pc = new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC");

        // Assert
        Assert.Equal(690m, pc.Teilepreis);
    }

    [Fact]
    public void GesamtpreisMitMontagepauschale50Ist740()
    {
        // Arrange
        var pc = ErstelleKompatiblesSet(50m);

        // Act
        var gesamtpreis = pc.Gesamtpreis;

        // Assert
        Assert.Equal(740m, gesamtpreis);
    }

    [Fact]
    public void NegativeMontagepauschale_WirftArgumentException()
    {
        // Arrange
        var caseItem = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, -50m, "Test-PC"));
    }
}
