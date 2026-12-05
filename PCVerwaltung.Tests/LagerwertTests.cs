using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using Assert = Xunit.Assert;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class LagerwertTests
    {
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
        public void Negativer_Wert_Wirft_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Lagerwertstand(DateTime.Today, -1m));
        }

        [Fact]
        public void Negativer_Wert_Datum_Strippt_Zeit()
        {
            var now = DateTime.UtcNow;
            var stand = new Lagerwertstand(now, 10m);
            Assert.Equal(now.Date, stand.Datum);
        }

        [Fact]
        public void Berechnen_Summiert_Bestand_Mal_Einkaufspreis()
        {
            var case1 = new Case("NZXT", "H5", 10m, 100m, Formfaktor.ATX);
            case1.Zubuchen(3);

            var cpu1 = new CPU("AMD", "5600X", 20m, 200m, 3.7, SockelTyp.AM4);
            cpu1.Zubuchen(2);

            var ergebnis = Lagerwertverlauf.Berechnen(new Komponente[] { case1, cpu1 });
            Assert.Equal(70m, ergebnis);
        }

        [Fact]
        public void SchnappschussAnlegen_Ein_Eintrag_Pro_Tag()
        {
            var teile = new List<Komponente>();
            var verlauf = new List<Lagerwertstand>();
            var tag1 = new DateTime(2026, 1, 5, 10, 0, 0);
            var tag2 = new DateTime(2026, 1, 5, 18, 0, 0);
            var tag3 = new DateTime(2026, 1, 6, 10, 0, 0);

            // 10:00 Uhr, derselbe Tag -> True, Count 1
            Assert.True(Lagerwertverlauf.SchnappschussAnlegen(tag1, teile, verlauf));
            Assert.Single(verlauf);

            // 18:00 Uhr, derselbe Tag -> False, Count bleibt 1
            Assert.False(Lagerwertverlauf.SchnappschussAnlegen(tag2, teile, verlauf));
            Assert.Single(verlauf);

            // Nächster Tag -> True, Count 2
            Assert.True(Lagerwertverlauf.SchnappschussAnlegen(tag3, teile, verlauf));
            Assert.Equal(2, verlauf.Count);
        }

        [Fact]
        public void Speichern_und_Laden_Lagerwerte()
        {
            MitTempOrdner(() =>
            {
                App.Lagerwerte.Add(new Lagerwertstand(new DateTime(2026, 1, 5), 123.45m));
                
                Datenspeicher.LagerwerteSpeichern();
                
                App.Lagerwerte.Clear();
                
                Datenspeicher.AllesLaden();
                
                Assert.Single(App.Lagerwerte);
                var entry = App.Lagerwerte.First();
                Assert.Equal(new DateTime(2026, 1, 5), entry.Datum);
                Assert.Equal(123.45m, entry.Wert);
            });
        }
    }
}
