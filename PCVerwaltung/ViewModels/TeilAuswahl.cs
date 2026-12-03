using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>
/// ViewModel-Klasse für die Auswahl eines Teils.
/// </summary>
public class TeilAuswahl
{
    private readonly Komponente _teil;

    /// <summary>
    /// Initialisiert eine neue Instanz der TeilAuswahl-Klasse.
    /// </summary>
    /// <param name="teil">Das auszuwählende Teil.</param>
    /// <exception cref="ArgumentException">Wird ausgelöst, wenn das Teil null ist.</exception>
    public TeilAuswahl(Komponente teil)
    {
        if (teil is null)
        {
            throw new ArgumentException("Teil ist Pflicht.");
        }

        _teil = teil;
    }

    /// <summary>
    /// Ruft das ausgewählte Teil ab.
    /// </summary>
    public Komponente Teil => _teil;

    /// <summary>
    /// Ruft die Anzeigetexte für das Teil ab.
    /// </summary>
    public string Anzeige
    {
        get
        {
            string typname = _teil.GetType().Name switch
            {
                "Case" => "Gehäuse",
                "CPU" => "CPU",
                "Mainboard" => "Mainboard",
                "Ram" => "RAM",
                "SSD" => "SSD",
                "Netzteil" => "Netzteil",
                _ => "Teil"
            };

            return $"{typname} {_teil.Hersteller} {_teil.Modell} (Bestand {_teil.Bestand})";
        }
    }

    /// <summary>
    /// Gibt die Anzeigetexte für das Teil zurück.
    /// </summary>
    /// <returns>Die Anzeigetexte für das Teil.</returns>
    public override string ToString() => Anzeige;
}
