using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    /// <summary>
    /// Lädt und speichert die Komponenten-Collections der App als JSON-Dateien.
    /// Enthält keinen UI-Code; Hinweise für den Benutzer landen in <see cref="Meldungen"/>.
    /// </summary>
    public static partial class Datenspeicher
    {
        /// <summary>Hinweise, die die UI nach dem Öffnen des Fensters anzeigen kann.</summary>
        public static List<string> Meldungen { get; } = new();

        /// <summary>Wird ausgelöst, wenn das automatische Speichern nach dem Start fehlschlägt.</summary>
        public static event Action<string>? FehlerAufgetreten;

        /// <summary>Lädt alle Collections; fehlende Dateien werden mit dem aktuellen (ggf. leeren) Stand angelegt; die Demo-Abfrage macht App.axaml.cs.</summary>
        public static void AllesLaden()
        {
            NummernkreisLaden();
            LadenOderSpeichern<Case, GehaeuseDatensatz>(App.Cases, "gehaeuse.json", d => d.ZuModell(), GehaeuseDatensatz.AusModell);
            LadenOderSpeichern<CPU, CpuDatensatz>(App.CPUs, "cpus.json", d => d.ZuModell(), CpuDatensatz.AusModell);
            LadenOderSpeichern<Mainboard, MainboardDatensatz>(App.Mainboards, "mainboards.json", d => d.ZuModell(), MainboardDatensatz.AusModell);
            LadenOderSpeichern<Ram, RamDatensatz>(App.Rams, "rams.json", d => d.ZuModell(), RamDatensatz.AusModell);
            LadenOderSpeichern<SSD, SsdDatensatz>(App.SSDs, "ssds.json", d => d.ZuModell(), SsdDatensatz.AusModell);
            LadenOderSpeichern<Netzteil, NetzteilDatensatz>(App.Netzteile, "netzteile.json", d => d.ZuModell(), NetzteilDatensatz.AusModell);
            LadenOderSpeichern<Kunde, KundeDatensatz>(App.Kunden, "kunden.json", d => d.ZuModell(), KundeDatensatz.AusModell);
            PcsLaden();
            // Firma muss vor Rechnungen geladen werden (Altdaten-Fallback)
            FirmaLaden();
            RechnungenLaden();
            LagerbewegungenLaden();
            LieferantenLaden();
            BestellungenLaden();
            MahnungenLaden();
            AngeboteLaden();
            LagerwerteLaden();
        }

        /// <summary>Speichert jede Collection bei jeder Änderung sofort in ihre Datei.</summary>
        public static void AenderungenVerbinden()
        {
            VerbindeSpeichern(App.Cases, "gehaeuse.json", GehaeuseDatensatz.AusModell);
            VerbindeSpeichern(App.CPUs, "cpus.json", CpuDatensatz.AusModell);
            VerbindeSpeichern(App.Mainboards, "mainboards.json", MainboardDatensatz.AusModell);
            VerbindeSpeichern(App.Rams, "rams.json", RamDatensatz.AusModell);
            VerbindeSpeichern(App.SSDs, "ssds.json", SsdDatensatz.AusModell);
            VerbindeSpeichern(App.Netzteile, "netzteile.json", NetzteilDatensatz.AusModell);
            VerbindeSpeichern(App.Kunden, "kunden.json", KundeDatensatz.AusModell);
            VerbindeSpeichern(App.PCs, "pcs.json", PcDatensatz.AusModell);
            VerbindeSpeichern(App.Rechnungen, "rechnungen.json", RechnungDatensatz.AusModell);
            VerbindeSpeichern(App.Lagerbewegungen, "lagerbewegungen.json", LagerbewegungDatensatz.AusModell);
            VerbindeSpeichern(App.Lieferanten, "lieferanten.json", LieferantDatensatz.AusModell);
            VerbindeSpeichern(App.Bestellungen, "bestellungen.json", BestellungDatensatz.AusModell);
            VerbindeSpeichern(App.Mahnungen, "mahnungen.json", MahnungDatensatz.AusModell);
            VerbindeSpeichern(App.Angebote, "angebote.json", AngebotDatensatz.AusModell);
            VerbindeSpeichern(App.Lagerwerte, "lagerwerte.json", LagerwertstandDatensatz.AusModell);
            App.Rechnungen.CollectionChanged += (_, _) => NummernkreisSpeichern();
            App.Bestellungen.CollectionChanged += (_, _) => NummernkreisSpeichern();
            App.Angebote.CollectionChanged += (_, _) => NummernkreisSpeichern();
        }

        /// <summary>
        /// speichert alle Hardware-Dateien, nötig wenn Lagerbestand ohne Änderung der Sammlung geändert wird.
        /// </summary>
        public static void KomponentenSpeichern()
        {
            DateiSpeichern(App.Cases, "gehaeuse.json", GehaeuseDatensatz.AusModell);
            DateiSpeichern(App.CPUs, "cpus.json", CpuDatensatz.AusModell);
            DateiSpeichern(App.Mainboards, "mainboards.json", MainboardDatensatz.AusModell);
            DateiSpeichern(App.Rams, "rams.json", RamDatensatz.AusModell);
            DateiSpeichern(App.SSDs, "ssds.json", SsdDatensatz.AusModell);
            DateiSpeichern(App.Netzteile, "netzteile.json", NetzteilDatensatz.AusModell);
        }

        private static void LadenOderSpeichern<TModell, TDatensatz>(
            ObservableCollection<TModell> sammlung, string dateiname,
            Func<TDatensatz, TModell> zuModell, Func<TModell, TDatensatz> ausModell)
        {
            try
            {
                var datensaetze = JsonSpeicher.Laden<TDatensatz>(dateiname);
                if (datensaetze == null)
                {
                    JsonSpeicher.Speichern(dateiname, sammlung.Select(ausModell));
                    return;
                }

                Uebernehmen(sammlung, dateiname, datensaetze, zuModell);
            }
            catch (JsonException)
            {
                BeschaedigteDateiBehandeln(sammlung, dateiname, ausModell);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
            }
        }

        private static void Uebernehmen<TModell, TDatensatz>(
            ObservableCollection<TModell> sammlung, string dateiname,
            List<TDatensatz> datensaetze, Func<TDatensatz, TModell> zuModell)
        {
            var geladen = new List<TModell>();
            var uebersprungen = 0;

            foreach (var datensatz in datensaetze)
            {
                if (datensatz == null)
                {
                    uebersprungen++;
                    continue;
                }

                try
                {
                    geladen.Add(zuModell(datensatz));
                }
                catch (ArgumentException)
                {
                    uebersprungen++;
                }
            }

            sammlung.Clear();
            foreach (var eintrag in geladen)
            {
                sammlung.Add(eintrag);
            }

            if (uebersprungen > 0)
            {
                Meldungen.Add($"{uebersprungen} ungültige Einträge in {dateiname} übersprungen.");
            }
        }

        private static void BeschaedigteDateiBehandeln<TModell, TDatensatz>(
            ObservableCollection<TModell> sammlung, string dateiname, Func<TModell, TDatensatz> ausModell)
        {
            try
            {
                JsonSpeicher.DefekteDateiUmbenennen(dateiname);
                JsonSpeicher.Speichern(dateiname, sammlung.Select(ausModell));
                Meldungen.Add($"{dateiname} war beschädigt (jetzt .defekt); Beispieldaten werden verwendet.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Meldungen.Add($"{dateiname} ist beschädigt und konnte nicht ersetzt werden: {ex.Message}");
            }
        }

        private static void DateiSpeichern<TModell, TDatensatz>(
            ObservableCollection<TModell> sammlung, string dateiname, Func<TModell, TDatensatz> ausModell)
        {
            try
            {
                JsonSpeicher.Speichern(dateiname, sammlung.Select(ausModell));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                var meldung = $"{dateiname} konnte nicht gespeichert werden: {ex.Message}";
                Meldungen.Add(meldung);
                FehlerAufgetreten?.Invoke(meldung);
            }
        }
        /// <summary>Flag, um das automatische Speichern zu pausieren.</summary>
        private static bool _speichernPausiert;

        private static void VerbindeSpeichern<TModell, TDatensatz>(
            ObservableCollection<TModell> sammlung, string dateiname, Func<TModell, TDatensatz> ausModell)
        {
            sammlung.CollectionChanged += (_, _) => { if (!_speichernPausiert) DateiSpeichern(sammlung, dateiname, ausModell); };
        }
    }
}
