using System.Text.Json;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;
using System.IO;
using System.Linq;

namespace PCVerwaltung.Tests
{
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
                var deserialized = JsonSerializer.Deserialize<EinstellungenDatensatz>(json);
                var model = deserialized.ZuModell();
                Assert.Equal(d, model.Darstellung);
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
            var filePath = Path.Combine(JsonSpeicher.Ordner, "einstellungen.json");

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var loadedSettings = Datenspeicher.EinstellungenLaden();
            Assert.Equal(Darstellung.System, loadedSettings.Darstellung);
        }

        [Fact]
        public void Speichern_und_Laden()
        {
            var settingsToSave = new Einstellungen(Darstellung.Dunkel);
            Datenspeicher.EinstellungenSpeichern(settingsToSave);

            var loadedSettings = Datenspeicher.EinstellungenLaden();
            Assert.Equal(Darstellung.Dunkel, loadedSettings.Darstellung);

            var filePath = Path.Combine(JsonSpeicher.Ordner, "einstellungen.json");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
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
            var model = datensatz.ZuModell();
            Assert.Equal(Darstellung.System, model.Darstellung);
        }
    }
}
