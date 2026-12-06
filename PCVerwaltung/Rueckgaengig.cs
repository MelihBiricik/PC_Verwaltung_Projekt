using System;
using System.Collections.ObjectModel;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Stellt Funktionen zum Rückgängigmachen von Aktionen bereit.
    /// </summary>
    public static class Rueckgaengig
    {
        /// <summary>
        /// Die Gültigkeitsdauer der Rückgängig-Funktion in Sekunden.
        /// </summary>
        public static TimeSpan Gueltigkeit { get; set; } = TimeSpan.FromSeconds(10);

        /// <summary>
        /// Gibt die aktuelle Zeit zurück (für Tests anpassbar).
        /// </summary>
        public static Func<DateTime> Jetzt { get; set; } = () => DateTime.Now;

        /// <summary>
        /// Wird ausgelöst, wenn die erinnerte Aktion geändert wird.
        /// </summary>
        public static event Action? Geaendert;

        /// <summary>
        /// Die Bezeichnung der erinnerten Aktion.
        /// </summary>
        public static string? Bezeichnung { get; private set; }

        // Gemerkte Wiederherstellung und Zeitpunkt der Löschung
        private static Func<bool>? _gemerkteAktion;
        private static DateTime? _gemerktZeitpunkt;

        /// <summary>
        /// Gibt an, ob die Rückgängig-Funktion verfügbar ist.
        /// </summary>
        public static bool IstVerfuegbar => _gemerkteAktion != null && (Jetzt() - _gemerktZeitpunkt) < Gueltigkeit;

        /// <summary>
        /// Merkt eine Aktion für die Rückgängig-Funktion.
        /// </summary>
        /// <param name="bezeichnung">Die Bezeichnung der Aktion.</param>
        /// <param name="wiederherstellen">Die Funktion zum Wiederherstellen.</param>
        public static void Merken(string bezeichnung, Func<bool> wiederherstellen)
        {
            _gemerkteAktion = wiederherstellen;
            _gemerktZeitpunkt = Jetzt();
            Bezeichnung = bezeichnung;
            Geaendert?.Invoke();
        }

        /// <summary>
        /// Führt die erinnerte Aktion aus.
        /// </summary>
        /// <returns>True, wenn die Aktion erfolgreich ausgeführt wurde, andernfalls false.</returns>
        public static bool Ausfuehren()
        {
            if (!IstVerfuegbar)
            {
                Verwerfen();
                return false;
            }

            bool ergebnis = _gemerkteAktion!();
            _gemerkteAktion = null;
            _gemerktZeitpunkt = null;
            Bezeichnung = null;
            Geaendert?.Invoke();
            return ergebnis;
        }

        /// <summary>
        /// Verwirft die erinnerte Aktion.
        /// </summary>
        public static void Verwerfen()
        {
            _gemerkteAktion = null;
            _gemerktZeitpunkt = null;
            Bezeichnung = null;
            Geaendert?.Invoke();
        }

        /// <summary>
        /// Löscht einen Eintrag aus einer Sammlung und merkt ihn sich für die Rückgängig-Funktion.
        /// </summary>
        /// <typeparam name="T">Der Typ der Sammlungselemente.</typeparam>
        /// <param name="sammlung">Die ObservableCollection.</param>
        /// <param name="eintrag">Der zu löschende Eintrag.</param>
        /// <param name="bezeichnung">Die Bezeichnung der Aktion.</param>
        public static void Loeschen<T>(ObservableCollection<T> sammlung, T eintrag, string bezeichnung) where T : class
        {
            int index = sammlung.IndexOf(eintrag);
            if (index == -1) return;

            sammlung.Remove(eintrag);

            Merken(bezeichnung, () =>
            {
                // Nur wiederherstellen, wenn der Eintrag fehlt und seine Bezüge noch bestehen.
                if (sammlung.Contains(eintrag)) return false;
                if (!KannWiederhergestelltWerden(eintrag)) return false;

                sammlung.Insert(Math.Min(index, sammlung.Count), eintrag);
                return true;
            });
        }

        /// <summary>
        /// Prüft, ob ein Objekt wiederhergestellt werden kann.
        /// </summary>
        /// <param name="eintrag">Das zu prüfende Objekt.</param>
        /// <returns>True, wenn das Objekt wiederhergestellt werden kann, andernfalls false.</returns>
        private static bool KannWiederhergestelltWerden(object eintrag)
        {
            if (eintrag is PC pc)
            {
                return App.Cases.Contains(pc.Case) &&
                       App.CPUs.Contains(pc.Cpu) &&
                       App.Mainboards.Contains(pc.Mainboard) &&
                       App.Rams.Contains(pc.Ram) &&
                       App.SSDs.Contains(pc.Ssd) &&
                       App.Netzteile.Contains(pc.Netzteil);
            }
            return true;
        }
    }
}
