using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt die Einstellungen für die Anwendung dar.
    /// </summary>
    public sealed class Einstellungen
    {
        /// <summary>
        /// Ruft die aktuelle Darstellungseinstellung ab.
        /// </summary>
        public Darstellung Darstellung { get; }

        /// <summary>
        /// Initialisiert eine neue Instanz der Einstellungen-Klasse.
        /// </summary>
        /// <param name="darstellung">Die zu verwendende Darstellung.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Darstellung ungültig ist.</exception>
        public Einstellungen(Darstellung darstellung)
        {
            if (!Enum.IsDefined(darstellung))
            {
                throw new ArgumentException("Ungültige Darstellung.");
            }

            Darstellung = darstellung;
        }

        /// <summary>
        /// Gibt die Standard-Einstellungen zurück.
        /// </summary>
        public static Einstellungen Standard => new(Darstellung.System);

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der aktuellen Einstellungen zurück.
        /// </summary>
        /// <returns>Die Zeichenfolgendarstellung.</returns>
        public override string ToString()
        {
            return $"Darstellung: {Darstellung}";
        }
    }
}
