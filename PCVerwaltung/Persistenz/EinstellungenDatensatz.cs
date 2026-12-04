using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Speicherformat (JSON-Datensatz) der Einstellungen; fehlende oder ungültige Werte ergeben die Darstellung System.
/// </summary>
public sealed record EinstellungenDatensatz(Darstellung? Darstellung, bool? ErsterStartBeantwortet = null)
{
    /// <summary>
    /// Erstellt einen Datensatz aus den Einstellungen.
    /// </summary>
    /// <param name="m">Die Einstellungen.</param>
    /// <returns>Ein neuer EinstellungenDatensatz.</returns>
    public static EinstellungenDatensatz AusModell(Einstellungen m) => new(m.Darstellung, m.ErsterStartBeantwortet);

    /// <summary>
    /// Erstellt die Einstellungen aus diesem Datensatz.
    /// </summary>
    /// <returns>Die Einstellungen.</returns>
    public Einstellungen ZuModell()
    {
        return new Einstellungen(
            Darstellung is { } d && Enum.IsDefined(d) ? d : PCVerwaltung.Classes.Darstellung.System,
            ErsterStartBeantwortet ?? false
        );
    }
}
