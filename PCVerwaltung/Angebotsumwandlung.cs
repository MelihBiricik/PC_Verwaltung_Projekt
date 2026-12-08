using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Klasse für die Umwandlung von Angeboten in Rechnungen.
    /// </summary>
    public static class Angebotsumwandlung
    {
        /// <summary>
        /// Gibt eine Liste von Artikelpositionen zurück, bei denen der Einzelpreis aktualisiert wurde.
        /// </summary>
        /// <param name="angebot">Das Angebot, dessen Positionen zurückgegeben werden sollen.</param>
        /// <returns>Eine schreibgeschützte Liste von Artikelpositionen mit aktualisierten Einzelpreisen.</returns>
        public static IReadOnlyList<Artikelposition> AktuellePositionen(Angebot angebot)
        {
            if (angebot == null)
                throw new ArgumentNullException(nameof(angebot));

            return angebot.Artikelpositionen.Select(p => new Artikelposition(p.Komponente, p.Menge, p.Komponente.VerkaufsPreis)).ToList().AsReadOnly();
        }

        /// <summary>
        /// Berechnet den neuen Betrag für ein Angebot unter Berücksichtigung von Rabatt.
        /// </summary>
        /// <param name="angebot">Das Angebot, dessen Betrag berechnet werden soll.</param>
        /// <returns>Der berechnete Betrag nach Rabatt.</returns>
        public static decimal NeuerBetrag(Angebot angebot)
        {
            if (angebot == null)
                throw new ArgumentNullException(nameof(angebot));

            decimal zwischensumme;
            if (angebot.PC != null)
            {
                zwischensumme = angebot.PC.Gesamtpreis * angebot.Anzahl;
            }
            else
            {
                zwischensumme = angebot.Artikelpositionen.Sum(p => p.Menge * p.Komponente.VerkaufsPreis);
            }

            decimal rabattbetrag = Math.Round(zwischensumme * angebot.RabattProzent / 100m, 2);
            return zwischensumme - rabattbetrag;
        }

        /// <summary>
        /// Ermittelt Fehlmengen für ein Angebot.
        /// </summary>
        /// <param name="angebot">Das Angebot, für das Fehlmengen ermittelt werden sollen.</param>
        /// <returns>Eine Liste mit Beschreibungen der Fehlmengen.</returns>
        public static List<string> Fehlmengen(Angebot angebot)
        {
            if (angebot == null)
                throw new ArgumentNullException(nameof(angebot));

            if (angebot.PC != null)
            {
                return Lagerpruefung.Fehlmengen(angebot.PC, angebot.Anzahl);
            }
            else
            {
                return Lagerpruefung.Fehlmengen(angebot.Artikelpositionen);
            }
        }

        /// <summary>
        /// Wandelt ein Angebot in eine Rechnung um.
        /// </summary>
        /// <param name="angebot">Das Angebot, das umgewandelt werden soll.</param>
        /// <param name="rechnungen">Die Sammlung, in der die neue Rechnung hinzugefügt wird.</param>
        /// <param name="zahlungszielTage">Anzahl der Tage für das Zahlungsziel.</param>
        /// <param name="komponentenSpeichern">Optional eine Aktion zum Speichern der Komponenten.</param>
        /// <returns>Die erstellte Rechnung.</returns>
        /// <exception cref="ArgumentException">Wird geworfen, wenn das Angebot null ist, nicht offen ist oder Fehlmengen vorhanden sind.</exception>
        public static Rechnung Umwandeln(Angebot angebot, ICollection<Rechnung> rechnungen, int zahlungszielTage, Action? komponentenSpeichern = null)
        {
            if (angebot == null)
                throw new ArgumentException("Das Angebot darf nicht null sein.");

            if (angebot.Status != Angebotsstatus.Offen)
                throw new ArgumentException("Nur offene Angebote können in eine Rechnung umgewandelt werden.");

            List<string> fehlMengen = Fehlmengen(angebot);
            if (fehlMengen.Count > 0)
            {
                string fehlerMeldung = "Nicht genug Bestand:" + Environment.NewLine + string.Join(Environment.NewLine, fehlMengen);
                throw new ArgumentException(fehlerMeldung);
            }

            DateTime? faellig = null;
            if (angebot.Finanzierung != Finanzierung.Barkauf)
            {
                faellig = DateTime.Today.AddDays(zahlungszielTage);
            }

            IReadOnlyList<Artikelposition>? positionen = angebot.PC == null ? AktuellePositionen(angebot) : null;

            int anzahl = angebot.PC != null ? angebot.Anzahl : 1;

            Rechnung rechnung = new Rechnung(
                angebot.Kunde,
                angebot.PC,
                angebot.Finanzierung,
                anzahl,
                angebot.RabattProzent,
                faellig,
                angebot.Jahreszins,
                angebot.LaufzeitMonate,
                positionen
            );

            rechnungen.Add(rechnung);

            if (angebot.PC != null)
            {
                foreach (Komponente teil in Lagerpruefung.Teile(angebot.PC))
                {
                    Lagerbuchung.Entnehmen(teil, angebot.Anzahl, Lagergrund.Rechnung, rechnung.Rechnungsnummer, null, false);
                }
            }
            else
            {
                foreach (Artikelposition position in angebot.Artikelpositionen)
                {
                    Lagerbuchung.Entnehmen(position.Komponente, position.Menge, Lagergrund.Rechnung, rechnung.Rechnungsnummer, null, false);
                }
            }

            komponentenSpeichern?.Invoke();
            angebot.AlsAngenommenMarkieren(rechnung.Rechnungsnummer);

            return rechnung;
        }
    }
}
