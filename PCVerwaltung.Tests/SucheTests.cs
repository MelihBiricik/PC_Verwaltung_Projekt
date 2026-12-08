using System;
using System.Linq;
using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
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
        App.Angebote.Clear();
        App.Mahnungen.Clear();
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
        var ergebnis = Suche.Ausfuehren("AMD");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Teil, ergebnis[0].Art);
        Assert.Equal(Ansicht.Lager, ergebnis[0].Ziel);
        Assert.Equal(cpu, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_TeilNachModell()
    {
        App.CPUs.Add(cpu);
        var ergebnis = Suche.Ausfuehren("5600X");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Teil, ergebnis[0].Art);
        Assert.Equal(Ansicht.Lager, ergebnis[0].Ziel);
        Assert.Equal(cpu, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachOrt()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("Berlin");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
        Assert.Equal(Ansicht.KundenListe, ergebnis[0].Ziel);
        Assert.Equal(kunde, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachEmail()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("max@test.de");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
        Assert.Equal(Ansicht.KundenListe, ergebnis[0].Ziel);
        Assert.Equal(kunde, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachTelefon()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("0301234");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
        Assert.Equal(Ansicht.KundenListe, ergebnis[0].Ziel);
        Assert.Equal(kunde, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_RechnungNachKundenname()
    {
        App.Rechnungen.Add(rechnung);
        var ergebnis = Suche.Ausfuehren("Muster");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Rechnung, ergebnis[0].Art);
        Assert.Equal(Ansicht.OffeneRechnungen, ergebnis[0].Ziel);
        Assert.Equal(rechnung, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_RechnungNachRechnungsnummer()
    {
        App.Rechnungen.Add(rechnung);
        var ergebnis = Suche.Ausfuehren(rechnung.Rechnungsnummer.ToString());

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Rechnung, ergebnis[0].Art);
        Assert.Equal(Ansicht.OffeneRechnungen, ergebnis[0].Ziel);
        Assert.Equal(rechnung, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_BestellungNachLieferantenname()
    {
        App.Bestellungen.Add(bestellung);
        var ergebnis = Suche.Ausfuehren("Teile GmbH");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Bestellung, ergebnis[0].Art);
        Assert.Equal(Ansicht.BestellungenListe, ergebnis[0].Ziel);
        Assert.Equal(bestellung, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_LieferantNachOrt()
    {
        App.Lieferanten.Add(lieferant);
        var ergebnis = Suche.Ausfuehren("Hamburg");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Lieferant, ergebnis[0].Art);
        Assert.Equal(Ansicht.LieferantenListe, ergebnis[0].Ziel);
        Assert.Equal(lieferant, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_LieferantNachEmail()
    {
        App.Lieferanten.Add(lieferant);
        var ergebnis = Suche.Ausfuehren("info@teile.de");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Lieferant, ergebnis[0].Art);
        Assert.Equal(Ansicht.LieferantenListe, ergebnis[0].Ziel);
        Assert.Equal(lieferant, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_PCNachName()
    {
        App.PCs.Add(pc);
        var ergebnis = Suche.Ausfuehren("Suchtest-Rechner");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.PC, ergebnis[0].Art);
        Assert.Equal(Ansicht.AlleListen, ergebnis[0].Ziel);
        Assert.Equal(pc, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_LeererOderZuKurzerBegriff_ErgibtKeineTreffer()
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
    public void Suche_TrefferNachArtGruppiert()
    {
        // Kunde mit Nachname Muster
        App.Kunden.Add(kunde);

        // Lieferant "Muster GmbH"
        var lieferantMuster = new Lieferant("Muster GmbH", "99999", "Musterstadt", "", "muster@test.de");
        App.Lieferanten.Add(lieferantMuster);

        // CPU mit Hersteller Muster
        var cpuMuster = new CPU("Muster", "123", 10m, 20m, 3.0, SockelTyp.AM4, null);
        App.CPUs.Add(cpuMuster);

        // PC mit Name "Muster-PC"
        var pcMuster = ErstellePc("Muster-PC");
        App.PCs.Add(pcMuster);

        // Rechnung über diesen Kunden
        var rechnungMuster = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpuMuster, 1, 20m) });
        App.Rechnungen.Add(rechnungMuster);

        // Bestellung über diesen Lieferanten
        var bestellungMuster = new Bestellung(lieferantMuster, new[] { new Bestellposition(cpuMuster, 1, 20m) });
        App.Bestellungen.Add(bestellungMuster);

        var ergebnis = Suche.Ausfuehren("Muster");

        Assert.Equal(6, ergebnis.Count);

        var verschiedeneArten = ergebnis.Select(treffer => treffer.Art).Distinct().ToList();
        Assert.Equal(new[] { Suchart.Teil, Suchart.Kunde, Suchart.Rechnung, Suchart.Bestellung, Suchart.Lieferant, Suchart.PC }, verschiedeneArten);
    }

    [Fact]
    public void Suche_KeinTreffer()
    {
        App.CPUs.Add(cpu);
        App.Kunden.Add(kunde);

        Assert.Empty(Suche.Ausfuehren("NichtDa"));
    }

    [Fact]
    public void Suche_GrossKleinschreibungEgal_Hersteller()
    {
        App.CPUs.Add(cpu);
        var ergebnis = Suche.Ausfuehren("amd");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Teil, ergebnis[0].Art);
    }

    [Fact]
    public void Suche_GrossKleinschreibungEgal_Ort()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("BERLIN");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
    }

    [Fact]
    public void Suche_KundeNachVorname()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("Max");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
        Assert.Equal(kunde, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_KundeNachNachname()
    {
        App.Kunden.Add(kunde);
        var ergebnis = Suche.Ausfuehren("Muster");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Kunde, ergebnis[0].Art);
        Assert.Equal(kunde, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_RechnungNachKundenVorname()
    {
        App.Rechnungen.Add(rechnung);
        var ergebnis = Suche.Ausfuehren("Max");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Rechnung, ergebnis[0].Art);
        Assert.Equal(rechnung, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_LieferantNachName()
    {
        App.Lieferanten.Add(lieferant);
        var ergebnis = Suche.Ausfuehren("Teile GmbH");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Lieferant, ergebnis[0].Art);
        Assert.Equal(lieferant, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_BestellungNachNummer()
    {
        App.Bestellungen.Add(bestellung);
        var ergebnis = Suche.Ausfuehren(bestellung.Nummer);

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Bestellung, ergebnis[0].Art);
        Assert.Equal(bestellung, ergebnis[0].Objekt);
    }
    [Fact]
    public void Suche_PCNachToStringInhalt()
    {
        App.PCs.Add(pc);
        // "Gehäuse" ist nicht der PC-Name, steht aber in der Textdarstellung (Gehäuse-Hersteller)
        var ergebnis = Suche.Ausfuehren("Gehäuse");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.PC, ergebnis[0].Art);
        Assert.Equal(pc, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_AngebotNachNummer()
    {
        var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, "AN-TEST-1", DateTime.Today, Angebotsstatus.Offen, null, 1, 0, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });
        App.Angebote.Add(angebot);
        var ergebnis = Suche.Ausfuehren("AN-TEST-1");

        Assert.Single(ergebnis);
        Assert.Equal(Suchart.Angebot, ergebnis[0].Art);
        Assert.Equal(angebot, ergebnis[0].Objekt);
    }

    [Fact]
    public void Suche_MahnungNachRechnungsnummer()
    {
        App.Rechnungen.Add(rechnung);
        var mahnung = new Mahnung(rechnung, 1, DateTime.Today, 5m, 1m, 100m);
        App.Mahnungen.Add(mahnung);
        var results = Suche.Ausfuehren(rechnung.Rechnungsnummer);

        Assert.Contains(results, r => r.Art == Suchart.Mahnung && r.Ziel == Ansicht.OffeneRechnungen && r.Objekt == rechnung);
        Assert.Contains(results, r => r.Art == Suchart.Rechnung);
    }

    [Fact]
    public void Suche_BezahlteRechnung_ZeigtRechnungsansicht()
    {
        App.Rechnungen.Add(rechnung);
        rechnung.AlsBezahltMarkieren(DateTime.Today);
        var ergebnis = Suche.Ausfuehren(rechnung.Rechnungsnummer);

        Assert.Single(ergebnis);
        Assert.Equal(Ansicht.Rechnung, ergebnis[0].Ziel);
    }
}
