using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using System.Text.Json;

namespace PCVerwaltung.Tests;

public class BestandTests
{
    [Fact]
    public void Konstruktor_NegativerBestand_WirftException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, -1));
    }

    [Fact]
    public void Konstruktor_StandardBestandIstNull()
    {
        // Arrange & Act
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);

        // Assert
        Assert.Equal(0, cpu.Bestand);
    }

    [Fact]
    public void Konstruktor_UebernimmtBestand()
    {
        // Arrange
        int expectedBestand = 5;

        // Act
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, expectedBestand);

        // Assert
        Assert.Equal(expectedBestand, cpu.Bestand);
    }

    [Fact]
    public void Entnehmen_ReduziertBestand()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 10);

        // Act
        cpu.Entnehmen(3);

        // Assert
        Assert.Equal(7, cpu.Bestand);
    }

    [Fact]
    public void Entnehmen_ZuVielEntnommen_WirftExceptionUndBestandBleibt()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 5);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => cpu.Entnehmen(10));
        Assert.Equal(5, cpu.Bestand); // Bestand bleibt gleich
    }

    [Fact]
    public void Entnehmen_MengeNull_WirftException()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 5);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => cpu.Entnehmen(0));
    }

    [Fact]
    public void Zubuchen_ErhoehtBestand()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 5);

        // Act
        cpu.Zubuchen(3);

        // Assert
        Assert.Equal(8, cpu.Bestand);
    }

    [Fact]
    public void Zubuchen_NegativeMenge_WirftException()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 5);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => cpu.Zubuchen(-5));
    }

    [Fact]
    public void Persistenz_Rundlauf_BehaeltBestand()
    {
        // Arrange
        var originalCpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 42);
        var dto = CpuDatensatz.AusModell(originalCpu);
        string json = JsonSerializer.Serialize(dto);
        var deserializedDto = JsonSerializer.Deserialize<CpuDatensatz>(json)!;
        var restoredCpu = deserializedDto.ZuModell();

        // Assert
        Assert.Equal(originalCpu.Bestand, restoredCpu.Bestand);
    }

    [Fact]
    public void Persistenz_AlteJsonOhneBestand_LaedtMitBestandNull()
    {
        // Arrange
        string json = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"AMD\",\"Modell\":\"5600X\",\"VerkaufsPreis\":199,\"Taktfrequenz\":3.7,\"Sockel\":0,\"EinkaufsPreis\":159}";
        var deserializedDto = JsonSerializer.Deserialize<CpuDatensatz>(json)!;
        var restoredCpu = deserializedDto.ZuModell();

        // Assert
        Assert.Equal(0, restoredCpu.Bestand);
    }

    [Fact]
    public void Netzteil_BestandIst3()
    {
        // Arrange & Act
        var nt = new Netzteil("be quiet!", "Pure Power", 72m, 90m, 650, Effizienz.Gold, null, 3);

        // Assert
        Assert.Equal(3, nt.Bestand);
    }
}
