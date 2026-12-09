using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public static class Belegloeschung
    {
        public static bool KannBestellungGeloeschtWerden(Bestellung b) =>
            b.Status == Bestellstatus.Bestellt || b.Status == Bestellstatus.Storniert;

        public static string BestaetigungsTextRechnung(Rechnung r)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Rechnung {r.Rechnungsnummer} wirklich löschen?");

            if (!r.IstStorno)
            {
                if (r.PC != null)
                {
                    var teile = Lagerpruefung.Teile(r.PC);
                    sb.AppendLine($"- Bestand der {teile.Count()} Teile wird zurückgebucht.");
                }
                else
                {
                    foreach (var pos in r.Artikelpositionen)
                    {
                        sb.AppendLine($"- Bestand von {pos.Komponente} wird zurückgebucht.");
                    }
                }
            }
            else
            {
                sb.AppendLine($"- Die Originalrechnung {r.StornoVon} gilt wieder als nicht storniert.");
                var original = App.Rechnungen.FirstOrDefault(x => x.Rechnungsnummer == r.StornoVon);
                if (original != null)
                {
                    if (original.PC != null)
                    {
                        var teile = Lagerpruefung.Teile(original.PC);
                        sb.AppendLine($"- Bestand der {teile.Count()} Teile wird wieder aus dem Lager entnommen.");
                    }
                    else
                    {
                        foreach (var pos in original.Artikelpositionen)
                        {
                            sb.AppendLine($"- Bestand von {pos.Komponente} wird wieder aus dem Lager entnommen.");
                        }
                    }
                }
            }

            var mahnungen = App.Mahnungen.Where(x => x.Rechnung == r).ToList();
            if (mahnungen.Count > 0)
            {
                sb.AppendLine($"- {mahnungen.Count} Mahnung(en) gelöscht.");
            }

            var storno = App.Rechnungen.FirstOrDefault(x => x.StornoVon == r.Rechnungsnummer);
            if (storno != null)
            {
                sb.AppendLine($"- Stornorechnung {storno.Rechnungsnummer} gelöscht.");
            }

            var angebot = App.Angebote.FirstOrDefault(x => x.RechnungsnummerUmgewandelt == r.Rechnungsnummer);
            if (angebot != null)
            {
                sb.AppendLine($"- Angebot {angebot.Angebotsnummer} wird wieder offen.");
            }

            return sb.ToString();
        }

        public static void RechnungLoeschen(Rechnung r)
        {
            if (r == null) throw new ArgumentNullException(nameof(r));

            var original = r.IstStorno ? App.Rechnungen.FirstOrDefault(x => x.Rechnungsnummer == r.StornoVon) : r;
            var storno = r.IstStorno ? null : App.Rechnungen.FirstOrDefault(x => x.StornoVon == r.Rechnungsnummer);
            var angebot = r.IstStorno ? null : App.Angebote.FirstOrDefault(x => x.RechnungsnummerUmgewandelt == r.Rechnungsnummer);

            var rechnungen = Merken(App.Rechnungen, new[] { r, storno }.Where(x => x != null).Cast<Rechnung>());
            var mahnungen = Merken(App.Mahnungen, App.Mahnungen.Where(m => m.Rechnung == r));

            // Bestandsänderungen: Original ohne Storno wird zurückgebucht, Storno löschen entnimmt erneut.
            var bestand = new List<(Komponente Teil, int Delta)>();
            if (r.IstStorno && original != null)
            {
                bestand.AddRange(Teilmengen(original).Select(t => (t.Teil, -t.Menge)));
                PruefenGenugBestand(bestand);
            }
            else if (!r.IstStorno && storno == null)
            {
                bestand.AddRange(Teilmengen(r).Select(t => (t.Teil, t.Menge)));
            }

            int alteAnzahl = App.Lagerbewegungen.Count;
            foreach (var (teil, delta) in bestand)
            {
                if (delta > 0)
                    Lagerbuchung.Zubuchen(teil, delta, Lagergrund.RechnungGeloescht, r.Rechnungsnummer, null, false);
                else
                    Lagerbuchung.Entnehmen(teil, -delta, Lagergrund.RechnungGeloescht, r.StornoVon, null, false);
            }
            var bewegungen = App.Lagerbewegungen.Skip(alteAnzahl).ToList();

            foreach (var (eintrag, _) in rechnungen) App.Rechnungen.Remove(eintrag);
            foreach (var (eintrag, _) in mahnungen) App.Mahnungen.Remove(eintrag);
            angebot?.UmwandlungZuruecknehmen();
            Lagerbuchung.Speicheraktion();

            Rueckgaengig.Merken($"Rechnung {r.Rechnungsnummer}", () =>
            {
                if (rechnungen.Any(x => App.Rechnungen.Contains(x.Eintrag))) return false;
                if (!BestandUmkehrbar(bestand)) return false;

                foreach (var (teil, delta) in bestand)
                {
                    if (delta > 0) teil.Entnehmen(delta);
                    else teil.Zubuchen(-delta);
                }
                foreach (var bewegung in bewegungen) App.Lagerbewegungen.Remove(bewegung);
                Wiederherstellen(App.Rechnungen, rechnungen);
                Wiederherstellen(App.Mahnungen, mahnungen);
                angebot?.UmwandlungWiederherstellen(r.Rechnungsnummer);
                Lagerbuchung.Speicheraktion();
                return true;
            });
        }

        // Merkt Einträge samt Position in der Sammlung (aufsteigend nach Index).
        private static List<(T Eintrag, int Index)> Merken<T>(ObservableCollection<T> sammlung, IEnumerable<T> eintraege) where T : class
        {
            return eintraege.Select(e => (e, sammlung.IndexOf(e))).Where(x => x.Item2 >= 0).OrderBy(x => x.Item2).ToList();
        }

        private static void Wiederherstellen<T>(ObservableCollection<T> sammlung, List<(T Eintrag, int Index)> eintraege) where T : class
        {
            foreach (var (eintrag, index) in eintraege)
            {
                sammlung.Insert(Math.Min(index, sammlung.Count), eintrag);
            }
        }

        // Teile samt Menge, die eine Rechnung verbraucht hat.
        private static IEnumerable<(Komponente Teil, int Menge)> Teilmengen(Rechnung rechnung)
        {
            if (rechnung.PC != null)
                return Lagerpruefung.Teile(rechnung.PC).Select(t => (t, rechnung.Anzahl));
            return rechnung.Artikelpositionen.Select(p => (p.Komponente, p.Menge));
        }

        private static IEnumerable<(Komponente Teil, int Menge)> Summiert(IEnumerable<(Komponente Teil, int Delta)> aenderungen) =>
            aenderungen.GroupBy(a => a.Teil).Select(g => (g.Key, g.Sum(a => a.Delta)));

        private static void PruefenGenugBestand(List<(Komponente Teil, int Delta)> aenderungen)
        {
            foreach (var (teil, summe) in Summiert(aenderungen))
            {
                if (summe < 0 && teil.Bestand < -summe)
                    throw new InvalidOperationException($"Nicht genug Bestand für {teil}: benötigt {-summe}, vorhanden {teil.Bestand}.");
            }
        }

        private static bool BestandUmkehrbar(List<(Komponente Teil, int Delta)> aenderungen)
        {
            // Umkehr: positive Änderungen werden entnommen, negative zugebucht.
            return Summiert(aenderungen).All(x => x.Menge <= 0 || x.Teil.Bestand >= x.Menge);
        }

        public static void BestellungLoeschen(Bestellung b)
        {
            if (!KannBestellungGeloeschtWerden(b))
            {
                throw new InvalidOperationException("Gelieferte Bestellungen können nicht gelöscht werden.");
            }

            Rueckgaengig.Loeschen(App.Bestellungen, b, $"Bestellung {b.Nummer}");
        }

        public static void AngebotLoeschen(Angebot a)
        {
            Rueckgaengig.Loeschen(App.Angebote, a, $"Angebot {a.Angebotsnummer}");
        }
    }
}
