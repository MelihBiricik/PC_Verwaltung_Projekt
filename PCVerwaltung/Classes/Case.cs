using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCVerwaltung.Classes
{
    public class Case : Komponente
    {
        public Formfaktor Formfaktor { get; }

        public Case(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, Formfaktor formfaktor, Guid? id = null, int bestand = 0, int mindestbestand = 0) : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            Formfaktor = formfaktor;
        }

        public override string ToString()
        {
            return $"{Hersteller} {Modell} ({Formfaktor}) – {VerkaufsPreis:0.00} €";
        }
    }
}
