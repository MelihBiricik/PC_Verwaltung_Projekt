using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record LieferantDatensatz(Guid Id, string Name, string Strasse, string Plz, string Ort, string Email, string Telefon)
    {
        /// <summary>Erstellt einen Datensatz aus einem Lieferant-Objekt.</summary>
        public static LieferantDatensatz AusModell(Lieferant m)
        {
            return new LieferantDatensatz(m.Id, m.Name, m.Strasse, m.Plz, m.Ort, m.Email, m.Telefon);
        }

        /// <summary>Erstellt ein Lieferant-Objekt aus diesem Datensatz.</summary>
        public Lieferant ZuModell()
        {
            return new Lieferant(Name, Plz, Ort, Strasse, Email, Telefon, IdHilfe.IdOderNeu(Id));
        }
    }
}
