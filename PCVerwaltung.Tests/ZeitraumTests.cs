using System;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class ZeitraumTests
{
    private static readonly DateTime Heute = new(2026, 12, 06);

    [Fact]
    public void DiesesJahr_Bounds_Gibt_Korrektes_Jahr_Zuruck()
    {
        // Arrange
        var expectedVon = new DateTime(2026, 1, 1);
        var expectedBis = new DateTime(2026, 12, 31);

        // Act
        var zeitraum = Zeitraum.Aus(ZeitraumVoreinstellung.DiesesJahr, Heute);

        // Assert
        Assert.Equal(expectedVon, zeitraum.Von);
        Assert.Equal(expectedBis, zeitraum.Bis);
    }

    [Fact]
    public void Letzte12Monate_Gibt_Korrekten_Zeitraum_Zuruck()
    {
        // Arrange
        var expectedVon = new DateTime(2026, 1, 1);
        var expectedBis = Heute.Date; // 2026-12-06

        // Act
        var zeitraum = Zeitraum.Aus(ZeitraumVoreinstellung.Letzte12Monate, Heute);

        // Assert
        Assert.Equal(expectedVon, zeitraum.Von);
        Assert.Equal(expectedBis, zeitraum.Bis);
    }

    [Fact]
    public void Gesamt_VonUndBisNull_Enthaelt_Jedes_Datum()
    {
        // Arrange
        var zeitraum = Zeitraum.Aus(ZeitraumVoreinstellung.Gesamt, Heute);

        // Act & Assert
        Assert.True(zeitraum.Enthaelt(new DateTime(2000, 1, 1)));
        Assert.True(zeitraum.Enthaelt(new DateTime(2026, 12, 6)));
        Assert.True(zeitraum.Enthaelt(new DateTime(2100, 12, 31)));
    }

    [Fact]
    public void Enthaelt_Inklusive_Grenzen()
    {
        // Arrange
        var zeitraum = new Zeitraum(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31));

        // Act & Assert
        Assert.True(zeitraum.Enthaelt(new DateTime(2026, 1, 1))); // Start
        Assert.True(zeitraum.Enthaelt(new DateTime(2026, 12, 31))); // End
    }

    [Fact]
    public void Enthaelt_Außerhalb_Grenzen()
    {
        // Arrange
        var zeitraum = new Zeitraum(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31));

        // Act & Assert
        Assert.False(zeitraum.Enthaelt(new DateTime(2025, 12, 31))); // Before
        Assert.False(zeitraum.Enthaelt(new DateTime(2027, 1, 1))); // After
    }

    [Fact]
    public void VonNachBis_Wirft_ArgumentException()
    {
        // Arrange
        var von = new DateTime(2026, 12, 31);
        var bis = new DateTime(2026, 1, 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Zeitraum(von, bis));
    }
}
