using System;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Hilfsklassen für Preisberechnungen.
    /// </summary>
    internal static class PreisHilfe
    {
        /// <summary>
        /// Ermittelt den Verkaufspreis. Wenn der angegebene Verkaufspreis größer als 0 ist, wird dieser verwendet.
        /// Andernfalls wird der alte Preis verwendet, falls vorhanden, sonst der angegebene Verkaufspreis.
        /// </summary>
        /// <param name="verkaufsPreis">Der aktuelle Verkaufspreis.</param>
        /// <param name="altPreis">Der alte Preis aus älteren JSON-Dateien (kann null sein).</param>
        /// <returns>Der zu verwendende Verkaufspreis.</returns>
        public static decimal Verkaufspreis(decimal verkaufsPreis, decimal? altPreis) 
            => verkaufsPreis > 0 ? verkaufsPreis : altPreis ?? verkaufsPreis;
    }
}
