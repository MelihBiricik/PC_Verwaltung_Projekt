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
        /// Ruft den Verzugszinssatz in Prozent ab.
        /// </summary>
        public decimal VerzugszinsProzent { get; }

        /// <summary>
        /// Initialisiert eine neue Instanz der Einstellungen-Klasse.
        /// </summary>
        /// <param name="darstellung">Die zu verwendende Darstellung.</param>
        /// <param name="ersterStartBeantwortet">Gibt an, ob der erste Start beantwortet wurde.</param>
        /// <param name="verzugszinsProzent">Der Verzugszinssatz in Prozent (Standard: 5).</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Darstellung oder der Verzugszinssatz ungültig ist.</exception>
        public Einstellungen(Darstellung darstellung, bool ersterStartBeantwortet = false, decimal verzugszinsProzent = 5m)
        {
            if (!Enum.IsDefined(darstellung))
            {
                throw new ArgumentException("Ungültige Darstellung.");
            }

            if (verzugszinsProzent < 0 || verzugszinsProzent > 20)
            {
                throw new ArgumentException("Der Verzugszins muss zwischen 0 und 20 Prozent liegen.");
            }

            Darstellung = darstellung;
            ErsterStartBeantwortet = ersterStartBeantwortet;
            VerzugszinsProzent = verzugszinsProzent;
        }

        /// <summary>
        /// Gibt die Standard-Einstellungen zurück.
        /// </summary>
        public static Einstellungen Standard => new(Darstellung.System, false, 5m);

        /// <summary>
        /// Erstellt eine neue Instanz mit geänderter Darstellung.
        /// </summary>
        /// <param name="darstellung">Die neue Darstellung.</param>
        /// <returns>Neue Einstellungen-Instanz.</returns>
        public Einstellungen MitDarstellung(Darstellung darstellung)
        {
            return new Einstellungen(darstellung, ErsterStartBeantwortet, VerzugszinsProzent);
        }

        /// <summary>
        /// Erstellt eine neue Instanz mit dem Flag "ErsterStart beantwortet" auf true gesetzt.
        /// </summary>
        /// <returns>Neue Einstellungen-Instanz.</returns>
        public Einstellungen MitErsterStartBeantwortet()
        {
            return new Einstellungen(Darstellung, true, VerzugszinsProzent);
        }

        /// <summary>
        /// Erstellt eine neue Instanz mit geändertem Verzugszinssatz.
        /// </summary>
        /// <param name="verzugszinsProzent">Der neue Verzugszinssatz in Prozent.</param>
        /// <returns>Neue Einstellungen-Instanz.</returns>
        public Einstellungen MitVerzugszinsProzent(decimal verzugszinsProzent)
        {
            return new Einstellungen(Darstellung, ErsterStartBeantwortet, verzugszinsProzent);
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der aktuellen Einstellungen zurück.
        /// </summary>
        /// <returns>Die Zeichenfolgendarstellung.</returns>
        public override string ToString()
        {
            return $"Darstellung: {Darstellung}, ErsterStart beantwortet: {ErsterStartBeantwortet}, Verzugszins: {VerzugszinsProzent} %";
        }
    }
}
