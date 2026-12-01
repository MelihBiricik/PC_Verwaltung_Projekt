using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests;

public class PcNameTests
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

        return new PC(caseItem, cpu, mainboard, ram, ssd, netzteil, montagepauschale);
    }

    // Helfer, der einen Namen akzeptiert und ein PC-Objekt zurückgibt
    private static PC ErstellePc(string name)
    {
        var kompatiblesSet = ErstelleKompatiblesSet();
        return new PC(kompatiblesSet.Case, kompatiblesSet.Cpu, kompatiblesSet.Mainboard, kompatiblesSet.Ram, kompatiblesSet.Ssd, kompatiblesSet.Netzteil, 0m, name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Name_LeerOderLeerzeichen_WirftArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() => ErstellePc(name));
    }

    [Fact]
    public void Name_WirdGetrimmt()
    {
        var pc = ErstellePc("  Büro-PC ");
        Assert.Equal("Büro-PC", pc.Name);
    }

    [Fact]
    public void ToString_BeginntMitNamen()
    {
        var name = "TestPC";
        var pc = ErstellePc(name);
        Assert.StartsWith(name, pc.ToString());
    }

    [Fact]
    public void Datensatz_Rundlauf_BehaeltName()
    {
        var name = "RundlaufPC";
        var pc = ErstellePc(name);
        var datensatz = PcDatensatz.AusModell(pc);
        Assert.Equal(name, datensatz.Name);
    }

    [Fact]
    public void Datensatz_OhneName_HatNull()
    {
        var pc = ErstelleKompatiblesSet();
        var datensatz = new PcDatensatz(pc.Id, pc.Case.Id, pc.Cpu.Id, pc.Mainboard.Id, pc.Ram.Id, pc.Ssd.Id, pc.Netzteil.Id, 0m);
        Assert.Null(datensatz.Name);
    }
}
