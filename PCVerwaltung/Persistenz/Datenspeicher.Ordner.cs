using System;
using System.IO;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Datenspeicher
    {
        /// <summary>
        /// Speichert alle Daten in den JSON-Dateien.
        /// </summary>
        public static void AllesSpeichern()
        {
            KomponentenSpeichern();
            DateiSpeichern(App.Kunden, "kunden.json", KundeDatensatz.AusModell);
            DateiSpeichern(App.PCs, "pcs.json", PcDatensatz.AusModell);
            DateiSpeichern(App.Rechnungen, "rechnungen.json", RechnungDatensatz.AusModell);
            DateiSpeichern(App.Lagerbewegungen, "lagerbewegungen.json", LagerbewegungDatensatz.AusModell);
            DateiSpeichern(App.Lieferanten, "lieferanten.json", LieferantDatensatz.AusModell);
            BestellungenSpeichern();
            MahnungenSpeichern();
            AngeboteSpeichern();
            LagerwerteSpeichern();
            NummernkreisSpeichern();
            FirmaSpeichern(App.Firma);
        }

        /// <summary>
        /// Lädt alle Daten aus einem anderen Ordner (z. B. Demo) ohne währenddessen zu speichern und schreibt sie danach in den echten Datenordner.
        /// </summary>
        /// <param name="ordner">Der Pfad zum Ordner, aus dem geladen werden soll.</param>
        public static void AusOrdnerLaden(string ordner)
        {
            string alterOrdner = JsonSpeicher.Ordner;
            _speichernPausiert = true;
            JsonSpeicher.OrdnerSetzen(ordner);

            try
            {
                AllesLaden();
            }
            finally
            {
                JsonSpeicher.OrdnerSetzen(alterOrdner);
                _speichernPausiert = false;
            }

            AllesSpeichern();
        }
    }
}
