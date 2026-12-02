using System;

namespace PCVerwaltung.Classes
{
    public class Netzteil : Komponente
    {
        public int LeistungWatt { get; }
        public Effizienz Zertifizierung { get; }

        public Netzteil(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, int leistungWatt, Effizienz zertifizierung, Guid? id = null, int bestand = 0, int mindestbestand = 0)
            : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            if (leistungWatt <= 0)
            {
                throw new ArgumentException("Leistung muss größer als 0 sein.");
            }

            LeistungWatt = leistungWatt;
            Zertifizierung = zertifizierung;
        }

        public override string ToString()
            => $"{Hersteller} {Modell} ({LeistungWatt} W, {Zertifizierung}) – {VerkaufsPreis:0.00} €";
    }
}
