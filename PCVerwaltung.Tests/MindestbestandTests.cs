using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using System.Text.Json;

namespace PCVerwaltung.Tests;

public class MindestbestandTests
{
    [Fact]
    public void Konstruktor_NegativerMindestbestand_WirftException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0, -1));
    }

    [Fact]
    public void Konstruktor_StandardMindestbestandIstNull()
    {
        // Arrange & Act
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0, 0);

        // Assert
        Assert.Equal(0, cpu.Mindestbestand);
    }

    [Fact]
    public void UnterMindestbestand_WahrWennBestandKleinerAlsMindestbestand()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 2, 5);

        // Act & Assert
        Assert.True(cpu.UnterMindestbestand);
    }

    [Fact]
    public void UnterMindestbestand_FalschWennBestandGleichMindestbestand()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 5, 5);

        // Act & Assert
        Assert.False(cpu.UnterMindestbestand);
    }

    [Fact]
    public void UnterMindestbestand_FalschWennBeideNull()
    {
        // Arrange
        var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0, 0);

        // Act & Assert
        Assert.False(cpu.UnterMindestbestand);
    }

    [Fact]
    public void Persistenz_Rundlauf_BehaeltMindestbestand()
    {
        // Arrange
        var originalCpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0, 4);
        var dto = CpuDatensatz.AusModell(originalCpu);
        string json = JsonSerializer.Serialize(dto);
        var deserializedDto = JsonSerializer.Deserialize<CpuDatensatz>(json)!;
        var restoredCpu = deserializedDto.ZuModell();

        // Assert
        Assert.Equal(4, restoredCpu.Mindestbestand);
    }

    [Fact]
    public void Persistenz_AlteJsonOhneMindestbestand_LaedtMitMindestbestandNull()
    {
        // Arrange
        string json = "{\"Id\":\"00000000-0000-0000-0000-000000000000\",\"Hersteller\":\"AMD\",\"Modell\":\"5600X\",\"VerkaufsPreis\":199,\"Taktfrequenz\":3.7,\"Sockel\":0,\"EinkaufsPreis\":159}";
        var deserializedDto = JsonSerializer.Deserialize<CpuDatensatz>(json)!;
        var restoredCpu = deserializedDto.ZuModell();

        // Assert
        Assert.Equal(0, restoredCpu.Mindestbestand);
    }
}
