using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Eine Firma der PC-Verwaltung.
    /// </summary>
    public class Firma
    {
        /// <summary>
        /// Der Name der Firma.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Die Straße der Firma.
        /// </summary>
        public string Strasse { get; }

        /// <summary>
        /// Die Postleitzahl der Firma.
        /// </summary>
        public string Plz { get; }

        /// <summary>
        /// Der Ort der Firma.
        /// </summary>
        public string Ort { get; }

        /// <summary>
        /// Die Steuernummer der Firma.
        /// </summary>
        public string Steuernummer { get; }

        /// <summary>
        /// Die IBAN der Firma.
        /// </summary>
        public string Iban { get; }

        /// <summary>
        /// Die Bank der Firma.
        /// </summary>
        public string Bank { get; }

        /// <summary>
        /// Die E-Mail-Adresse der Firma.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Die Telefonnummer der Firma.
        /// </summary>
        public string Telefon { get; }

        /// <summary>
        /// Das Zahlungsziel der Firma in Tagen.
        /// </summary>
        public int ZahlungszielTage { get; }

        /// <summary>
        /// Rabatt für PRIME-Kunden in Prozent
        /// </summary>
        public decimal RabattPrime { get; }

        /// <summary>
        /// Rabatt für STANDARD-Kunden in Prozent.
        /// </summary>
        public decimal RabattStandard { get; }

        /// <summary>
        /// Rabatt für LOW-Kunden in Prozent.
        /// </summary>
        public decimal RabattLow { get; }

        /// <summary>
        /// Standard-Zinssatz der Finanzierung pro Jahr in Prozent
        /// </summary>
        public decimal Jahreszins { get; }

        /// <summary>
        /// Standard-Laufzeit der Finanzierung in Monaten
        /// </summary>
        public int LaufzeitMonate { get; }

        /// <summary>
        /// Erstellt eine neue Firma.
        /// </summary>
        /// <param name="name">Der Name der Firma.</param>
        /// <param name="strasse">Die Straße der Firma.</param>
        /// <param name="plz">Die Postleitzahl der Firma.</param>
        /// <param name="ort">Der Ort der Firma.</param>
        /// <param name="zahlungszielTage">Das Zahlungsziel der Firma in Tagen (Standard: 14).</param>
        /// <param name="steuernummer">Die Steuernummer der Firma (optional, Standard: leer).</param>
        /// <param name="iban">Die IBAN der Firma (optional, Standard: leer).</param>
        /// <param name="bank">Die Bank der Firma (optional, Standard: leer).</param>
        /// <param name="email">Die E-Mail-Adresse der Firma (optional, Standard: leer).</param>
        /// <param name="telefon">Die Telefonnummer der Firma (optional, Standard: leer).</param>
        public Firma(string name, string strasse, string plz, string ort, int zahlungszielTage = 14, string steuernummer = "", string iban = "", string bank = "", string email = "", string telefon = "", decimal rabattPrime = 14, decimal rabattStandard = 5, decimal rabattLow = 0, decimal jahreszins = 5.9m, int laufzeitMonate = 24)
        {
            // Trim und Null-Handling
            this.Name = name?.Trim() ?? "";
            this.Strasse = strasse?.Trim() ?? "";
            this.Plz = plz?.Trim() ?? "";
            this.Ort = ort?.Trim() ?? "";
            this.Steuernummer = steuernummer?.Trim() ?? "";
            this.Iban = iban?.Trim() ?? "";
            this.Bank = bank?.Trim() ?? "";
            this.Email = email?.Trim() ?? "";
            this.Telefon = telefon?.Trim() ?? "";
            this.ZahlungszielTage = zahlungszielTage;
            this.RabattPrime = rabattPrime;
            this.RabattStandard = rabattStandard;
            this.RabattLow = rabattLow;
            this.Jahreszins = jahreszins;
            this.LaufzeitMonate = laufzeitMonate;

            // Validierung
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                throw new ArgumentException("Name darf nicht leer sein.");
            }

            if (string.IsNullOrWhiteSpace(this.Strasse))
            {
                throw new ArgumentException("Straße darf nicht leer sein.");
            }

            if (string.IsNullOrWhiteSpace(this.Ort))
            {
                throw new ArgumentException("Ort darf nicht leer sein.");
            }

            if (this.Plz.Length != 5 || !this.Plz.All(char.IsAsciiDigit))
            {
                throw new ArgumentException("PLZ muss genau 5 Ziffern enthalten.");
            }

            if (this.ZahlungszielTage < 0 || this.ZahlungszielTage > 365)
            {
                throw new ArgumentException("Zahlungsziel muss zwischen 0 und 365 Tagen liegen.");
            }

            if (this.RabattPrime < 0 || this.RabattPrime > 100)
            {
                throw new ArgumentException("Rabatt Prime muss zwischen 0 und 100 Prozent liegen.");
            }

            if (this.RabattStandard < 0 || this.RabattStandard > 100)
            {
                throw new ArgumentException("Rabatt Standard muss zwischen 0 und 100 Prozent liegen.");
            }

            if (this.RabattLow < 0 || this.RabattLow > 100)
            {
                throw new ArgumentException("Rabatt Low muss zwischen 0 und 100 Prozent liegen.");
            }

            if (this.Jahreszins < 0 || this.Jahreszins > 30)
            {
                throw new ArgumentException("Jahreszins muss zwischen 0 und 30 Prozent liegen.");
            }

            if (this.LaufzeitMonate < 1 || this.LaufzeitMonate > 120)
            {
                throw new ArgumentException("Laufzeit muss zwischen 1 und 120 Monaten liegen.");
            }

            if (!string.IsNullOrWhiteSpace(this.Iban))
            {
                // Iban ohne Leerzeichen speichern
                this.Iban = this.Iban.Replace(" ", "");

                if (this.Iban.Length < 15 || this.Iban.Length > 34)
                {
                    throw new ArgumentException("IBAN muss zwischen 15 und 34 Zeichen lang sein.");
                }

                if (!char.IsAsciiLetter(this.Iban[0]) || !char.IsAsciiLetter(this.Iban[1]))
                {
                    throw new ArgumentException("IBAN muss mit zwei Buchstaben beginnen.");
                }
            }
        }

        /// <summary>
        /// Gibt den Rabatt für das angegebene Ranking zurück.
        /// </summary>
        /// <param name="ranking">Das Ranking für das der Rabatt berechnet werden soll.</param>
        /// <returns>Der Rabatt als Decimal.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Wird geworfen, wenn das Ranking ungültig ist.</exception>
        public decimal RabattFuer(Ranking ranking)
        {
            return ranking switch
            {
                Ranking.PRIME => RabattPrime,
                Ranking.STANDARD => RabattStandard,
                Ranking.LOW => RabattLow,
                _ => throw new ArgumentOutOfRangeException(nameof(ranking), "Das Ranking ist ungültig.")
            };
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der Firma zurück.
        /// </summary>
        public override string ToString()
        {
            return $"{Name}, {Plz} {Ort}";
        }
    }
}
