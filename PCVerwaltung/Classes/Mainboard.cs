using System;

namespace PCVerwaltung.Classes
{
    /// <summary>
    /// Hauptplatine einer PC-Komponente.
    /// </summary>
    public class Mainboard : Komponente
    {
        /// <summary>
        /// Formfaktor der Hauptplatine.
        /// </summary>
        public Formfaktor Formfaktor { get; }

        /// <summary>
        /// Sockeltyp der Hauptplatine.
        /// </summary>
        public SockelTyp Sockel { get; }

        /// <summary>
        /// Typ des verwendeten Arbeitsspeichers.
        /// </summary>
        public RamTyp RamTyp { get; }

        /// <summary>
        /// Erstellt eine neue Hauptplatine.
        /// </summary>
        /// <param name="hersteller">Hersteller der Hauptplatine.</param>
        /// <param name="modell">Modellbezeichnung der Hauptplatine.</param>
        /// <param name="preis">Preis der Hauptplatine.</param>
        /// <param name="formfaktor">Formfaktor der Hauptplatine.</param>
        /// <param name="sockel">Sockeltyp der Hauptplatine.</param>
        /// <param name="ramTyp">Typ des Arbeitsspeichers.</param>
        /// <param name="id">Optionale Kennung (beim Laden aus einer Datei), sonst wird eine neue erzeugt.</param>
        public Mainboard(string hersteller, string modell, decimal preis, Formfaktor formfaktor, SockelTyp sockel, RamTyp ramTyp, Guid? id = null) 
            : base(hersteller, modell, preis, id)
        {
            Formfaktor = formfaktor;
            Sockel = sockel;
            RamTyp = ramTyp;
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der Hauptplatine zurück.
        /// </summary>
        public override string ToString() 
            => $"{Hersteller} {Modell} ({Formfaktor}, {Sockel}, {RamTyp}) – {Preis:0.00} €";
    }
}
