using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

/// <summary>
/// Speicherformat (JSON-Datensatz) der Einstellungen; fehlende oder ungültige Werte ergeben die Darstellung System.
/// </summary>
public sealed record EinstellungenDatensatz(Darstellung? Darstellung, bool? ErsterStartBeantwortet = null, decimal? VerzugszinsProzent = null, Mahnlaufmodus? Mahnlauf = null, int? AngebotGueltigkeitTage = null)
{
    /// <summary>
    /// Erstellt einen Datensatz aus den Einstellungen.
    /// </summary>
    /// <param name="m">Die Einstellungen.</param>
    /// <returns>Ein neuer EinstellungenDatensatz.</returns>
    public static EinstellungenDatensatz AusModell(Einstellungen m) => new(m.Darstellung, m.ErsterStartBeantwortet, m.VerzugszinsProzent, m.Mahnlauf, m.AngebotGueltigkeitTage);

    /// <summary>
    /// Erstellt die Einstellungen aus diesem Datensatz.
    /// </summary>
    /// <returns>Die Einstellungen.</returns>
    public Einstellungen ZuModell()
    {
        decimal rate = VerzugszinsProzent ?? 5m;
        if (rate < 0 || rate > 20) rate = 5m;

        int tage = AngebotGueltigkeitTage ?? 14;
        if (tage < 1) tage = 14;

        return new Einstellungen(
            Darstellung is { } d && Enum.IsDefined(d) ? d : PCVerwaltung.Classes.Darstellung.System,
            ErsterStartBeantwortet ?? false,
            rate,
            Mahnlauf is { } ml && Enum.IsDefined(ml) ? ml : Mahnlaufmodus.Fragen,
            tage
        );
    }
}
