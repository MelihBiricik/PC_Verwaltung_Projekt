using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCVerwaltung.Classes
{
    public class CPU
    {
        
        public double Taktfrequenz { get; set; } = 0.0;
        public string Modell { get; set; } = "";
        public SockelTyp Sockel { get; set; }

        public CPU(string modell, double taktfrequenz, SockelTyp sockel)
        {
            Modell = modell;
            Taktfrequenz = taktfrequenz;
            Sockel = sockel;
        }

        
        public override string ToString() => $"{Modell} ({Taktfrequenz:0.##} GHz, {Sockel})";
    }
}
