using System;
using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using Assert = Xunit.Assert;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class MahnungTests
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

    [Fact]
    public void Gebuehr_Stufen()
    {
        Assert.Equal(0, Mahnwesen.Gebuehr(1));
        Assert.Equal(5, Mahnwesen.Gebuehr(2));
        Assert.Equal(10, Mahnwesen.Gebuehr(3));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Gebuehr_UngueltigeStufen(int stufe)
    {
        Assert.Throws<ArgumentException>(() => Mahnwesen.Gebuehr(stufe));
    }

    [Fact]
    public void Verzugszinsen_Berechnung()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin");
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, DateTime.Today.AddDays(-73));
        var stichtag = DateTime.Today;

        // 640 * 5 / 100 * 73 / 365 = 6.40
        Assert.Equal(6.40m, Mahnwesen.Verzugszinsen(rechnung, stichtag, 5));

        // stichtag == faellig -> 0
        rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, stichtag);
        Assert.Equal(0, Mahnwesen.Verzugszinsen(rechnung, stichtag, 5));

        // stichtag before faellig -> 0
        rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, stichtag.AddDays(1));
        Assert.Equal(0, Mahnwesen.Verzugszinsen(rechnung, stichtag, 5));

        // rechnung without faellig (null) -> 0
        rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, null);
        Assert.Equal(0, Mahnwesen.Verzugszinsen(rechnung, stichtag, 5));

        // 0 percent -> 0
        Assert.Equal(0, Mahnwesen.Verzugszinsen(rechnung, stichtag, 0));

        // 20 percent with 365 days -> 128.00
        rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, stichtag.AddDays(-365));
        Assert.Equal(128.00m, Mahnwesen.Verzugszinsen(rechnung, stichtag, 20));
    }

    [Fact]
    public void Mahnung_Konstruktor()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin");
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, DateTime.Today.AddDays(-73));
        var stichtag = DateTime.Today;
        var gebuehr = 5m;
        var verzugszinsen = 6.40m;
        var offenerBetrag = 640m;

        // Stufe 0 and 4 throw
        Assert.Throws<ArgumentException>(() => new Mahnung(rechnung, 0, stichtag, gebuehr, verzugszinsen, offenerBetrag));
        Assert.Throws<ArgumentException>(() => new Mahnung(rechnung, 4, stichtag, gebuehr, verzugszinsen, offenerBetrag));

        // Negative values throw
        Assert.Throws<ArgumentException>(() => new Mahnung(rechnung, 1, stichtag, -1m, verzugszinsen, offenerBetrag));
        Assert.Throws<ArgumentException>(() => new Mahnung(rechnung, 1, stichtag, gebuehr, -1m, offenerBetrag));
        Assert.Throws<ArgumentException>(() => new Mahnung(rechnung, 1, stichtag, gebuehr, verzugszinsen, -1m));

        // Null Rechnung throws
        Assert.Throws<ArgumentException>(() => new Mahnung(null, 1, stichtag, gebuehr, verzugszinsen, offenerBetrag));

        // Valid construction
        var mahnung = new Mahnung(rechnung, 1, stichtag, gebuehr, verzugszinsen, offenerBetrag);
        Assert.Equal(offenerBetrag + gebuehr + verzugszinsen, mahnung.Gesamtbetrag);
        Assert.Equal(stichtag, mahnung.Datum);
        Assert.Contains(rechnung.Rechnungsnummer, mahnung.ToString());
    }

    [Fact]
    public void Speichern_Laden()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin");
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, DateTime.Today.AddDays(-73));
        var stichtag = DateTime.Today;
        var gebuehr = 5m;
        var verzugszinsen = 6.40m;
        var offenerBetrag = 640m;
        var pdfDatei = "test.pdf";

        var mahnung = new Mahnung(rechnung, 1, stichtag, gebuehr, verzugszinsen, offenerBetrag);
        mahnung.PdfDatei = pdfDatei;

        var datensatz = MahnungDatensatz.AusModell(mahnung);
        var json = JsonSerializer.Serialize(datensatz);
        var deserialized = JsonSerializer.Deserialize<MahnungDatensatz>(json)!;

        var rechnungen = new[] { rechnung };
        var neu = deserialized.ZuModell(rechnungen);

        Assert.Equal(1, neu.Stufe);
        Assert.Equal(stichtag, neu.Datum);
        Assert.Equal(gebuehr, neu.Gebuehr);
        Assert.Equal(verzugszinsen, neu.Verzugszinsen);
        Assert.Equal(offenerBetrag, neu.OffenerBetrag);
        Assert.Equal(pdfDatei, neu.PdfDatei);
        Assert.Equal(rechnung, neu.Rechnung);

        Assert.Throws<ArgumentException>(() => deserialized.ZuModell(Array.Empty<Rechnung>()));
    }

    [Fact]
    public void Mahnwesen_AktuelleStufe()
    {
        var kunde = new Kunde("Muster", "12345", "Berlin");
        var pc = NeuerPc();
        var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, DateTime.Today.AddDays(-73));
        var rechnung2 = new Rechnung(kunde, pc, Finanzierung.Barkauf, 2, 0m, DateTime.Today.AddDays(-100));

        try
        {
            App.Mahnungen.Clear();
            Assert.Equal(0, Mahnwesen.AktuelleStufe(rechnung));

            var mahnung1 = new Mahnung(rechnung, 1, DateTime.Today, 0, 0, 0);
            var mahnung2 = new Mahnung(rechnung, 2, DateTime.Today, 0, 0, 0);
            var mahnung3 = new Mahnung(rechnung2, 3, DateTime.Today, 0, 0, 0);

            App.Mahnungen.Add(mahnung1);
            App.Mahnungen.Add(mahnung2);
            App.Mahnungen.Add(mahnung3);

            Assert.Equal(2, Mahnwesen.AktuelleStufe(rechnung));
            Assert.Equal(3, Mahnwesen.AktuelleStufe(rechnung2));
        }
        finally
        {
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void Verzugszins_Einstellung()
    {
        // Invalid values
        Assert.Throws<ArgumentException>(() => new Einstellungen(Darstellung.System, false, -1m));
        Assert.Throws<ArgumentException>(() => new Einstellungen(Darstellung.System, false, 21m));

        // Standard
        Assert.Equal(5m, Einstellungen.Standard.VerzugszinsProzent);

        // Old JSON deserialization
        var oldJson = "{\"Darstellung\":0,\"ErsterStartBeantwortet\":true}";
        var oldDatensatz = JsonSerializer.Deserialize<EinstellungenDatensatz>(oldJson)!;
        var settings = oldDatensatz.ZuModell();
        Assert.Equal(5m, settings.VerzugszinsProzent);

        // Roundtrip
        var datensatz = new EinstellungenDatensatz(Darstellung.System, false, 7.5m);
        var json = JsonSerializer.Serialize(datensatz);
        var roundtrip = JsonSerializer.Deserialize<EinstellungenDatensatz>(json)!;
        Assert.Equal(7.5m, roundtrip.VerzugszinsProzent);

        // 50 -> 5
        var highDatensatz = new EinstellungenDatensatz(Darstellung.System, false, 50m);
        var highSettings = highDatensatz.ZuModell();
        Assert.Equal(5m, highSettings.VerzugszinsProzent);
    }
}
