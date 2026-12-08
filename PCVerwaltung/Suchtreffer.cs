using System;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung;

/// <summary>
/// Die Art eines Suchtreffers.
/// </summary>
public enum Suchart
{
    Teil,
    Kunde,
    Rechnung,
    Bestellung,
    Lieferant,
    PC,
    Angebot,
    Mahnung
}

/// <summary>
/// Stellt einen Suchtreffer dar.
/// </summary>
public sealed class Suchtreffer
{
    /// <summary>
    /// Der Typ des Suchtreffers.
    /// </summary>
    public Suchart Art { get; }

    /// <summary>
    /// Der Pluralname der Art.
    /// </summary>
    public string Artbezeichnung => Art switch
    {
        Suchart.Teil => "Teile",
        Suchart.Kunde => "Kunden",
        Suchart.Rechnung => "Rechnungen",
        Suchart.Bestellung => "Bestellungen",
        Suchart.Lieferant => "Lieferanten",
        Suchart.PC => "PCs",
        Suchart.Angebot => "Angebote",
        Suchart.Mahnung => "Mahnungen",
        _ => throw new ArgumentOutOfRangeException(nameof(Art))
    };

    /// <summary>
    /// Der Text, der für die Anzeige vorgesehen ist.
    /// </summary>
    public string Anzeigetext { get; }

    /// <summary>
    /// Die Ansicht, die bei Klick auf den Treffer geöffnet werden soll.
    /// </summary>
    public Ansicht Ziel { get; }

    /// <summary>
    /// Das zugrundeliegende Objekt.
    /// </summary>
    public object Objekt { get; }

    /// <summary>
    /// Initialisiert eine neue Instanz der <see cref="Suchtreffer"/>-Klasse.
    /// </summary>
    /// <param name="art">Der Typ des Suchtreffers.</param>
    /// <param name="anzeigetext">Der Text für die Anzeige.</param>
    /// <param name="ziel">Die Zielansicht.</param>
    /// <param name="objekt">Das zugrundeliegende Objekt.</param>
    /// <exception cref="ArgumentException">
    /// Wird ausgelöst, wenn <paramref name="anzeigetext"/> leer oder nur Whitespace ist,
    /// oder wenn <paramref name="objekt"/> null ist.
    /// </exception>
    public Suchtreffer(Suchart art, string anzeigetext, Ansicht ziel, object objekt)
    {
        if (string.IsNullOrWhiteSpace(anzeigetext))
        {
            throw new ArgumentException("Anzeigetext darf nicht leer oder nur Whitespace sein.", nameof(anzeigetext));
        }

        if (objekt is null)
        {
            throw new ArgumentException("Objekt darf nicht null sein.", nameof(objekt));
        }

        Art = art;
        Anzeigetext = anzeigetext;
        Ziel = ziel;
        Objekt = objekt;
    }

    /// <summary>
    /// Gibt eine Zeichenfolgendarstellung des Suchtreffers zurück.
    /// </summary>
    /// <returns>"Art: Anzeigetext"</returns>
    public override string ToString()
    {
        return $"{Art}: {Anzeigetext}";
    }
}
