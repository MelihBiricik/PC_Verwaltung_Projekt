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
        private static PC PcAusDatensatz(PcDatensatz d)
        {
            return new PC(
                TeilSuchen(App.Cases, d.CaseId),
                TeilSuchen(App.CPUs, d.CpuId),
                TeilSuchen(App.Mainboards, d.MainboardId),
                TeilSuchen(App.Rams, d.RamId),
                TeilSuchen(App.SSDs, d.SsdId),
                TeilSuchen(App.Netzteile, d.NetzteilId),
                d.Montagepauschale,
                d.Id == Guid.Empty ? Guid.NewGuid() : d.Id
            );
        }

        /// <summary>
        /// Sucht ein Teil anhand seiner ID.
        /// </summary>
        private static T TeilSuchen<T>(IEnumerable<T> teile, Guid id) where T : Komponente
        {
            var teil = teile.FirstOrDefault(t => t.Id == id);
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
                        TeilPerName(App.Cases, v.Case),
                        TeilPerName(App.CPUs, v.Cpu),
                        TeilPerName(App.Mainboards, v.Mainboard),
                        TeilPerName(App.Rams, v.Ram),
                        TeilPerName(App.SSDs, v.Ssd),
                        TeilPerName(App.Netzteile, v.Netzteil),
                        v.Montagepauschale
                    ));
                }
                catch (ArgumentException)
                {
                    // Beispiel-PC wird bei fehlenden Teilen übersprungen
                }
            }
        }

        /// <summary>
        /// Sucht ein Teil anhand von Hersteller und Modell.
        /// </summary>
        private static T TeilPerName<T>(IEnumerable<T> teile, T vorlage) where T : Komponente
        {
            var teil = teile.FirstOrDefault(t => t.Hersteller == vorlage.Hersteller && t.Modell == vorlage.Modell);
            if (teil == null)
            {
                throw new ArgumentException("Teil nicht gefunden.");
            }
            return teil;
        }
    }
}
