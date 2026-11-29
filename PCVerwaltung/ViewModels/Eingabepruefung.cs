using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Statische Hilfsmethoden zur Validierung und Umwandlung von Eingaben.
    /// </summary>
    public static class Eingabepruefung
    {
        /// <summary>
        /// Überprüft, ob der angegebene Wert ein gültiger Preis ist.
        /// </summary>
        /// <param name="wert">Der zu prüfende Preis als Zeichenfolge.</param>
        /// <param name="ctx">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? PreisPruefen(string? wert, ValidationContext ctx)
        {
            if (!decimal.TryParse(wert, NumberStyles.Number, CultureInfo.CurrentCulture, out _))
            {
                return new ValidationResult("Bitte einen gültigen Preis angeben.");
            }
            return ValidationResult.Success;
        }

        /// <summary>
        /// Überprüft, ob der angegebene Wert eine Ganzzahl größer als Null ist.
        /// </summary>
        /// <param name="wert">Der zu prüfende Wert als Zeichenfolge.</param>
        /// <param name="ctx">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? GanzzahlGroesserNullPruefen(string? wert, ValidationContext ctx)
        {
            if (!int.TryParse(wert, out int zahl) || zahl <= 0)
            {
                return new ValidationResult($"Bitte {ctx.DisplayName} angeben.");
            }
            return ValidationResult.Success;
        }

        /// <summary>
        /// Wandelt eine Zeichenfolge in einen Preis um.
        /// </summary>
        /// <param name="text">Der Preis als Zeichenfolge.</param>
        /// <returns>Der umgewandelte Preis.</returns>
        public static decimal PreisParsen(string text) => decimal.Parse(text, NumberStyles.Number, CultureInfo.CurrentCulture);

        /// <summary>
        /// Wandelt eine Zeichenfolge in eine Ganzzahl um.
        /// </summary>
        /// <param name="text">Der Wert als Zeichenfolge.</param>
        /// <returns>Die umgewandelte Ganzzahl.</returns>
        public static int GanzzahlParsen(string text) => int.Parse(text);
    }
}
