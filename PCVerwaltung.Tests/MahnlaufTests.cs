using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using Assert = Xunit.Assert;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class MahnlaufTests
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

    private Rechnung NeueRechnung(DateTime? faellig, Finanzierung f = Finanzierung.Barkauf)
    {
        return new Rechnung(
            new Kunde("Muster", "12345", "Berlin"),
            NeuerPc(),
            f,
            1,
            0m,
            faellig,
            f == Finanzierung.Finanzierung ? 5m : 0m,
            f == Finanzierung.Finanzierung ? 12 : 0
        );
    }

    private readonly DateTime heute = new DateTime(2026, 6, 30);

    [Theory]
    [InlineData(6, 0, 0)]
    [InlineData(7, 0, 1)]
    [InlineData(13, 0, 1)]
    [InlineData(14, 1, 2)]
    [InlineData(20, 1, 2)]
    [InlineData(21, 2, 3)]
    [InlineData(30, 0, 1)]
    public void FaelligeMahnungen_Stufen(int tage, int vorhandeneStufe, int erwarteteStufe)
    {
        var faellig = heute.AddDays(-tage);
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(faellig);
        App.Rechnungen.Add(r);

        if (vorhandeneStufe > 0)
        {
            App.Mahnungen.Add(new Mahnung(r, vorhandeneStufe, heute, 0m, 0m, r.Bruttosumme));
        }

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            if (erwarteteStufe == 0)
            {
                Assert.Empty(faellige);
            }
            else
            {
                Assert.Single(faellige);
                Assert.Equal(erwarteteStufe, faellige[0].Stufe);
            }
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void FaelligeMahnungen_Ausschluss_Bezahlt()
    {
        var tage = 30;
        var faellig = heute.AddDays(-tage);
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(faellig);
        App.Rechnungen.Add(r);
        r.AlsBezahltMarkieren(DateTime.Today);

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            Assert.Empty(faellige);
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void FaelligeMahnungen_Ausschluss_Storniert()
    {
        var tage = 30;
        var faellig = heute.AddDays(-tage);
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(faellig);
        App.Rechnungen.Add(r);
        var storno = Rechnung.StornoErstellen(r);
        App.Rechnungen.Add(storno);

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            Assert.Empty(faellige);
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void FaelligeMahnungen_Ausschluss_Finanziert()
    {
        var tage = 30;
        var faellig = heute.AddDays(-tage);
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(faellig, Finanzierung.Finanzierung);
        App.Rechnungen.Add(r);

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            Assert.Empty(faellige);
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void FaelligeMahnungen_Ausschluss_OhneFaellig()
    {
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(null);
        App.Rechnungen.Add(r);

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            Assert.Empty(faellige);
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }

    [Fact]
    public void FaelligeMahnungen_Stufe3_40Tage()
    {
        var tage = 40;
        var faellig = heute.AddDays(-tage);
        App.Rechnungen.Clear();
        App.Mahnungen.Clear();

        var r = NeueRechnung(faellig);
        App.Rechnungen.Add(r);
        App.Mahnungen.Add(new Mahnung(r, 3, heute, 10m, 0m, r.Bruttosumme));

        try
        {
            var faellige = Mahnwesen.FaelligeMahnungen(heute);
            Assert.Empty(faellige);
            Assert.True(Mahnwesen.InkassoPruefen(r));
        }
        finally
        {
            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
        }
    }
}
