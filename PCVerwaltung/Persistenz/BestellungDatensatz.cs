using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record BestellpositionDatensatz(Guid KomponenteId, int Menge, decimal Einkaufspreis)
    {
        /// <summary>Erstellt einen Datensatz aus einer Bestellposition.</summary>
        public static BestellpositionDatensatz AusModell(Bestellposition m)
        {
            return new BestellpositionDatensatz(m.Komponente.Id, m.Menge, m.Einkaufspreis);
        }

        /// <summary>Erstellt eine Bestellposition aus diesem Datensatz.</summary>
        public Bestellposition ZuModell(IEnumerable<Komponente> komponenten)
        {
            var komponente = komponenten.FirstOrDefault(k => k.Id == KomponenteId);
            if (komponente == null)
            {
                throw new ArgumentException("Komponente nicht gefunden.");
            }
            return new Bestellposition(komponente, Menge, Einkaufspreis);
        }
    }

    public sealed record BestellungDatensatz(string Nummer, DateTime Datum, Guid LieferantId, List<BestellpositionDatensatz> Positionen, Bestellstatus Status, DateTime? GeliefertAm)
    {
        /// <summary>Erstellt einen Datensatz aus einer Bestellung.</summary>
        public static BestellungDatensatz AusModell(Bestellung m)
        {
            var positionen = m.Positionen.Select(p => BestellpositionDatensatz.AusModell(p)).ToList();
            return new BestellungDatensatz(m.Nummer, m.Datum, m.Lieferant.Id, positionen, m.Status, m.GeliefertAm);
        }

        /// <summary>Erstellt eine Bestellung aus diesem Datensatz.</summary>
        public Bestellung ZuModell(IEnumerable<Lieferant> lieferanten, IEnumerable<Komponente> komponenten)
        {
            var lieferant = lieferanten.FirstOrDefault(l => l.Id == LieferantId);
            if (lieferant == null)
            {
                throw new ArgumentException("Lieferant nicht gefunden.");
            }

            var positionen = Positionen.Select(p => p.ZuModell(komponenten)).ToList();

            return new Bestellung(Nummer, Datum, lieferant, positionen, Status, GeliefertAm);
        }
    }
}
