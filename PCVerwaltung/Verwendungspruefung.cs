using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Klasse zur Überprüfung, wo ein Eintrag (Komponente, PC oder Kunde) verwendet wird.
    /// </summary>
    public static class Verwendungspruefung
    {
        /// <summary>
        /// Ermittelt die Verwendung eines Eintrags.
        /// </summary>
        /// <param name="eintrag">Der zu prüfende Eintrag (Komponente, PC oder Kunde).</param>
        /// <returns>Eine Liste von Strings, die die Verwendung beschreibt.</returns>
        public static IReadOnlyList<string> WoVerwendet(object eintrag)
        {
            if (eintrag is Komponente komponente)
            {
                var verwendung = PcsMitKomponente(komponente);
                verwendung.AddRange(BestellungenMitKomponente(komponente));
                verwendung.AddRange(RechnungenMitArtikelposition(komponente));
                return verwendung;
            }
            else if (eintrag is PC pc)
            {
                return RechnungenZuPc(pc);
            }
            else if (eintrag is Kunde kunde)
            {
                return RechnungenZuKunde(kunde);
            }
            else if (eintrag is Lieferant lieferant)
            {
                return BestellungenZuLieferant(lieferant);
            }

            return new List<string>();
        }

        /// <summary>
        /// Ermittelt alle PCs, die die angegebene Komponente enthalten.
        /// </summary>
        private static List<string> PcsMitKomponente(Komponente komponente)
        {
            return App.PCs
                .Where(pc => pc.Case.Id == komponente.Id ||
                             pc.Cpu.Id == komponente.Id ||
                             pc.Mainboard.Id == komponente.Id ||
                             pc.Ram.Id == komponente.Id ||
                             pc.Ssd.Id == komponente.Id ||
                             pc.Netzteil.Id == komponente.Id)
                .Select(pc => "PC: " + pc.ToString())
                .ToList();
        }

        /// <summary>
        /// Ermittelt alle Rechnungen, die zu einem bestimmten PC gehören.
        /// </summary>
        private static List<string> RechnungenZuPc(PC pc)
        {
            return App.Rechnungen
                .Where(r => r.PC != null && r.PC.Id == pc.Id)
                .Select(r => "Rechnung " + r.Rechnungsnummer)
                .ToList();
        }

        /// <summary>
        /// Ermittelt alle Rechnungen, die zu einem bestimmten Kunden gehören.
        /// </summary>
        private static List<string> RechnungenZuKunde(Kunde kunde)
        {
            return App.Rechnungen
                .Where(r => r.Kunde.Id == kunde.Id)
                .Select(r => "Rechnung " + r.Rechnungsnummer)
                .ToList();
        }

        /// <summary>
        /// Ermittelt alle Teile-Rechnungen, die eine bestimmte Komponente als Artikelposition enthalten.
        /// </summary>
        private static List<string> RechnungenMitArtikelposition(Komponente komponente)
        {
            return App.Rechnungen
                .Where(r => r.Artikelpositionen.Any(p => p.Komponente.Id == komponente.Id))
                .Select(r => "Rechnung " + r.Rechnungsnummer)
                .ToList();
        }

        /// <summary>
        /// Ermittelt alle Bestellungen, die eine bestimmte Komponente enthalten.
        /// </summary>
        private static List<string> BestellungenMitKomponente(Komponente komponente)
        {
            return App.Bestellungen
                .Where(b => b.Positionen.Any(p => p.Komponente.Id == komponente.Id))
                .Select(b => "Bestellung " + b.Nummer)
                .ToList();
        }

        /// <summary>
        /// Ermittelt alle Bestellungen eines Lieferanten.
        /// </summary>
        private static List<string> BestellungenZuLieferant(Lieferant lieferant)
        {
            return App.Bestellungen.Where(b => b.Lieferant.Id == lieferant.Id).Select(b => "Bestellung " + b.Nummer).ToList();
        }

        /// <summary>
        /// Ermittelt alle Rechnungen, die eine bestimmte Komponente enthalten.
        /// </summary>
        /// <param name="komponente">Die zu prüfende Komponente.</param>
        /// <returns>Eine Liste von Strings, die die Rechnungen beschreiben.</returns>
        public static IReadOnlyList<string> RechnungenMitKomponente(Komponente komponente)
        {
            return App.Rechnungen
                .Where(r => (r.PC != null && (r.PC.Case.Id == komponente.Id || r.PC.Cpu.Id == komponente.Id || r.PC.Mainboard.Id == komponente.Id || r.PC.Ram.Id == komponente.Id || r.PC.Ssd.Id == komponente.Id || r.PC.Netzteil.Id == komponente.Id)) || r.Artikelpositionen.Any(p => p.Komponente.Id == komponente.Id))
                .Select(r => "Rechnung " + r.Rechnungsnummer)
                .ToList();
        }
    }
}
