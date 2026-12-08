using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Hilfsklasse für das Mahnwesen.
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
            return App.Mahnungen
                .Where(m => m.Rechnung == rechnung)
                .Select(m => m.Stufe)
                .DefaultIfEmpty(0)
                .Max();
        }

        /// <summary>
        /// Bestimmt die nächste Mahnstufe basierend auf der Anzahl der überfälligen Tage.
        /// </summary>
        /// <param name="tageUeberfaellig">Die Anzahl der überfälligen Tage.</param>
        /// <returns>Die Mahnstufe (0, 1, 2 oder 3).</returns>
        public static int StufeFuerTage(int tageUeberfaellig)
        {
            if (tageUeberfaellig >= 21) return 3;
            if (tageUeberfaellig >= 14) return 2;
            if (tageUeberfaellig >= 7) return 1;
            return 0;
        }

        /// <summary>
        /// Prüft, ob eine Rechnung gemahnt werden soll.
        /// </summary>
        /// <param name="r">Die Rechnung.</param>
        /// <returns>True, wenn gemahnt werden soll, sonst False.</returns>
        public static bool WirdGemahnt(Rechnung r)
        {
            if (r.Faellig is null) return false;
            if (r.BezahltAm != null) return false;
            if (r.IstStorno) return false;
            if (r.IstFinanzierung) return false;
            if (App.Rechnungen.Any(rechnung => rechnung.StornoVon == r.Rechnungsnummer)) return false;
            return true;
        }

        /// <summary>
        /// Prüft, ob eine Rechnung für das Inkasso relevant ist.
        /// </summary>
        /// <param name="r">Die Rechnung.</param>
        /// <returns>True, wenn die aktuelle Stufe >= 3 und die Rechnung noch nicht bezahlt ist.</returns>
        public static bool InkassoPruefen(Rechnung r)
        {
            return AktuelleStufe(r) >= 3 && r.BezahltAm == null;
        }

        /// <summary>
        /// Ermittelt alle Mahnungen, die heute ausgestellt werden müssen.
        /// </summary>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <returns>Liste der fälligen Mahnungen.</returns>
        public static List<FaelligeMahnung> FaelligeMahnungen(DateTime heute)
        {
            var result = new List<FaelligeMahnung>();
            foreach (var r in App.Rechnungen)
            {
                if (!WirdGemahnt(r)) continue;

                int aktuell = AktuelleStufe(r);
                if (aktuell >= 3) continue;

                int tageUeberfaellig = (heute.Date - r.Faellig.Value.Date).Days;
                int naechsteStufe = StufeFuerTage(tageUeberfaellig);

                if (naechsteStufe > aktuell)
                {
                    result.Add(new FaelligeMahnung(r, aktuell + 1));
                }
            }
            return result;
        }

        /// <summary>
        /// Führt einen Mahnlauf aus.
        /// </summary>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <param name="ordner">Der Ordner für die PDF-Dateien.</param>
        /// <param name="erstellte">Liste der bereits erstellten Mahnungen.</param>
        /// <returns>Liste der erstellten Mahnungen.</returns>
        public static List<Mahnung> MahnlaufAusfuehren(DateTime heute, string? ordner = null, List<Mahnung>? erstellte = null)
        {
            if (ordner is null)
            {
                ordner = Path.Combine(JsonSpeicher.Ordner, "Mahnungen");
            }

            Directory.CreateDirectory(ordner);

            var result = erstellte ?? new List<Mahnung>();
            foreach (var f in FaelligeMahnungen(heute))
            {
                decimal gebuehr = Gebuehr(f.Stufe);
                decimal zinsen = Verzugszinsen(f.Rechnung, heute, App.Einstellungen.VerzugszinsProzent);
                decimal offen = f.Rechnung.Bruttosumme;
                string pfad = Path.Combine(ordner, $"{f.Rechnung.Rechnungsnummer}-Stufe{f.Stufe}.pdf");

                var mahnung = new Mahnung(f.Rechnung, f.Stufe, heute, gebuehr, zinsen, offen, pfad);
                new MahnungPdf(mahnung).Speichern(pfad);
                App.Mahnungen.Add(mahnung);
                result.Add(mahnung);
            }

            return result;
        }

        /// <summary>
        /// Bereitet einen Mahnlauf für den Programmstart vor.
        /// </summary>
        /// <param name="modus">Der Modus für den Mahnlauf.</param>
        /// <param name="heute">Das aktuelle Datum.</param>
        /// <param name="ordner">Der Ordner für die PDF-Dateien.</param>
        /// <param name="erstellte">Liste der bereits erstellten Mahnungen.</param>
        /// <returns>Liste der erstellten Mahnungen.</returns>
        public static List<Mahnung> MahnlaufFuerStart(Mahnlaufmodus modus, DateTime heute, string? ordner = null, List<Mahnung>? erstellte = null)
        {
            if (modus == Mahnlaufmodus.Aus)
            {
                return erstellte ?? new List<Mahnung>();
            }
            return MahnlaufAusfuehren(heute, ordner, erstellte);
        }
    }

    /// <summary>
    /// Datenstruktur für eine fällige Mahnung.
    /// </summary>
    public sealed record FaelligeMahnung(Rechnung Rechnung, int Stufe);
}
