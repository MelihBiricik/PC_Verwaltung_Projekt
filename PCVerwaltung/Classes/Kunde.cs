using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Ein Kunde der PC-Verwaltung.
    /// </summary>
    public class Kunde
    {
        /// <summary>
        /// Die eindeutige Kennung des Kunden.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Der Vorname des Kunden.
        /// </summary>
        public string Vorname { get; }

        /// <summary>
        /// Der Nachname des Kunden.
        /// </summary>
        public string Nachname { get; }

        /// <summary>
        /// Die Straße des Kunden.
        /// </summary>
        public string Strasse { get; }

        /// <summary>
        /// Die Postleitzahl des Kunden.
        /// </summary>
        public string Plz { get; }

        /// <summary>
        /// Der Ort des Kunden.
        /// </summary>
        public string Ort { get; }

        /// <summary>
        /// Die E-Mail-Adresse des Kunden.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Die Telefonnummer des Kunden.
        /// </summary>
        public string Telefon { get; }

        /// <summary>
        /// Das Zahlungsranking des Kunden.
        /// </summary>
        public Ranking Ranking { get; }

        /// <summary>
        /// Erstellt einen neuen Kunden.
        /// </summary>
        /// <param name="nachname">Der Nachname des Kunden.</param>
        /// <param name="plz">Die Postleitzahl des Kunden.</param>
        /// <param name="ort">Der Ort des Kunden.</param>
        /// <param name="vorname">Der Vorname des Kunden (optional, Standard: leer).</param>
        /// <param name="strasse">Die Straße des Kunden (optional, Standard: leer).</param>
        /// <param name="email">Die E-Mail-Adresse des Kunden (optional, Standard: leer).</param>
        /// <param name="telefon">Die Telefonnummer des Kunden (optional, Standard: leer).</param>
        /// <param name="ranking">Das Zahlungsranking des Kunden (optional, Standard: STANDARD).</param>
        /// <param name="id">Die eindeutige Kennung des Kunden (optional). Wenn nicht angegeben, wird eine neue GUID generiert.</param>
        public Kunde(string nachname, string plz, string ort, string vorname = "", string strasse = "", string email = "", string telefon = "", Ranking ranking = Ranking.STANDARD, Guid? id = null)
        {
            this.Id = id ?? Guid.NewGuid();

            // Trim und Null-Handling
            this.Nachname = nachname?.Trim() ?? "";
            this.Plz = plz?.Trim() ?? "";
            this.Ort = ort?.Trim() ?? "";
            this.Vorname = vorname?.Trim() ?? "";
            this.Strasse = strasse?.Trim() ?? "";
            this.Email = email?.Trim() ?? "";
            this.Telefon = telefon?.Trim() ?? "";
            this.Ranking = ranking;

            // Validierung
            if (string.IsNullOrWhiteSpace(this.Nachname))
            {
                throw new ArgumentException("Nachname darf nicht leer sein.");
            }

            if (string.IsNullOrWhiteSpace(this.Ort))
            {
                throw new ArgumentException("Ort darf nicht leer sein.");
            }

            if (this.Plz.Length != 5 || !this.Plz.All(char.IsAsciiDigit))
            {
                throw new ArgumentException("PLZ muss genau 5 Ziffern enthalten.");
            }
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung des Kunden zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Vorname} {Nachname}, {Plz} {Ort}".Trim();
        }
    }
}
