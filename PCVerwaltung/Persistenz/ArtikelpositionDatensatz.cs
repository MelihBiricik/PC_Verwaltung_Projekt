using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record ArtikelpositionDatensatz(Guid KomponenteId, int Menge, decimal Einzelpreis, decimal? EinkaufsPreis = null)
    {
        /// <summary>Erstellt einen Datensatz aus einer Artikelposition.</summary>
        public static ArtikelpositionDatensatz AusModell(Artikelposition m)
        {
            return new ArtikelpositionDatensatz(m.Komponente.Id, m.Menge, m.Einzelpreis, m.EinkaufsPreis);
        }

        /// <summary>Erstellt eine Artikelposition aus diesem Datensatz.</summary>
        public Artikelposition ZuModell(IEnumerable<Komponente> komponenten)
        {
            var komponente = komponenten.FirstOrDefault(k => k.Id == KomponenteId);
            if (komponente == null)
            {
                throw new ArgumentException("Komponente nicht gefunden.");
            }
            return new Artikelposition(komponente, Menge, Einzelpreis, EinkaufsPreis);
        }
    }
}
