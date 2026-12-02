using System;

namespace PCVerwaltung.Classes
{
    public class Lagerbewegung
    {
        public DateTime Datum { get; }
        public Guid KomponenteId { get; }
        public string Teilbezeichnung { get; }
        public int Menge { get; }
        public Lagergrund Grund { get; }
        public string? Referenz { get; }
        public string? Bemerkung { get; }

        public Lagerbewegung(DateTime datum, Guid komponenteId, string teilbezeichnung, int menge, Lagergrund grund, string? referenz = null, string? bemerkung = null)
        {
            if (string.IsNullOrWhiteSpace(teilbezeichnung))
            {
                throw new ArgumentException("Teilbezeichnung darf nicht leer sein.");
            }

            if (menge == 0)
            {
                throw new ArgumentException("Menge darf nicht 0 sein.");
            }

            Datum = datum;
            KomponenteId = komponenteId;
            Teilbezeichnung = teilbezeichnung.Trim();
            Menge = menge;
            Grund = grund;
            Referenz = string.IsNullOrWhiteSpace(referenz) ? null : referenz.Trim();
            Bemerkung = string.IsNullOrWhiteSpace(bemerkung) ? null : bemerkung.Trim();
        }

        public override string ToString()
        {
            return $"{Datum:dd.MM.yyyy HH:mm} {Teilbezeichnung}: {Menge:+#;-#} ({Grund})";
        }
    }
}
