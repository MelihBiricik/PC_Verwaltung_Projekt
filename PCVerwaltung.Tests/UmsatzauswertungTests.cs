using PCVerwaltung.Classes;
using Xunit;
using System;
using System.Collections.Generic;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class UmsatzauswertungTests
{
    private PC NeuerPc()
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
    }

    private Rechnung RechnungAm(DateTime datum, string nummer)
    {
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), NeuerPc(), Finanzierung.Barkauf, nummer, datum);
    }

    [Fact]
    public void NachMonatGruppieren_LeereEingabe_GibtLeereListeZurueck()
    {
        var result = Umsatzauswertung.NachMonatGruppieren(new List<Rechnung>());
        Assert.Empty(result);
    }

    [Fact]
    public void NachMonatGruppieren_NullEingabe_WirftArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Umsatzauswertung.NachMonatGruppieren(null!));
    }

    [Fact]
    public void NachMonatGruppieren_ZweiRechnungenImSelbenMonat_GibtEineZeileMitAnzahl2UndSumme1280Zurueck()
    {
        var rechnung1 = RechnungAm(new DateTime(2026, 11, 1), "R1");
        var rechnung2 = RechnungAm(new DateTime(2026, 11, 2), "R2");
        var result = Umsatzauswertung.NachMonatGruppieren(new List<Rechnung> { rechnung1, rechnung2 });
        Assert.Single(result);
        Assert.Equal(2, result[0].AnzahlRechnungen);
        Assert.Equal(1280m, result[0].SummeBrutto);
    }

    [Fact]
    public void NachMonatGruppieren_RechnungenInDreiMonaten_SortiertNeuesteErst()
    {
        var r1 = RechnungAm(new DateTime(2026, 11, 1), "R1");
        var r2 = RechnungAm(new DateTime(2026, 10, 1), "R2");
        var r3 = RechnungAm(new DateTime(2025, 12, 1), "R3");
        var result = Umsatzauswertung.NachMonatGruppieren(new List<Rechnung> { r1, r2, r3 });
        Assert.Equal(3, result.Count);
        Assert.Equal(2026, result[0].Jahr);
        Assert.Equal(11, result[0].Monat);
        Assert.Equal(2026, result[1].Jahr);
        Assert.Equal(10, result[1].Monat);
        Assert.Equal(2025, result[2].Jahr);
        Assert.Equal(12, result[2].Monat);
    }

    [Fact]
    public void NachMonatGruppieren_MonatsnameIstFormatiertAlsJahrMonat()
    {
        var r1 = RechnungAm(new DateTime(2026, 11, 1), "R1");
        var result = Umsatzauswertung.NachMonatGruppieren(new List<Rechnung> { r1 });
        Assert.Single(result);
        Assert.Equal("11/2026", result[0].Monatsname);
    }

    [Fact]
    public void Gesamtsumme_LeereEingabe_GibtAnzahl0Zurueck()
    {
        var result = Umsatzauswertung.Gesamtsumme(new List<Monatsumsatz>());
        Assert.Equal(0, result.AnzahlRechnungen);
    }

    [Fact]
    public void Gesamtsumme_SummiertAnzahlUndBrutto()
    {
        var r1 = RechnungAm(new DateTime(2026, 11, 1), "R1");
        var r2 = RechnungAm(new DateTime(2026, 11, 2), "R2");
        var r3 = RechnungAm(new DateTime(2026, 10, 1), "R3");
        var grouped = Umsatzauswertung.NachMonatGruppieren(new List<Rechnung> { r1, r2, r3 });
        var result = Umsatzauswertung.Gesamtsumme(grouped);
        Assert.Equal(3, result.AnzahlRechnungen);
        Assert.Equal(1920m, result.SummeBrutto);
    }
}
