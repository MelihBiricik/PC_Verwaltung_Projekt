namespace PCVerwaltung.Classes
{
    public class Ram
    {
        public string Hersteller { get; set; } = "";
        public string Modell { get; set; } = "";
        public int KapazitaetGb { get; set; }
        public RamTyp Typ { get; set; } = RamTyp.DDR4;
        public int TaktMhz { get; set; }

        public Ram(string hersteller, string modell, int kapazitaetGb, RamTyp typ, int taktMhz)
        {
            Hersteller = hersteller;
            Modell = modell;
            KapazitaetGb = kapazitaetGb;
            Typ = typ;
            TaktMhz = taktMhz;
        }
    }
}
