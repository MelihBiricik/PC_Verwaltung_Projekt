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
        /// Anzahl der RAM-Steckplätze.
        /// </summary>
        public int RamSteckplaetze { get; }

        /// <summary>
        /// Erstellt eine neue Hauptplatine.
        /// </summary>
        /// <param name="hersteller">Hersteller der Hauptplatine.</param>
        /// <param name="modell">Modellbezeichnung der Hauptplatine.</param>
        /// <param name="einkaufsPreis">Einkaufspreis der Hauptplatine.</param>
        /// <param name="verkaufsPreis">Verkaufspreis der Hauptplatine.</param>
        /// <param name="formfaktor">Formfaktor der Hauptplatine.</param>
        /// <param name="sockel">Sockeltyp der Hauptplatine.</param>
        /// <param name="ramTyp">Typ des Arbeitsspeichers.</param>
        /// <param name="ramSteckplaetze">Anzahl der RAM-Steckplätze.</param>
        /// <param name="id">Optionale Kennung (beim Laden aus einer Datei), sonst wird eine neue erzeugt.</param>
        /// <param name="bestand">Anzahl der vorhandenen Einheiten.</param>
        public Mainboard(string hersteller, string modell, decimal einkaufsPreis, decimal verkaufsPreis, Formfaktor formfaktor, SockelTyp sockel, RamTyp ramTyp, int ramSteckplaetze, Guid? id = null, int bestand = 0, int mindestbestand = 0) 
            : base(hersteller, modell, einkaufsPreis, verkaufsPreis, id, bestand, mindestbestand)
        {
            if (ramSteckplaetze <= 0)
            {
                throw new ArgumentException("Anzahl der RAM-Steckplätze muss größer als 0 sein.");
            }

            Formfaktor = formfaktor;
            Sockel = sockel;
            RamTyp = ramTyp;
            RamSteckplaetze = ramSteckplaetze;
        }

        /// <summary>
        /// Gibt eine Zeichenfolgendarstellung der Hauptplatine zurück.
        /// </summary>
        public override string ToString() 
            => $"{Hersteller} {Modell} ({Formfaktor}, {Sockel}, {RamTyp}, {RamSteckplaetze} RAM-Slots) – {VerkaufsPreis:0.00} €";
    }
}
