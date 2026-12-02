using System;

namespace PCVerwaltung.Classes
{
    public class SSD : Komponente
    {
        public int KapazitaetGb { get; }
        public SsdSchnittstelle Schnittstelle { get; }

        public SSD(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, int kapazitaetGb, SsdSchnittstelle schnittstelle, Guid? id = null, int bestand = 0, int mindestbestand = 0)
            : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            if (kapazitaetGb <= 0)
            {
                throw new ArgumentException("Kapazität muss größer als 0 sein.");
            }

            KapazitaetGb = kapazitaetGb;
            Schnittstelle = schnittstelle;
        }

        public override string ToString()
            => $"{Hersteller} {Modell} ({KapazitaetGb} GB {Schnittstelle}) – {VerkaufsPreis:0.00} €";
    }
}
