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
        /// Ruft ab, ob der erste Start beantwortet wurde.
        /// </summary>
        public bool ErsterStartBeantwortet { get; }

        /// <summary>
        /// Initialisiert eine neue Instanz der Einstellungen-Klasse.
        /// </summary>
        /// <param name="darstellung">Die zu verwendende Darstellung.</param>
        /// <param name="ersterStartBeantwortet">Gibt an, ob der erste Start beantwortet wurde.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Darstellung ungültig ist.</exception>
        public Einstellungen(Darstellung darstellung, bool ersterStartBeantwortet = false)
        {
            if (!Enum.IsDefined(darstellung))
            {
                throw new ArgumentException("Ungültige Darstellung.");
            }

            Darstellung = darstellung;
            ErsterStartBeantwortet = ersterStartBeantwortet;
        }

        /// <summary>
        /// Gibt die Standard-Einstellungen zurück.
        /// </summary>
        public static Einstellungen Standard => new(Darstellung.System, false);

        /// <summary>
        /// Erstellt eine neue Instanz mit geänderter Darstellung.
        /// </summary>
        /// <param name="darstellung">Die neue Darstellung.</param>
        /// <returns>Neue Einstellungen-Instanz.</returns>
        public Einstellungen MitDarstellung(Darstellung darstellung)
        {
            return new Einstellungen(darstellung, ErsterStartBeantwortet);
        }

        /// <summary>
        /// Erstellt eine neue Instanz mit dem Flag "ErsterStart beantwortet" auf true gesetzt.
        /// </summary>
        /// <returns>Neue Einstellungen-Instanz.</returns>
        public Einstellungen MitErsterStartBeantwortet()
        {
            return new Einstellungen(Darstellung, true);
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der aktuellen Einstellungen zurück.
        /// </summary>
        /// <returns>Die Zeichenfolgendarstellung.</returns>
        public override string ToString()
        {
            return $"Darstellung: {Darstellung}, ErsterStart beantwortet: {ErsterStartBeantwortet}";
        }
    }
}
