using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung;

/// <summary>
/// Statische Klasse zur Berechnung und Verwaltung von Lagerwerten.
/// </summary>
public static class Lagerwertverlauf
{
    /// <summary>
    /// Berechnet den Lagerwert für eine gegebene Liste von Komponenten.
    /// </summary>
    /// <param name="teile">Die Liste der Komponenten.</param>
    /// <returns>Die Summe aus Bestand und Einkaufspreis.</returns>
    public static decimal Berechnen(IEnumerable<Komponente> teile)
    {
        return teile.Sum(t => t.Bestand * t.EinkaufsPreis);
    }

    /// <summary>
    /// Berechnet den Lagerwert für alle Teile in den App-Kollektionen.
    /// </summary>
    /// <returns>Die Summe aller Lagerwerte.</returns>
    public static decimal Berechnen()
    {
        return Berechnen(AlleTeile());
    }

    private static IEnumerable<Komponente> AlleTeile()
    {
        return App.Cases.Cast<Komponente>()
                       .Concat(App.CPUs.Cast<Komponente>())
                       .Concat(App.Mainboards.Cast<Komponente>())
                       .Concat(App.Rams.Cast<Komponente>())
                       .Concat(App.SSDs.Cast<Komponente>())
                       .Concat(App.Netzteile.Cast<Komponente>());
    }

    /// <summary>
    /// Erstellt einen neuen Lagerwertstand, falls noch kein Eintrag für das aktuelle Datum existiert.
    /// </summary>
    /// <param name="heute">Das Datum des Schnappschusses.</param>
    /// <param name="teile">Die Liste der Komponenten.</param>
    /// <param name="verlauf">Die Liste der Lagerwertstände.</param>
    /// <returns>True, wenn der Schnappschuss angelegt wurde, sonst False.</returns>
    public static bool SchnappschussAnlegen(DateTime heute, IEnumerable<Komponente> teile, ICollection<Lagerwertstand> verlauf)
    {
        if (verlauf.Any(v => v.Datum == heute.Date))
        {
            return false;
        }

        verlauf.Add(new Lagerwertstand(heute, Berechnen(teile)));
        return true;
    }

    /// <summary>
    /// Erstellt einen Schnappschuss für das aktuelle Datum.
    /// </summary>
    /// <returns>True, wenn der Schnappschuss angelegt wurde, sonst False.</returns>
    public static bool HeutigenSchnappschussAnlegen()
    {
        return SchnappschussAnlegen(DateTime.Today, AlleTeile(), App.Lagerwerte);
    }
}
