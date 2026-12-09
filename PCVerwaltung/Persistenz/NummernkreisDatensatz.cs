using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>Datensatz für den aktuellen Stand der Nummernkreise.</summary>
    public sealed record NummernkreisDatensatz(int LetzteRechnungsnummer, int LetzteBestellnummer, int LetzteAngebotsnummer)
    {
        /// <summary>Erstellt einen Datensatz aus den aktuellen Zählern der Modelle.</summary>
        /// <returns>Ein NummernkreisDatensatz mit den aktuellen Werten.</returns>
        public static NummernkreisDatensatz AusZaehlern()
        {
            return new NummernkreisDatensatz(
                Rechnung.ZaehlerStand(),
                Bestellung.ZaehlerStand(),
                Angebot.ZaehlerStand()
            );
        }

        /// <summary>Setzt die Zähler der Modelle auf die gespeicherten Werte fort.</summary>
        public void ZaehlerFortsetzen()
        {
            Rechnung.ZaehlerFortsetzen(LetzteRechnungsnummer);
            Bestellung.ZaehlerFortsetzen(LetzteBestellnummer);
            Angebot.ZaehlerFortsetzen(LetzteAngebotsnummer);
        }
    }
}
