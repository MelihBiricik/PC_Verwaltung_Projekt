using System;
using System.Linq;
using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung.Tests;

public class SucheTests : IDisposable
{
    private readonly CPU cpu;
    private readonly Kunde kunde;
    private readonly Lieferant lieferant;
    private readonly Bestellung bestellung;
    private readonly Rechnung rechnung;
    private readonly PC pc;

    public SucheTests()
    {
        Leeren();

        cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
        kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
        lieferant = new Lieferant("Teile GmbH", "12345", "Hamburg", "", "info@teile.de");
        bestellung = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
        rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });

        pc = ErstellePc("Suchtest-Rechner");
    }

    private void Leeren()
    {
        App.Cases.Clear();
        App.CPUs.Clear();
        App.Mainboards.Clear();
        App.Rams.Clear();
        App.SSDs.Clear();
        App.Netzteile.Clear();
        App.Kunden.Clear();
        App.Rechnungen.Clear();
        App.Bestellungen.Clear();
        App.Lieferanten.Clear();
        App.PCs.Clear();
    }

    public void Dispose()
    {
        Leeren();
    }

    private PC ErstellePc(string name)
    {
        return new PC(
            new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX),
            new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4),
            new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4),
            new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2),
            new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA),
            new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze),
            50m,
            name
        );
    }

    [Fact]
    public void Suche_TeilNachHersteller()
    {
        App.CPUs.Add(cpu);
        var result = Suche.Ausfuehren("AMD");

        Assert.Single(result);
        Assert.Equal("Teil", result[0].Art);
        Assert.Equal(Ansicht.AlleListen, result[0].Ziel);
        Assert.Equal(cpu, result[0].Objekt);
    }

    [Fact]
    public void Suche_TeilNachModell()
    {
        App.CPUs.Add(cpu);
        var result = Suche.Ausfuehren("5600X");

        Assert.Single(result);
        Assert.Equal("Teil", result[0].Art);
        Assert.Equal(Ansicht.AlleListen, result[0].Ziel);
        Assert.Equal(cpu, result[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachOrt()
    {
        App.Kunden.Add(kunde);
        var result = Suche.Ausfuehren("Berlin");

        Assert.Single(result);
        Assert.Equal("Kunde", result[0].Art);
        Assert.Equal(Ansicht.KundenListe, result[0].Ziel);
        Assert.Equal(kunde, result[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachEmail()
    {
        App.Kunden.Add(kunde);
        var result = Suche.Ausfuehren("max@test.de");

        Assert.Single(result);
        Assert.Equal("Kunde", result[0].Art);
        Assert.Equal(Ansicht.KundenListe, result[0].Ziel);
        Assert.Equal(kunde, result[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachTelefon()
    {
        App.Kunden.Add(kunde);
        var result = Suche.Ausfuehren("0301234");

        Assert.Single(result);
        Assert.Equal("Kunde", result[0].Art);
        Assert.Equal(Ansicht.KundenListe, result[0].Ziel);
        Assert.Equal(kunde, result[0].Objekt);
    }

    [Fact]
    public void Suche_RechnungNachKundenname()
    {
        App.Rechnungen.Add(rechnung);
        var result = Suche.Ausfuehren("Muster");

        Assert.Single(result);
        Assert.Equal("Rechnung", result[0].Art);
        Assert.Equal(Ansicht.AlleListen, result[0].Ziel);
        Assert.Equal(rechnung, result[0].Objekt);
    }

    [Fact]
    public void Suche_RechnungNachRechnungsnummer()
    {
        App.Rechnungen.Add(rechnung);
        var result = Suche.Ausfuehren(rechnung.Rechnungsnummer.ToString());

        Assert.Single(result);
        Assert.Equal("Rechnung", result[0].Art);
        Assert.Equal(Ansicht.AlleListen, result[0].Ziel);
        Assert.Equal(rechnung, result[0].Objekt);
    }

    [Fact]
    public void Suche_BestellungNachLieferantenname()
    {
        App.Bestellungen.Add(bestellung);
        var result = Suche.Ausfuehren("Teile GmbH");

        Assert.Single(result);
        Assert.Equal("Bestellung", result[0].Art);
        Assert.Equal(Ansicht.BestellungenListe, result[0].Ziel);
        Assert.Equal(bestellung, result[0].Objekt);
    }

    [Fact]
    public void Suche_LieferantNachOrt()
    {
        App.Lieferanten.Add(lieferant);
        var result = Suche.Ausfuehren("Hamburg");

        Assert.Single(result);
        Assert.Equal("Lieferant", result[0].Art);
        Assert.Equal(Ansicht.LieferantenListe, result[0].Ziel);
        Assert.Equal(lieferant, result[0].Objekt);
    }

    [Fact]
    public void Suche_LieferantNachEmail()
    {
        App.Lieferanten.Add(lieferant);
        var result = Suche.Ausfuehren("info@teile.de");

        Assert.Single(result);
        Assert.Equal("Lieferant", result[0].Art);
        Assert.Equal(Ansicht.LieferantenListe, result[0].Ziel);
        Assert.Equal(lieferant, result[0].Objekt);
    }

    [Fact]
    public void Suche_PCNachName()
    {
        App.PCs.Add(pc);
        var result = Suche.Ausfuehren("Suchtest-Rechner");

        Assert.Single(result);
        Assert.Equal("PC", result[0].Art);
        Assert.Equal(Ansicht.AlleListen, result[0].Ziel);
        Assert.Equal(pc, result[0].Objekt);
    }

    [Fact]
    public void Suche_Empty_Null_OneChar_Whitespace()
    {
        App.CPUs.Add(cpu);
        App.Kunden.Add(kunde);
        App.Rechnungen.Add(rechnung);
        App.Bestellungen.Add(bestellung);
        App.Lieferanten.Add(lieferant);
        App.PCs.Add(pc);

        Assert.Empty(Suche.Ausfuehren(""));
        Assert.Empty(Suche.Ausfuehren(null!));
        Assert.Empty(Suche.Ausfuehren("a"));
        Assert.Empty(Suche.Ausfuehren("   "));
    }

    [Fact]
    public void Suche_Ordering_Muster()
    {
        // Kunde Nachname Muster
        App.Kunden.Add(kunde);

        // Lieferant 'Muster GmbH'
        var lieferantMuster = new Lieferant("Muster GmbH", "99999", "Musterstadt", "", "muster@test.de");
        App.Lieferanten.Add(lieferantMuster);

        // CPU Hersteller Muster
        var cpuMuster = new CPU("Muster", "123", 10m, 20m, 3.0, SockelTyp.AM4, null);
        App.CPUs.Add(cpuMuster);

        // PC name 'Muster-PC'
        var pcMuster = ErstellePc("Muster-PC");
        App.PCs.Add(pcMuster);

        // Rechnung via that Kunde
        var rechnungMuster = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpuMuster, 1, 20m) });
        App.Rechnungen.Add(rechnungMuster);

        // Bestellung via that Lieferant
        var bestellungMuster = new Bestellung(lieferantMuster, new[] { new Bestellposition(cpuMuster, 1, 20m) });
        App.Bestellungen.Add(bestellungMuster);

        var result = Suche.Ausfuehren("Muster");

        Assert.Equal(6, result.Count);

        var distinctArts = result.Select(r => r.Art).Distinct().ToList();
        Assert.Equal(new[] { "Teil", "Kunde", "Rechnung", "Bestellung", "Lieferant", "PC" }, distinctArts);
    }

    [Fact]
    public void Suche_NoMatch()
    {
        App.CPUs.Add(cpu);
        App.Kunden.Add(kunde);

        Assert.Empty(Suche.Ausfuehren("NichtDa"));
    }
}
