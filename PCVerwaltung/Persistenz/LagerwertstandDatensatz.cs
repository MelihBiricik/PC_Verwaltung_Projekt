using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record LagerwertstandDatensatz(DateTime Datum, decimal Wert)
    {
        /// <summary>Erstellt einen Datensatz aus einem Lagerwertstand-Objekt.</summary>
        public static LagerwertstandDatensatz AusModell(Lagerwertstand m)
        {
            return new LagerwertstandDatensatz(m.Datum, m.Wert);
        }

        /// <summary>Erstellt ein Lagerwertstand-Objekt aus diesem Datensatz.</summary>
        public Lagerwertstand ZuModell()
        {
            return new Lagerwertstand(Datum, Wert);
        }
    }
}
