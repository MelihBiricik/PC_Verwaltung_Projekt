using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

public class RamSteckplatzTests
{
    private static PC ErstellePc(int anzahlModule, int ramSteckplaetze)
    {
        var gehaeuse = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var mainboard = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, ramSteckplaetze);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 32, RamTyp.DDR4, 3200, anzahlModule);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 0m, "Test-PC");
    }

    [Fact]
    public void VierModuleAufZweiSteckplaetzen_WirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ErstellePc(4, 2));
    }

    [Fact]
    public void ZweiModuleAufZweiSteckplaetzen_Ok()
    {
        Assert.NotNull(ErstellePc(2, 2));
    }

    [Fact]
    public void Ram_AnzahlModuleNull_WirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("Corsair", "Vengeance", 0m, 89m, 16, RamTyp.DDR4, 3200, 0));
    }

    [Fact]
    public void Mainboard_RamSteckplaetzeNull_WirftArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Mainboard("MSI", "B550", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 0));
    }

    [Fact]
    public void Ram_KapazitaetProModul_WirdBerechnet()
    {
        var ram = new Ram("Corsair", "Vengeance", 0m, 89m, 32, RamTyp.DDR4, 3200, 4);
        Assert.Equal(8, ram.KapazitaetProModulGb);
    }

    [Fact]
    public void RamDatensatz_OhneAnzahlModule_NutztStandardwert()
    {
        string json = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"Corsair\",\"Modell\":\"Vengeance\",\"Preis\":89,\"KapazitaetGb\":16,\"Typ\":0,\"TaktMhz\":3200}";
        var datensatz = JsonSerializer.Deserialize<RamDatensatz>(json)!;

        Assert.Equal(2, datensatz.ZuModell().AnzahlModule);
    }

    [Fact]
    public void MainboardDatensatz_OhneRamSteckplaetze_NutztStandardwert()
    {
        string atx = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"MSI\",\"Modell\":\"B550\",\"Preis\":150,\"Formfaktor\":0,\"Sockel\":0,\"RamTyp\":0}";
        var datensatz = JsonSerializer.Deserialize<MainboardDatensatz>(atx)!;
        Assert.Equal(4, datensatz.ZuModell().RamSteckplaetze);

        var miniItx = datensatz with { Formfaktor = Formfaktor.MiniITX };
        Assert.Equal(2, miniItx.ZuModell().RamSteckplaetze);
    }

    [Fact]
    public void AltesJsonMitPreis_WirdAlsVerkaufspreisGeladen()
    {
        string json = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"Corsair\",\"Modell\":\"Vengeance\",\"Preis\":89,\"KapazitaetGb\":16,\"Typ\":0,\"TaktMhz\":3200,\"AnzahlModule\":2}";
        var ram = JsonSerializer.Deserialize<RamDatensatz>(json)!.ZuModell();

        Assert.Equal(89m, ram.VerkaufsPreis);
        Assert.Equal(0m, ram.EinkaufsPreis);
    }

    [Fact]
    public void NeuesJsonMitBeidenPreisen_BehaeltEkUndVk()
    {
        string json = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"Corsair\",\"Modell\":\"Vengeance\",\"VerkaufsPreis\":89,\"EinkaufsPreis\":60,\"KapazitaetGb\":16,\"Typ\":0,\"TaktMhz\":3200,\"AnzahlModule\":2}";
        var ram = JsonSerializer.Deserialize<RamDatensatz>(json)!.ZuModell();

        Assert.Equal(89m, ram.VerkaufsPreis);
        Assert.Equal(60m, ram.EinkaufsPreis);
    }

    [Fact]
    public void Komponente_NegativerEinkaufspreis_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Ram("Corsair", "Vengeance", -1m, 89m, 16, RamTyp.DDR4, 3200, 2));
    }
}
