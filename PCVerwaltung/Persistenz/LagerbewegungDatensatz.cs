using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record LagerbewegungDatensatz(DateTime Datum, Guid KomponenteId, string Teilbezeichnung, int Menge, Lagergrund Grund, string? Referenz = null, string? Bemerkung = null)
    {
        /// <summary>Erstellt einen Datensatz aus einem Lagerbewegung-Objekt.</summary>
        public static LagerbewegungDatensatz AusModell(Lagerbewegung m)
        {
            return new LagerbewegungDatensatz(m.Datum, m.KomponenteId, m.Teilbezeichnung, m.Menge, m.Grund, m.Referenz, m.Bemerkung);
        }

        /// <summary>Erstellt ein Lagerbewegung-Objekt aus diesem Datensatz.</summary>
        public Lagerbewegung ZuModell()
        {
            return new Lagerbewegung(Datum, KomponenteId, Teilbezeichnung, Menge, Grund, Referenz, Bemerkung);
        }
    }
}
