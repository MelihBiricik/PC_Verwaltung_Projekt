using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class EinstellungenTests
    {
        [Fact]
        public void Rundlauf()
        {
            var darstellungen = Enum.GetValues(typeof(Darstellung)).Cast<Darstellung>();

            foreach (var d in darstellungen)
            {
                var datensatz = EinstellungenDatensatz.AusModell(new Einstellungen(d));
                var json = JsonSerializer.Serialize(datensatz);
                var deserialisiert = JsonSerializer.Deserialize<EinstellungenDatensatz>(json);
                var modell = deserialisiert.ZuModell();
                Assert.Equal(d, modell.Darstellung);
            }
        }

        [Fact]
        public void Standard_ist_System()
        {
            Assert.Equal(Darstellung.System, Einstellungen.Standard.Darstellung);
        }

        [Fact]
        public void Fehlende_Datei_ergibt_System()
        {
            var dateiPfad = Path.Combine(JsonSpeicher.Ordner, "einstellungen.json");

            if (File.Exists(dateiPfad))
            {
                File.Delete(dateiPfad);
            }

            var geladen = Datenspeicher.EinstellungenLaden();
            Assert.Equal(Darstellung.System, geladen.Darstellung);
        }

        [Fact]
        public void Speichern_und_Laden()
        {
            var zuSpeichern = new Einstellungen(Darstellung.Dunkel);
            Datenspeicher.EinstellungenSpeichern(zuSpeichern);

            var geladen = Datenspeicher.EinstellungenLaden();
            Assert.Equal(Darstellung.Dunkel, geladen.Darstellung);

            var dateiPfad = Path.Combine(JsonSpeicher.Ordner, "einstellungen.json");
            if (File.Exists(dateiPfad))
            {
                File.Delete(dateiPfad);
            }
        }

        [Fact]
        public void Ungueltige_Darstellung_wirft()
        {
            Assert.Throws<ArgumentException>(() => new Einstellungen((Darstellung)99));
        }

        [Fact]
        public void DatensatzOhneWert_ergibt_System()
        {
            var datensatz = new EinstellungenDatensatz(null);
            var modell = datensatz.ZuModell();
            Assert.Equal(Darstellung.System, modell.Darstellung);
        }
    }
}
