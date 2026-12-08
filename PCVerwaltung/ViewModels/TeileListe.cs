using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Stellt den gemeinsamen Zustand für die Teilauswahl und Artikelpositionen bereit.
    /// </summary>
    public sealed class TeileListe
    {
        /// <summary>
        /// Sammlung der aktuell ausgewählten Teile.
        /// </summary>
        public ObservableCollection<TeilAuswahl> Teilauswahl { get; } = new();

        /// <summary>
        /// Sammlung der Artikelpositionen (im Warenkorb).
        /// </summary>
        public ObservableCollection<Artikelposition> ArtikelPositionen { get; } = new();

        private Func<IEnumerable<Komponente>> _quelle = () => Array.Empty<Komponente>();

        /// <summary>
        /// Setzt die Funktion, die die Komponentenquelle liefert.
        /// Standardmäßig wird eine leere Liste zurückgegeben, wenn null übergeben wird.
        /// </summary>
        /// <param name="quelle">Die Funktion zur Ermittlung der Komponenten.</param>
        public void QuelleSetzen(Func<IEnumerable<Komponente>> quelle)
        {
            _quelle = quelle ?? (() => Array.Empty<Komponente>());
        }

        /// <summary>
        /// Aktualisiert die Teilauswahl basierend auf der Quelle und gibt das gemerkte Element zurück.
        /// </summary>
        /// <param name="gemerkt">Das zu suchende Teil (optional).</param>
        /// <returns>Das gefundene TeilAuswahl-Objekt oder null.</returns>
        public TeilAuswahl? Aktualisieren(TeilAuswahl? gemerkt)
        {
            Teilauswahl.Clear();
            foreach (var auswahl in _quelle().Select(t => new TeilAuswahl(t)).OrderBy(a => a.Anzeige))
            {
                Teilauswahl.Add(auswahl);
            }

            return Teilauswahl.FirstOrDefault(a => a.Teil == gemerkt?.Teil);
        }

        /// <summary>
        /// Fügt ein Teil zur Positionsliste hinzu.
        /// </summary>
        /// <param name="teil">Das hinzuzufügende Teil.</param>
        /// <param name="menge">Die Menge.</param>
        public void Hinzufuegen(Komponente teil, int menge)
        {
            Positionsliste.Hinzufuegen(ArtikelPositionen, teil, menge);
        }

        /// <summary>
        /// Entfernt eine Artikelposition aus der Liste.
        /// </summary>
        /// <param name="p">Die zu entfernende Position.</param>
        public void Entfernen(Artikelposition p)
        {
            ArtikelPositionen.Remove(p);
        }

        /// <summary>
        /// Entfernt alle Artikelpositionen.
        /// </summary>
        public void Leeren()
        {
            ArtikelPositionen.Clear();
        }

        /// <summary>
        /// Berechnet die Summe aller Artikelpositionen.
        /// </summary>
        public decimal Summe => ArtikelPositionen.Sum(p => p.Summe);

        /// <summary>
        /// Gibt die formatierte Summe als Text zurück.
        /// </summary>
        public string SummeText => $"Zwischensumme: {Summe:0.00} €";
    }
}
