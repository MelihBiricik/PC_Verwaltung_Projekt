using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public static partial class Datenspeicher
    {
        /// <summary>
        /// Lädt PCs aus der Datei 'pcs.json'.
        /// </summary>
        private static void PcsLaden()
        {
            const string dateiname = "pcs.json";
            try
            {
                var datensaetze = JsonSpeicher.Laden<PcDatensatz>(dateiname);
                if (datensaetze == null)
                {
                    BeispielPcsNeuAufbauen();
                    JsonSpeicher.Speichern(dateiname, App.PCs.Select(PcDatensatz.AusModell));
                    return;
                }
                Uebernehmen(App.PCs, dateiname, datensaetze, PcAusDatensatz);
            }
            catch (JsonException)
            {
                BeispielPcsNeuAufbauen();
                BeschaedigteDateiBehandeln(App.PCs, dateiname, PcDatensatz.AusModell);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Meldungen.Add($"{dateiname} konnte nicht gelesen werden: {ex.Message}");
            }
        }

        /// <summary>
        /// Erstellt ein PC-Modell aus einem Datensatz.
        /// </summary>
        internal static PC PcAusDatensatz(PcDatensatz d)
        {
            return new PC(
                FindenOderFehler(App.Cases, t => t.Id == d.CaseId),
                FindenOderFehler(App.CPUs, t => t.Id == d.CpuId),
                FindenOderFehler(App.Mainboards, t => t.Id == d.MainboardId),
                FindenOderFehler(App.Rams, t => t.Id == d.RamId),
                FindenOderFehler(App.SSDs, t => t.Id == d.SsdId),
                FindenOderFehler(App.Netzteile, t => t.Id == d.NetzteilId),
                d.Montagepauschale,
                string.IsNullOrWhiteSpace(d.Name) ? "PC " + FindenOderFehler(App.CPUs, t => t.Id == d.CpuId).Modell : d.Name,
                IdHilfe.IdOderNeu(d.Id)
            );
        }

        /// <summary>
        /// Sucht ein Teil anhand einer Bedingung und wirft eine ArgumentException, falls es nicht gefunden wird.
        /// </summary>
        private static T FindenOderFehler<T>(IEnumerable<T> teile, Func<T, bool> bedingung)
        {
            var teil = teile.FirstOrDefault(bedingung);
            if (teil == null)
            {
                throw new ArgumentException("Teil nicht gefunden.");
            }
            return teil;
        }

        /// <summary>
        /// Baut Beispiel-PCs neu auf, falls Daten beschädigt oder nicht vorhanden sind.
        /// </summary>
        private static void BeispielPcsNeuAufbauen()
        {
            var vorlagen = App.PCs.ToList();
            App.PCs.Clear();
            foreach (var v in vorlagen)
            {
                try
                {
                    App.PCs.Add(new PC(
                        FindenOderFehler(App.Cases, t => t.Hersteller == v.Case.Hersteller && t.Modell == v.Case.Modell),
                        FindenOderFehler(App.CPUs, t => t.Hersteller == v.Cpu.Hersteller && t.Modell == v.Cpu.Modell),
                        FindenOderFehler(App.Mainboards, t => t.Hersteller == v.Mainboard.Hersteller && t.Modell == v.Mainboard.Modell),
                        FindenOderFehler(App.Rams, t => t.Hersteller == v.Ram.Hersteller && t.Modell == v.Ram.Modell),
                        FindenOderFehler(App.SSDs, t => t.Hersteller == v.Ssd.Hersteller && t.Modell == v.Ssd.Modell),
                        FindenOderFehler(App.Netzteile, t => t.Hersteller == v.Netzteil.Hersteller && t.Modell == v.Netzteil.Modell),
                        v.Montagepauschale,
                        v.Name
                    ));
                }
                catch (ArgumentException)
                {
                    // Beispiel-PC wird bei fehlenden Teilen übersprungen
                }
            }
        }
    }
}
