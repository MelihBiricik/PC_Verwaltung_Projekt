using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    /// <summary>
    /// Baut PCs neu auf, wenn eine verbaute Komponente geändert wurde.
    /// </summary>
    public static class PcAktualisierung
    {
        /// <summary>
        /// Ersetzt die Komponente in allen betroffenen PCs. Es werden erst alle PCs neu gebaut;
        /// schlägt ein Aufbau fehl (ArgumentException), bleibt App.PCs unverändert.
        /// </summary>
        public static void KomponenteErsetzen(Komponente alt, Komponente neu)
        {
            var betroffene = App.PCs.Where(pc => EnthaeltKomponente(pc, alt)).ToList();
            var neuePcs = new List<(PC Alt, PC Neu)>();

            foreach (var pc in betroffene)
            {
                neuePcs.Add((pc, PcNeuBauen(pc, alt, neu)));
            }

            foreach (var (altPc, neuPc) in neuePcs)
            {
                Listenhelfer.Ersetzen(App.PCs, altPc, neuPc);
            }
        }

        private static bool EnthaeltKomponente(PC pc, Komponente komponente)
        {
            return pc.Case.Id == komponente.Id || pc.Cpu.Id == komponente.Id ||
                   pc.Mainboard.Id == komponente.Id || pc.Ram.Id == komponente.Id ||
                   pc.Ssd.Id == komponente.Id || pc.Netzteil.Id == komponente.Id;
        }

        private static PC PcNeuBauen(PC pc, Komponente alt, Komponente neu)
        {
            return new PC(
                Ersatz(pc.Case, alt, neu),
                Ersatz(pc.Cpu, alt, neu),
                Ersatz(pc.Mainboard, alt, neu),
                Ersatz(pc.Ram, alt, neu),
                Ersatz(pc.Ssd, alt, neu),
                Ersatz(pc.Netzteil, alt, neu),
                pc.Montagepauschale,
                pc.Name,
                pc.Id);
        }

        private static T Ersatz<T>(T aktuell, Komponente alt, Komponente neu) where T : Komponente
        {
            if (aktuell.Id != alt.Id)
            {
                return aktuell;
            }

            return neu as T ?? throw new ArgumentException("Die neue Komponente hat nicht den passenden Typ.");
        }
    }
}
