using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Stellt eine Zeile im Lager dar.
    /// </summary>
    public class LagerZeile
    {
        /// <summary>
        /// Erstellt eine neue Lagerzeile.
        /// </summary>
        /// <param name="typ">Der Typ der Komponente.</param>
        /// <param name="teil">Die Komponente.</param>
        public LagerZeile(string typ, Komponente teil)
        {
            Typ = typ;
            Teil = teil;
        }

        /// <summary>
        /// Der Typ der Komponente.
        /// </summary>
        public string Typ { get; }

        /// <summary>
        /// Die Komponente.
        /// </summary>
        public Komponente Teil { get; }

        /// <summary>
        /// Bezeichnung der Komponente.
        /// </summary>
        public string Bezeichnung => Teil.ToString();

        /// <summary>
        /// Aktueller Bestand.
        /// </summary>
        public int Bestand => Teil.Bestand;

        /// <summary>
        /// Mindestbestand.
        /// </summary>
        public int Mindestbestand => Teil.Mindestbestand;

        /// <summary>
        /// Einkaufspreis.
        /// </summary>
        public decimal EinkaufsPreis => Teil.EinkaufsPreis;

        /// <summary>
        /// Verkaufspreis.
        /// </summary>
        public decimal VerkaufsPreis => Teil.VerkaufsPreis;

        /// <summary>
        /// Lagerwert (Bestand * Einkaufspreis).
        /// </summary>
        public decimal Lagerwert => Bestand * EinkaufsPreis;

        /// <summary>
        /// Gibt an, ob der Bestand unter dem Mindestbestand liegt.
        /// </summary>
        public bool UnterMindestbestand => Teil.UnterMindestbestand;

        /// <summary>
        /// Gibt die Vorschlagsmenge zurück.
        /// </summary>
        public int Vorschlagsmenge => System.Math.Max(1, Mindestbestand - Bestand);
        /// <summary>
        /// Textdarstellung des Lagerwerts.
        /// </summary>
        public string LagerwertText => $"{Lagerwert:0.00} €";

        /// <summary>
        /// Textdarstellung des Einkaufspreises.
        /// </summary>
        public string EkText => $"{EinkaufsPreis:0.00} €";

        /// <summary>
        /// Textdarstellung des Verkaufspreises.
        /// </summary>
        public string VkText => $"{VerkaufsPreis:0.00} €";
    }

    /// <summary>
    /// Stellt einen Lagerwert nach Typ zusammen.
    /// </summary>
    public class TypLagerwert
    {
        /// <summary>
        /// Erstellt eine neue Typ-Lagerwert-Instanz.
        /// </summary>
        /// <param name="typ">Der Typ.</param>
        /// <param name="wert">Der Lagerwert.</param>
        public TypLagerwert(string typ, decimal wert)
        {
            Typ = typ;
            Wert = wert;
        }

        /// <summary>
        /// Der Typ.
        /// </summary>
        public string Typ { get; }

        /// <summary>
        /// Der Lagerwert.
        /// </summary>
        public decimal Wert { get; }

        /// <summary>
        /// Textdarstellung.
        /// </summary>
        public string Text => $"{Typ}: {Wert:0.00} €";
    }
}
