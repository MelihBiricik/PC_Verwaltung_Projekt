using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Statische Klasse für den Umgang mit JSON-Daten.
    /// </summary>
    public static class JsonSpeicher
    {
        /// <summary>
        /// Der Pfad zum Ordner für die Daten.
        /// </summary>
        public static string Ordner { get; private set; } = StandardOrdner();

        private static string StandardOrdner()
        {
            string? umgebung = Environment.GetEnvironmentVariable("PCVERWALTUNG_DATENORDNER");
            if (!string.IsNullOrWhiteSpace(umgebung))
            {
                return umgebung;
            }
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PCVerwaltung");
        }

        /// <summary>
        /// Optionen für die Serialisierung.
        /// </summary>
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>
        /// Lädt Daten vom Typ T aus einer JSON-Datei.
        /// </summary>
        /// <typeparam name="T">Der Typ der Daten.</typeparam>
        /// <param name="dateiname">Der Name der Datei.</param>
        /// <param name="ordner">Der Ordnerpfad. Wenn null, wird der Standardordner verwendet.</param>
        /// <returns>Eine Liste der geladenen Daten oder null, wenn die Datei fehlt.</returns>
        public static List<T>? Laden<T>(string dateiname, string? ordner = null)
        {
            string pfadOrdner = ordner ?? Ordner;
            Directory.CreateDirectory(pfadOrdner);
            string pfad = Path.Combine(pfadOrdner, dateiname);
            if (!File.Exists(pfad))
            {
                return null;
            }
            string jsonText = File.ReadAllText(pfad);
            return JsonSerializer.Deserialize<List<T>>(jsonText, _jsonOptions);
        }

        /// <summary>
        /// Speichert Daten vom Typ T in eine JSON-Datei.
        /// </summary>
        /// <typeparam name="T">Der Typ der Daten.</typeparam>
        /// <param name="dateiname">Der Name der Datei.</param>
        /// <param name="daten">Die zu speichernden Daten.</param>
        /// <param name="ordner">Der Ordnerpfad. Wenn null, wird der Standardordner verwendet.</param>
        public static void Speichern<T>(string dateiname, IEnumerable<T> daten, string? ordner = null)
        {
            string pfadOrdner = ordner ?? Ordner;
            Directory.CreateDirectory(pfadOrdner);
            string ziel = Path.Combine(pfadOrdner, dateiname);
            string temp = ziel + ".tmp";
            string jsonText = JsonSerializer.Serialize(daten, _jsonOptions);
            File.WriteAllText(temp, jsonText, new System.Text.UTF8Encoding(false));
            File.Move(temp, ziel, overwrite: true);
        }

        /// <summary>
        /// Benennt eine beschädigte Datei um.
        /// </summary>
        /// <param name="dateiname">Der Name der Datei.</param>
        public static void DefekteDateiUmbenennen(string dateiname)
        {
            string ziel = Path.Combine(Ordner, Path.ChangeExtension(dateiname, ".defekt"));
            string quelle = Path.Combine(Ordner, dateiname);
            File.Move(quelle, ziel, overwrite: true);
        }

        /// <summary>
        /// Setzt den Ordner für die Daten.
        /// </summary>
        /// <param name="ordner">Der neue Ordnerpfad.</param>
        /// <exception cref="ArgumentException">Wird geworfen, wenn der Ordnerpfad null oder nur Leerzeichen enthält.</exception>
        public static void OrdnerSetzen(string ordner)
        {
            if (string.IsNullOrWhiteSpace(ordner))
            {
                throw new ArgumentException("Der Ordnerpfad darf nicht null oder nur Leerzeichen enthalten.", nameof(ordner));
            }
            Ordner = ordner;
        }
    }
}
