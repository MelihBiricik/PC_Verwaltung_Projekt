using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCVerwaltung.Classes
{
    public class Case : Komponente
    {
        public string Hersteller { get; set; } = "";
        public string Modell { get; set; } = "";
        public decimal Preis { get; set; } = 0;
        public Formfaktor Formfaktor { get; } = Formfaktor.ATX;

        public Case(string hersteller, string modell, decimal preis, Formfaktor formfaktor) : base(hersteller, modell, preis)
        {
            Formfaktor = formfaktor;
        }

        public override string ToString()
        {
            return $"{Hersteller} {Modell} ({Formfaktor}) – {Preis:0.00} €";
        }
    }
}
