using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Data.Converters;

namespace PCVerwaltung;

/// <summary>
/// Enum für die Voreinstellung eines Zeitraums.
/// </summary>
public enum ZeitraumVoreinstellung
{
    /// <summary>
    /// Das aktuelle Jahr.
    /// </summary>
    DiesesJahr,
    /// <summary>
    /// Die letzten 12 Monate.
    /// </summary>
    Letzte12Monate,
    /// <summary>
    /// Der Gesamtzeitraum.
    /// </summary>
    Gesamt,
    /// <summary>
    /// Ein freier Zeitraum.
    /// </summary>
    Frei
}

/// <summary>Deutsche Anzeigetexte der Zeitraum-Voreinstellungen.</summary>
public static class ZeitraumAnzeige
{
    /// <summary>Liefert den Anzeigetext einer Voreinstellung, z. B. "Letzte 12 Monate".</summary>
    public static string Text(ZeitraumVoreinstellung wert) => wert switch
    {
        ZeitraumVoreinstellung.DiesesJahr => "Dieses Jahr",
        ZeitraumVoreinstellung.Letzte12Monate => "Letzte 12 Monate",
        ZeitraumVoreinstellung.Gesamt => "Gesamt",
        ZeitraumVoreinstellung.Frei => "Frei",
        _ => wert.ToString()
    };

    /// <summary>Konverter für die Auswahlliste in der Ansicht.</summary>
    public static readonly FuncValueConverter<ZeitraumVoreinstellung, string> Konverter = new(Text);
}

/// <summary>
/// Stellt einen Zeitraum dar.
/// </summary>
public sealed record Zeitraum
{
    /// <summary>
    /// Der Anfang des Zeitraums.
    /// </summary>
    public DateTime? Von { get; init; }

    /// <summary>
    /// Das Ende des Zeitraums.
    /// </summary>
    public DateTime? Bis { get; init; }

    /// <summary>
    /// Erstellt einen neuen Zeitraum.
    /// </summary>
    /// <param name="von">Das Anfangsdatum (optional).</param>
    /// <param name="bis">Das Enddatum (optional).</param>
    /// <exception cref="ArgumentException">Wird geworfen, wenn das Von-Datum nach dem Bis-Datum liegt.</exception>
    public Zeitraum(DateTime? von, DateTime? bis)
    {
        if (von.HasValue && bis.HasValue && von.Value.Date > bis.Value.Date)
        {
            throw new ArgumentException("Das Von-Datum darf nicht nach dem Bis-Datum liegen.");
        }

        Von = von?.Date;
        Bis = bis?.Date;
    }

    /// <summary>
    /// Erstellt einen Zeitraum basierend auf der Voreinstellung.
    /// </summary>
    /// <param name="voreinstellung">Die Voreinstellung.</param>
    /// <param name="heute">Das aktuelle Datum.</param>
    /// <returns>Der konfigurierte Zeitraum.</returns>
    public static Zeitraum Aus(ZeitraumVoreinstellung voreinstellung, DateTime heute)
    {
        return voreinstellung switch
        {
            ZeitraumVoreinstellung.DiesesJahr => new Zeitraum(
                new DateTime(heute.Year, 1, 1),
                new DateTime(heute.Year, 12, 31)),
            ZeitraumVoreinstellung.Letzte12Monate => new Zeitraum(
                new DateTime(heute.Year, heute.Month, 1).AddMonths(-11),
                heute.Date),
            ZeitraumVoreinstellung.Gesamt => new Zeitraum(null, null),
            ZeitraumVoreinstellung.Frei => new Zeitraum(null, null),
            _ => throw new ArgumentOutOfRangeException(nameof(voreinstellung))
        };
    }

    /// <summary>
    /// Prüft, ob ein Datum innerhalb des Zeitraums liegt.
    /// </summary>
    /// <param name="datum">Das zu prüfende Datum.</param>
    /// <returns>True, wenn das Datum im Zeitraum liegt.</returns>
    public bool Enthaelt(DateTime datum)
    {
        var tag = datum.Date;
        return (Von == null || tag >= Von) && (Bis == null || tag <= Bis);
    }

    /// <summary>
    /// Filtert eine Liste von Rechnungen nach diesem Zeitraum.
    /// </summary>
    /// <param name="rechnungen">Die Liste der Rechnungen.</param>
    /// <returns>Die gefilterte Liste.</returns>
    /// <exception cref="ArgumentNullException">Wird geworfen, wenn die Liste null ist.</exception>
    public IEnumerable<PCVerwaltung.Classes.Rechnung> Filtern(IEnumerable<PCVerwaltung.Classes.Rechnung> rechnungen)
    {
        if (rechnungen is null)
        {
            throw new ArgumentNullException(nameof(rechnungen));
        }

        return rechnungen.Where(r => Enthaelt(r.Datum));
    }
}
