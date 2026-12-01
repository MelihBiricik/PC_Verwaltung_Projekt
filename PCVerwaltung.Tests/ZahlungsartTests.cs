using System;
using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class ZahlungsartTests
{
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

    private static Kunde NeuerKunde(Ranking ranking) => new Kunde("Muster", "12345", "Berlin", ranking: ranking);

    private static Firma NeueFirma() => new Firma("Test GmbH", "Musterstr. 1", "10115", "Berlin");

    private static string Json(string finanzierungWert) => $$"""
        {
            "Rechnungsnummer": "RE-2026-0001",
            "Datum": "2026-05-17T00:00:00",
            "KundeId": "00000000-0000-0000-0000-000000000001",
            "PcId": "00000000-0000-0000-0000-000000000002",
            "Finanzierung": {{finanzierungWert}}
        }
        """;

    [Fact]
    public void Barkauf_Prime_Rabatt14Prozent()
    {
        var kunde = NeuerKunde(Ranking.PRIME);
        var pc = NeuerPc();
        var firma = NeueFirma();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Barkauf, firma);

        Assert.Equal(14, rechnung.RabattProzent);
        Assert.Equal(0, rechnung.Jahreszins);
        Assert.Equal(0, rechnung.LaufzeitMonate);
        Assert.Equal(rechnung.Bruttosumme, rechnung.Endpreis);
        Assert.Equal(0, rechnung.MonatlicheRate);
    }

    [Fact]
    public void Barkauf_Standard_Rabatt5Prozent()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Barkauf, NeueFirma());

        Assert.Equal(5, rechnung.RabattProzent);
    }

    [Fact]
    public void Barkauf_Low_KeinRabatt()
    {
        var kunde = NeuerKunde(Ranking.LOW);
        var pc = NeuerPc();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Barkauf, NeueFirma());

        Assert.Equal(0, rechnung.RabattProzent);
    }

    [Fact]
    public void Finanzierung_Standard_KeinRabattMitFirmaKonditionen()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();
        var firma = NeueFirma();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Finanzierung, firma);

        Assert.Equal(0, rechnung.RabattProzent);
        Assert.Equal(5.9m, rechnung.Jahreszins);
        Assert.Equal(24, rechnung.LaufzeitMonate);
        Assert.True(rechnung.IstFinanzierung);
        Assert.Equal(640m, rechnung.Bruttosumme);
        Assert.Equal(rechnung.MonatlicheRate * 24, rechnung.Endpreis);
        Assert.True(rechnung.Endpreis - 640m > 0);
    }

    [Fact]
    public void Finanzierung_EigeneLaufzeit()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Finanzierung, NeueFirma(), laufzeitMonate: 12);

        Assert.Equal(12, rechnung.LaufzeitMonate);
    }

    [Fact]
    public void Finanzierung_LowKunde_WirftArgumentException()
    {
        var kunde = NeuerKunde(Ranking.LOW);
        var pc = NeuerPc();

        Assert.Throws<ArgumentException>(() => Rechnung.Neu(kunde, pc, Finanzierung.Finanzierung, NeueFirma()));
        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, pc, Finanzierung.Finanzierung, 1, 0, null, 5.9m, 24));
    }

    [Fact]
    public void Finanzierung_UngueltigeLaufzeit_Wirft()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();

        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, pc, Finanzierung.Finanzierung, 1, 0, null, 5.9m, 0));
        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, pc, Finanzierung.Finanzierung, 1, 0, null, 5.9m, 121));
    }

    [Fact]
    public void Finanzierung_NegativerZins_Wirft()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();

        Assert.Throws<ArgumentException>(() => new Rechnung(kunde, pc, Finanzierung.Finanzierung, 24, 0, null, -1m, 24));
    }

    [Fact]
    public void Ratenrechner_NullZins_TeiltBetragDurchLaufzeit()
    {
        var rate = Ratenrechner.MonatlicheRate(1200m, 0m, 12);
        Assert.Equal(100m, rate);
        Assert.Equal(1200m, Ratenrechner.Endpreis(1200m, 0m, 12));
        Assert.Equal(0m, Ratenrechner.Zinsanteil(1200m, 0m, 12));
    }

    [Fact]
    public void Ratenrechner_MitZins()
    {
        var rate = Ratenrechner.MonatlicheRate(1200m, 6m, 12);
        Assert.Equal(103.28m, rate);
        Assert.Equal(1239.36m, Ratenrechner.Endpreis(1200m, 6m, 12));
        Assert.Equal(39.36m, Ratenrechner.Zinsanteil(1200m, 6m, 12));
    }

    [Fact]
    public void Ratenrechner_UngueltigeLaufzeit_Wirft()
    {
        Assert.Throws<ArgumentException>(() => Ratenrechner.MonatlicheRate(1200m, 0m, 0));
    }

    [Fact]
    public void Storno_UebernimmtKonditionen()
    {
        var kunde = NeuerKunde(Ranking.STANDARD);
        var pc = NeuerPc();
        var firma = NeueFirma();
        var rechnung = Rechnung.Neu(kunde, pc, Finanzierung.Finanzierung, firma);
        var storno = Rechnung.StornoErstellen(rechnung);

        Assert.Equal(rechnung.Finanzierung, storno.Finanzierung);
        Assert.Equal(rechnung.Jahreszins, storno.Jahreszins);
        Assert.Equal(rechnung.LaufzeitMonate, storno.LaufzeitMonate);
        Assert.Equal(rechnung.RabattProzent, storno.RabattProzent);
    }

    [Fact]
    public void AltdatenJson_Ratenzahlung_LaedtAlsFinanzierung()
    {
        var json = Json("\"Ratenzahlung\"");
        var datensatz = JsonSerializer.Deserialize<RechnungDatensatz>(json);
        Assert.Equal(Finanzierung.Finanzierung, datensatz!.Finanzierung);
    }

    [Fact]
    public void AltdatenJson_Rechnung_LaedtAlsBarkauf()
    {
        var json = Json("\"Rechnung\"");
        var datensatz = JsonSerializer.Deserialize<RechnungDatensatz>(json);
        Assert.Equal(Finanzierung.Barkauf, datensatz!.Finanzierung);
    }

    [Fact]
    public void AltdatenJson_Bar_LaedtAlsBarkauf()
    {
        var json = Json("\"Bar\"");
        var datensatz = JsonSerializer.Deserialize<RechnungDatensatz>(json);
        Assert.Equal(Finanzierung.Barkauf, datensatz!.Finanzierung);
    }

    [Fact]
    public void AltdatenJson_ZahlungsartNummer_LaedtAlsFinanzierung()
    {
        var json = Json("3");
        var datensatz = JsonSerializer.Deserialize<RechnungDatensatz>(json);
        Assert.Equal(Finanzierung.Finanzierung, datensatz!.Finanzierung);
    }

    [Fact]
    public void Altrechnung_Finanzierung_BehaeltGespeicherterRabatt()
    {
        var rechnung = new Rechnung(NeuerKunde(Ranking.STANDARD), NeuerPc(), Finanzierung.Finanzierung,
            "RE-2020-0001", new DateTime(2020, 1, 1), 1, 7m, null, null, 5m, 24);

        Assert.Equal(7m, rechnung.RabattProzent);
    }

    [Fact]
    public void Altrechnung_Finanzierung_FuerLowKundeLaedt()
    {
        var rechnung = new Rechnung(NeuerKunde(Ranking.LOW), NeuerPc(), Finanzierung.Finanzierung,
            "RE-2020-0002", new DateTime(2020, 1, 1), 1, 0m, null, null, 5m, 24);

        Assert.True(rechnung.IstFinanzierung);
    }

    [Fact]
    public void Storno_FinanzierteRechnung_FuerNunLowKundeFunktioniert()
    {
        // Kunde ist inzwischen LOW, die Rechnung wurde frueher als Finanzierung erstellt
        var original = new Rechnung(NeuerKunde(Ranking.LOW), NeuerPc(), Finanzierung.Finanzierung,
            "RE-2020-0003", new DateTime(2020, 1, 1), 1, 0m, null, null, 5m, 24);

        var storno = Rechnung.StornoErstellen(original);

        Assert.True(storno.IstStorno);
        Assert.Equal(original.Jahreszins, storno.Jahreszins);
        Assert.Equal(-original.MonatlicheRate, storno.MonatlicheRate);
    }
}
