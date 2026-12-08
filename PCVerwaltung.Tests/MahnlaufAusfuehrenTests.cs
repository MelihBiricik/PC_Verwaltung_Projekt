using System;
using System.IO;
using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using Assert = Xunit.Assert;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class MahnlaufAusfuehrenTests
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

    private Rechnung NeueRechnung(DateTime faellig)
    {
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), NeuerPc(), Finanzierung.Barkauf, 1, 0m, faellig);
    }

    private readonly DateTime heute = new DateTime(2026, 6, 30);

    [Fact]
    public void Lauf_1_2_3_4()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var ordner = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();

            var rechnung = NeueRechnung(heute.AddDays(-30));
            App.Rechnungen.Add(rechnung);

            var mahnungen = Mahnwesen.MahnlaufAusfuehren(heute, ordner);

            Assert.Single(mahnungen);
            Assert.Equal(1, mahnungen[0].Stufe);
            Assert.Equal(rechnung.Rechnungsnummer, mahnungen[0].Rechnung.Rechnungsnummer);

            mahnungen = Mahnwesen.MahnlaufAusfuehren(heute, ordner);

            Assert.Single(mahnungen);
            Assert.Equal(2, mahnungen[0].Stufe);

            mahnungen = Mahnwesen.MahnlaufAusfuehren(heute, ordner);

            Assert.Single(mahnungen);
            Assert.Equal(3, mahnungen[0].Stufe);

            mahnungen = Mahnwesen.MahnlaufAusfuehren(heute, ordner);

            Assert.Empty(mahnungen);

            Assert.Equal(3, App.Mahnungen.Count);
        }
        finally
        {
            Directory.Delete(ordner, true);
        }
    }

    [Fact]
    public void MahnlaufFuerStart_Aus_ErstelltNichts()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var ordner = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
            App.Rechnungen.Add(NeueRechnung(heute.AddDays(-30)));

            var mahnungen = Mahnwesen.MahnlaufFuerStart(Mahnlaufmodus.Aus, heute, ordner);

            Assert.Empty(mahnungen);
            Assert.Empty(App.Mahnungen);
            Assert.False(Directory.Exists(ordner) && Directory.GetFiles(ordner).Length > 0);
        }
        finally
        {
            if (Directory.Exists(ordner))
                Directory.Delete(ordner, true);
        }
    }

    [Fact]
    public void Pdf_Erstellt()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var ordner = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();

            var rechnung = NeueRechnung(heute.AddDays(-30));
            App.Rechnungen.Add(rechnung);

            var mahnungen = Mahnwesen.MahnlaufAusfuehren(heute, ordner);

            Assert.Single(mahnungen);
            var mahnung = mahnungen[0];
            var pdfPath = Path.Combine(ordner, rechnung.Rechnungsnummer + "-Stufe1.pdf");

            Assert.True(File.Exists(pdfPath));
            Assert.True(new FileInfo(pdfPath).Length > 0);
            Assert.Equal(pdfPath, mahnung.PdfDatei);
        }
        finally
        {
            Directory.Delete(ordner, true);
        }
    }

    [Fact]
    public void MahnlaufEinstellung_StandardUndAlteDatei_ErgebenFragen()
    {
        Assert.Equal(Mahnlaufmodus.Fragen, Einstellungen.Standard.Mahnlauf);
        Assert.Equal(Mahnlaufmodus.Fragen, new EinstellungenDatensatz(null).ZuModell().Mahnlauf);
        Assert.Equal(Mahnlaufmodus.Fragen, JsonSerializer.Deserialize<EinstellungenDatensatz>("{\"Darstellung\":0,\"ErsterStartBeantwortet\":true}")!.ZuModell().Mahnlauf);
        Assert.Equal(Mahnlaufmodus.Aus, EinstellungenDatensatz.AusModell(Einstellungen.Standard.MitMahnlauf(Mahnlaufmodus.Aus)).ZuModell().Mahnlauf);
    }
}
