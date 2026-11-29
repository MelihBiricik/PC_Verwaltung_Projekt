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

        public Case(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, Formfaktor formfaktor, Guid? id = null) : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id)
        {
            Formfaktor = formfaktor;
        }

        public override string ToString()
        {
            return $"{Hersteller} {Modell} ({Formfaktor}) – {VerkaufsPreis:0.00} €";
        }
    }
}
