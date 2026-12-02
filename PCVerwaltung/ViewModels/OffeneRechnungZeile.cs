using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// Stellt eine Zeile für eine offene Rechnung dar.
    /// </summary>
    public sealed class OffeneRechnungZeile
    {
        private readonly Rechnung _rechnung;
        private readonly DateTime _heute;

        public OffeneRechnungZeile(Rechnung rechnung, DateTime heute)
        {
            _rechnung = rechnung;
            _heute = heute;
        }

        public Rechnung Rechnung => _rechnung;

        public string Rechnungsnummer => _rechnung.Rechnungsnummer;

        public string Kunde => _rechnung.Kunde.ToString();

        // Art der Rechnung (Teile oder PC)
        public string Art => _rechnung.IstTeileRechnung ? "Teile" : "PC";

        public string DatumText => _rechnung.Datum.ToString("dd.MM.yyyy");

        public string FaelligText => _rechnung.Faellig?.ToString("dd.MM.yyyy") ?? "-";

        public decimal Betrag => _rechnung.Endpreis;

        public string BetragText => $"{Betrag:0.00} €";

        public bool IstUeberfaellig => _rechnung.IstUeberfaellig(_heute);

        public string Status => IstUeberfaellig ? "Überfällig" : "Offen";
    }
}
