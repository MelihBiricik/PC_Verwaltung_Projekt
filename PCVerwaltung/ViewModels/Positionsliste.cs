using System;
using System.Collections.Generic;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>
/// Stellt statische Methoden zur Verwaltung einer Liste von Artikelpositionen bereit.
/// </summary>
public static class Positionsliste
{
    /// <summary>
    /// Fügt eine Komponente zur Liste hinzu oder erhöht die Menge, falls sie bereits vorhanden ist.
    /// </summary>
    /// <param name="liste">Die Liste der Artikelpositionen.</param>
    /// <param name="teil">Die hinzuzufügende Komponente.</param>
    /// <param name="menge">Die Menge der Komponente.</param>
    /// <exception cref="ArgumentException">Wird geworfen, wenn die Menge kleiner als 1 ist.</exception>
    public static void Hinzufuegen(IList<Artikelposition> liste, Komponente teil, int menge)
    {
        if (menge < 1)
        {
            throw new ArgumentException("Die Menge muss mindestens 1 betragen.");
        }

        for (int i = 0; i < liste.Count; i++)
        {
            if (ReferenceEquals(liste[i].Komponente, teil))
            {
                var alt = liste[i];
                liste[i] = new Artikelposition(alt.Komponente, alt.Menge + menge, alt.Einzelpreis);
                return;
            }
        }

        liste.Add(new Artikelposition(teil, menge, teil.VerkaufsPreis));
    }
}
