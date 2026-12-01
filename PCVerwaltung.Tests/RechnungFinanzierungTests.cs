using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Rechnungszaehler")]
    public class RechnungFinanzierungTests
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

        private Rechnung Laden(Func<Guid, Guid, RechnungDatensatz> erzeuge)
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var pc = NeuerPc();

            Kunden.Add(kunde);
            PCs.Add(pc);

            try
            {
                return Datenspeicher.RechnungAusDatensatz(erzeuge(kunde.Id, pc.Id));
            }
            finally
            {
                Kunden.Remove(kunde);
                PCs.Remove(pc);
            }
        }

        [Fact]
        public void Laden_FinanzierungOhneLaufzeit_UebernimmtGespeicherteFirmenwerte()
        {
            var alteFirma = PCVerwaltung.App.Firma;

            try
            {
                PCVerwaltung.App.FirmaOhneSpeichern(new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin", jahreszins: 7.5m, laufzeitMonate: 36));

                var ergebnis = Laden((kundeId, pcId) => new RechnungDatensatz(
                    Rechnungsnummer: "R-1",
                    Datum: new DateTime(2026, 1, 1),
                    KundeId: kundeId,
                    PcId: pcId,
                    Finanzierung: Finanzierung.Finanzierung,
                    Anzahl: 1,
                    RabattProzent: 0,
                    Faellig: null,
                    StornoVon: null,
                    Jahreszins: 0,
                    LaufzeitMonate: 0,
                    BezahltAm: null
                ));

                Assert.Equal(7.5m, ergebnis.Jahreszins);
                Assert.Equal(36, ergebnis.LaufzeitMonate);
            }
            finally
            {
                PCVerwaltung.App.FirmaOhneSpeichern(alteFirma);
            }
        }

        [Fact]
        public void Finanzierung_MitBruttosumme0_WirftNicht()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var pc = NeuerPc();

            var ergebnis = new Rechnung(kunde, pc, Finanzierung.Finanzierung, 1, 100m, null, 5.9m, 24);

            Assert.Equal(0m, ergebnis.Bruttosumme);
            Assert.Equal(0m, ergebnis.MonatlicheRate);
            Assert.Equal(0m, ergebnis.Endpreis);
        }
    }
}
