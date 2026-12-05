using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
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
        /// Hilfsmethode zum Erstellen der Spaltendefinitionen, um die Listen kurz zu halten.
        /// </summary>
        private static IReadOnlyList<(string Ueberschrift, Func<T, object?> Wert)> ErstelleSpalten<T>(params (string Ueberschrift, Func<T, object?> Wert)[] definition) where T : class
        {
            return definition.ToList();
        }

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
            var sb = new StringBuilder();

            // Erste Zeile: Überschriften
            foreach (var spalte in spalten)
            {
                sb.Append(EscapeCsvField(spalte.Ueberschrift));
                sb.Append(',');
            }
            sb.Length--; // Entferne das letzte Komma
            sb.Append("\r\n");

            // Datenzeilen
            if (zeilen != null)
            {
                foreach (var zeile in zeilen)
                {
                    foreach (var spalte in spalten)
                    {
                        var val = spalte.Wert(zeile);
                        sb.Append(EscapeCsvField(Formatieren(val)));
                        sb.Append(',');
                    }
                    sb.Length--; // Entferne das letzte Komma
                    sb.Append("\r\n");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Schreibt den CSV-Text in die angegebene Datei mit UTF-8 ohne BOM.
        /// </summary>
        public static void Schreiben<T>(IEnumerable<T> zeilen, IReadOnlyList<(string Ueberschrift, Func<T, object?> Wert)> spalten, string datei)
        {
            File.WriteAllText(datei, Erzeugen(zeilen, spalten), new UTF8Encoding(false));
        }

        #region Spaltendefinitionen

        public static readonly IReadOnlyList<(string Ueberschrift, Func<LagerZeile, object?> Wert)> LagerSpalten = ErstelleSpalten<LagerZeile>(
            ("Kategorie", z => z.Typ),
            ("Hersteller", z => z.Teil.Hersteller),
            ("Modell", z => z.Teil.Modell),
            ("EK", z => z.EinkaufsPreis),
            ("VK", z => z.VerkaufsPreis),
            ("Bestand", z => z.Bestand),
            ("Mindestbestand", z => z.Mindestbestand)
        );

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Kunde, object?> Wert)> KundenSpalten = ErstelleSpalten<Kunde>(
            ("Vorname", k => k.Vorname),
            ("Nachname", k => k.Nachname),
            ("Straße", k => k.Strasse),
            ("PLZ", k => k.Plz),
            ("Ort", k => k.Ort),
            ("E-Mail", k => k.Email),
            ("Telefon", k => k.Telefon),
            ("Ranking", k => k.Ranking)
        );

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Lieferant, object?> Wert)> LieferantenSpalten = ErstelleSpalten<Lieferant>(
            ("Name", l => l.Name),
            ("Straße", l => l.Strasse),
            ("PLZ", l => l.Plz),
            ("Ort", l => l.Ort),
            ("E-Mail", l => l.Email),
            ("Telefon", l => l.Telefon)
        );

        public static readonly IReadOnlyList<(string Ueberschrift, Func<OffeneRechnungZeile, object?> Wert)> RechnungenSpalten = ErstelleSpalten<OffeneRechnungZeile>(
            ("Nummer", r => r.Rechnungsnummer),
            ("Datum", r => r.Rechnung.Datum),
            ("Kunde", r => r.Kunde),
            ("Betrag", r => r.Betrag),
            ("Status", r => r.Status)
        );

        public static readonly IReadOnlyList<(string Ueberschrift, Func<Bestellung, object?> Wert)> BestellungenSpalten = ErstelleSpalten<Bestellung>(
            ("Nummer", b => b.Nummer),
            ("Datum", b => b.Datum),
            ("Lieferant", b => b.Lieferant.Name),
            ("Status", b => b.Status.ToString()),
            ("Betrag", b => b.Gesamtbetrag)
        );

        #endregion

        /// <summary>
        /// Maskiert ein Feld für den CSV-Export gemäß RFC 4180.
        /// Enthält das Feld Komma, Anführungszeichen, CR oder LF, wird es in Anführungszeichen gesetzt.
        /// Interne Anführungszeichen werden verdoppelt.
        /// </summary>
        private static string EscapeCsvField(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\r") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}
