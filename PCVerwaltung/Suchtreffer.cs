namespace PCVerwaltung;

/// <summary>
/// Stellt einen Suchtreffer dar.
/// </summary>
public sealed class Suchtreffer
{
    /// <summary>
    /// Der Typ des Suchtreffers.
    /// </summary>
    public string Art { get; }

    /// <summary>
    /// Der Text, der für die Anzeige vorgesehen ist.
    /// </summary>
    public string Anzeigetext { get; }

    /// <summary>
    /// Die Ansicht, die bei Klick auf den Treffer geöffnet werden soll.
    /// </summary>
    public PCVerwaltung.ViewModels.Ansicht Ziel { get; }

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
    /// Wird ausgelöst, wenn <paramref name="art"/> oder <paramref name="anzeigetext"/> leer oder nur Whitespace ist,
    /// oder wenn <paramref name="objekt"/> null ist.
    /// </exception>
    public Suchtreffer(string art, string anzeigetext, PCVerwaltung.ViewModels.Ansicht ziel, object objekt)
    {
        if (string.IsNullOrWhiteSpace(art))
        {
            throw new ArgumentException("Art darf nicht leer oder nur Whitespace sein.", nameof(art));
        }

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
