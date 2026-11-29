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
    int? ZahlungszielTage)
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
            m.ZahlungszielTage);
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
            Telefon ?? "");
    }
}
