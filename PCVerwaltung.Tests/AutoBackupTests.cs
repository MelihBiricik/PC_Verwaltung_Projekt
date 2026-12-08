using System;
using System.IO;
using System.Linq;
using PCVerwaltung.Persistenz;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class AutoBackupTests
    {
        private static void MitTempOrdner(Action<string> aktion)
        {
            string original = JsonSpeicher.Ordner;
            string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            try
            {
                JsonSpeicher.OrdnerSetzen(temp);
                Directory.CreateDirectory(temp);
                aktion(temp);
            }
            finally
            {
                JsonSpeicher.OrdnerSetzen(original);
                if (Directory.Exists(temp))
                {
                    Directory.Delete(temp, recursive: true);
                }
            }
        }

        [Fact]
        public void AutomatischesBackup_ErsterStart_ErstelltNichts()
        {
            MitTempOrdner(temp =>
            {
                // No data files in temp
                var result = Datensicherung.AutomatischesBackupErstellen();
                Assert.Null(result);
                string backupsPath = Path.Combine(temp, "Backups");
                Assert.False(Directory.Exists(backupsPath));
            });
        }

        [Fact]
        public void SiebenStarts_BehaltenNurFuenfAutoBackups()
        {
            MitTempOrdner(temp =>
            {
                string firmaPath = Path.Combine(temp, "firma.json");
                File.WriteAllText(firmaPath, "[]");

                for (int i = 1; i <= 7; i++)
                {
                    Datensicherung.AutomatischesBackupErstellen(new DateTime(2025, 1, 1, 12, 0, i));
                }

                string backupsPath = Path.Combine(temp, "Backups");
                Assert.True(Directory.Exists(backupsPath));

                var autoFiles = Directory.GetFiles(backupsPath, "auto-*.zip");
                Assert.Equal(5, autoFiles.Length);

                // Check specific files exist
                for (int i = 3; i <= 7; i++)
                {
                    string expectedFile = Path.Combine(backupsPath, $"auto-2025-01-01-12000{i}.zip");
                    Assert.True(File.Exists(expectedFile));
                }
            });
        }

        [Fact]
        public void AlteAutoBackupsLoeschen_LaesstAndereZipsStehen()
        {
            MitTempOrdner(temp =>
            {
                string backupsPath = Path.Combine(temp, "Backups");
                Directory.CreateDirectory(backupsPath);

                // Create 7 auto backups
                for (int i = 1; i <= 7; i++)
                {
                    File.Create(Path.Combine(backupsPath, $"auto-2025-01-01-12000{i}.zip")).Dispose();
                }

                // Create other files
                File.Create(Path.Combine(backupsPath, "Sicherheit-2025-01-01-000000.zip")).Dispose();
                File.Create(Path.Combine(backupsPath, "manuell.zip")).Dispose();

                Datensicherung.AlteAutoBackupsLoeschen();

                var autoFiles = Directory.GetFiles(backupsPath, "auto-*.zip");
                Assert.Equal(5, autoFiles.Length);

                Assert.True(File.Exists(Path.Combine(backupsPath, "Sicherheit-2025-01-01-000000.zip")));
                Assert.True(File.Exists(Path.Combine(backupsPath, "manuell.zip")));
            });
        }

        [Fact]
        public void AlteAutoBackupsLoeschen_MitBehaltenDrei()
        {
            MitTempOrdner(temp =>
            {
                string backupsPath = Path.Combine(temp, "Backups");
                Directory.CreateDirectory(backupsPath);

                // Create 5 auto backups
                for (int i = 1; i <= 5; i++)
                {
                    File.Create(Path.Combine(backupsPath, $"auto-2025-01-01-12000{i}.zip")).Dispose();
                }

                Datensicherung.AlteAutoBackupsLoeschen(3);

                var autoFiles = Directory.GetFiles(backupsPath, "auto-*.zip");
                Assert.Equal(3, autoFiles.Length);
            });
        }
    }
}
