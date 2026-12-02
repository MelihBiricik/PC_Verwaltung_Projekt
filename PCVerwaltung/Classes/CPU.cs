using System;

namespace PCVerwaltung.Classes
{
    public class CPU : Komponente
    {
        public double Taktfrequenz { get; }
        public SockelTyp Sockel { get; }

        public CPU(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, double taktfrequenz, SockelTyp sockel, Guid? id = null, int bestand = 0, int mindestbestand = 0) 
            : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            if (taktfrequenz <= 0)
            {
                throw new ArgumentException("Taktfrequenz muss größer als 0 sein.");
            }

            Taktfrequenz = taktfrequenz;
            Sockel = sockel;
        }

        public override string ToString() 
            => $"{Hersteller} {Modell} ({Taktfrequenz:0.##} GHz, {Sockel}) – {VerkaufsPreis:0.00} €";
    }
}
