using System;
using System.IO;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using Assert = Xunit.Assert;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class AngebotTests
    {
        private static PC NeuerPc()
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        }

        private static Kunde NeuerKunde() => new Kunde("Muster", "12345", "Berlin");

        private void MitTempOrdner(Action aktion)
        {
            string original = JsonSpeicher.Ordner;
            var firma = App.Firma;
            string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            try
            {
                JsonSpeicher.OrdnerSetzen(temp);
                Directory.CreateDirectory(temp);
                Datenverwaltung.AlleDatenZuruecksetzen();
                aktion();
            }
            finally
            {
                Datenverwaltung.AlleDatenZuruecksetzen();
                App.Firma = firma;
                JsonSpeicher.OrdnerSetzen(original);
                if (Directory.Exists(temp))
                    Directory.Delete(temp, true);
            }
        }

        [Fact]
        public void Nummernformat_und_ZaehlerFortsetzen()
        {
            Angebot.ZaehlerFortsetzen(41);
            var a = new Angebot(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf);
            Assert.Matches(@"^AN-\d{4}-\d{4}$", a.Angebotsnummer);

            string letzteNummerA = a.Angebotsnummer.Split('-').Last();
            Assert.True(int.Parse(letzteNummerA) >= 42);

            var b = new Angebot(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf);
            string letzteNummerB = b.Angebotsnummer.Split('-').Last();
            Assert.Equal(int.Parse(letzteNummerA) + 1, int.Parse(letzteNummerB));
        }

        [Fact]
        public void ZaehlerFortsetzen_mit_niedrigerer_Zahl_erhoeht_nicht_den_Zaehler()
        {
            var a = new Angebot(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf);
            string letzteNummerA = a.Angebotsnummer.Split('-').Last();
            int letzteNummerAZahl = int.Parse(letzteNummerA);

            Angebot.ZaehlerFortsetzen(1);

            var b = new Angebot(NeuerKunde(), NeuerPc(), Finanzierung.Barkauf);
            string letzteNummerB = b.Angebotsnummer.Split('-').Last();
            int letzteNummerBZahl = int.Parse(letzteNummerB);

            Assert.True(letzteNummerBZahl > letzteNummerAZahl);
        }

        [Fact]
        public void GueltigBis_entspricht_Datum_AddDays_14()
        {
            var datum = new DateTime(2026, 1, 10);
            var kunde = NeuerKunde();
            var pc = NeuerPc();

            var a = new Angebot(kunde, pc, Finanzierung.Barkauf);
            Assert.Equal(DateTime.Today.AddDays(14), a.GueltigBis);

            var b = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2026-0007", datum, Angebotsstatus.Offen);
            Assert.Equal(datum.AddDays(14), b.GueltigBis);
        }

        [Fact]
        public void Status_Bestimmt_sich_aus_Datum()
        {
            var kunde = NeuerKunde();
            var pc = NeuerPc();

            var a = new Angebot(kunde, pc, Finanzierung.Barkauf);
            Assert.Equal(Angebotsstatus.Offen, a.Status);

            var b = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2020-0001", new DateTime(2020, 1, 1), Angebotsstatus.Offen);
            Assert.Equal(Angebotsstatus.Abgelaufen, b.Status);

            var c = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2026-0007", new DateTime(2026, 1, 10), Angebotsstatus.Offen);
            Assert.Equal(Angebotsstatus.Offen, c.StatusAm(new DateTime(2026, 1, 24)));
            Assert.Equal(Angebotsstatus.Abgelaufen, c.StatusAm(new DateTime(2026, 1, 25)));

            var d = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2020-0002", new DateTime(2020, 1, 1), Angebotsstatus.Abgelehnt);
            Assert.Equal(Angebotsstatus.Abgelehnt, d.Status);
        }

        [Fact]
        public void Ablehnen_setzt_Status_Abgelehnt()
        {
            var kunde = NeuerKunde();
            var pc = NeuerPc();
            var a = new Angebot(kunde, pc, Finanzierung.Barkauf);
            a.Ablehnen();
            Assert.Equal(Angebotsstatus.Abgelehnt, a.Status);
        }

        [Fact]
        public void Ablehnen_auf_abgelaufenem_Angebot_wirft_ArgumentException()
        {
            var kunde = NeuerKunde();
            var pc = NeuerPc();
            var a = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2020-0001", new DateTime(2020, 1, 1), Angebotsstatus.Offen);
            Assert.Throws<ArgumentException>(() => a.Ablehnen());
        }

        [Fact]
        public void AlsAngenommenMarkieren_setzt_Status_Angenommen_und_Rechnungsnummer()
        {
            var kunde = NeuerKunde();
            var pc = NeuerPc();
            var a = new Angebot(kunde, pc, Finanzierung.Barkauf);
            a.AlsAngenommenMarkieren("RE-2026-0001");
            Assert.Equal(Angebotsstatus.Angenommen, a.Status);
            Assert.Equal("RE-2026-0001", a.RechnungsnummerUmgewandelt);

            Assert.Throws<ArgumentException>(() => a.AlsAngenommenMarkieren("RE-2026-0002"));
        }

        [Fact]
        public void Ungueltige_Werte_werfen_ArgumentException()
        {
            var kunde = NeuerKunde();
            var pc = NeuerPc();

            Assert.Throws<ArgumentException>(() => new Angebot(null!, pc, Finanzierung.Barkauf));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, null!, Finanzierung.Barkauf));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2026-0001", DateTime.Today, Angebotsstatus.Offen, anzahl: 0));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2026-0001", DateTime.Today, Angebotsstatus.Offen, rabattProzent: 101));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, pc, Finanzierung.Finanzierung, "AN-2026-0001", DateTime.Today, Angebotsstatus.Offen, laufzeitMonate: 0));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, pc, Finanzierung.Finanzierung, "AN-2026-0001", DateTime.Today, Angebotsstatus.Offen, jahreszins: 101));
            Assert.Throws<ArgumentException>(() => new Angebot(kunde, pc, Finanzierung.Barkauf, "", DateTime.Today, Angebotsstatus.Offen));
        }

        [Fact]
        public void Speichern_und_Laden_von_Angeboten()
        {
            MitTempOrdner(() =>
            {
                var kunde = NeuerKunde();
                var pc = NeuerPc();

                App.Cases.Add(pc.Case);
                App.CPUs.Add(pc.Cpu);
                App.Mainboards.Add(pc.Mainboard);
                App.Rams.Add(pc.Ram);
                App.SSDs.Add(pc.Ssd);
                App.Netzteile.Add(pc.Netzteil);
                App.PCs.Add(pc);
                App.Kunden.Add(kunde);

                var angebot = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2026-0007", new DateTime(2026, 3, 1), Angebotsstatus.Angenommen, "RE-2026-0003", rabattProzent: 5);
                App.Angebote.Add(angebot);

                Datenspeicher.AllesSpeichern();

                App.Angebote.Clear();
                Datenspeicher.AllesLaden();

                Assert.Single(App.Angebote);
                var geladen = App.Angebote.First();
                Assert.Equal("AN-2026-0007", geladen.Angebotsnummer);
                Assert.Equal(Angebotsstatus.Angenommen, geladen.Status);
                Assert.Equal("RE-2026-0003", geladen.RechnungsnummerUmgewandelt);
                Assert.Equal(5, geladen.RabattProzent);
                Assert.Equal(kunde.Id, geladen.Kunde.Id);
                Assert.Equal(pc.Id, geladen.PC.Id);
            });
        }

        [Fact]
        public void Altes_Abgeschlossenes_Angebot_wird_Abgelaufen_geladen_und_Zaehler_weiter()
        {
            MitTempOrdner(() =>
            {
                var kunde = NeuerKunde();
                var pc = NeuerPc();

                App.Cases.Add(pc.Case);
                App.CPUs.Add(pc.Cpu);
                App.Mainboards.Add(pc.Mainboard);
                App.Rams.Add(pc.Ram);
                App.SSDs.Add(pc.Ssd);
                App.Netzteile.Add(pc.Netzteil);
                App.PCs.Add(pc);
                App.Kunden.Add(kunde);

                var angebot = new Angebot(kunde, pc, Finanzierung.Barkauf, "AN-2020-0001", new DateTime(2020, 1, 1), Angebotsstatus.Offen);
                App.Angebote.Add(angebot);

                Datenspeicher.AllesSpeichern();

                App.Angebote.Clear();
                Datenspeicher.AllesLaden();

                var geladen = App.Angebote.First();
                Assert.Equal(Angebotsstatus.Abgelaufen, geladen.Status);

                Angebot.ZaehlerFortsetzen(7);
                var naechstes = new Angebot(kunde, pc, Finanzierung.Barkauf);
                string letzteNummer = naechstes.Angebotsnummer.Split('-').Last();
                Assert.True(int.Parse(letzteNummer) > 7);
            });
        }
    }
}
