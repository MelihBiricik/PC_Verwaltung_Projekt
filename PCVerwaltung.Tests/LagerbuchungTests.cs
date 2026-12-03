using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class LagerbuchungTests : System.IDisposable
{
    private readonly System.Action _urspruenglicheSpeicheraktion = Lagerbuchung.Speicheraktion;

    public void Dispose()
    {
        Lagerbuchung.Speicheraktion = _urspruenglicheSpeicheraktion;
    }

    public LagerbuchungTests()
    {
        Lagerbuchung.Speicheraktion = () => { };
    }

    private static CPU NeueCpu(int bestand) => new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, bestand);

    private static List<Lagerbewegung> Bewegungen(Komponente teil) =>
        App.Lagerbewegungen.Where(b => b.KomponenteId == teil.Id).ToList();

    [Fact]
    public void Zubuchen_ErhoehtBestandUndProtokolliert()
    {
        var cpu = NeueCpu(1);

        Lagerbuchung.Zubuchen(cpu, 3, Lagergrund.Zubuchung);

        var bewegung = Assert.Single(Bewegungen(cpu));
        Assert.Equal(4, cpu.Bestand);
        Assert.Equal(3, bewegung.Menge);
        Assert.Equal(Lagergrund.Zubuchung, bewegung.Grund);
    }

    [Fact]
    public void Entnehmen_SenktBestandUndProtokolliertNegativ()
    {
        var cpu = NeueCpu(5);

        Lagerbuchung.Entnehmen(cpu, 2, Lagergrund.Rechnung, "R-1");

        var bewegung = Assert.Single(Bewegungen(cpu));
        Assert.Equal(3, cpu.Bestand);
        Assert.Equal(-2, bewegung.Menge);
        Assert.Equal(Lagergrund.Rechnung, bewegung.Grund);
        Assert.Equal("R-1", bewegung.Referenz);
    }

    [Fact]
    public void Entnehmen_UeberBestand_WirftUndKeineBewegung()
    {
        var cpu = NeueCpu(1);

        Assert.Throws<ArgumentException>(() => Lagerbuchung.Entnehmen(cpu, 2, Lagergrund.Rechnung, "R-1"));

        Assert.Equal(1, cpu.Bestand);
        Assert.Empty(Bewegungen(cpu));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Korrigieren_OhneBemerkung_WirftException(string? bemerkung)
    {
        var cpu = NeueCpu(5);

        Assert.Throws<ArgumentException>(() => Lagerbuchung.Korrigieren(cpu, 2, bemerkung));

        Assert.Equal(5, cpu.Bestand);
        Assert.Empty(Bewegungen(cpu));
    }

    [Fact]
    public void Korrigieren_MitBemerkung_ProtokolliertDifferenz()
    {
        var cpu = NeueCpu(5);

        Lagerbuchung.Korrigieren(cpu, 2, "Inventur");

        var bewegung = Assert.Single(Bewegungen(cpu));
        Assert.Equal(2, cpu.Bestand);
        Assert.Equal(-3, bewegung.Menge);
        Assert.Equal(Lagergrund.Korrektur, bewegung.Grund);
        Assert.Equal("Inventur", bewegung.Bemerkung);
    }

    [Fact]
    public void Korrigieren_GleicherBestand_KeineBewegung()
    {
        var cpu = NeueCpu(5);

        Lagerbuchung.Korrigieren(cpu, 5, "Inventur");

        Assert.Empty(Bewegungen(cpu));
    }

    [Fact]
    public void BestandImFormular_Neu_MitBestand_ProtokolliertAnfangsbestand()
    {
        var cpu = NeueCpu(4);

        Lagerbuchung.BestandImFormularProtokollieren(cpu, null);

        var bewegung = Assert.Single(Bewegungen(cpu));
        Assert.Equal(4, bewegung.Menge);
        Assert.Equal(Lagergrund.Anfangsbestand, bewegung.Grund);
    }

    [Fact]
    public void BestandImFormular_Neu_OhneBestand_KeineBewegung()
    {
        var cpu = NeueCpu(0);

        Lagerbuchung.BestandImFormularProtokollieren(cpu, null);

        Assert.Empty(Bewegungen(cpu));
    }

    [Fact]
    public void BestandImFormular_Bearbeitet_ProtokolliertKorrekturMitBemerkung()
    {
        var cpu = NeueCpu(8);

        Lagerbuchung.BestandImFormularProtokollieren(cpu, 5);

        var bewegung = Assert.Single(Bewegungen(cpu));
        Assert.Equal(3, bewegung.Menge);
        Assert.Equal(Lagergrund.Korrektur, bewegung.Grund);
        Assert.Equal("Bestand im Formular geändert", bewegung.Bemerkung);
    }

    [Fact]
    public void BestandImFormular_Bearbeitet_GleicherBestand_KeineBewegung()
    {
        var cpu = NeueCpu(5);

        Lagerbuchung.BestandImFormularProtokollieren(cpu, 5);

        Assert.Empty(Bewegungen(cpu));
    }
}

public class LagerbewegungTests
{
    [Fact]
    public void Konstruktor_MengeNull_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Lagerbewegung(DateTime.Now, Guid.NewGuid(), "CPU", 0, Lagergrund.Zubuchung));
    }

    [Fact]
    public void Konstruktor_LeereTeilbezeichnung_WirftException()
    {
        Assert.Throws<ArgumentException>(() => new Lagerbewegung(DateTime.Now, Guid.NewGuid(), " ", 1, Lagergrund.Zubuchung));
    }

    [Fact]
    public void Datensatz_RundreiseBehaeltWerte()
    {
        var original = new Lagerbewegung(new DateTime(2026, 1, 2, 3, 4, 5), Guid.NewGuid(), "AMD 5600X", -2, Lagergrund.Rechnung, "R-1", "Test");

        var kopie = LagerbewegungDatensatz.AusModell(original).ZuModell();

        Assert.Equal(original.Datum, kopie.Datum);
        Assert.Equal(original.KomponenteId, kopie.KomponenteId);
        Assert.Equal(original.Teilbezeichnung, kopie.Teilbezeichnung);
        Assert.Equal(original.Menge, kopie.Menge);
        Assert.Equal(original.Grund, kopie.Grund);
        Assert.Equal(original.Referenz, kopie.Referenz);
        Assert.Equal(original.Bemerkung, kopie.Bemerkung);
    }
}
