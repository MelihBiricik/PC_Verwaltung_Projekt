using PCVerwaltung.Classes;
using System;
using System.Linq;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Hilfsklassen für das Mahnwesen.
    /// </summary>
    public static class Mahnwesen
    {
        /// <summary>
        /// Berechnet die Mahngebühr basierend auf der angegebenen Mahnstufe.
        /// </summary>
        /// <param name="stufe">Die Mahnstufe (1 bis 3).</param>
        /// <returns>Die Mahngebühr als Decimal.</returns>
        /// <exception cref="ArgumentException">Wird geworfen, wenn die Stufe nicht zwischen 1 und 3 liegt.</exception>
        public static decimal Gebuehr(int stufe)
        {
            return stufe switch
            {
                1 => 0m,
                2 => 5m,
                3 => 10m,
                _ => throw new ArgumentException("Die Mahnstufe muss zwischen 1 und 3 liegen.")
            };
        }

        /// <summary>
        /// Berechnet die Verzugszinsen für eine Rechnung.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <param name="stichtag">Der Stichtag für die Berechnung.</param>
        /// <param name="zinsProzent">Der Zinssatz in Prozent.</param>
        /// <returns>Die Verzugszinsen als Decimal.</returns>
        public static decimal Verzugszinsen(Rechnung rechnung, DateTime stichtag, decimal zinsProzent)
        {
            if (rechnung.Faellig is null || stichtag.Date <= rechnung.Faellig.Value.Date)
            {
                return 0m;
            }

            int tage = (stichtag.Date - rechnung.Faellig.Value.Date).Days;
            return Math.Round(rechnung.Bruttosumme * zinsProzent / 100m * tage / 365m, 2);
        }

        /// <summary>
        /// Ermittelt die höchste Mahnstufe für eine Rechnung.
        /// </summary>
        /// <param name="rechnung">Die Rechnung.</param>
        /// <returns>Die höchste Stufe oder 0, wenn keine Mahnungen existieren.</returns>
        public static int AktuelleStufe(Rechnung rechnung)
        {
            if (App.Mahnungen == null) return 0;

            return App.Mahnungen
                .Where(m => m.Rechnung == rechnung)
                .Select(m => m.Stufe)
                .DefaultIfEmpty(0)
                .Max();
        }
    }
}
