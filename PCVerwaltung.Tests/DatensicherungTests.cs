using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class DatensicherungTests
    {
        /// <summary>Führt eine Aktion in einem frischen Temp-Datenordner aus und stellt danach Ordner und Firma wieder her.</summary>
        private static void MitTempOrdner(Action<string> aktion)
        {
            string original = JsonSpeicher.Ordner;
            var urspruenglicheFirma = App.Firma;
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
                App.Firma = urspruenglicheFirma;
                JsonSpeicher.OrdnerSetzen(original);
                if (Directory.Exists(temp))
                    Directory.Delete(temp, recursive: true);
            }
        }

        private static Firma FirmaMitNamen(string name) => new Firma(name, "Weg 2", "10115", "Berlin", 14);

        [Fact]
        public void BackupEnthaeltNurDatendateien()
        {
            MitTempOrdner(temp =>
            {
                Directory.CreateDirectory(Path.Combine(temp, "Demo"));
                Directory.CreateDirectory(Path.Combine(temp, "Backups"));
                File.WriteAllText(Path.Combine(temp, "einstellungen.json"), "{}");
                File.WriteAllText(Path.Combine(temp, "Demo", "cpus.json"), "[]");
                File.WriteAllText(Path.Combine(temp, "Backups", "alt.zip"), "dummy");
                string backup = Path.Combine(temp, "backup.zip");

                Datensicherung.BackupErstellen(backup);

                using var archiv = ZipFile.OpenRead(backup);
                var eintraege = archiv.Entries.Select(e => e.FullName).OrderBy(n => n).ToList();
                Assert.Equal(Datensicherung.DatenDateien.OrderBy(n => n).ToList(), eintraege);
            });
        }

        [Fact]
        public void WiederherstellenErgibtAltenStandUndLegtSicherheitsBackupAn()
        {
            MitTempOrdner(temp =>
            {
                App.Firma = FirmaMitNamen("Alt GmbH");
                string backup = Path.Combine(temp, "backup.zip");
                Datensicherung.BackupErstellen(backup);

                App.Firma = FirmaMitNamen("Neu GmbH");
                Datensicherung.BackupWiederherstellen(backup);

                Assert.Equal("Alt GmbH", App.Firma.Name);
                Assert.Single(Directory.GetFiles(Path.Combine(temp, "Backups"), "*.zip"));
            });
        }

        [Fact]
        public void UngueltigesZipLaesstDatenUnveraendert()
        {
            MitTempOrdner(temp =>
            {
                App.Firma = FirmaMitNamen("Bestand GmbH");
                Datenspeicher.AllesSpeichern();
                string unvollstaendig = Path.Combine(temp, "unvollstaendig.zip");
                using (var archiv = ZipFile.Open(unvollstaendig, ZipArchiveMode.Create))
                    archiv.CreateEntry("kunden.json");
                string keinZip = Path.Combine(temp, "kein_zip.zip");
                File.WriteAllText(keinZip, "Dies ist kein ZIP-Archiv");
                string firmaVorher = File.ReadAllText(Path.Combine(temp, "firma.json"));

                Assert.ThrowsAny<InvalidDataException>(() => Datensicherung.BackupWiederherstellen(unvollstaendig));
                Assert.ThrowsAny<InvalidDataException>(() => Datensicherung.BackupWiederherstellen(keinZip));

                Assert.Equal("Bestand GmbH", App.Firma.Name);
                Assert.Equal(firmaVorher, File.ReadAllText(Path.Combine(temp, "firma.json")));
                Assert.False(Directory.Exists(Path.Combine(temp, "Backups")));
            });
        }
    }
}
