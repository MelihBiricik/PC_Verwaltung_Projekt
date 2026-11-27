using System;

namespace PCVerwaltung.Classes
{
    public class Ram : Komponente
    {
        public int KapazitaetGb { get; }
        public RamTyp Typ { get; }
        public int TaktMhz { get; }

        public Ram(string hersteller, string modell, decimal preis, int kapazitaetGb, RamTyp typ, int taktMhz, Guid? id = null)
            : base(hersteller, modell, preis, id)
        {
            if (kapazitaetGb <= 0)
            {
                throw new ArgumentException("Kapazität muss größer als 0 sein.");
            }

            if (taktMhz <= 0)
            {
                throw new ArgumentException("Takt muss größer als 0 sein.");
            }

            KapazitaetGb = kapazitaetGb;
            Typ = typ;
            TaktMhz = taktMhz;
        }

        public override string ToString()
            => $"{Hersteller} {Modell} ({KapazitaetGb} GB {Typ}, {TaktMhz} MHz) – {Preis:0.00} €";
    }
}
