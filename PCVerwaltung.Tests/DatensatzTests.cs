using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class DatensatzTests
{
    // Serialisiert nach JSON und liest wieder ein (ohne Dateisystem).
    private static T Rundlauf<T>(T wert)
    {
        string json = JsonSerializer.Serialize(wert);
        return JsonSerializer.Deserialize<T>(json)!;
    }

    private static Case NeuesGehaeuse() => new("NZXT", "H5", 79m, 99m, Formfaktor.ATX);
    private static CPU NeueCpu() => new("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4);
    private static Mainboard NeuesMainboard() => new("MSI", "B550", 120m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
    private static Ram NeuerRam() => new("Corsair", "Vengeance", 71m, 89m, 16, RamTyp.DDR4, 3200, 2);
    private static SSD NeueSsd() => new("Samsung", "980", 56m, 70m, 1000, SsdSchnittstelle.NVMe);
    private static Netzteil NeuesNetzteil() => new("be quiet!", "Pure Power", 72m, 90m, 650, Effizienz.Gold);
    private static Kunde NeuerKunde() => new("Muster", "12345", "Berlin", "Max", "Hauptstr. 1", "max@example.de", "0301234");

    private static PC NeuerPc() => new(NeuesGehaeuse(), NeueCpu(), NeuesMainboard(), NeuerRam(), NeueSsd(), NeuesNetzteil(), 50m, "Test-PC");

    [Fact]
    public void Gehaeuse_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeuesGehaeuse();
        var zurueck = Rundlauf(GehaeuseDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.Formfaktor, zurueck.Formfaktor);
    }

    [Fact]
    public void Cpu_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeueCpu();
        var zurueck = Rundlauf(CpuDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.Taktfrequenz, zurueck.Taktfrequenz);
        Assert.Equal(original.Sockel, zurueck.Sockel);
    }

    [Fact]
    public void Mainboard_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeuesMainboard();
        var zurueck = Rundlauf(MainboardDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.Formfaktor, zurueck.Formfaktor);
        Assert.Equal(original.Sockel, zurueck.Sockel);
        Assert.Equal(original.RamTyp, zurueck.RamTyp);
    }

    [Fact]
    public void Ram_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeuerRam();
        var zurueck = Rundlauf(RamDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.KapazitaetGb, zurueck.KapazitaetGb);
        Assert.Equal(original.Typ, zurueck.Typ);
        Assert.Equal(original.TaktMhz, zurueck.TaktMhz);
    }

    [Fact]
    public void Ssd_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeueSsd();
        var zurueck = Rundlauf(SsdDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.KapazitaetGb, zurueck.KapazitaetGb);
        Assert.Equal(original.Schnittstelle, zurueck.Schnittstelle);
    }

    [Fact]
    public void Netzteil_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeuesNetzteil();
        var zurueck = Rundlauf(NetzteilDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Hersteller, zurueck.Hersteller);
        Assert.Equal(original.Modell, zurueck.Modell);
        Assert.Equal(original.EinkaufsPreis, zurueck.EinkaufsPreis);
        Assert.Equal(original.VerkaufsPreis, zurueck.VerkaufsPreis);
        Assert.Equal(original.LeistungWatt, zurueck.LeistungWatt);
        Assert.Equal(original.Zertifizierung, zurueck.Zertifizierung);
    }

    [Fact]
    public void Kunde_Rundlauf_BehaeltIdUndWerte()
    {
        var original = NeuerKunde();
        var zurueck = Rundlauf(KundeDatensatz.AusModell(original)).ZuModell();
        Assert.Equal(original.Id, zurueck.Id);
        Assert.Equal(original.Nachname, zurueck.Nachname);
        Assert.Equal(original.Plz, zurueck.Plz);
        Assert.Equal(original.Ort, zurueck.Ort);
        Assert.Equal(original.Vorname, zurueck.Vorname);
        Assert.Equal(original.Strasse, zurueck.Strasse);
        Assert.Equal(original.Email, zurueck.Email);
        Assert.Equal(original.Telefon, zurueck.Telefon);
    }

    [Fact]
    public void Pc_Rundlauf_BehaeltIdsUndMontagepauschale()
    {
        var pc = NeuerPc();
        var datensatz = PcDatensatz.AusModell(pc);
        var zurueck = Rundlauf(datensatz);
        Assert.Equal(datensatz, zurueck);
        Assert.Equal(pc.Id, zurueck.Id);
        Assert.Equal(pc.Case.Id, zurueck.CaseId);
        Assert.Equal(pc.Cpu.Id, zurueck.CpuId);
        Assert.Equal(pc.Mainboard.Id, zurueck.MainboardId);
        Assert.Equal(pc.Ram.Id, zurueck.RamId);
        Assert.Equal(pc.Ssd.Id, zurueck.SsdId);
        Assert.Equal(pc.Netzteil.Id, zurueck.NetzteilId);
        Assert.Equal(50m, zurueck.Montagepauschale);
    }

    [Fact]
    public void Rechnung_Rundlauf_BehaeltNummerDatumUndIds()
    {
        var kunde = NeuerKunde();
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, "RE-2026-0001", new DateTime(2026, 5, 17));
        var datensatz = RechnungDatensatz.AusModell(rechnung);
        var zurueck = Rundlauf(datensatz);
        Assert.True((datensatz.Artikelpositionen ?? new()).SequenceEqual(zurueck.Artikelpositionen ?? new()));
        Assert.Equal(datensatz with { Artikelpositionen = null }, zurueck with { Artikelpositionen = null });
        Assert.Equal("RE-2026-0001", zurueck.Rechnungsnummer);
        Assert.Equal(new DateTime(2026, 5, 17), zurueck.Datum);
        Assert.Equal(kunde.Id, zurueck.KundeId);
        Assert.Equal(pc.Id, zurueck.PcId);
        Assert.Equal(Finanzierung.Barkauf, zurueck.Finanzierung);
    }

    [Fact]
    public void Rechnung_AlterDatensatzOhneNeueFelder_HatStandardwerte()
    {
        var datensatz = System.Text.Json.JsonSerializer.Deserialize<RechnungDatensatz>(
            "{\"Rechnungsnummer\":\"RE-2026-0001\",\"Datum\":\"2026-05-17T00:00:00\",\"KundeId\":\"00000000-0000-0000-0000-000000000001\",\"PcId\":\"00000000-0000-0000-0000-000000000002\",\"Finanzierung\":0}");
        Assert.NotNull(datensatz);
        Assert.Equal(1, datensatz!.Anzahl);
        Assert.Equal(0m, datensatz.RabattProzent);
        Assert.Null(datensatz.Faellig);
    }

    [Fact]
    public void Kunde_StandardRanking_IstStandard()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin");
        Assert.Equal(Ranking.STANDARD, kunde.Ranking);
    }

    [Fact]
    public void Kunde_Rundlauf_BehaeltRanking()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "", "", Ranking.PRIME);
        var datensatz = KundeDatensatz.AusModell(kunde);
        var result = Rundlauf(datensatz).ZuModell();
        Assert.Equal(Ranking.PRIME, result.Ranking);
    }

    [Fact]
    public void Kunde_AlterDatensatzOhneRanking_LaedtMitStandard()
    {
        var json = "{\"Id\":\"00000000-0000-0000-0000-000000000001\",\"Vorname\":\"Max\",\"Nachname\":\"Muster\",\"Strasse\":\"\",\"Plz\":\"12345\",\"Ort\":\"Berlin\",\"Email\":\"\",\"Telefon\":\"\"}";
        var datensatz = System.Text.Json.JsonSerializer.Deserialize<KundeDatensatz>(json);
        Assert.NotNull(datensatz);
        var kunde = Rundlauf(datensatz).ZuModell();
        Assert.Equal(Ranking.STANDARD, kunde.Ranking);
    }

    [Fact]
    public void Komponente_GeschriebeneJson_EnthaeltKeinFeldPreis()
    {
        // Serialisiere Gehaeuse
        var jsonGehaeuse = System.Text.Json.JsonSerializer.Serialize(GehaeuseDatensatz.AusModell(NeuesGehaeuse()));
        Assert.DoesNotContain("\"Preis\"", jsonGehaeuse);
        Assert.Contains("VerkaufsPreis", jsonGehaeuse);

        // Serialisiere Cpu
        var jsonCpu = System.Text.Json.JsonSerializer.Serialize(CpuDatensatz.AusModell(NeueCpu()));
        Assert.DoesNotContain("\"Preis\"", jsonCpu);

        // Serialisiere Mainboard
        var jsonMainboard = System.Text.Json.JsonSerializer.Serialize(MainboardDatensatz.AusModell(NeuesMainboard()));
        Assert.DoesNotContain("\"Preis\"", jsonMainboard);

        // Serialisiere Ram
        var jsonRam = System.Text.Json.JsonSerializer.Serialize(RamDatensatz.AusModell(NeuerRam()));
        Assert.DoesNotContain("\"Preis\"", jsonRam);

        // Serialisiere Ssd
        var jsonSsd = System.Text.Json.JsonSerializer.Serialize(SsdDatensatz.AusModell(NeueSsd()));
        Assert.DoesNotContain("\"Preis\"", jsonSsd);

        // Serialisiere Netzteil
        var jsonNetzteil = System.Text.Json.JsonSerializer.Serialize(NetzteilDatensatz.AusModell(NeuesNetzteil()));
        Assert.DoesNotContain("\"Preis\"", jsonNetzteil);
    }
}
