using System;
using System.IO;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class NummernkreisTests
    {
        private static void MitTempOrdner(Action<string> aktion)
        {
            string original = JsonSpeicher.Ordner;
            var urspruenglicheFirma = App.Firma;
            var urspruenglicheAktion = Lagerbuchung.Speicheraktion;
            string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            try
            {
                JsonSpeicher.OrdnerSetzen(temp);
                Directory.CreateDirectory(temp);
                Datenverwaltung.AlleDatenZuruecksetzen();
                Lagerbuchung.Speicheraktion = () => { };
                Rueckgaengig.Verwerfen();
                aktion(temp);
            }
            finally
            {
                Lagerbuchung.Speicheraktion = urspruenglicheAktion;
                Rueckgaengig.Verwerfen();
                Datenverwaltung.AlleDatenZuruecksetzen();
                App.Firma = urspruenglicheFirma;
                JsonSpeicher.OrdnerSetzen(original);
                if (Directory.Exists(temp)) Directory.Delete(temp, recursive: true);
            }
        }

        private static (Kunde kunde, CPU cpu) Grunddaten()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            App.Kunden.Add(kunde);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            cpu.Zubuchen(10);
            App.CPUs.Add(cpu);
            return (kunde, cpu);
        }

        private static int LaufendeNummer(string nummer) => int.Parse(nummer.Split('-')[^1]);

        [Fact]
        public void RechnungsnummerWirdNachLoeschenUndNeustartNichtWiederverwendet()
        {
            MitTempOrdner(temp =>
            {
                var (kunde, cpu) = Grunddaten();

                var erste = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(erste);

                var zweite = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(zweite);

                Belegloeschung.RechnungLoeschen(zweite);
                Datenspeicher.AllesSpeichern();

                Rechnung.ZaehlerWiederherstellen(0);
                Datenspeicher.AllesLaden();

                var dritte = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(dritte);

                Assert.True(LaufendeNummer(dritte.Rechnungsnummer) > LaufendeNummer(zweite.Rechnungsnummer));
            });
        }

        [Fact]
        public void BestellnummerWirdNachLoeschenUndNeustartNichtWiederverwendet()
        {
            MitTempOrdner(temp =>
            {
                var (kunde, cpu) = Grunddaten();

                var lieferant = new Lieferant("Teile GmbH", "12345", "Berlin");
                App.Lieferanten.Add(lieferant);

                var erste = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
                App.Bestellungen.Add(erste);

                var zweite = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
                App.Bestellungen.Add(zweite);

                Belegloeschung.BestellungLoeschen(zweite);
                Datenspeicher.AllesSpeichern();

                Bestellung.ZaehlerWiederherstellen(0);
                Datenspeicher.AllesLaden();

                var dritte = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
                App.Bestellungen.Add(dritte);

                Assert.True(LaufendeNummer(dritte.Nummer) > LaufendeNummer(zweite.Nummer));
            });
        }

        [Fact]
        public void AngebotsnummerWirdNachLoeschenUndNeustartNichtWiederverwendet()
        {
            MitTempOrdner(temp =>
            {
                var (kunde, cpu) = Grunddaten();

                var erste = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 0m, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Angebote.Add(erste);

                var zweite = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 0m, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Angebote.Add(zweite);

                Belegloeschung.AngebotLoeschen(zweite);
                Datenspeicher.AllesSpeichern();

                Angebot.ZaehlerWiederherstellen(0);
                Datenspeicher.AllesLaden();

                var dritte = new Angebot(kunde, null, Finanzierung.Barkauf, 1, 0m, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Angebote.Add(dritte);

                Assert.True(LaufendeNummer(dritte.Angebotsnummer) > LaufendeNummer(zweite.Angebotsnummer));
            });
        }

        [Fact]
        public void FehlendeZaehlerDateiFaelltAufHoechsteNummerZurueck()
        {
            MitTempOrdner(temp =>
            {
                var (kunde, cpu) = Grunddaten();

                var erste = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(erste);

                var zweite = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(zweite);

                Datenspeicher.AllesSpeichern();

                File.Delete(Path.Combine(temp, "zaehler.json"));

                Rechnung.ZaehlerWiederherstellen(0);
                Datenspeicher.AllesLaden();

                Assert.Equal(LaufendeNummer(zweite.Rechnungsnummer), Rechnung.ZaehlerStand());
            });
        }

        [Fact]
        public void RueckgaengigSenktZaehlerNicht()
        {
            MitTempOrdner(temp =>
            {
                var (kunde, cpu) = Grunddaten();

                var erste = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0m, null, 0m, 0, new[] { new Artikelposition(cpu, 1, 200m) });
                App.Rechnungen.Add(erste);

                Belegloeschung.RechnungLoeschen(erste);

                int stand = Rechnung.ZaehlerStand();

                Rueckgaengig.Ausfuehren();

                Assert.True(Rechnung.ZaehlerStand() >= stand);

                Datenspeicher.AllesSpeichern();

                Assert.True(File.Exists(Path.Combine(temp, "zaehler.json")));
            });
        }
    }
}
