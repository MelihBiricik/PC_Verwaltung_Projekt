using Xunit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Tests
{
    public class CsvExportTests
    {
        [Fact]
        public void Erzeugen_KommaImFeldWirdQuoted()
        {
            // Arrange
            var zeilen = new List<string> { "Wert,mit,Komma" };
            var spalten = new List<(string Ueberschrift, Func<string, object?> Wert)>
            {
                ("Spalte1", s => s)
            };

            // Act
            var result = CsvExport.Erzeugen(zeilen, spalten);

            // Assert
            Assert.Contains("\"Wert,mit,Komma\"", result);
        }

        [Fact]
        public void Erzeugen_AnfuehrungszeichenImFeldWirdDoppeltUndQuoted()
        {
            // Arrange
            var zeilen = new List<string> { "Wert\"mit\"Anfuehrungszeichen" };
            var spalten = new List<(string Ueberschrift, Func<string, object?> Wert)>
            {
                ("Spalte1", s => s)
            };

            // Act
            var result = CsvExport.Erzeugen(zeilen, spalten);

            // Assert
            Assert.Contains("\"Wert\"\"mit\"\"Anfuehrungszeichen\"", result);
        }

        [Fact]
        public void Erzeugen_ZeilenumbruchImFeldWirdQuoted()
        {
            // Arrange
            var zeilen = new List<string> { "Zeile1\r\nZeile2" };
            var spalten = new List<(string Ueberschrift, Func<string, object?> Wert)>
            {
                ("Spalte1", s => s)
            };

            // Act
            var result = CsvExport.Erzeugen(zeilen, spalten);

            // Assert
            Assert.Contains("\"Zeile1\r\nZeile2\"", result);
        }

        [Fact]
        public void Formatieren_DezimalzahlMitDe_DEFormatierungGibt0_00MitPunktAus()
        {
            // Arrange
            var oldCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");

                // Act
                var result = CsvExport.Formatieren(1234.5m);

                // Assert
                Assert.Equal("1234.50", result);
            }
            finally
            {
                CultureInfo.CurrentCulture = oldCulture;
            }
        }

        [Fact]
        public void Formatieren_DatumGibtYYYYMMDDAus()
        {
            // Act
            var result = CsvExport.Formatieren(new DateTime(2024, 3, 7));

            // Assert
            Assert.Equal("2024-03-07", result);
        }

        [Fact]
        public void Erzeugen_KopfzeileErsteZeileUndReihenEndenMitRn()
        {
            // Arrange
            var zeilen = new List<string> { "A", "B", "C" };
            var spalten = new List<(string Ueberschrift, Func<string, object?> Wert)>
            {
                ("H1", s => s),
                ("H2", s => s)
            };

            // Act
            var result = CsvExport.Erzeugen(zeilen, spalten);

            // Assert
            Assert.StartsWith("H1,H2\r\n", result);
            Assert.EndsWith("A,A\r\nB,B\r\nC,C\r\n", result);
        }

        [Fact]
        public void Schreiben_SchreibtDateiOhneBOMUndLoeschtSie()
        {
            // Arrange
            var datei = Path.GetTempFileName();
            var zeilen = new List<string> { "Test" };
            var spalten = new List<(string Ueberschrift, Func<string, object?> Wert)>
            {
                ("H", s => s)
            };

            // Act
            CsvExport.Schreiben(zeilen, spalten, datei);

            // Assert
            var bytes = File.ReadAllBytes(datei);
            Assert.NotEqual(0xEF, bytes[0]); // UTF-8 ohne BOM

            // Cleanup
            File.Delete(datei);
        }

        [Fact]
        public void KundenSpalten_UeberschriftenStimmenMitErwartungUeberein()
        {
            // Arrange
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max");

            // Act
            var result = CsvExport.Erzeugen(new List<Kunde> { kunde }, CsvExport.KundenSpalten);

            // Assert
            Assert.StartsWith("Vorname,Nachname,Straße,PLZ,Ort,E-Mail,Telefon,Ranking\r\n", result);
        }
    }
}
