using System;

namespace PCVerwaltung.Classes
{
    public class Netzteil : Komponente
    {
        public int LeistungWatt { get; }
        public Effizienz Zertifizierung { get; }

        public Netzteil(string hersteller, string modell, decimal preis, int leistungWatt, Effizienz zertifizierung, Guid? id = null)
            : base(hersteller, modell, preis, id)
        {
            if (leistungWatt <= 0)
            {
                throw new ArgumentException("Leistung muss größer als 0 sein.");
            }

            LeistungWatt = leistungWatt;
            Zertifizierung = zertifizierung;
        }

        public override string ToString()
            => $"{Hersteller} {Modell} ({LeistungWatt} W, {Zertifizierung}) – {Preis:0.00} €";
    }
}
