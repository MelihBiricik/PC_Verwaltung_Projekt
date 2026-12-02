using System;
using System.Text.RegularExpressions;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Ein Lieferant der PC-Verwaltung.
    /// </summary>
    public class Lieferant
    {
        /// <summary>
        /// Die eindeutige Kennung des Lieferanten.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Der Name des Lieferanten.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Die Straße des Lieferanten.
        /// </summary>
        public string Strasse { get; }

        /// <summary>
        /// Die Postleitzahl des Lieferanten.
        /// </summary>
        public string Plz { get; }

        /// <summary>
        /// Der Ort des Lieferanten.
        /// </summary>
        public string Ort { get; }

        /// <summary>
        /// Die E-Mail-Adresse des Lieferanten.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Die Telefonnummer des Lieferanten.
        /// </summary>
        public string Telefon { get; }

        /// <summary>
        /// Erstellt einen neuen Lieferanten.
        /// </summary>
        /// <param name="name">Der Name des Lieferanten.</param>
        /// <param name="plz">Die Postleitzahl des Lieferanten.</param>
        /// <param name="ort">Der Ort des Lieferanten.</param>
        /// <param name="strasse">Die Straße des Lieferanten (optional, Standard: leer).</param>
        /// <param name="email">Die E-Mail-Adresse des Lieferanten (optional, Standard: leer).</param>
        /// <param name="telefon">Die Telefonnummer des Lieferanten (optional, Standard: leer).</param>
        /// <param name="id">Die eindeutige Kennung des Lieferanten (optional). Wenn nicht angegeben, wird eine neue GUID generiert.</param>
        public Lieferant(string name, string plz, string ort, string strasse = "", string email = "", string telefon = "", Guid? id = null)
        {
            this.Id = id ?? Guid.NewGuid();

            // Trim und Null-Handling
            this.Name = name?.Trim() ?? "";
            this.Plz = plz?.Trim() ?? "";
            this.Ort = ort?.Trim() ?? "";
            this.Strasse = strasse?.Trim() ?? "";
            this.Email = email?.Trim() ?? "";
            this.Telefon = telefon?.Trim() ?? "";

            // Validierung
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                throw new ArgumentException("Name darf nicht leer sein.");
            }

            if (string.IsNullOrWhiteSpace(this.Ort))
            {
                throw new ArgumentException("Ort darf nicht leer sein.");
            }

            if (this.Plz.Length != 5 || !this.Plz.All(char.IsAsciiDigit))
            {
                throw new ArgumentException("PLZ muss genau 5 Ziffern enthalten.");
            }

            if (!string.IsNullOrWhiteSpace(this.Email) && !IstGueltigeEmail(this.Email))
            {
                throw new ArgumentException("E-Mail-Adresse ist ungültig.");
            }
        }

        /// <summary>
        /// Überprüft, ob die angegebene E-Mail-Adresse gültig ist.
        /// </summary>
        /// <param name="email">Die zu überprüfende E-Mail-Adresse.</param>
        /// <returns>True, wenn die E-Mail-Adresse gültig ist oder leer, andernfalls False.</returns>
        public static bool IstGueltigeEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true;
            }

            // Regex: Einmal @, davor nicht leer, danach nicht leer, danach Punkt mit Zeichen davor und danach, keine Leerzeichen
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung des Lieferanten zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Name}, {Plz} {Ort}";
        }
    }
}
