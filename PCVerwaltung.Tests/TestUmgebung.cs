using System;
using System.IO;
using System.Runtime.CompilerServices;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests
{
    /// <summary>
    /// Testumgebung für die PCVerwaltung-Tests.
    /// Initialisiert temporäre Ordner für die Persistenz und sorgt für sauberes Aufräumen.
    /// </summary>
    internal static class TestUmgebung
    {
        /// <summary>
        /// Initialisiert die Testumgebung.
        /// Erstellt einen temporären Ordner, setzt ihn als Speicherort für JSON-Daten
        /// und registriert einen Handler für den Prozess-Exit, um den Ordner zu löschen.
        /// </summary>
        [System.Runtime.CompilerServices.ModuleInitializer]
        internal static void Initialisieren()
        {
            // Temporären Ordner erstellen
            string tempOrdner = Path.Combine(Path.GetTempPath(), "PCVerwaltungTests_" + Guid.NewGuid().ToString("N"));
            
            // Ordner setzen als Speicherort für JSON-Daten
            JsonSpeicher.OrdnerSetzen(tempOrdner);
            
            // Handler für den Prozess-Exit registrieren
            AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
            {
                try
                {
                    // Ordner rekursiv löschen
                    if (Directory.Exists(tempOrdner))
                    {
                        Directory.Delete(tempOrdner, recursive: true);
                    }
                }
                catch (IOException)
                {
                    // IOException ignorieren
                }
                catch (UnauthorizedAccessException)
                {
                    // UnauthorizedAccessException ignorieren
                }
            };
        }
    }
}
