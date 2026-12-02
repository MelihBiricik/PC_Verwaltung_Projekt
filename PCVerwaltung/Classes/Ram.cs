using System;

namespace PCVerwaltung.Classes
{
    public class Ram : Komponente
    {
        public int KapazitaetGb { get; }
        public RamTyp Typ { get; }
        public int TaktMhz { get; }
        public int AnzahlModule { get; }

        public Ram(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, int kapazitaetGb, RamTyp typ, int taktMhz, int anzahlModule, Guid? id = null, int bestand = 0, int mindestbestand = 0)
            : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            if (kapazitaetGb <= 0)
            {
                throw new ArgumentException("Kapazität muss größer als 0 sein.");
            }

            if (taktMhz <= 0)
            {
                throw new ArgumentException("Takt muss größer als 0 sein.");
            }

            if (anzahlModule <= 0)
            {
                throw new ArgumentException("Anzahl der Module muss größer als 0 sein.");
            }

            KapazitaetGb = kapazitaetGb;
            Typ = typ;
            TaktMhz = taktMhz;
            AnzahlModule = anzahlModule;
        }

        public int KapazitaetProModulGb => KapazitaetGb / AnzahlModule;

        public override string ToString()
            => $"{Hersteller} {Modell} ({AnzahlModule}x {KapazitaetProModulGb} GB {Typ}, {TaktMhz} MHz) – {VerkaufsPreis:0.00} €";
    }
}
