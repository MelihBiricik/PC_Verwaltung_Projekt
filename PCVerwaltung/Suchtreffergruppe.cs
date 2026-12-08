using System;
using System.Collections.Generic;
using System.Linq;

namespace PCVerwaltung;

/// <summary>
/// Eine Gruppe von Suchtreffern.
/// </summary>
public sealed class Suchtreffergruppe
{
    /// <summary>
    /// Der Titel der Gruppe.
    /// </summary>
    public string Titel { get; }

    /// <summary>
    /// Die Liste der Suchtreffer in der Gruppe.
    /// </summary>
    public IReadOnlyList<Suchtreffer> Treffer { get; }

    /// <summary>
    /// Initialisiert eine neue Instanz der <see cref="Suchtreffergruppe"/>-Klasse.
    /// </summary>
    /// <param name="titel">Der Titel der Gruppe.</param>
    /// <param name="treffer">Die Suchtreffer.</param>
    /// <exception cref="ArgumentException">
    /// Wird ausgelöst, wenn <paramref name="titel"/> leer oder nur Whitespace ist,
    /// oder wenn <paramref name="treffer"/> null ist.
    /// </exception>
    public Suchtreffergruppe(string titel, IEnumerable<Suchtreffer> treffer)
    {
        if (string.IsNullOrWhiteSpace(titel))
        {
            throw new ArgumentException("Titel darf nicht leer oder nur Whitespace sein.", nameof(titel));
        }

        if (treffer is null)
        {
            throw new ArgumentException("Treffer darf nicht null sein.", nameof(treffer));
        }

        Titel = titel;
        Treffer = treffer.ToList();
    }

    /// <summary>
    /// Gibt eine Zeichenfolgendarstellung der Gruppe zurück.
    /// </summary>
    /// <returns>"Titel (Anzahl)"</returns>
    public override string ToString()
    {
        return $"{Titel} ({Treffer.Count})";
    }
}
