using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Stellt eine Zeile für den Rechnungsexport dar.
    /// </summary>
    public sealed class RechnungExportZeile
    {
        private readonly Rechnung _rechnung;
        private readonly DateTime _heute;

        /// <summary>
        /// Initialisiert eine neue Instanz der RechnungExportZeile-Klasse.
        /// </summary>
        /// <param name="rechnung">Die Rechnung, die exportiert werden soll.</param>
        /// <param name="heute">Das aktuelle Datum für die Überprüfung der Fälligkeit.</param>
        public RechnungExportZeile(Rechnung rechnung, DateTime heute)
        {
            _rechnung = rechnung;
            _heute = heute;
        }

        /// <summary>
        /// Die Rechnungsnummer.
        /// </summary>
        public string Rechnungsnummer => _rechnung.Rechnungsnummer;

        /// <summary>
        /// Das Rechnungsdatum.
        /// </summary>
        public DateTime Datum => _rechnung.Datum;

        /// <summary>
        /// Der Name des Kunden.
        /// </summary>
        public string Kunde => _rechnung.Kunde.ToString();

        /// <summary>
        /// Der Endbetrag der Rechnung.
        /// </summary>
        public decimal Betrag => _rechnung.Endpreis;

        /// <summary>
        /// Das Rechnungsdatum als Text (Format: dd.MM.yyyy).
        /// </summary>
        public string DatumText => _rechnung.Datum.ToString("dd.MM.yyyy");

        /// <summary>
        /// Der Endbetrag als Text (Format: 0.00 €).
        /// </summary>
        public string BetragText => $"{Betrag:0.00} €";

        /// <summary>
        /// Der Status der Rechnung (Storno, Bezahlt, Überfällig oder Offen).
        /// </summary>
        public string Status
        {
            get
            {
                if (_rechnung.IstStorno)
                    return "Storno";
                if (_rechnung.BezahltAm != null)
                    return "Bezahlt";
                if (_rechnung.IstUeberfaellig(_heute))
                    return "Überfällig";
                return "Offen";
            }
        }
    }
}
