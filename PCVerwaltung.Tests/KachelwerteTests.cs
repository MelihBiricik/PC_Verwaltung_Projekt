using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Rechnungszaehler")]
    public class KachelwerteTests
    {
        private static Rechnung NeueRechnung(DateTime? datum = null)
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
            var kunde = new Kunde("Muster", "12345", "Berlin");
            return datum == null ? new Rechnung(kunde, pc, Finanzierung.Barkauf) : new Rechnung(kunde, pc, Finanzierung.Barkauf, "RE-T-" + Guid.NewGuid().ToString("N")[..6], datum.Value);
        }

        private static Bestellung NeueBestellung(int menge, decimal preis)
        {
            return new Bestellung(new Lieferant("Teile GmbH", "12345", "Berlin"), new[] { new Bestellposition(new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4), menge, preis) });
        }

        [Fact]
        public void LeereListen_GibtNullWerteZuruck()
        {
            var heute = DateTime.Today;
            var rechnungen = new List<Rechnung>();
            var bestellungen = new List<Bestellung>();
            var teile = new List<Komponente>();

            var result = KachelwerteBerechnung.Berechnen(rechnungen, bestellungen, teile, heute);

            Assert.Equal(0, result.OffeneRechnungenAnzahl);
            Assert.Equal(0m, result.OffeneRechnungenSumme);
            Assert.Equal(0m, result.UmsatzDiesenMonat);
            Assert.Equal(0, result.TeileUnterMindestbestand);
            Assert.Equal(0, result.OffeneBestellungenAnzahl);
            Assert.Equal(0m, result.OffeneBestellungenSumme);
        }

        [Fact]
        public void EineOffeneRechnung_GibtAnzahlUndSummeZuruck()
        {
            var heute = DateTime.Today;
            var rechnung = NeueRechnung();
            var rechnungen = new List<Rechnung> { rechnung };

            var result = KachelwerteBerechnung.Berechnen(rechnungen, new List<Bestellung>(), new List<Komponente>(), heute);

            Assert.Equal(1, result.OffeneRechnungenAnzahl);
            Assert.Equal(rechnung.Endpreis, result.OffeneRechnungenSumme);
        }

        [Fact]
        public void BezahlteRechnung_ZaehltNichtAlsOffen()
        {
            var heute = DateTime.Today;
            var rechnung = NeueRechnung();
            rechnung.AlsBezahltMarkieren(heute);
            var rechnungen = new List<Rechnung> { rechnung };

            var result = KachelwerteBerechnung.Berechnen(rechnungen, new List<Bestellung>(), new List<Komponente>(), heute);

            Assert.Equal(0, result.OffeneRechnungenAnzahl);
        }

        [Fact]
        public void UmsatzDiesenMonat_BerechnetSichAusRechnungMitHeutigemDatum()
        {
            var heute = DateTime.Today;
            var rechnungHeute = NeueRechnung(heute);
            var rechnungAlt = NeueRechnung(heute.AddMonths(-2));
            var rechnungen = new List<Rechnung> { rechnungHeute, rechnungAlt };

            var result = KachelwerteBerechnung.Berechnen(rechnungen, new List<Bestellung>(), new List<Komponente>(), heute);

            Assert.Equal(rechnungHeute.Bruttosumme, result.UmsatzDiesenMonat);
        }

        [Fact]
        public void TeileUnterMindestbestand_ZaehltCPUMitBestand1UndMindestbestand5()
        {
            var heute = DateTime.Today;
            var cpuUnten = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, bestand: 1, mindestbestand: 5);
            var cpuGleich = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, bestand: 5, mindestbestand: 5);
            var cpuNull = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, bestand: 0, mindestbestand: 0);
            var teile = new List<Komponente> { cpuUnten, cpuGleich, cpuNull };

            var result = KachelwerteBerechnung.Berechnen(new List<Rechnung>(), new List<Bestellung>(), teile, heute);

            Assert.Equal(1, result.TeileUnterMindestbestand);
        }

        [Fact]
        public void OffeneBestellungen_ZaehltNurNichtStornierte()
        {
            var heute = DateTime.Today;
            var bestellungOffen = NeueBestellung(2, 100m);
            var bestellungStorniert = NeueBestellung(1, 50m);
            bestellungStorniert.Stornieren();
            var bestellungen = new List<Bestellung> { bestellungOffen, bestellungStorniert };

            var result = KachelwerteBerechnung.Berechnen(new List<Rechnung>(), bestellungen, new List<Komponente>(), heute);

            Assert.Equal(1, result.OffeneBestellungenAnzahl);
            Assert.Equal(200m, result.OffeneBestellungenSumme);
        }
    }
}
