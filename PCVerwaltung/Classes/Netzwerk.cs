using System;
using System.Collections.Generic;
using System.Globalization;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Stellt eine Netzwerkadresse mit Subnetzmaske dar.
    /// </summary>
    public class Netzwerk
    {
        private readonly uint _router;
        private readonly uint _netz;
        private readonly uint _broadcast;

        /// <summary>
        /// Die Router-Adresse als String.
        /// </summary>
        public string RouterAdresse { get; }

        /// <summary>
        /// Die Länge des Präfixes (Subnetzmaske).
        /// </summary>
        public int PraefixLaenge { get; }

        /// <summary>
        /// Erstellt eine neue Netzwerk-Instanz.
        /// </summary>
        /// <param name="routerAdresse">Die Router-Adresse im Format a.b.c.d</param>
        /// <param name="praefixLaenge">Die Länge des Präfixes (8 bis 30)</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn die Adresse ungültig ist oder das Präfix außerhalb des gültigen Bereichs liegt.</exception>
        public Netzwerk(string routerAdresse, int praefixLaenge)
        {
            if (string.IsNullOrWhiteSpace(routerAdresse))
            {
                throw new ArgumentException("Die Router-Adresse darf nicht leer sein.", nameof(routerAdresse));
            }

            string bereinigteAdresse = routerAdresse.Trim();
            string[] teile = bereinigteAdresse.Split('.');
            if (teile.Length != 4)
            {
                throw new ArgumentException("Ungültige IP-Adresse: erwartet wird das Format a.b.c.d.", nameof(routerAdresse));
            }

            byte[] oktette = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                if (!TeilParsen(teile[i], out oktette[i]))
                {
                    throw new ArgumentException("Ungültige IP-Adresse: erwartet wird das Format a.b.c.d.", nameof(routerAdresse));
                }
            }

            if (praefixLaenge < 8 || praefixLaenge > 30)
            {
                throw new ArgumentException("Das Präfix muss zwischen 8 und 30 liegen.", nameof(praefixLaenge));
            }

            // Konvertierung IP->uint im Big-Endian-Format
            _router = (uint)(oktette[0] << 24 | oktette[1] << 16 | oktette[2] << 8 | oktette[3]);

            uint maske = uint.MaxValue << (32 - praefixLaenge);
            _netz = _router & maske;
            _broadcast = _netz | ~maske;

            if (_router == _netz || _router == _broadcast)
            {
                throw new ArgumentException("Die Router-Adresse darf nicht Netz- oder Broadcast-Adresse sein.", nameof(routerAdresse));
            }

            RouterAdresse = string.Join('.', oktette);
            PraefixLaenge = praefixLaenge;
        }

        /// <summary>
        /// Wandelt einen Adressteil in ein Byte um (nur Ziffern 0-9, Wert 0 bis 255).
        /// </summary>
        private static bool TeilParsen(string teil, out byte wert)
        {
            return byte.TryParse(teil, NumberStyles.None, CultureInfo.InvariantCulture, out wert);
        }

        /// <summary>
        /// Konvertiert eine uint-Adresse zurück in ein String-Format a.b.c.d.
        /// </summary>
        /// <param name="adresse">Die uint-Adresse im Big-Endian-Format.</param>
        /// <returns>Die IP-Adresse als String.</returns>
        private static string AdresseAlsText(uint adresse)
        {
            return $"{(adresse >> 24) & 0xFF}.{(adresse >> 16) & 0xFF}.{(adresse >> 8) & 0xFF}.{adresse & 0xFF}";
        }

        /// <summary>
        /// Gibt eine Liste von verfügbaren IP-Adressen zurück, die vergeben werden können.
        /// </summary>
        /// <param name="anzahlPcs">Die Anzahl der PCs, für die Adressen benötigt werden.</param>
        /// <returns>Eine schreibgeschützte Liste von IP-Adressen.</returns>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn nicht genug Adressen verfügbar sind.</exception>
        public IReadOnlyList<string> AdressenVergeben(int anzahlPcs)
        {
            if (anzahlPcs <= 0)
            {
                throw new ArgumentException("Die Anzahl der PCs muss größer als 0 sein.", nameof(anzahlPcs));
            }

            List<string> adressen = new List<string>();
            uint aktuelleAdresse = _router + 1;

            for (int i = 0; i < anzahlPcs; i++)
            {
                // Prüfe ob Broadcast erreicht wurde
                if (aktuelleAdresse >= _broadcast)
                {
                    throw new ArgumentException("Nicht genug verfügbare Adressen im Subnetz. Die Broadcast-Adresse wurde erreicht.", nameof(anzahlPcs));
                }

                adressen.Add(AdresseAlsText(aktuelleAdresse));
                aktuelleAdresse++;
            }

            return adressen.AsReadOnly();
        }

        /// <summary>
        /// Gibt die Netzwerkadresse zurück.
        /// </summary>
        public string Netz => AdresseAlsText(_netz);

        /// <summary>
        /// Gibt die Broadcast-Adresse zurück.
        /// </summary>
        public string Broadcast => AdresseAlsText(_broadcast);

        /// <summary>
        /// Gibt eine Zeichenfolge zurück, die die Netzwerkadresse und das Präfix darstellt.
        /// </summary>
        /// <returns>Die Netzwerkadresse im Format router/praefix.</returns>
        public override string ToString()
        {
            return $"{RouterAdresse}/{PraefixLaenge}";
        }
    }
}
