using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Rechnungszaehler")]
public class OffeneRechnungenTests
{
    private static Rechnung NeueRechnung(DateTime? faellig = null)
    {
        var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        return new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf, 2, 10m, faellig: faellig);
    }

    [Fact]
    public void NeueRechnung_IstOffen_UndBezahltAmNull()
    {
        var r = NeueRechnung();
        Assert.True(r.IstOffen(new List<Rechnung>{r}));
        Assert.Null(r.BezahltAm);
    }

    [Fact]
    public void AlsBezahltMarkieren_SetztDatum_UndIstNichtMehrOffen()
    {
        var r = NeueRechnung();
        r.AlsBezahltMarkieren(DateTime.Today);
        Assert.Equal(DateTime.Today, r.BezahltAm);
        Assert.False(r.IstOffen(new List<Rechnung>{r}));
    }

    [Fact]
    public void AlsBezahltMarkieren_VorRechnungsdatum_WirftArgumentException()
    {
        var r = NeueRechnung();
        Assert.Throws<ArgumentException>(() => r.AlsBezahltMarkieren(DateTime.Today.AddDays(-1)));
    }

    [Fact]
    public void Stornorechnung_IstNichtOffen_UndKannNichtBezahltWerden()
    {
        var r = NeueRechnung();
        var storno = Rechnung.StornoErstellen(r);
        Assert.False(storno.IstOffen(new List<Rechnung>{r, storno}));
        Assert.Throws<ArgumentException>(() => storno.AlsBezahltMarkieren(DateTime.Today));
    }

    [Fact]
    public void StornierteOriginalrechnung_IstNichtOffen()
    {
        var r = NeueRechnung();
        var storno = Rechnung.StornoErstellen(r);
        Assert.False(r.IstOffen(new List<Rechnung>{r, storno}));
    }

    [Fact]
    public void IstUeberfaellig_FaelligGesternUndOffen_IstTrue()
    {
        var rechnungen = new List<Rechnung> { NeueRechnung(faellig: DateTime.Today.AddDays(-1)) };
        Assert.True(rechnungen[0].IstUeberfaellig(DateTime.Today));
    }

    [Fact]
    public void IstUeberfaellig_BezahltOderOhneFaelligkeit_IstFalse()
    {
        var bezahlt = NeueRechnung();
        bezahlt.AlsBezahltMarkieren(DateTime.Today);
        var ohneFaelligkeit = NeueRechnung();
        var zukunft = NeueRechnung(faellig: DateTime.Today.AddDays(1));
        
        Assert.False(bezahlt.IstUeberfaellig(DateTime.Today));
        Assert.False(ohneFaelligkeit.IstUeberfaellig(DateTime.Today));
        Assert.False(zukunft.IstUeberfaellig(DateTime.Today));
    }

    [Fact]
    public void Datensatz_AusModell_UebernimmtBezahltAm()
    {
        var r = NeueRechnung();
        r.AlsBezahltMarkieren(DateTime.Today);
        var datensatz = RechnungDatensatz.AusModell(r);
        Assert.Equal(r.BezahltAm, datensatz.BezahltAm);
    }

    [Fact]
    public void Datensatz_AlterJsonOhneBezahltAm_LaedtMitNull()
    {
        var json = """
        {
            "Rechnungsnummer": "12345",
            "Datum": "2026-01-01T00:00:00Z",
            "KundeId": "00000000-0000-0000-0000-000000000001",
            "PcId": "00000000-0000-0000-0000-000000000002",
            "Finanzierung": "Barkauf"
        }
        """;
        var datensatz = JsonSerializer.Deserialize<RechnungDatensatz>(json)!;
        Assert.Null(datensatz.BezahltAm);
    }

    [Fact]
    public async Task BezahltMarkieren_SchreibtBezahltAmInDatensatzJson()
    {
        // Rechnung markieren
        var rechnung = NeueRechnung();
        var rechnungen = new System.Collections.ObjectModel.ObservableCollection<Rechnung> { rechnung };
        var vm = new PCVerwaltung.ViewModels.OffeneRechnungenViewModel(rechnungen);
        vm.Verbinden();
        vm.AusgewaehlteZeile = vm.Zeilen[0];
        await vm.BezahltMarkierenCommand.ExecuteAsync(null);

        // Prüfen, dass BezahltAm in den zu speichernden Datensätzen steht
        var json = JsonSerializer.Serialize(rechnungen.Select(RechnungDatensatz.AusModell));
        var gelesen = JsonSerializer.Deserialize<List<RechnungDatensatz>>(json)!;
        Assert.Equal(DateTime.Today, gelesen[0].BezahltAm);
        vm.Trennen();
        Assert.Empty(vm.Zeilen);
    }
}
