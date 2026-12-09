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
            string bereinigterBegriff = begriff?.Trim() ?? string.Empty;
            if (bereinigterBegriff.Length < 2)
            {
                return new List<Suchtreffer>();
            }

            var treffer = new List<Suchtreffer>();

            // Teile
            treffer.AddRange(SucheTeile(bereinigterBegriff));
            // Kunden
            treffer.AddRange(SucheKunden(bereinigterBegriff));
            // Rechnungen
            treffer.AddRange(SucheRechnungen(bereinigterBegriff));
            // Bestellungen
            treffer.AddRange(SucheBestellungen(bereinigterBegriff));
            // Lieferanten
            treffer.AddRange(SucheLieferanten(bereinigterBegriff));
            // PCs
            treffer.AddRange(SuchePCs(bereinigterBegriff));
            // Angebote
            treffer.AddRange(SucheAngebote(bereinigterBegriff));
            // Mahnungen
            treffer.AddRange(SucheMahnungen(bereinigterBegriff));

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

            foreach (var komponente in komponenten)
            {
                if (Enthaelt(komponente.Hersteller, begriff) || Enthaelt(komponente.Modell, begriff))
                {
                    string anzeigetext = $"{komponente.Hersteller} {komponente.Modell}";
                    ergebnis.Add(new Suchtreffer(Suchart.Teil, anzeigetext, Ansicht.Lager, komponente));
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

            foreach (var kunde in App.Kunden)
            {
                if (Enthaelt(kunde.Vorname, begriff) || Enthaelt(kunde.Nachname, begriff) ||
                    Enthaelt(kunde.Ort, begriff) || Enthaelt(kunde.Email, begriff) || Enthaelt(kunde.Telefon, begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.Kunde, kunde.ToString(), Ansicht.KundenListe, kunde));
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

            foreach (var rechnung in App.Rechnungen)
            {
                if (Enthaelt(rechnung.Rechnungsnummer, begriff) || Enthaelt(rechnung.Kunde.Nachname, begriff) || Enthaelt(rechnung.Kunde.Vorname, begriff))
                {
                    var view = rechnung.IstOffen(App.Rechnungen) ? Ansicht.OffeneRechnungen : Ansicht.Rechnung;
                    ergebnis.Add(new Suchtreffer(Suchart.Rechnung, rechnung.ToString(), view, rechnung));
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

            foreach (var bestellung in App.Bestellungen)
            {
                if (Enthaelt(bestellung.Nummer, begriff) || Enthaelt(bestellung.Lieferant.Name, begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.Bestellung, bestellung.ToString(), Ansicht.BestellungenListe, bestellung));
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

            foreach (var lieferant in App.Lieferanten)
            {
                if (Enthaelt(lieferant.Name, begriff) || Enthaelt(lieferant.Ort, begriff) || Enthaelt(lieferant.Email, begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.Lieferant, lieferant.Name, Ansicht.LieferantenListe, lieferant));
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

            foreach (var pc in App.PCs)
            {
                if (Enthaelt(pc.ToString(), begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.PC, pc.ToString(), Ansicht.AlleListen, pc));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Angeboten.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Angebote.</returns>
        private static List<Suchtreffer> SucheAngebote(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var angebot in App.Angebote)
            {
                if (Enthaelt(angebot.Angebotsnummer, begriff) || Enthaelt(angebot.Kunde.Nachname, begriff) || Enthaelt(angebot.Kunde.Vorname, begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.Angebot, $"{angebot.Angebotsnummer} - {angebot.Kunde.Nachname}", Ansicht.Angebote, angebot));
                }
            }

            return ergebnis;
        }

        /// <summary>
        /// Sucht nach Mahnungen.
        /// </summary>
        /// <param name="begriff">Der Suchbegriff.</param>
        /// <returns>Liste der Suchtreffer für Mahnungen.</returns>
        private static List<Suchtreffer> SucheMahnungen(string begriff)
        {
            var ergebnis = new List<Suchtreffer>();

            foreach (var mahnung in App.Mahnungen)
            {
                if (Enthaelt(mahnung.Rechnung.Rechnungsnummer, begriff))
                {
                    ergebnis.Add(new Suchtreffer(Suchart.Mahnung, $"Mahnung {mahnung.Stufe} zu {mahnung.Rechnung.Rechnungsnummer}", Ansicht.OffeneRechnungen, mahnung.Rechnung));
                }
            }

            return ergebnis;
        }
    }
}
