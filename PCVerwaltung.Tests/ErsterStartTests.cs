using System;
using System.IO;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class ErsterStartTests
    {
        /// <summary>Führt eine Aktion in einem frischen Temp-Datenordner mit leeren Listen aus und räumt danach auf.</summary>
        private static void MitTempOrdner(Action<string> aktion)
        {
            string original = JsonSpeicher.Ordner;
            string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            try
            {
                JsonSpeicher.OrdnerSetzen(temp);
                Directory.CreateDirectory(temp);
                Datenverwaltung.AlleDatenZuruecksetzen();
                aktion(temp);
            }
            finally
            {
                Datenverwaltung.AlleDatenZuruecksetzen();
                JsonSpeicher.OrdnerSetzen(original);
                if (Directory.Exists(temp))
                    Directory.Delete(temp, recursive: true);
            }
        }

        [Fact]
        public void FragenBeiLeerenListenUndOhneFlag()
        {
            MitTempOrdner(_ => Assert.True(Demodaten.ErstenStartFragen(Einstellungen.Standard)));
        }

        [Fact]
        public void NichtFragenWennFlagGesetzt()
        {
            MitTempOrdner(_ => Assert.False(Demodaten.ErstenStartFragen(Einstellungen.Standard.MitErsterStartBeantwortet())));
        }

        [Fact]
        public void NichtFragenBeiVorhandenenDatenUndDatenBleiben()
        {
            MitTempOrdner(_ =>
            {
                var cpu = Demodaten.Erzeugen().CPUs[0];
                App.CPUs.Add(cpu);

                Assert.False(Demodaten.ErstenStartFragen(Einstellungen.Standard));
                Assert.Single(App.CPUs);
            });
        }

        [Fact]
        public void DemoOrdnerSchreibenErzeugtAlleDateienUndLaesstEchteDateienUnberuehrt()
        {
            MitTempOrdner(temp =>
            {
                string echt = Path.Combine(temp, "cpus.json");
                File.WriteAllText(echt, "[]");

                Demodaten.DemoOrdnerSchreiben();

                Assert.Equal("[]", File.ReadAllText(echt));
                Assert.True(Demodaten.DemoOrdnerGueltig());
                Assert.True(File.Exists(Path.Combine(temp, "Demo", "cpus.json")));
                Assert.True(File.Exists(Path.Combine(temp, "Demo", "firma.json")));
                Assert.False(File.Exists(Path.Combine(temp, "kunden.json")));
            });
        }

        [Fact]
        public void DemoOrdnerSchreibenLaesstNummernzaehlerUnveraendert()
        {
            MitTempOrdner(_ =>
            {
                int rechnungsStand = Rechnung.ZaehlerStand();
                int bestellStand = Bestellung.ZaehlerStand();
                int angebotStand = Angebot.ZaehlerStand();

                Demodaten.DemoOrdnerSchreiben();

                Assert.Equal(rechnungsStand, Rechnung.ZaehlerStand());
                Assert.Equal(bestellStand, Bestellung.ZaehlerStand());
                Assert.Equal(angebotStand, Angebot.ZaehlerStand());
            });
        }

        [Fact]
        public void DemoDatenLadenUebernimmtDatenAusDemoOrdner()
        {
            MitTempOrdner(_ =>
            {
                Demodaten.DemoOrdnerSchreiben();

                Datenverwaltung.DemoDatenLaden();

                Assert.NotEmpty(App.CPUs);
                Assert.NotEmpty(App.Kunden);
                Assert.NotEmpty(App.PCs);
                Assert.NotEmpty(App.Rechnungen);
                Assert.True(File.Exists(Path.Combine(JsonSpeicher.Ordner, "cpus.json")));
            });
        }

        [Fact]
        public void FehlenderDemoOrdnerWirdNeuErzeugt()
        {
            MitTempOrdner(temp =>
            {
                Assert.False(Demodaten.DemoOrdnerGueltig());

                Datenverwaltung.DemoDatenLaden();

                Assert.True(Directory.Exists(Path.Combine(temp, "Demo")));
                Assert.NotEmpty(App.CPUs);
            });
        }

        [Fact]
        public void DefekterDemoOrdnerWirdNeuErzeugt()
        {
            MitTempOrdner(temp =>
            {
                Demodaten.DemoOrdnerSchreiben();
                File.WriteAllText(Path.Combine(temp, "Demo", "cpus.json"), "{kaputt");
                Assert.False(Demodaten.DemoOrdnerGueltig());

                Demodaten.DemoOrdnerSicherstellen();

                Assert.True(Demodaten.DemoOrdnerGueltig());
            });
        }

        [Fact]
        public void AlteEinstellungenOhneFlagLadenMitFalse()
        {
            MitTempOrdner(temp =>
            {
                File.WriteAllText(Path.Combine(temp, "einstellungen.json"), "[{\"Darstellung\":\"Dunkel\"}]");

                var einstellungen = Datenspeicher.EinstellungenLaden();

                Assert.Equal(Darstellung.Dunkel, einstellungen.Darstellung);
                Assert.False(einstellungen.ErsterStartBeantwortet);
            });
        }

        [Fact]
        public void FlagWirdGespeichertUndGeladen()
        {
            MitTempOrdner(_ =>
            {
                Datenspeicher.EinstellungenSpeichern(Einstellungen.Standard.MitErsterStartBeantwortet());

                Assert.True(Datenspeicher.EinstellungenLaden().ErsterStartBeantwortet);
            });
        }

        [Fact]
        public void MitDarstellungBehaeltDasFlag()
        {
            var e = Einstellungen.Standard.MitErsterStartBeantwortet().MitDarstellung(Darstellung.Hell);

            Assert.True(e.ErsterStartBeantwortet);
            Assert.Equal(Darstellung.Hell, e.Darstellung);
        }
    }
}
