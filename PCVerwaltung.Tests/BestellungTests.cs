using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class BestellungTests : System.IDisposable
{
    private readonly System.Action _urspruenglicheSpeicheraktion = Lagerbuchung.Speicheraktion;

    public void Dispose()
    {
        Lagerbuchung.Speicheraktion = _urspruenglicheSpeicheraktion;
    }

    public BestellungTests()
    {
        Lagerbuchung.Speicheraktion = () => { };
    }

    private static CPU NeueCpu(int bestand) => new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, bestand);

    private static Lieferant NeuerLieferant() => new Lieferant("Teile GmbH", "12345", "Berlin");

    private static Bestellung NeueBestellung(CPU cpu, int menge, decimal preis) => 
        new Bestellung(NeuerLieferant(), new[] { new Bestellposition(cpu, menge, preis) });

    [Fact]
    public void Liefern_ErhoehtBestandUndProtokolliert()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);
        var originalBestand = cpu.Bestand;
        var originalEinkaufspreis = cpu.EinkaufsPreis;

        bestellung.Liefern();

        Assert.Equal(originalBestand + 5, cpu.Bestand);
        Assert.Equal(Bestellstatus.Geliefert, bestellung.Status);
        Assert.NotNull(bestellung.GeliefertAm);
        Assert.Equal(150m, cpu.EinkaufsPreis);

        var bewegungen = Bewegungen(cpu);
        Assert.Single(bewegungen);
        Assert.Equal(cpu.Id, bewegungen[0].KomponenteId);
        Assert.Equal(Lagergrund.Wareneingang, bewegungen[0].Grund);
        Assert.Equal(bestellung.Nummer, bewegungen[0].Referenz);
        Assert.Equal(5, bewegungen[0].Menge);
    }

    [Fact]
    public void Liefern_Zweimal_LöstInvalidOperationExceptionAus()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);

        bestellung.Liefern();

        Assert.Throws<InvalidOperationException>(() => bestellung.Liefern());
    }

    [Fact]
    public void StornierenDannLiefern_LöstInvalidOperationExceptionAusUndBestandUnverändert()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);
        var originalBestand = cpu.Bestand;

        bestellung.Stornieren();

        var ex = Assert.Throws<InvalidOperationException>(() => bestellung.Liefern());
        Assert.Equal(cpu.Bestand, originalBestand);
    }

    [Fact]
    public void LiefernDannStornieren_LöstInvalidOperationExceptionAus()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);

        bestellung.Liefern();

        Assert.Throws<InvalidOperationException>(() => bestellung.Stornieren());
    }

    [Fact]
    public void Stornieren_SetztStatusAufStorniert()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);

        bestellung.Stornieren();

        Assert.Equal(Bestellstatus.Storniert, bestellung.Status);
    }

    [Fact]
    public void BestellungOhnePositionen_LöstArgumentExceptionAus()
    {
        var lieferant = NeuerLieferant();

        Assert.Throws<ArgumentException>(() => new Bestellung(lieferant, Array.Empty<Bestellposition>()));
    }

    [Fact]
    public void BestellpositionMitMengeNullOderNull_LöstArgumentExceptionAus()
    {
        var cpu = NeueCpu(0);
        var lieferant = NeuerLieferant();

        Assert.Throws<ArgumentException>(() => new Bestellposition(cpu, 0, 150m));
        Assert.Throws<ArgumentException>(() => new Bestellposition(cpu, -1, 150m));
    }

    [Fact]
    public void BestellpositionMitEinkaufspreisNullOderNull_LöstArgumentExceptionAus()
    {
        var cpu = NeueCpu(0);
        var lieferant = NeuerLieferant();

        Assert.Throws<ArgumentException>(() => new Bestellposition(cpu, 5, 0m));
        Assert.Throws<ArgumentException>(() => new Bestellposition(cpu, 5, -1m));
    }

    [Fact]
    public void Nummer_MachtRegexPruefungUndGesamtbetrag()
    {
        var cpu = NeueCpu(0);
        var bestellung = NeueBestellung(cpu, 5, 150m);

        Assert.Matches(new Regex("^B-\\d{4}$"), bestellung.Nummer);
        Assert.Equal(5 * 150m, bestellung.Gesamtbetrag);
    }

    [Fact]
    public void KomponenteEinkaufspreisAendernNull_LöstArgumentExceptionAus()
    {
        var cpu = NeueCpu(0);

        Assert.Throws<ArgumentException>(() => cpu.EinkaufspreisAendern(0m));
    }

    [Fact]
    public void BestellungDatensatz_RoundTrip_SpeichertAlleDatenExakt()
    {
        var cpu = NeueCpu(0);
        var lieferant = NeuerLieferant();
        var bestellung = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });

        var datensatz = BestellungDatensatz.AusModell(bestellung);
        var aktualisierteDatensatz = datensatz.ZuModell(new[] { lieferant }, new Komponente[] { cpu });

        Assert.Equal(bestellung.Nummer, aktualisierteDatensatz.Nummer);
        Assert.Equal(bestellung.Status, aktualisierteDatensatz.Status);
        Assert.Equal(bestellung.Datum, aktualisierteDatensatz.Datum);
        Assert.Equal(bestellung.Gesamtbetrag, aktualisierteDatensatz.Gesamtbetrag);
        Assert.Single(aktualisierteDatensatz.Positionen);
        Assert.Equal(cpu.Id, aktualisierteDatensatz.Positionen[0].Komponente.Id);
    }

    private static List<Lagerbewegung> Bewegungen(Komponente teil) =>
        App.Lagerbewegungen.Where(b => b.KomponenteId == teil.Id).ToList();
}
