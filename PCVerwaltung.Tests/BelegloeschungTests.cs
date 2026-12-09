using System;
using System.Linq;
using PCVerwaltung.Classes;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class BelegloeschungTests : IDisposable
    {
        private Action _originalSpeicheraktion;
        private Func<DateTime> _originalRueckgaengigJetzt;

        public BelegloeschungTests()
        {
            _originalSpeicheraktion = Lagerbuchung.Speicheraktion;
            Lagerbuchung.Speicheraktion = () => { };
            Rueckgaengig.Jetzt = () => new DateTime(2025, 1, 1, 12, 0, 0);
            Rueckgaengig.Verwerfen();

            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
            App.Angebote.Clear();
            App.Bestellungen.Clear();
            App.Lagerbewegungen.Clear();
        }

        public void Dispose()
        {
            Lagerbuchung.Speicheraktion = _originalSpeicheraktion;
            Rueckgaengig.Jetzt = () => DateTime.Now;
            Rueckgaengig.Verwerfen();

            App.Rechnungen.Clear();
            App.Mahnungen.Clear();
            App.Angebote.Clear();
            App.Bestellungen.Clear();
            App.Lagerbewegungen.Clear();
        }

        private Rechnung CreateTestRechnung()
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);

            var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");

            var rechnung = new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf, 2, 10m);
            App.Rechnungen.Add(rechnung);

            var teile = Lagerpruefung.Teile(pc);
            foreach (var teil in teile)
            {
                teil.Zubuchen(10);
            }

            return rechnung;
        }

        [Fact]
        public void RechnungLoeschen_BuchtTeileZurueck()
        {
            var rechnung = CreateTestRechnung();

            Belegloeschung.RechnungLoeschen(rechnung);

            Assert.Empty(App.Rechnungen);
            var teile = Lagerpruefung.Teile(rechnung.PC);
            foreach (var teil in teile)
            {
                Assert.Equal(12, teil.Bestand);
            }
            Assert.Equal(6, App.Lagerbewegungen.Count);
            Assert.All(App.Lagerbewegungen, m => Assert.Equal(Lagergrund.RechnungGeloescht, m.Grund));
        }

        [Fact]
        public void RechnungLoeschen_MitMahnungenUndAngebot()
        {
            var rechnung = CreateTestRechnung();
            var kunde = rechnung.Kunde;
            var pc = rechnung.PC;

            App.Mahnungen.Add(new Mahnung(rechnung, 1, DateTime.Today, 5m, 0m, 100m));
            var angebot = new Angebot(kunde, pc, Finanzierung.Barkauf, 2);
            App.Angebote.Add(angebot);
            angebot.AlsAngenommenMarkieren(rechnung.Rechnungsnummer);

            Belegloeschung.RechnungLoeschen(rechnung);

            Assert.Empty(App.Mahnungen);
            Assert.Equal(Angebotsstatus.Offen, angebot.Status);
            Assert.Null(angebot.RechnungsnummerUmgewandelt);
        }

        [Fact]
        public void RechnungLoeschen_OriginalMitStorno()
        {
            var rechnung = CreateTestRechnung();
            var storno = Rechnung.StornoErstellen(rechnung);
            App.Rechnungen.Add(storno);

            var teile = Lagerpruefung.Teile(rechnung.PC);
            foreach (var teil in teile)
            {
                Lagerbuchung.Zubuchen(teil, 2, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
            }

            Belegloeschung.RechnungLoeschen(rechnung);

            Assert.Empty(App.Rechnungen);
            foreach (var teil in teile)
            {
                Assert.Equal(12, teil.Bestand);
            }
            var geloeschtMovements = App.Lagerbewegungen.Where(m => m.Grund == Lagergrund.RechnungGeloescht).ToList();
            Assert.Empty(geloeschtMovements);
        }

        [Fact]
        public void StornoLoeschen_EntnimmtTeileWieder()
        {
            var rechnung = CreateTestRechnung();
            var storno = Rechnung.StornoErstellen(rechnung);
            App.Rechnungen.Add(storno);

            var teile = Lagerpruefung.Teile(rechnung.PC);
            foreach (var teil in teile)
            {
                Lagerbuchung.Zubuchen(teil, 2, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
            }

            Belegloeschung.RechnungLoeschen(storno);

            Assert.Single(App.Rechnungen);
            Assert.Equal(rechnung.Rechnungsnummer, App.Rechnungen.First().Rechnungsnummer);
            foreach (var teil in teile)
            {
                Assert.Equal(10, teil.Bestand);
            }
            var geloescht = App.Lagerbewegungen.Where(m => m.Grund == Lagergrund.RechnungGeloescht).ToList();
            Assert.Equal(6, geloescht.Count);
            Assert.All(geloescht, m => Assert.True(m.Menge < 0));
        }

        [Fact]
        public void Rueckgaengig_RechnungMitAllem_StelltZustandWiederHer()
        {
            var rechnung = CreateTestRechnung();
            var storno = Rechnung.StornoErstellen(rechnung);
            App.Rechnungen.Add(storno);

            var teile = Lagerpruefung.Teile(rechnung.PC);
            foreach (var teil in teile)
            {
                Lagerbuchung.Zubuchen(teil, 2, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
            }

            var kunde = rechnung.Kunde;
            App.Mahnungen.Add(new Mahnung(rechnung, 1, DateTime.Today, 5m, 0m, 100m));
            var angebot = new Angebot(kunde, rechnung.PC, Finanzierung.Barkauf, 2);
            App.Angebote.Add(angebot);
            angebot.AlsAngenommenMarkieren(rechnung.Rechnungsnummer);

            var originalRechnungen = App.Rechnungen.ToList();
            var originalBestand = teile.First().Bestand;
            var originalLagerCount = App.Lagerbewegungen.Count;

            Belegloeschung.RechnungLoeschen(rechnung);
            var success = Rueckgaengig.Ausfuehren();

            Assert.True(success);
            Assert.Equal(originalRechnungen, App.Rechnungen);
            Assert.Single(App.Mahnungen);
            Assert.Equal(Angebotsstatus.Angenommen, angebot.Status);
            Assert.Equal(rechnung.Rechnungsnummer, angebot.RechnungsnummerUmgewandelt);
            Assert.Equal(originalBestand, teile.First().Bestand);
            Assert.Equal(originalLagerCount, App.Lagerbewegungen.Count);
        }

        [Fact]
        public void Rueckgaengig_StornoLoeschen_StelltBestandWiederHer()
        {
            var rechnung = CreateTestRechnung();
            var storno = Rechnung.StornoErstellen(rechnung);
            App.Rechnungen.Add(storno);

            var teile = Lagerpruefung.Teile(rechnung.PC);
            foreach (var teil in teile)
            {
                Lagerbuchung.Zubuchen(teil, 2, Lagergrund.Storno, storno.Rechnungsnummer, null, false);
            }

            var originalBestand = teile.First().Bestand;
            var originalLagerCount = App.Lagerbewegungen.Count;
            var originalStornoIndex = App.Rechnungen.IndexOf(storno);

            Belegloeschung.RechnungLoeschen(storno);
            var success = Rueckgaengig.Ausfuehren();

            Assert.True(success);
            Assert.Equal(originalBestand, teile.First().Bestand);
            Assert.Equal(originalLagerCount, App.Lagerbewegungen.Count);
            Assert.Equal(originalStornoIndex, App.Rechnungen.IndexOf(storno));
        }

        [Fact]
        public void BestellungLoeschen_Geliefert_WirftException()
        {
            var lieferant = new Lieferant("Teile GmbH", "12345", "Berlin");
            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0);
            cpu.Zubuchen(5);
            var bestellung = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
            App.Bestellungen.Add(bestellung);

            bestellung.Liefern();

            Assert.False(Belegloeschung.KannBestellungGeloeschtWerden(bestellung));
            Assert.Throws<InvalidOperationException>(() => Belegloeschung.BestellungLoeschen(bestellung));
        }

        [Fact]
        public void BestellungLoeschenUndRueckgaengig()
        {
            var lieferant = new Lieferant("Teile GmbH", "12345", "Berlin");
            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 0);
            cpu.Zubuchen(5);
            var bestellung = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
            App.Bestellungen.Add(bestellung);

            Belegloeschung.BestellungLoeschen(bestellung);
            var success = Rueckgaengig.Ausfuehren();

            Assert.True(success);
            Assert.Equal(1, App.Bestellungen.Count);
            Assert.Equal(cpu.Bestand, 5);
        }

        [Fact]
        public void AngebotLoeschenUndRueckgaengig()
        {
            var rechnung = CreateTestRechnung();
            var kunde = rechnung.Kunde;
            var pc = rechnung.PC;

            var angebot1 = new Angebot(kunde, pc, Finanzierung.Barkauf, 2);
            App.Angebote.Add(angebot1);

            var angebot2 = new Angebot(kunde, pc, Finanzierung.Barkauf, 2);
            App.Angebote.Add(angebot2);

            var originalOrder = App.Angebote.ToList();

            Belegloeschung.AngebotLoeschen(angebot1);
            var success = Rueckgaengig.Ausfuehren();

            Assert.True(success);
            Assert.Equal(originalOrder, App.Angebote);
        }
    }
}
