using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;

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
        /// <param name="kontext">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? PreisPruefen(string? wert, ValidationContext kontext)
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
        /// <param name="kontext">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? GanzzahlGroesserNullPruefen(string? wert, ValidationContext kontext)
        {
            if (!int.TryParse(wert, out int zahl) || zahl <= 0)
            {
                return new ValidationResult($"Bitte {kontext.DisplayName} angeben.");
            }
            return ValidationResult.Success;
        }

        /// <summary>
        /// Überprüft, ob der angegebene Wert ein gültiger Bestand ist.
        /// </summary>
        /// <param name="wert">Der zu prüfende Bestand als Zeichenfolge.</param>
        /// <param name="kontext">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? BestandPruefen(string? wert, ValidationContext kontext)
        {
            if (!int.TryParse(wert, out int zahl) || zahl < 0)
            {
                return new ValidationResult("Bitte einen Bestand von 0 oder mehr angeben.");
            }
            return ValidationResult.Success;
        }

        /// <summary>
        /// Überprüft, ob die Postleitzahl aus genau 5 Ziffern besteht.
        /// </summary>
        /// <param name="wert">Die zu prüfende PLZ.</param>
        /// <param name="kontext">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? PlzPruefen(string? wert, ValidationContext kontext)
        {
            if (wert == null || wert.Length != 5 || !wert.All(char.IsAsciiDigit))
            {
                return new ValidationResult("PLZ muss genau 5 Ziffern enthalten.");
            }
            return ValidationResult.Success;
        }

        /// <summary>
        /// Überprüft, ob die E-Mail-Adresse leer oder gültig ist.
        /// </summary>
        /// <param name="wert">Die zu prüfende E-Mail-Adresse.</param>
        /// <param name="kontext">Der Validierungskontext.</param>
        /// <returns>Ein ValidationResult, das angibt, ob die Prüfung erfolgreich war.</returns>
        public static ValidationResult? EmailPruefen(string? wert, ValidationContext kontext)
        {
            if (!PCVerwaltung.Classes.Lieferant.IstGueltigeEmail(wert?.Trim()))
            {
                return new ValidationResult("E-Mail-Adresse ist ungültig.");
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
