using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests;

[Collection("Lagerbuch")]
public class KundenhistorieTests
{
    private static Rechnung NeueRechnung(Kunde kunde, DateTime? faellig = null, PC? pc = null)
    {
        if (pc == null)
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        }

        // anzahl 1, rabatt 0
        return new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, faellig: faellig);
    }

    [Fact]
    public void RechnungenVon_ShouldFilterByKundeAndSortNewestFirst()
    {
        // Arrange
        var kundeA = new Kunde("Hans", "12345", "Musterstadt");
        var kundeB = new Kunde("Greta", "54321", "Berlin");

        var pcA = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
        var cpuA = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
        var mbA = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
        var ramA = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
        var ssdA = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
        var ntA = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
        var pcA_inst = new PC(pcA, cpuA, mbA, ramA, ssdA, ntA, 50m, "PC-A");

        var pcB = new Case("Corsair", "7000D", 0m, 120m, Formfaktor.ATX);
        var cpuB = new CPU("Intel", "13700K", 0m, 350m, 5.4, SockelTyp.LGA1700);
        var mbB = new Mainboard("ASUS", "ROG", 0m, 150m, Formfaktor.ATX, SockelTyp.LGA1700, RamTyp.DDR5, 5);
        var ramB = new Ram("G.Skill", "Trident Z5", 0m, 120m, 32, RamTyp.DDR5, 6000, 2);
        var ssdB = new SSD("Samsung", "990 Pro", 0m, 100m, 2000, SsdSchnittstelle.NVMe);
        var ntB = new Netzteil("Seasonic", "Focus GX-850", 0m, 100m, 850, Effizienz.Platin);
        var pcB_inst = new PC(pcB, cpuB, mbB, ramB, ssdB, ntB, 60m, "PC-B");

        // Contracts for Kunde A
        var r1 = new Rechnung(kundeA, pcA_inst, Finanzierung.Barkauf, "RE-2025-0001", new DateTime(2025, 1, 1));
        var r2 = new Rechnung(kundeA, pcA_inst, Finanzierung.Barkauf, "RE-2025-0002", new DateTime(2025, 2, 1));
        var r3 = new Rechnung(kundeA, pcA_inst, Finanzierung.Barkauf, "RE-2025-0003", new DateTime(2025, 3, 1));

        // Contract for Kunde B
        var r4 = new Rechnung(kundeB, pcB_inst, Finanzierung.Barkauf, "RE-2025-0004", new DateTime(2025, 1, 15));

        var allRechnungen = new List<Rechnung> { r1, r2, r3, r4 };

        // Act
        var result = Kundenhistorie.RechnungenVon(kundeA, allRechnungen);

        // Assert
        Assert.Equal(new[] { r3, r2, r1 }, result);
    }

    [Fact]
    public void Status_ShouldReturnCorrectStatusForDifferentStates()
    {
        // Arrange
        var kunde = new Kunde("Hans", "12345", "Musterstadt");
        var pc = NeueRechnung(kunde, null).PC; 

        var heute = DateTime.Today;
        var ueberfaelligDatum = heute.AddDays(-5);

        var r_offen = NeueRechnung(kunde, null, pc);
        var r_ueberfaellig = NeueRechnung(kunde, ueberfaelligDatum, pc);
        var r_bezahlt = NeueRechnung(kunde, null, pc);
        r_bezahlt.AlsBezahltMarkieren(heute);
        
        var r_storno_original = NeueRechnung(kunde, null, pc);
        var r_storno = Rechnung.StornoErstellen(r_storno_original);

        var heute_mock = heute; // Mocking today for Storno check (Storno usually checks own datum)

        // Act
        var statusOffen = Kundenhistorie.Status(r_offen, new List<Rechnung> { r_offen }, heute);
        var statusUeberfaellig = Kundenhistorie.Status(r_ueberfaellig, new List<Rechnung> { r_ueberfaellig }, heute);
        var statusBezahlt = Kundenhistorie.Status(r_bezahlt, new List<Rechnung> { r_bezahlt }, heute);
        var statusStorno = Kundenhistorie.Status(r_storno, new List<Rechnung> { r_storno }, heute);

        // Assert
        Assert.Equal("Offen", statusOffen);
        Assert.Equal("Überfällig", statusUeberfaellig);
        Assert.Equal("Bezahlt", statusBezahlt);
        Assert.Equal("Storno", statusStorno);
        Assert.Equal("Storniert", Kundenhistorie.Status(r_storno_original, new List<Rechnung> { r_storno_original, r_storno }, heute));
    }

    [Fact]
    public void Gesamtumsatz_ShouldSumRechnungenCorrectly()
    {
        // Arrange
        var kunde = new Kunde("Hans", "12345", "Musterstadt");
        var pc = NeueRechnung(kunde, null).PC;
        
        // Original invoice
        var r1 = NeueRechnung(kunde, null, pc);
        // Storno invoice
        var r1_storno = Rechnung.StornoErstellen(r1);
        // Extra normal invoice
        var r2 = new Rechnung(kunde, pc, Finanzierung.Barkauf, 1, 0m, faellig: null);

        var alleRechnungen = new List<Rechnung> { r1, r1_storno, r2 };

        // Act
        var sum = Kundenhistorie.Gesamtumsatz(r1.Kunde, alleRechnungen);

        // Assert
        // Assuming Bruttosumme is the Endpreis. Original + Storno (0) + Extra = Bruttosumme
        Assert.Equal(r1.Bruttosumme, sum);
    }

    [Fact]
    public void OffenerBetrag_ShouldOnlyCountOpenInvoices()
    {
        // Arrange
        var kunde = new Kunde("Hans", "12345", "Musterstadt");
        var pc = NeueRechnung(kunde, null).PC;
        
        var heute = DateTime.Today;
        var ueberfaelligDatum = heute.AddDays(-5);

        var r_offen = NeueRechnung(kunde, null, pc);
        var r_bezahlt = NeueRechnung(kunde, null, pc);
        r_bezahlt.AlsBezahltMarkieren(heute);
        var r_storno = Rechnung.StornoErstellen(NeueRechnung(kunde, null, pc));

        var alleRechnungen = new List<Rechnung> { r_offen, r_bezahlt, r_storno };

        // Act
        var offenerBetrag = Kundenhistorie.OffenerBetrag(r_offen.Kunde, alleRechnungen);

        // Assert
        Assert.Equal(r_offen.Endpreis, offenerBetrag);
    }

    [Fact]
    public void GekauftePcs_ShouldReturnPCsFromValidInvoicesForCustomer()
    {
        // Arrange
        var kundeA = new Kunde("Hans", "12345", "Musterstadt");
        var kundeB = new Kunde("Greta", "54321", "Berlin");
        
        var pcA = NeueRechnung(kundeA, null).PC;
        var pcB = NeueRechnung(kundeB, null).PC;

        var rA1 = NeueRechnung(kundeA, null, pcA);
        var rA_storno = Rechnung.StornoErstellen(NeueRechnung(kundeA, null, pcA)); // Cancelled, should not appear
        var rB1 = new Rechnung(kundeB, pcB, Finanzierung.Barkauf, 1, 0m, faellig: null);

        var alleRechnungen = new List<Rechnung> { rA1, rA_storno, rB1 };

        // Act
        var pcsA = Kundenhistorie.GekauftePcs(kundeA, alleRechnungen);
        var pcsB = Kundenhistorie.GekauftePcs(kundeB, alleRechnungen);

        // Assert
        Assert.Contains(pcA, pcsA);
        Assert.DoesNotContain(pcA, pcsB);
        Assert.Contains(pcB, pcsB);
    }

    [Fact]
    public void AngeboteVon_FiltertNachKundeUndSortiertNeuesteZuerst()
    {
        // Arrange
        var kundeHans = new Kunde("Hans", "12345", "Musterstadt");
        var kundeGreta = new Kunde("Greta", "54321", "Berlin");
        
        var pcHans = NeueRechnung(kundeHans).PC;
        var pcGreta = NeueRechnung(kundeGreta).PC;

        var a1 = new Angebot(kundeHans, pcHans, Finanzierung.Barkauf, "AN-2025-0001", new DateTime(2025, 1, 1), Angebotsstatus.Offen);
        var a2 = new Angebot(kundeHans, pcHans, Finanzierung.Barkauf, "AN-2025-0002", new DateTime(2025, 3, 1), Angebotsstatus.Offen);
        var a3 = new Angebot(kundeHans, pcHans, Finanzierung.Barkauf, "AN-2025-0003", new DateTime(2025, 5, 1), Angebotsstatus.Offen);
        var aGreta = new Angebot(kundeGreta, pcGreta, Finanzierung.Barkauf, "AN-2025-0004", new DateTime(2025, 4, 1), Angebotsstatus.Offen);

        var alleAngebote = new List<Angebot> { a1, a2, a3, aGreta };

        // Act
        var result = Kundenhistorie.AngeboteVon(kundeHans, alleAngebote);

        // Assert
        Assert.Equal(new[] { a3, a2, a1 }, result);
    }

    [Fact]
    public void MahnungenAn_FiltertNachKundeUndSortiertNeuesteZuerst()
    {
        // Arrange
        var kundeHans = new Kunde("Hans", "12345", "Musterstadt");
        var kundeGreta = new Kunde("Greta", "54321", "Berlin");
        
        var pcHans = NeueRechnung(kundeHans).PC;
        var pcGreta = NeueRechnung(kundeGreta).PC;

        var rHans = NeueRechnung(kundeHans);
        var rGreta = NeueRechnung(kundeGreta);

        var m1 = new Mahnung(rHans, 1, new DateTime(2025, 2, 1), 5m, 0m, 100m);
        var m2 = new Mahnung(rHans, 2, new DateTime(2025, 3, 1), 5m, 0m, 100m);
        var mGreta = new Mahnung(rGreta, 1, new DateTime(2025, 1, 1), 5m, 0m, 100m);

        var alleMahnungen = new List<Mahnung> { m1, m2, mGreta };

        // Act
        var result = Kundenhistorie.MahnungenAn(kundeHans, alleMahnungen);

        // Assert
        Assert.Equal(new[] { m2, m1 }, result);
    }

    [Fact]
    public void AngeboteUndMahnungen_ThrowArgumentNullException_WhenKundeIsNull()
    {
        // Arrange & Act
        var alleAngebote = new List<Angebot>();
        var alleMahnungen = new List<Mahnung>();
        
        // Assert
        Assert.Throws<ArgumentNullException>(() => Kundenhistorie.AngeboteVon(null, alleAngebote));
        Assert.Throws<ArgumentNullException>(() => Kundenhistorie.MahnungenAn(null, alleMahnungen));
    }
}
