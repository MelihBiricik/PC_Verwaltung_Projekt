using System.Collections.Generic;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public static class Lagerpruefung
    {
        public static List<string> Fehlmengen(PC pc, int anzahl)
        {
            var fehlerListe = new List<string>();

            if (pc.Case.Bestand < anzahl)
                fehlerListe.Add($"Gehäuse {pc.Case.Hersteller} {pc.Case.Modell}: benötigt {anzahl}, vorhanden {pc.Case.Bestand}");
            if (pc.Cpu.Bestand < anzahl)
                fehlerListe.Add($"CPU {pc.Cpu.Hersteller} {pc.Cpu.Modell}: benötigt {anzahl}, vorhanden {pc.Cpu.Bestand}");
            if (pc.Mainboard.Bestand < anzahl)
                fehlerListe.Add($"Mainboard {pc.Mainboard.Hersteller} {pc.Mainboard.Modell}: benötigt {anzahl}, vorhanden {pc.Mainboard.Bestand}");
            if (pc.Ram.Bestand < anzahl)
                fehlerListe.Add($"RAM {pc.Ram.Hersteller} {pc.Ram.Modell}: benötigt {anzahl}, vorhanden {pc.Ram.Bestand}");
            if (pc.Ssd.Bestand < anzahl)
                fehlerListe.Add($"SSD {pc.Ssd.Hersteller} {pc.Ssd.Modell}: benötigt {anzahl}, vorhanden {pc.Ssd.Bestand}");
            if (pc.Netzteil.Bestand < anzahl)
                fehlerListe.Add($"Netzteil {pc.Netzteil.Hersteller} {pc.Netzteil.Modell}: benötigt {anzahl}, vorhanden {pc.Netzteil.Bestand}");

            return fehlerListe;
        }

        public static List<string> Fehlmengen(IEnumerable<Artikelposition> positionen)
        {
            var summen = new Dictionary<System.Guid, int>();
            var komponenten = new Dictionary<System.Guid, Komponente>();

            foreach (var position in positionen)
            {
                if (!summen.ContainsKey(position.Komponente.Id))
                {
                    summen[position.Komponente.Id] = 0;
                    komponenten[position.Komponente.Id] = position.Komponente;
                }
                summen[position.Komponente.Id] += position.Menge;
            }

            var fehlerListe = new List<string>();

            foreach (var kvp in summen)
            {
                var summe = kvp.Value;
                var komponente = komponenten[kvp.Key];
                if (komponente.Bestand < summe)
                {
                    fehlerListe.Add($"{komponente.Hersteller} {komponente.Modell}: benötigt {summe}, vorhanden {komponente.Bestand}");
                }
            }

            return fehlerListe;
        }

        public static IEnumerable<Komponente> Teile(PC pc)
        {
            yield return pc.Case;
            yield return pc.Cpu;
            yield return pc.Mainboard;
            yield return pc.Ram;
            yield return pc.Ssd;
            yield return pc.Netzteil;
        }
    }
}
