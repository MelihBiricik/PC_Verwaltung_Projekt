using System;

namespace PCVerwaltung.Classes
{
    public class CPU : Komponente
    {
        public double Taktfrequenz { get; }
        public SockelTyp Sockel { get; }

        public CPU(string hersteller, string modell, decimal preis, double taktfrequenz, SockelTyp sockel) 
            : base(hersteller, modell, preis)
        {
            if (taktfrequenz <= 0)
            {
                throw new ArgumentException("Taktfrequenz muss größer als 0 sein.");
            }

            Taktfrequenz = taktfrequenz;
            Sockel = sockel;
        }

        public override string ToString() 
            => $"{Hersteller} {Modell} ({Taktfrequenz:0.##} GHz, {Sockel}) – {Preis:0.00} €";
    }
}
