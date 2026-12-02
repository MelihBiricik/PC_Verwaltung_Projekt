using System;
using System.Collections.ObjectModel;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung
{
    public static class Lagerbuchung
    {
        // Speicheraktion für das Speichern von Daten
        public static Action Speicheraktion { get; set; } = Datenspeicher.KomponentenSpeichern;

        // Komponente zum Bestand hinzufügen
        public static void Zubuchen(Komponente teil, int menge, Lagergrund grund, string? referenz = null, string? bemerkung = null, bool speichern = true)
        {
            teil.Zubuchen(menge);

            Protokollieren(teil, menge, grund, referenz, bemerkung);

            if (speichern)
            {
                Speicheraktion();
            }
        }

        // Komponente vom Bestand entfernen
        public static void Entnehmen(Komponente teil, int menge, Lagergrund grund, string? referenz = null, string? bemerkung = null, bool speichern = true)
        {
            teil.Entnehmen(menge);

            Protokollieren(teil, -menge, grund, referenz, bemerkung);

            if (speichern)
            {
                Speicheraktion();
            }
        }

        // Bestand korrigieren
        public static void Korrigieren(Komponente teil, int neuerBestand, string? bemerkung)
        {
            if (string.IsNullOrWhiteSpace(bemerkung))
            {
                throw new ArgumentException("Für eine Korrektur ist eine Bemerkung Pflicht.");
            }

            if (neuerBestand < 0)
            {
                throw new ArgumentException("Neuer Bestand darf nicht negativ sein.");
            }

            int diff = neuerBestand - teil.Bestand;

            if (diff == 0)
            {
                return;
            }

            if (diff > 0)
            {
                teil.Zubuchen(diff);
            }
            else
            {
                teil.Entnehmen(-diff);
            }

            Protokollieren(teil, diff, Lagergrund.Korrektur, null, bemerkung);
            Speicheraktion();
        }

        // Bestandänderung im Formular protokollieren (keine Bestandsänderung)
        public static void BestandImFormularProtokollieren(Komponente neu, int? alterBestand)
        {
            if (alterBestand == null)
            {
                if (neu.Bestand > 0)
                {
                    Protokollieren(neu, neu.Bestand, Lagergrund.Anfangsbestand);
                }
            }
            else
            {
                int diff = neu.Bestand - alterBestand.Value;
                if (diff != 0)
                {
                    Protokollieren(neu, diff, Lagergrund.Korrektur, null, "Bestand im Formular geändert");
                }
            }
        }

        // Lagerbewegung protokollieren
        public static void Protokollieren(Komponente teil, int menge, Lagergrund grund, string? referenz = null, string? bemerkung = null)
        {
            App.Lagerbewegungen.Add(new Lagerbewegung(DateTime.Now, teil.Id, teil.ToString() ?? $"{teil.Hersteller} {teil.Modell}", menge, grund, referenz, bemerkung));
        }
    }
}
