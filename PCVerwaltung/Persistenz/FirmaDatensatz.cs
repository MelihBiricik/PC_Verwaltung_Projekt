using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Datensatz für Firmendaten zur Persistenz.
/// </summary>
public sealed record FirmaDatensatz(
    string? Name,
    string? Strasse,
    string? Plz,
    string? Ort,
    string? Steuernummer,
    string? Iban,
    string? Bank,
    string? Email,
    string? Telefon,
    int? ZahlungszielTage,
    decimal? RabattPrime,
    decimal? RabattStandard,
    decimal? RabattLow,
    decimal? Jahreszins,
    int? LaufzeitMonate)
{
    /// <summary>
    /// Erstellt einen Datensatz aus einem Modell-Objekt.
    /// </summary>
    public static FirmaDatensatz AusModell(Firma m)
    {
        return new FirmaDatensatz(
            m.Name,
            m.Strasse,
            m.Plz,
            m.Ort,
            m.Steuernummer,
            m.Iban,
            m.Bank,
            m.Email,
            m.Telefon,
            m.ZahlungszielTage,
            m.RabattPrime,
            m.RabattStandard,
            m.RabattLow,
            m.Jahreszins,
            m.LaufzeitMonate);
    }

    /// <summary>
    /// Erstellt ein Modell-Objekt aus diesem Datensatz.
    /// </summary>
    public Firma ZuModell()
    {
        return new Firma(
            Name ?? "",
            Strasse ?? "",
            Plz ?? "",
            Ort ?? "",
            ZahlungszielTage ?? 14,
            Steuernummer ?? "",
            Iban ?? "",
            Bank ?? "",
            Email ?? "",
            Telefon ?? "",
            RabattPrime ?? 14,
            RabattStandard ?? 5,
            RabattLow ?? 0,
            Jahreszins ?? 5.9m,
            LaufzeitMonate ?? 24);
    }
}
