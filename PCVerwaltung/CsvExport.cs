using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Klasse zum Exportieren von Daten nach CSV-Format.
    /// </summary>
    public static class CsvExport
    {

        /// <summary>
        /// Formatiert einen Objektwert basierend auf seinem Typ.
        /// </summary>
        public static string Formatieren(object? wert)
        {
            if (wert == null) return string.Empty;

            if (wert is DateTime dt) return dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (wert is decimal d) return d.ToString("0.00", CultureInfo.InvariantCulture);
            if (wert is double || wert is float) return Convert.ToString(wert, CultureInfo.InvariantCulture) ?? string.Empty;
            if (wert is IFormattable formattable) return formattable.ToString(null, CultureInfo.InvariantCulture);

            return wert.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Erstellt CSV-Text aus den bereitgestellten Zeilen und Spalteninformationen.
        /// RFC 4180 konform: Komma als Trennzeichen, \r\n als Zeilenende.
        /// Sonderzeichen werden maskiert.
        /// </summary>
        public static string Erzeugen<T>(IEnumerable<T> zeilen, IReadOnlyList<(string Ueberschrift, Func<T, object?> Wert)> spalten)
        {
            var text = new StringBuilder();

            // Erste Zeile: Überschriften
            var kopfzeile = string.Join(",", spalten.Select(spalte => FeldMaskieren(spalte.Ueberschrift)));
            text.Append(kopfzeile + "\r\n");

            // Datenzeilen
            if (zeilen != null)
            {
                foreach (var zeile in zeilen)
                {
                    var datenzeile = string.Join(",", spalten.Select(spalte => FeldMaskieren(Formatieren(spalte.Wert(zeile)))));
                    text.Append(datenzeile + "\r\n");
                }
            }

            return text.ToString();
        }

        /// <summary>
        /// Schreibt den CSV-Text in die angegebene Datei mit UTF-8 ohne BOM.
        /// </summary>
        public static void Schreiben<T>(IEnumerable<T> zeilen, IReadOnlyList<(string Ueberschrift, Func<T, object?> Wert)> spalten, string datei)
        {
            File.WriteAllText(datei, Erzeugen(zeilen, spalten), new UTF8Encoding(false));
        }

        /// <summary>
        /// Exportiert alle Listen ungefiltert als CSV-Dateien in einen neuen Unterordner (nichts wird überschrieben).
        /// </summary>
        /// <param name="ordner">Das Basisverzeichnis für den Export.</param>
        /// <returns>Der vollständige Pfad des erstellten Unterordners.</returns>
        public static string AllesExportieren(string ordner)
        {
            string folderName = $"Export-{DateTime.Now:yyyy-MM-dd-HHmm}";
            string folderPath = Path.Combine(ordner, folderName);
            int suffix = 1;

            while (Directory.Exists(folderPath))
            {
                folderPath = Path.Combine(ordner, $"{folderName}-{suffix}");
                suffix++;
            }

            Directory.CreateDirectory(folderPath);

            // teile.csv
            var teileListe = new List<LagerZeile>();
            teileListe.AddRange(App.Cases.Select(x => new LagerZeile("Gehäuse", x)));
            teileListe.AddRange(App.CPUs.Select(x => new LagerZeile("CPU", x)));
            teileListe.AddRange(App.Mainboards.Select(x => new LagerZeile("Mainboard", x)));
            teileListe.AddRange(App.Rams.Select(x => new LagerZeile("RAM", x)));
            teileListe.AddRange(App.SSDs.Select(x => new LagerZeile("SSD", x)));
            teileListe.AddRange(App.Netzteile.Select(x => new LagerZeile("Netzteil", x)));
            Schreiben(teileListe, LagerSpalten, Path.Combine(folderPath, "teile.csv"));

            // kunden.csv
            Schreiben(App.Kunden, KundenSpalten, Path.Combine(folderPath, "kunden.csv"));

            // rechnungen.csv
            var rechnungenListe = App.Rechnungen
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Rechnungsnummer)
                .Select(r => new RechnungExportZeile(r, DateTime.Today));
            Schreiben(rechnungenListe, RechnungenSpalten, Path.Combine(folderPath, "rechnungen.csv"));

            // bestellungen.csv
            Schreiben(App.Bestellungen, BestellungenSpalten, Path.Combine(folderPath, "bestellungen.csv"));

            // lieferanten.csv
            Schreiben(App.Lieferanten, LieferantenSpalten, Path.Combine(folderPath, "lieferanten.csv"));

            return folderPath;
        }

        /// <summary>Fragt das Ziel ab, schreibt die CSV-Datei und zeigt Erfolg oder Fehler als Meldung an.</summary>
        public static async Task ExportierenAsync<T>(IReadOnlyCollection<T> zeilen, IReadOnlyList<(string Ueberschrift, Func<T, object?> Wert)> spalten, string vorschlagsname, Func<string, Task<string?>>? zielAnfordern, Func<string, string, Task>? meldungAnzeigen)
        {
            if (zielAnfordern is null) return;

            var ziel = await zielAnfordern(vorschlagsname);
            if (ziel is null) return;

            try
            {
                Schreiben(zeilen, spalten, ziel);
                await MeldenAsync(meldungAnzeigen, "Export", $"{zeilen.Count} Einträge nach '{ziel}' exportiert.");
            }
            catch (IOException ex)
            {
                await MeldenAsync(meldungAnzeigen, "Export fehlgeschlagen", "Die Datei konnte nicht geschrieben werden: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                await MeldenAsync(meldungAnzeigen, "Export fehlgeschlagen", "Die Datei konnte nicht geschrieben werden: " + ex.Message);
            }
        }

        private static async Task MeldenAsync(Func<string, string, Task>? meldungAnzeigen, string titel, string text)
        {
            if (meldungAnzeigen != null)
            {
                await meldungAnzeigen(titel, text);
            }
        }

        #region Spaltendefinitionen

        public static readonly IReadOnlyList<(string Ueberschrift, Func<LagerZeile, object?> Wert)> LagerSpalten = new (string Ueberschrift, Func<LagerZeile, object?> Wert)[] {
            ("Kategorie", z => z.Typ),
            ("Hersteller", z => z.Teil.Hersteller),
            ("Modell", z => z.Teil.Modell),
            ("EK", z => z.EinkaufsPreis),
            ("VK", z => z.VerkaufsPreis),
            ("Bestand", z => z.Bestand),
            ("Mindestbestand", z => z.Mindestbestand)
        };

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Kunde, object?> Wert)> KundenSpalten = new (string Ueberschrift, Func<Kunde, object?> Wert)[] {
            ("Vorname", k => k.Vorname),
            ("Nachname", k => k.Nachname),
            ("Straße", k => k.Strasse),
            ("PLZ", k => k.Plz),
            ("Ort", k => k.Ort),
            ("E-Mail", k => k.Email),
            ("Telefon", k => k.Telefon),
            ("Ranking", k => k.Ranking)
        };

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Lieferant, object?> Wert)> LieferantenSpalten = new (string Ueberschrift, Func<Lieferant, object?> Wert)[] {
            ("Name", l => l.Name),
            ("Straße", l => l.Strasse),
            ("PLZ", l => l.Plz),
            ("Ort", l => l.Ort),
            ("E-Mail", l => l.Email),
            ("Telefon", l => l.Telefon)
        };

        public static readonly IReadOnlyList<(string Ueberschrift, Func<RechnungExportZeile, object?> Wert)> RechnungenSpalten = new (string Ueberschrift, Func<RechnungExportZeile, object?> Wert)[] {
            ("Nummer", r => r.Rechnungsnummer),
            ("Datum", r => r.Datum),
            ("Kunde", r => r.Kunde),
            ("Betrag", r => r.Betrag),
            ("Status", r => r.Status)
        };

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Bestellung, object?> Wert)> BestellungenSpalten = new (string Ueberschrift, Func<Bestellung, object?> Wert)[] {
            ("Nummer", b => b.Nummer),
            ("Datum", b => b.Datum),
            ("Lieferant", b => b.Lieferant.Name),
            ("Status", b => b.Status.ToString()),
            ("Betrag", b => b.Gesamtbetrag)
        };

        #endregion

        /// <summary>
        /// Maskiert ein Feld für den CSV-Export gemäß RFC 4180.
        /// Enthält das Feld Komma, Anführungszeichen, CR oder LF, wird es in Anführungszeichen gesetzt.
        /// Interne Anführungszeichen werden verdoppelt.
        /// </summary>
        private static string FeldMaskieren(string feld)
        {
            if (string.IsNullOrEmpty(feld))
                return string.Empty;

            if (feld.Contains(",") || feld.Contains("\"") || feld.Contains("\r") || feld.Contains("\n"))
            {
                return "\"" + feld.Replace("\"", "\"\"") + "\"";
            }

            return feld;
        }
    }
}
