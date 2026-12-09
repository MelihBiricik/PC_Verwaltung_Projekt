using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class GewinnberechnungTests
{
    private static Kunde NeuerKunde() => new Kunde("Muster", "12345", "Berlin");

    private static CPU NeueCpu() => new CPU("AMD", "5600X", 150m, 200m, 3.7, SockelTyp.AM4);

    private static PC NeuerPc()
    {
        var gehaeuse = new Case("NZXT", "H5", 60m, 100m, Formfaktor.ATX);
        var cpu = NeueCpu();
        var mainboard = new Mainboard("MSI", "B550", 40m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 50m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 40m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 60m, 90m, 650, Effizienz.Gold);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
    }

    private static Rechnung NeueTeileRechnung(CPU cpu) =>
        new Rechnung(NeuerKunde(), null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new List<Artikelposition> { new Artikelposition(cpu, 2, 200m) });

    [Fact]
    public void NeueTeileRechnung_SpeichertEinkaufspreis()
    {
        var cpu = NeueCpu();
        var r = NeueTeileRechnung(cpu);

        Assert.Equal(150m, r.Artikelpositionen[0].EinkaufsPreis);
        Assert.False(Gewinnberechnung.IstGeschaetzt(r));
        Assert.Equal(r.Nettosumme - 300m, Gewinnberechnung.Gewinn(r));
    }

    [Fact]
    public void SpaetereEkAenderung_AendertGewinnNichtMehr()
    {
        var cpu = NeueCpu();
        var r = NeueTeileRechnung(cpu);
        decimal vorher = Gewinnberechnung.Gewinn(r);

        cpu.EinkaufspreisAendern(180m);

        Assert.Equal(vorher, Gewinnberechnung.Gewinn(r));
    }

    [Fact]
    public void AlteTeileRechnung_OhneEk_IstGeschaetzt()
    {
        var cpu = NeueCpu();
        var r = new Rechnung(NeuerKunde(), null, Finanzierung.Barkauf, "RE-2020-0001", new DateTime(2020, 1, 1), 1, 0m, null, null, 0m, 0,
            new List<Artikelposition> { new Artikelposition(cpu, 1, 200m) });

        Assert.True(Gewinnberechnung.IstGeschaetzt(r));
        Assert.Equal(r.Nettosumme - cpu.EinkaufsPreis, Gewinnberechnung.Gewinn(r));
    }

    [Fact]
    public void Storno_WirdMitNegativemVorzeichenVerrechnet()
    {
        var original = NeueTeileRechnung(NeueCpu());
        var storno = Rechnung.StornoErstellen(original);

        Assert.Equal(-Gewinnberechnung.Gewinn(original), Gewinnberechnung.Gewinn(storno));
        Assert.False(Gewinnberechnung.IstGeschaetzt(storno));
    }

    [Fact]
    public void NeueRechnung_Pc_SpeichertSummeDerEinkaufspreise()
    {
        var r = new Rechnung(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf, 2);

        Assert.Equal(400m, r.PcEinkaufsPreis);
        Assert.Equal(r.Nettosumme - 800m, Gewinnberechnung.Gewinn(r));
        Assert.False(Gewinnberechnung.IstGeschaetzt(r));
    }

    [Fact]
    public void AltePcRechnung_OhneEk_IstGeschaetzt()
    {
        var r = new Rechnung(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf, "RE-2020-0002", new DateTime(2020, 1, 1));

        Assert.Null(r.PcEinkaufsPreis);
        Assert.True(Gewinnberechnung.IstGeschaetzt(r));
    }

    [Fact]
    public void NachMonat_VerrechnetStornoNetto()
    {
        var original = NeueTeileRechnung(NeueCpu());
        var storno = Rechnung.StornoErstellen(original);

        var monate = Gewinnberechnung.NachMonat(new List<Rechnung> { original, storno });

        Assert.Single(monate);
        Assert.Equal(0m, monate[0].Gewinn);
    }

    [Fact]
    public void Zeilen_SummeEntsprichtMonatssumme()
    {
        var liste = new List<Rechnung> { NeueTeileRechnung(NeueCpu()), new Rechnung(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf, 2) };

        decimal summeZeilen = 0m;
        foreach (var z in Gewinnberechnung.Zeilen(liste)) summeZeilen += z.Gewinn;
        decimal summeMonate = 0m;
        foreach (var m in Gewinnberechnung.NachMonat(liste)) summeMonate += m.Gewinn;

        Assert.Equal(summeZeilen, summeMonate);
    }

    [Fact]
    public void Marge_BeiVerkaufspreisNull_IstNullProzent()
    {
        Assert.Equal(0m, Gewinnberechnung.Marge(0m, 50m));
        Assert.Equal(25m, Gewinnberechnung.Marge(200m, 50m));
    }

    [Fact]
    public void NachMonat_SortiertUeberJahreshinwegChronologisch()
    {
        var kunde = NeuerKunde();
        var cpu = NeueCpu();
        var positionen = new List<Artikelposition> { new Artikelposition(cpu, 1, 200m, 150m) };
        var jan = new Rechnung(kunde, null, Finanzierung.Barkauf, "RE-2026-0001", new DateTime(2026, 1, 10), 1, 0m, null, null, 0m, 0, positionen);
        var dez = new Rechnung(kunde, null, Finanzierung.Barkauf, "RE-2025-0001", new DateTime(2025, 12, 10), 1, 0m, null, null, 0m, 0, positionen);

        var monate = Gewinnberechnung.NachMonat(new List<Rechnung> { jan, dez });

        Assert.Equal(2, monate.Count);
        Assert.Equal((2025, 12), (monate[0].Jahr, monate[0].Monat));
        Assert.Equal((2026, 1), (monate[1].Jahr, monate[1].Monat));
    }

    [Fact]
    public void Zeile_BeiVerkaufspreisNull_HatMargeNull()
    {
        var r = new Rechnung(NeuerKunde(), null, Finanzierung.Barkauf, 1, 100m, null, 0, 0, new List<Artikelposition> { new Artikelposition(NeueCpu(), 1, 200m) });

        var zeile = Gewinnberechnung.Zeile(r);

        Assert.Equal(0m, zeile.Verkaufspreis);
        Assert.Equal(0m, zeile.Marge);
    }

    [Fact]
    public void Zeilen_MarkierenGeschaetzteRechnungenNurBeiFehlendemEk()
    {
        var cpu = NeueCpu();
        var alt = new Rechnung(NeuerKunde(), null, Finanzierung.Barkauf, "RE-2020-0001", new DateTime(2020, 1, 1), 1, 0m, null, null, 0m, 0,
            new List<Artikelposition> { new Artikelposition(cpu, 1, 200m) });
        var neu = NeueTeileRechnung(cpu);

        var zeilen = Gewinnberechnung.Zeilen(new List<Rechnung> { alt, neu });

        Assert.True(zeilen.Find(z => z.Nummer == alt.Rechnungsnummer)!.IstGeschaetzt);
        Assert.False(zeilen.Find(z => z.Nummer == neu.Rechnungsnummer)!.IstGeschaetzt);
    }
}
