using Xunit;
using System;
using System.IO;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class CsvExportAllesTests
    {
        /// <summary>
        /// Testet, ob die Methode CsvExport.AllesExportieren fünf CSV-Dateien mit korrekten Kopfzeilen im angegebenen Ordner erstellt.
        /// </summary>
        [Fact]
        public void AllesExportieren_SchreibtFuenfDateienMitKopfzeile()
        {
            // Temporären Ordner erstellen
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                // Methode aufrufen
                string result = PCVerwaltung.CsvExport.AllesExportieren(tempDir);

                // Prüfen, ob der zurückgegebene Pfad einen Unterordner enthält, der mit 'Export-' beginnt
                Assert.StartsWith("Export-", Path.GetFileName(result));

                // Prüfen, ob alle erwarteten Dateien existieren
                string[] expectedFiles = { "teile.csv", "kunden.csv", "rechnungen.csv", "bestellungen.csv", "lieferanten.csv" };
                foreach (string file in expectedFiles)
                {
                    string fullPath = Path.Combine(result, file);
                    Assert.True(File.Exists(fullPath), $"Datei {file} wurde nicht gefunden.");
                }

                // Prüfen der Kopfzeilen der Dateien
                // teile.csv
                Assert.Equal("Kategorie,Hersteller,Modell,EK,VK,Bestand,Mindestbestand", 
                    File.ReadAllLines(Path.Combine(result, "teile.csv"))[0]);

                // rechnungen.csv
                Assert.Equal("Nummer,Datum,Kunde,Betrag,Status", 
                    File.ReadAllLines(Path.Combine(result, "rechnungen.csv"))[0]);

                // bestellungen.csv
                Assert.Equal("Nummer,Datum,Lieferant,Status,Betrag", 
                    File.ReadAllLines(Path.Combine(result, "bestellungen.csv"))[0]);

                // kunden.csv (prüft nur den Anfang der Zeile)
                Assert.StartsWith("Vorname", File.ReadAllLines(Path.Combine(result, "kunden.csv"))[0]);

                // lieferanten.csv (prüft nur den Anfang der Zeile)
                Assert.StartsWith("Name", File.ReadAllLines(Path.Combine(result, "lieferanten.csv"))[0]);
            }
            finally
            {
                // Temporären Ordner und Inhalt bereinigen
                Directory.Delete(tempDir, true);
            }
        }

        /// <summary>
        /// Testet, ob ein zweiter Export in denselben Ordner einen neuen Unterordner erstellt und nicht überschreibt.
        /// </summary>
        [Fact]
        public void AllesExportieren_ZweiterExportUeberschreibtNichts()
        {
            // Temporären Ordner erstellen
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                // Ersten Export aufrufen
                string path1 = PCVerwaltung.CsvExport.AllesExportieren(tempDir);
                
                // Zweiten Export in denselben Ordner aufrufen
                string path2 = PCVerwaltung.CsvExport.AllesExportieren(tempDir);

                // Prüfen, dass die Pfade unterschiedlich sind
                Assert.NotEqual(path1, path2);

                // Prüfen, dass beide Ordner existieren
                Assert.True(Directory.Exists(path1));
                Assert.True(Directory.Exists(path2));
            }
            finally
            {
                // Temporären Ordner und Inhalt bereinigen
                Directory.Delete(tempDir, true);
            }
        }
    }
}
