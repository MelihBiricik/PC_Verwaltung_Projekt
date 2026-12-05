using Xunit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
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

            try
            {
                // Act
                CsvExport.Schreiben(zeilen, spalten, datei);

                // Assert
                var bytes = File.ReadAllBytes(datei);
                Assert.NotEqual(0xEF, bytes[0]); // UTF-8 ohne BOM
            }
            finally
            {
                File.Delete(datei);
            }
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

        [Fact]
        public void Formatieren_DoubleIntUndEnumWerdenInvariantFormatiert()
        {
            var alteKultur = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");

                Assert.Equal("3.5", CsvExport.Formatieren(3.5));
                Assert.Equal("42", CsvExport.Formatieren(42));
                Assert.Equal("PRIME", CsvExport.Formatieren(Ranking.PRIME));
            }
            finally
            {
                CultureInfo.CurrentCulture = alteKultur;
            }
        }

        [Fact]
        public void Erzeugen_OhneSpaltenWirftNichtUndLiefertLeereZeilen()
        {
            var result = CsvExport.Erzeugen(new List<string> { "A" }, new List<(string Ueberschrift, Func<string, object?> Wert)>());

            Assert.Equal("\r\n\r\n", result);
        }

        [Fact]
        public void RechnungenSpalten_ExportiertAlleStatusInklusiveStornoUndBezahlt()
        {
            var offen = NeueRechnung();
            var bezahlt = NeueRechnung();
            bezahlt.AlsBezahltMarkieren(DateTime.Today);
            var original = NeueRechnung();
            var storno = Rechnung.StornoErstellen(original);
            var heute = DateTime.Today;
            var zeilen = new List<RechnungExportZeile>
            {
                new(offen, heute), new(bezahlt, heute), new(storno, heute)
            };

            var result = CsvExport.Erzeugen(zeilen, CsvExport.RechnungenSpalten);

            Assert.StartsWith("Nummer,Datum,Kunde,Betrag,Status\r\n", result);
            Assert.Contains(",Offen\r\n", result);
            Assert.Contains(",Bezahlt\r\n", result);
            Assert.Contains(",Storno\r\n", result);
            Assert.Contains(",-", result);
        }

        [Fact]
        public void RechnungenSpalten_LeereListeLiefertNurKopfzeile()
        {
            var result = CsvExport.Erzeugen(new List<RechnungExportZeile>(), CsvExport.RechnungenSpalten);

            Assert.Equal("Nummer,Datum,Kunde,Betrag,Status\r\n", result);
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
            return new Rechnung(new Kunde("Muster", "12345", "Berlin"), pc, Finanzierung.Barkauf);
        }
    }
}
