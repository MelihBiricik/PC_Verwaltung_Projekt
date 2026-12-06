using System;
using System.Collections.ObjectModel;
using System.Linq;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class RueckgaengigTests : IDisposable
{
    private static DateTime _zeit = new DateTime(2025, 1, 1, 12, 0, 0);
    private readonly TimeSpan _gueltigkeit = Rueckgaengig.Gueltigkeit;
    private readonly Func<DateTime> _jetzt = Rueckgaengig.Jetzt;

    public RueckgaengigTests()
    {
        _zeit = new DateTime(2025, 1, 1, 12, 0, 0);
        Rueckgaengig.Jetzt = () => _zeit;
        Rueckgaengig.Gueltigkeit = TimeSpan.FromSeconds(10);
        Rueckgaengig.Verwerfen();
    }

    public void Dispose()
    {
        Rueckgaengig.Verwerfen();
        Rueckgaengig.Jetzt = _jetzt;
        Rueckgaengig.Gueltigkeit = _gueltigkeit;
    }

    private static CPU NeueCpu(string modell) => new CPU("AMD", modell, 159m, 199m, 3.7, SockelTyp.AM4, null, 5);

    private static ObservableCollection<CPU> DreiCpus() =>
        new ObservableCollection<CPU> { NeueCpu("A"), NeueCpu("B"), NeueCpu("C") };

    [Fact]
    public void LoeschenUndRueckgaengig_StelltGleichenZustandWiederHer()
    {
        var liste = DreiCpus();
        var mitte = liste[1];
        var id = mitte.Id;

        Rueckgaengig.Loeschen(liste, mitte, "B");
        Assert.Equal(2, liste.Count);

        Assert.True(Rueckgaengig.Ausfuehren());
        Assert.Equal(3, liste.Count);
        Assert.Same(mitte, liste[1]);
        Assert.Equal(id, liste[1].Id);
        Assert.Equal(5, liste[1].Bestand);
    }

    [Fact]
    public void NachAusfuehren_NichtMehrVerfuegbar()
    {
        var liste = DreiCpus();
        Rueckgaengig.Loeschen(liste, liste[0], "A");
        Assert.True(Rueckgaengig.Ausfuehren());
        Assert.False(Rueckgaengig.IstVerfuegbar);
        Assert.False(Rueckgaengig.Ausfuehren());
        Assert.Equal(3, liste.Count);
    }

    [Fact]
    public void ZweiteLoeschung_ErsetztDieErste()
    {
        var liste = DreiCpus();
        var erste = liste[0];
        var zweite = liste[1];
        Rueckgaengig.Loeschen(liste, erste, "A");
        Rueckgaengig.Loeschen(liste, zweite, "B");

        Assert.True(Rueckgaengig.Ausfuehren());
        Assert.Contains(zweite, liste);
        Assert.DoesNotContain(erste, liste);
    }

    [Fact]
    public void NachAblaufDerZeit_NichtMehrMoeglich()
    {
        var liste = DreiCpus();
        var cpu = liste[2];
        Rueckgaengig.Loeschen(liste, cpu, "C");
        _zeit = _zeit.AddSeconds(11);

        Assert.False(Rueckgaengig.IstVerfuegbar);
        Assert.False(Rueckgaengig.Ausfuehren());
        Assert.DoesNotContain(cpu, liste);
    }

    [Fact]
    public void Loeschen_LoestGeaendertAus()
    {
        var liste = DreiCpus();
        int aufrufe = 0;
        Action handler = () => aufrufe++;
        Rueckgaengig.Geaendert += handler;
        try
        {
            Rueckgaengig.Loeschen(liste, liste[0], "A");
        }
        finally
        {
            Rueckgaengig.Geaendert -= handler;
        }
        Assert.Equal(1, aufrufe);
        Assert.Equal("A", Rueckgaengig.Bezeichnung);
    }

    [Fact]
    public void LoeschenEinesFremdenEintrags_TutNichts()
    {
        var liste = DreiCpus();
        Rueckgaengig.Loeschen(liste, NeueCpu("X"), "X");
        Assert.False(Rueckgaengig.IstVerfuegbar);
        Assert.Equal(3, liste.Count);
    }

    private static PC PcInAppAblegen()
    {
        App.Cases.Clear(); App.CPUs.Clear(); App.Mainboards.Clear(); App.Rams.Clear(); App.SSDs.Clear(); App.Netzteile.Clear(); App.PCs.Clear();
        var gehaeuse = new Case("Gehäuse", "ATX", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("Prozessor", "AM4", 0m, 200m, 3.5, SockelTyp.AM4);
        var board = new Mainboard("Mainboard", "ATX", 0m, 150m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Arbeitsspeicher", "DDR4", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Festplatte", "SATA", 0m, 70m, 500, SsdSchnittstelle.SATA);
        var netzteil = new Netzteil("Netzteil", "Bronze", 0m, 90m, 550, Effizienz.Bronze);
        App.Cases.Add(gehaeuse); App.CPUs.Add(cpu); App.Mainboards.Add(board); App.Rams.Add(ram); App.SSDs.Add(ssd); App.Netzteile.Add(netzteil);
        var pc = new PC(gehaeuse, cpu, board, ram, ssd, netzteil, 0m, "Test-PC");
        App.PCs.Add(pc);
        return pc;
    }

    private static void AppLeeren()
    {
        App.Cases.Clear(); App.CPUs.Clear(); App.Mainboards.Clear(); App.Rams.Clear(); App.SSDs.Clear(); App.Netzteile.Clear(); App.PCs.Clear();
    }

    [Fact]
    public void PcWiederherstellen_MitUnveraendertenTeilen_Gelingt()
    {
        try
        {
            var pc = PcInAppAblegen();
            Rueckgaengig.Loeschen(App.PCs, pc, "Test-PC");
            Assert.True(Rueckgaengig.Ausfuehren());
            Assert.Same(pc, App.PCs[0]);
        }
        finally { AppLeeren(); }
    }

    [Fact]
    public void PcWiederherstellen_MitFehlendemTeil_WirdAbgelehnt()
    {
        try
        {
            var pc = PcInAppAblegen();
            Rueckgaengig.Loeschen(App.PCs, pc, "Test-PC");
            App.CPUs.Clear();
            Assert.False(Rueckgaengig.Ausfuehren());
            Assert.Empty(App.PCs);
        }
        finally { AppLeeren(); }
    }
}
