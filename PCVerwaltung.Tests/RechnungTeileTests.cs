using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class RechnungTeileTests
{
    private static CPU NeueCpu(int bestand = 10) => new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, null, bestand);
    private static Kunde NeuerKunde() => new Kunde("Muster", "12345", "Berlin");
    private static PC NeuerPc()
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
    }

    [Fact]
    public void Artikelposition_MengeNullWirftArgumentException()
    {
        var cpu = NeueCpu();
        Assert.Throws<ArgumentException>(() => new Artikelposition(cpu, 0, 200m));
    }

    [Fact]
    public void Artikelposition_SummeBerechnetKorrekt()
    {
        var cpu = NeueCpu();
        var pos = new Artikelposition(cpu, 3, 200m);
        Assert.Equal(600, pos.Summe);
    }

    [Fact]
    public void Rechnung_TeileRechnungOhnePC_EigenschaftenPruefen()
    {
        var kunde = NeuerKunde();
        var cpu = NeueCpu();
        var pos = new Artikelposition(cpu, 2, 200m);
        var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { pos });

        Assert.True(rechnung.IstTeileRechnung);
        Assert.Null(rechnung.PC);
        Assert.Equal(400, rechnung.Zwischensumme);
        Assert.Equal(400, rechnung.Bruttosumme);
        Assert.Single(rechnung.Positionen);
    }

    [Fact]
    public void Rechnung_OhnePcUndOhnePositionenWirftArgumentException()
    {
        var kunde = NeuerKunde();
        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, null));
    }

    [Fact]
    public void Rechnung_PcUndPositionenWirftArgumentException()
    {
        var kunde = NeuerKunde();
        var pc = NeuerPc();
        var cpu = NeueCpu();
        var pos = new Artikelposition(cpu, 1, 100m);
        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { pos }));
    }

    [Fact]
    public void Rechnung_NurPcIstTeileRechnungFalse()
    {
        var kunde = NeuerKunde();
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0, null, 0, 0, null);

        Assert.False(rechnung.IstTeileRechnung);
    }

    [Fact]
    public void Rechnung_TeileRechnungMitRabattBruttosumme360()
    {
        var kunde = NeuerKunde();
        var cpu = NeueCpu();
        var pos = new Artikelposition(cpu, 2, 200m);
        var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 10, null, 0, 0, new[] { pos });

        Assert.Equal(360, rechnung.Bruttosumme);
    }

    [Fact]
    public void Rechnung_StornoErstellen_EigenschaftenPruefen()
    {
        var kunde = NeuerKunde();
        var cpu = NeueCpu();
        var pos = new Artikelposition(cpu, 2, 200m);
        var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { pos });
        var storno = Rechnung.StornoErstellen(rechnung);

        Assert.True(storno.IstTeileRechnung);
        Assert.Equal(-400, storno.Zwischensumme);
        Assert.Single(storno.Positionen);
    }

    [Fact]
    public void Lagerpruefung_Fehlmengen_EinPosition()
    {
        var cpu = NeueCpu(5);
        var pos1 = new Artikelposition(cpu, 3, 200m);
        var pos2 = new Artikelposition(cpu, 4, 200m);
        var fehlmengen = Lagerpruefung.Fehlmengen(new[] { pos1, pos2 });

        Assert.Single(fehlmengen);
    }

    [Fact]
    public void Lagerpruefung_Fehlmengen_KeineFehlmengen()
    {
        var cpu = NeueCpu(7);
        var pos1 = new Artikelposition(cpu, 3, 200m);
        var pos2 = new Artikelposition(cpu, 4, 200m);
        var fehlmengen = Lagerpruefung.Fehlmengen(new[] { pos1, pos2 });

        Assert.Empty(fehlmengen);
    }

    [Fact]
    public void Lagerpruefung_Fehlmengen_GleichesTeilInZweiPositionen_SummiertMengen()
    {
        var cpu = NeueCpu(3);
        var fehlmengen = Lagerpruefung.Fehlmengen(new[] { new Artikelposition(cpu, 2, 200m), new Artikelposition(cpu, 2, 200m) });

        Assert.Single(fehlmengen);
        Assert.Contains("benötigt 4, vorhanden 3", fehlmengen.Single());
    }

    [Fact]
    public void Datenspeicher_AltdatensatzOhneArtikelpositionen_LiefertPcRechnung()
    {
        var kunde = NeuerKunde();
        var pc = NeuerPc();
        App.Kunden.Add(kunde);
        App.PCs.Add(pc);
        try
        {
            var json = $"{{\"Rechnungsnummer\":\"RE-2020-0001\",\"Datum\":\"2020-01-01T00:00:00\",\"KundeId\":\"{kunde.Id}\",\"PcId\":\"{pc.Id}\",\"Finanzierung\":0}}";
            var datensatz = System.Text.Json.JsonSerializer.Deserialize<PCVerwaltung.Persistenz.RechnungDatensatz>(json)!;
            var rechnung = PCVerwaltung.Persistenz.Datenspeicher.RechnungAusDatensatz(datensatz);

            Assert.False(rechnung.IstTeileRechnung);
            Assert.Same(pc, rechnung.PC);
            Assert.Empty(rechnung.Artikelpositionen);
        }
        finally
        {
            App.Kunden.Remove(kunde);
            App.PCs.Remove(pc);
        }
    }
}
