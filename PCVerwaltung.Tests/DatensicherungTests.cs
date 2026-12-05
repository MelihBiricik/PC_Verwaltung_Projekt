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
                Assert.Equal(Datensicherung.DatenDateien.Concat(Datensicherung.OptionaleDatenDateien).OrderBy(n => n).ToList(), eintraege);
            });
        }

        private static Rechnung NeueRechnung()
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            var pc = new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
            var kunde = new Kunde("Muster", "12345", "Berlin");
            App.Kunden.Add(kunde);
            App.Cases.Add(gehaeuse);
            App.CPUs.Add(cpu);
            App.Mainboards.Add(mainboard);
            App.Rams.Add(ram);
            App.SSDs.Add(ssd);
            App.Netzteile.Add(netzteil);
            App.PCs.Add(pc);
            return new Rechnung(kunde, pc, Finanzierung.Barkauf, "RE-2026-0001", new DateTime(2026, 5, 17));
        }

        [Fact]
        public void BackupUndWiederherstellenBehaeltMahnungen()
        {
            MitTempOrdner(temp =>
            {
                var rechnung = NeueRechnung();
                App.Rechnungen.Add(rechnung);
                App.Mahnungen.Add(new Mahnung(rechnung, 1, new DateTime(2026, 6, 20), 0m, 1m, 640m));
                string backup = Path.Combine(temp, "backup.zip");
                Datensicherung.BackupErstellen(backup);

                App.Mahnungen.Clear();
                Datensicherung.BackupWiederherstellen(backup);

                Assert.Single(App.Mahnungen);
                Assert.Equal("RE-2026-0001", App.Mahnungen[0].Rechnung.Rechnungsnummer);
            });
        }

        [Fact]
        public void AltesBackupOhneMahnungenWirdWiederhergestellt()
        {
            MitTempOrdner(temp =>
            {
                string backup = Path.Combine(temp, "backup.zip");
                Datensicherung.BackupErstellen(backup);
                string alt = Path.Combine(temp, "alt.zip");
                using (var quelle = ZipFile.OpenRead(backup))
                using (var ziel = ZipFile.Open(alt, ZipArchiveMode.Create))
                {
                    foreach (var eintrag in quelle.Entries.Where(e => e.FullName != "mahnungen.json"))
                        ziel.CreateEntryFromFile(Path.Combine(temp, eintrag.FullName), eintrag.FullName);
                }
                var rechnung = NeueRechnung();
                App.Rechnungen.Add(rechnung);
                App.Mahnungen.Add(new Mahnung(rechnung, 1, new DateTime(2026, 6, 20), 0m, 1m, 640m));
                Datenspeicher.AllesSpeichern();

                Datensicherung.BackupWiederherstellen(alt);

                Assert.Empty(App.Mahnungen);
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
