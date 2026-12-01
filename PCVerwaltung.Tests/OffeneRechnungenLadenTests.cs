using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Rechnungszaehler")]
    public class OffeneRechnungenLadenTests
    {
        private static readonly System.Collections.ObjectModel.ObservableCollection<Kunde> Kunden = PCVerwaltung.App.Kunden;
        private static readonly System.Collections.ObjectModel.ObservableCollection<PC> PCs = PCVerwaltung.App.PCs;

        private PC NeuerPc()
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        }

        private Rechnung Laden(Func<Guid, Guid, RechnungDatensatz> baue)
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var pc = NeuerPc();

            Kunden.Add(kunde);
            PCs.Add(pc);

            try
            {
                return Datenspeicher.RechnungAusDatensatz(baue(kunde.Id, pc.Id));
            }
            finally
            {
                Kunden.Remove(kunde);
                PCs.Remove(pc);
            }
        }

        [Fact]
        public void Laden_OhneBezahltAm_IstOffen()
        {
            var result = Laden((kundeId, pcId) => new RechnungDatensatz(
                Rechnungsnummer: "R-1",
                Datum: new DateTime(2026, 1, 1),
                KundeId: kundeId,
                PcId: pcId,
                Finanzierung: Finanzierung.Barkauf,
                Anzahl: 1,
                RabattProzent: 0,
                Faellig: null,
                StornoVon: null,
                Jahreszins: 0,
                LaufzeitMonate: 0,
                BezahltAm: null
            ));

            Assert.Null(result.BezahltAm);
            Assert.True(result.IstOffen(new List<Rechnung> { result }));
        }

        [Fact]
        public void Laden_BezahltAmVorRechnungsdatum_LaedtTrotzdem()
        {
            var result = Laden((kundeId, pcId) => new RechnungDatensatz(
                Rechnungsnummer: "R-2",
                Datum: new DateTime(2026, 1, 1),
                KundeId: kundeId,
                PcId: pcId,
                Finanzierung: Finanzierung.Barkauf,
                Anzahl: 1,
                RabattProzent: 0,
                Faellig: null,
                StornoVon: null,
                Jahreszins: 0,
                LaufzeitMonate: 0,
                BezahltAm: new DateTime(2025, 1, 1)
            ));

            Assert.Equal(new DateTime(2025, 1, 1), result.BezahltAm);
        }

        [Fact]
        public void Laden_StornoMitBezahltAm_LaedtTrotzdem()
        {
            var result = Laden((kundeId, pcId) => new RechnungDatensatz(
                Rechnungsnummer: "R-3",
                Datum: new DateTime(2026, 1, 1),
                KundeId: kundeId,
                PcId: pcId,
                Finanzierung: Finanzierung.Barkauf,
                Anzahl: 1,
                RabattProzent: 0,
                Faellig: null,
                StornoVon: "R-0",
                Jahreszins: 0,
                LaufzeitMonate: 0,
                BezahltAm: new DateTime(2026, 2, 1)
            ));

            Assert.Null(result.BezahltAm);
            Assert.True(result.IstStorno);
        }

        [Fact]
        public void FinanzierteRechnung_IstOffen_UndKannBezahltWerden()
        {
            var r = Laden((kundeId, pcId) => new RechnungDatensatz(
                Rechnungsnummer: "R-4",
                Datum: new DateTime(2026, 1, 1),
                KundeId: kundeId,
                PcId: pcId,
                Finanzierung: Finanzierung.Finanzierung,
                Anzahl: 1,
                RabattProzent: 0,
                Faellig: null,
                StornoVon: null,
                Jahreszins: 5m,
                LaufzeitMonate: 12,
                BezahltAm: null
            ));

            Assert.True(r.IstOffen(new List<Rechnung> { r }));

            r.AlsBezahltMarkieren(new DateTime(2026, 2, 1));

            Assert.False(r.IstOffen(new List<Rechnung> { r }));
        }

        [Fact]
        public void AlsBezahltMarkieren_BereitsBezahlt_WirftArgumentException()
        {
            var r = Laden((kundeId, pcId) => new RechnungDatensatz(
                Rechnungsnummer: "R-5",
                Datum: new DateTime(2026, 1, 1),
                KundeId: kundeId,
                PcId: pcId,
                Finanzierung: Finanzierung.Barkauf,
                Anzahl: 1,
                RabattProzent: 0,
                Faellig: null,
                StornoVon: null,
                Jahreszins: 0,
                LaufzeitMonate: 0,
                BezahltAm: null
            ));

            r.AlsBezahltMarkieren(new DateTime(2026, 2, 1));

            Assert.Throws<ArgumentException>(() => r.AlsBezahltMarkieren(new DateTime(2026, 3, 1)));
        }
    }
}
