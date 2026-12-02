using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class PcAktualisierungTests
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
    public void KomponenteErsetzen_TeilInKeinemPC_AendertAppPcsNicht()
    {
        // Arrange
        App.PCs.Clear();
        App.Rechnungen.Clear();
        var pc = ErstelleKompatiblesSet();
        App.PCs.Add(pc);
        var originalPc = pc;

        // Act
        PcAktualisierung.KomponenteErsetzen(new CPU("Fremd", "X", 0m, 100m, 4.0, SockelTyp.AM4), new CPU("Fremd", "AM4", 0m, 100m, 4.0, SockelTyp.AM4));

        // Assert
        Assert.Single(App.PCs);
        Assert.Same(originalPc, App.PCs[0]);
    }

    [Fact]
    public void KomponenteErsetzen_CpuErsetzenDurchNeueCpu_AendertCpuModell()
    {
        // Arrange
        App.PCs.Clear();
        App.Rechnungen.Clear();
        var pc = ErstelleKompatiblesSet();
        App.PCs.Add(pc);

        // Act
        PcAktualisierung.KomponenteErsetzen(pc.Cpu, new CPU("AMD", "Neu", 0m, 999m, 4.0, SockelTyp.AM4, pc.Cpu.Id));

        // Assert
        Assert.Single(App.PCs);
        Assert.Equal("Neu", App.PCs[0].Cpu.Modell);
        Assert.Equal(pc.Cpu.Id, App.PCs[0].Cpu.Id);
        Assert.Equal("Test-PC", App.PCs[0].Name);
    }

    [Fact]
    public void KomponenteErsetzen_InkompatibleCpuWirftArgumentException()
    {
        // Arrange
        App.PCs.Clear();
        App.Rechnungen.Clear();
        var pc = ErstelleKompatiblesSet();
        App.PCs.Add(pc);
        var originalPc = pc;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            PcAktualisierung.KomponenteErsetzen(pc.Cpu, new CPU("Inkompatibel", "AMD", 0m, 100m, 4.0, SockelTyp.AM5, pc.Cpu.Id)));

        // Assert
        Assert.Single(App.PCs);
        Assert.Same(originalPc, App.PCs[0]);
    }

    [Fact]
    public void RechnungenMitKomponente_LeerOhneRechnung()
    {
        // Arrange
        App.PCs.Clear();
        App.Rechnungen.Clear();
        var pc = ErstelleKompatiblesSet();
        App.PCs.Add(pc);

        // Act
        var rechnungen = Verwendungspruefung.RechnungenMitKomponente(pc.Cpu);

        // Assert
        Assert.Empty(rechnungen);
    }

    [Fact]
    public void RechnungenMitKomponente_MitRechnungGibtRechnungsnummerZurueck()
    {
        // Arrange
        App.PCs.Clear();
        App.Rechnungen.Clear();
        var pc = ErstelleKompatiblesSet();
        App.PCs.Add(pc);
        var rechnung = new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf);
        App.Rechnungen.Add(rechnung);

        // Act
        var rechnungen = Verwendungspruefung.RechnungenMitKomponente(pc.Cpu);

        // Assert
        Assert.Single(rechnungen);
        Assert.Contains(rechnung.Rechnungsnummer, rechnungen[0]);
    }
}
