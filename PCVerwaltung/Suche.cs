using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    /// <summary>
    /// Stellt statische Methoden zur Suche in der PC-Verwaltung bereit.
    /// </summary>
    public static class Suche
    {
        /// <summary>
        /// Führt eine Suche nach dem angegebenen Begriff durch.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Eine Liste von Suchtreffern.</returns>
        public static List<Suchtreffer> Ausfuehren(string begriff)
        {
            string trimmedBegriff = begriff?.Trim() ?? string.Empty;
            if (trimmedBegriff.Length < 2)
            {
                return new List<Suchtreffer>();
            }

            var treffer = new List<Suchtreffer>();

            // Teile
            treffer.AddRange(SucheTeile(trimmedBegriff));
            // Kunden
            treffer.AddRange(SucheKunden(trimmedBegriff));
            // Rechnungen
            treffer.AddRange(SucheRechnungen(trimmedBegriff));
            // Bestellungen
            treffer.AddRange(SucheBestellungen(trimmedBegriff));
            // Lieferanten
            treffer.AddRange(SucheLieferanten(trimmedBegriff));
            // PCs
            treffer.AddRange(SuchePCs(trimmedBegriff));

            return treffer;
        }

        /// <summary>
        /// Prüft, ob der angegebene Text den Suchbegriff enthält (case-insensitive).
        /// </summary>
        /// <param name="text">Der zu prüfende Text.</param>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>True, wenn der Text nicht null ist und den Begriff enthält.</returns>
        private static bool Enthaelt(string? text, string begriff)
        {
            return text != null && text.Contains(begriff, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Sucht nach Komponenten (Teile).
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Teile.</returns>
        private static List<Suchtreffer> SucheTeile(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            // Reihenfolge: Cases, CPUs, Mainboards, Rams, SSDs, Netzteile
            var komponenten = new List<Komponente>();
            komponenten.AddRange(App.Cases);
            komponenten.AddRange(App.CPUs);
            komponenten.AddRange(App.Mainboards);
            komponenten.AddRange(App.Rams);
            komponenten.AddRange(App.SSDs);
            komponenten.AddRange(App.Netzteile);

            foreach (var k in komponenten)
            {
                if (Enthaelt(k.Hersteller, begriff) || Enthaelt(k.Modell, begriff))
                {
                    string anzeigetext = $"{k.Hersteller} {k.Modell}";
                    ergebnis.Add(new Suchtreffer("Teil", anzeigetext, Ansicht.AlleListen, k));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Kunden.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Kunden.</returns>
        private static List<Suchtreffer> SucheKunden(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var k in App.Kunden)
            {
                if (Enthaelt(k.Vorname, begriff) || Enthaelt(k.Nachname, begriff) ||
                    Enthaelt(k.Ort, begriff) || Enthaelt(k.Email, begriff) || Enthaelt(k.Telefon, begriff))
                {
                    ergebnis.Add(new Suchtreffer("Kunde", k.ToString(), Ansicht.KundenListe, k));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Rechnungen.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Rechnungen.</returns>
        private static List<Suchtreffer> SucheRechnungen(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var r in App.Rechnungen)
            {
                if (Enthaelt(r.Rechnungsnummer, begriff) || Enthaelt(r.Kunde.Nachname, begriff) || Enthaelt(r.Kunde.Vorname, begriff))
                {
                    ergebnis.Add(new Suchtreffer("Rechnung", r.ToString(), Ansicht.AlleListen, r));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Bestellungen.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Bestellungen.</returns>
        private static List<Suchtreffer> SucheBestellungen(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var b in App.Bestellungen)
            {
                if (Enthaelt(b.Nummer, begriff) || Enthaelt(b.Lieferant.Name, begriff))
                {
                    ergebnis.Add(new Suchtreffer("Bestellung", b.ToString(), Ansicht.BestellungenListe, b));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Lieferanten.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Lieferanten.</returns>
        private static List<Suchtreffer> SucheLieferanten(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var l in App.Lieferanten)
            {
                if (Enthaelt(l.Name, begriff) || Enthaelt(l.Ort, begriff) || Enthaelt(l.Email, begriff))
                {
                    ergebnis.Add(new Suchtreffer("Lieferant", l.Name, Ansicht.LieferantenListe, l));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach PCs.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für PCs.</returns>
        private static List<Suchtreffer> SuchePCs(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var p in App.PCs)
            {
                if (Enthaelt(p.Name, begriff) || Enthaelt(p.ToString(), begriff))
                {
                    ergebnis.Add(new Suchtreffer("PC", p.ToString(), Ansicht.AlleListen, p));
                }
            }

            return ergebnis;
        }
    }
}
