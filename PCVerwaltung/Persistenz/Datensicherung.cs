using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Statische Klasse für Datensicherungsoperationen.
    /// </summary>
    public static class Datensicherung
    {
        /// <summary>
        /// Liste der Dateinamen, die bei Backups berücksichtigt werden.
        /// </summary>
        public static readonly IReadOnlyList<string> DatenDateien = new[]
        {
            "gehaeuse.json", "cpus.json", "mainboards.json", "rams.json",
            "ssds.json", "netzteile.json", "kunden.json", "pcs.json",
            "firma.json", "rechnungen.json", "lagerbewegungen.json",
            "lieferanten.json", "bestellungen.json"
        };

        /// <summary>Optionale Dateien, die im Backup fehlen dürfen (ältere Backups).</summary>
        public static readonly IReadOnlyList<string> OptionaleDatenDateien = new[] { "mahnungen.json", "angebote.json", "lagerwerte.json", "zaehler.json" };

        /// <summary>
        /// Erstellt ein ZIP-Backup der Datendateien im angegebenen Ziel.
        /// </summary>
        /// <param name="zielDatei">Pfad zur ZIP-Datei.</param>
        public static void BackupErstellen(string zielDatei)
        {
            // Aktuellen Stand speichern, damit jede Datendatei vorhanden und aktuell ist.
            Datenspeicher.AllesSpeichern();
            DateienPacken(zielDatei);
        }

        /// <summary>
        /// Packt die vorhandenen Datendateien ohne vorheriges Speichern in die ZIP-Datei.
        /// </summary>
        /// <param name="zielDatei">Pfad zur ZIP-Datei.</param>
        private static void DateienPacken(string zielDatei)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(zielDatei)!);
            using var zip = ZipFile.Open(zielDatei, ZipArchiveMode.Create);
            foreach (var datei in DatenDateien.Concat(OptionaleDatenDateien))
            {
                var quelle = Path.Combine(JsonSpeicher.Ordner, datei);
                if (File.Exists(quelle))
                {
                    zip.CreateEntryFromFile(quelle, datei);
                }
            }
        }

        /// <summary>
        /// Erstellt ein Sicherheits-Backup im Backups-Ordner.
        /// </summary>
        /// <returns>Pfad zur erstellten ZIP-Datei.</returns>
        public static string SicherheitsBackupErstellen()
        {
            var backupsOrdner = Path.Combine(JsonSpeicher.Ordner, "Backups");
            Directory.CreateDirectory(backupsOrdner);
            var name = $"Sicherheit-{DateTime.Now:yyyy-MM-dd-HHmmss}.zip";
            var pfad = Path.Combine(backupsOrdner, name);
            BackupErstellen(pfad);
            return pfad;
        }

        /// <summary>
        /// Erstellt ein automatisches Backup im Backups-Ordner.
        /// </summary>
        /// <param name="zeitpunkt">Der Zeitpunkt für das Backup (Standard: DateTime.Now).</param>
        /// <returns>Pfad zur erstellten ZIP-Datei oder null, wenn keine Datendateien vorhanden sind.</returns>
        public static string? AutomatischesBackupErstellen(DateTime? zeitpunkt = null)
        {
            // Prüfen, ob mindestens eine Datendatei existiert (sonst erster Start).
            if (!DatenDateien.Any(d => File.Exists(Path.Combine(JsonSpeicher.Ordner, d))))
            {
                return null;
            }

            var backupsOrdner = Path.Combine(JsonSpeicher.Ordner, "Backups");
            Directory.CreateDirectory(backupsOrdner);
            var name = $"auto-{zeitpunkt ?? DateTime.Now:yyyy-MM-dd-HHmmss}.zip";
            var pfad = Path.Combine(backupsOrdner, name);

            // Kein Speichern: beim Start sind die Daten noch nicht geladen.
            DateienPacken(pfad);
            AlteAutoBackupsLoeschen();
            return pfad;
        }

        /// <summary>
        /// Löscht alte automatische Backups im Backups-Ordner.
        /// </summary>
        /// <param name="behalten">Anzahl der zu behaltenden Backups.</param>
        public static void AlteAutoBackupsLoeschen(int behalten = 5)
        {
            var backupsOrdner = Path.Combine(JsonSpeicher.Ordner, "Backups");
            if (!Directory.Exists(backupsOrdner)) return;

            var dateien = Directory.GetFiles(backupsOrdner, "auto-*.zip");
            var zuLoeschen = dateien.OrderByDescending(f => Path.GetFileName(f)).Skip(behalten).ToList();
            foreach (var datei in zuLoeschen)
            {
                File.Delete(datei);
            }
        }

        /// <summary>
        /// Stellt ein Backup aus der angegebenen ZIP-Datei wieder her.
        /// </summary>
        /// <param name="zipDatei">Pfad zur ZIP-Datei.</param>
        public static void BackupWiederherstellen(string zipDatei)
        {
            ZipPruefen(zipDatei);
            SicherheitsBackupErstellen();
            using (var zip = ZipFile.OpenRead(zipDatei))
            {
                foreach (var eintrag in zip.Entries)
                {
                    if (DatenDateien.Contains(eintrag.FullName) || OptionaleDatenDateien.Contains(eintrag.FullName))
                    {
                        var ziel = Path.Combine(JsonSpeicher.Ordner, eintrag.FullName);
                        var tmp = ziel + ".tmp";
                        File.WriteAllBytes(tmp, EintragLesen(eintrag));
                        File.Move(tmp, ziel, true);
                    }
                }

                foreach (var name in OptionaleDatenDateien)
                {
                    if (zip.GetEntry(name) == null)
                    {
                        File.WriteAllText(Path.Combine(JsonSpeicher.Ordner, name), "[]");
                    }
                }
            }
            Datenspeicher.AusOrdnerLaden(JsonSpeicher.Ordner);
        }

        private static void ZipPruefen(string zipDatei)
        {
            using var zip = ZipOeffnen(zipDatei);

            // Alle Pflichtdateien prüfen
            foreach (var datei in DatenDateien)
            {
                var eintrag = zip.GetEntry(datei);
                EintragPruefen(eintrag, datei);
            }

            // Optionale Dateien prüfen, falls vorhanden
            foreach (var datei in OptionaleDatenDateien)
            {
                var eintrag = zip.GetEntry(datei);
                if (eintrag != null)
                {
                    EintragPruefen(eintrag, datei);
                }
            }
        }

        private static void EintragPruefen(ZipArchiveEntry? eintrag, string datei)
        {
            // Prüfen, ob der Eintrag existiert
            if (eintrag == null)
            {
                throw new InvalidDataException($"Das Backup ist ungültig: {datei} fehlt.");
            }

            try
            {
                using var stream = eintrag.Open();
                using var dokument = JsonDocument.Parse(stream);
                if (dokument.RootElement.ValueKind != JsonValueKind.Array)
                    throw new InvalidDataException();
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidDataException)
            {
                throw new InvalidDataException($"Das Backup ist ungültig: {datei} ist defekt.");
            }
        }

        /// <summary>Öffnet die ZIP-Datei; eine Datei, die kein ZIP ist, ergibt eine deutsche Fehlermeldung.</summary>
        private static ZipArchive ZipOeffnen(string zipDatei)
        {
            try
            {
                return ZipFile.OpenRead(zipDatei);
            }
            catch (InvalidDataException)
            {
                throw new InvalidDataException("Das Backup ist ungültig: Die Datei ist kein ZIP-Archiv.");
            }
        }

        private static byte[] EintragLesen(ZipArchiveEntry eintrag)
        {
            using var stream = eintrag.Open();
            using var speicher = new MemoryStream();
            stream.CopyTo(speicher);
            return speicher.ToArray();
        }
    }
}
