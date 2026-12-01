using System;

namespace PCVerwaltung.Classes
{
    public class PC
    {
        // Eigenschaften
        public Guid Id { get; }
        public string Name { get; }
        public Case Case { get; }
        public CPU Cpu { get; }
        public Mainboard Mainboard { get; }
        public Ram Ram { get; }
        public SSD Ssd { get; }
        public Netzteil Netzteil { get; }
        public decimal Montagepauschale { get; }

        // Konstruktor
        public PC(Case @case, CPU cpu, Mainboard mainboard, Ram ram, SSD ssd, Netzteil netzteil, decimal montagepauschale = 0, string name = "PC", Guid? id = null)
        {
            Id = id ?? Guid.NewGuid();
            NamePruefen(name);
            Name = name.Trim();

            Case = @case ?? throw new ArgumentNullException(nameof(@case));
            Cpu = cpu ?? throw new ArgumentNullException(nameof(cpu));
            Mainboard = mainboard ?? throw new ArgumentNullException(nameof(mainboard));
            Ram = ram ?? throw new ArgumentNullException(nameof(ram));
            Ssd = ssd ?? throw new ArgumentNullException(nameof(ssd));
            Netzteil = netzteil ?? throw new ArgumentNullException(nameof(netzteil));

            SockelPruefen(cpu, mainboard);
            RamTypPruefen(ram, mainboard);
            RamModuleAnzahlPruefen(ram, mainboard);
            FormfaktorPruefen(@case, mainboard);
            MontagepauschalePruefen(montagepauschale);
            Montagepauschale = montagepauschale;
        }

        // Private Hilfsmethoden zur Validierung
        private static void SockelPruefen(CPU cpu, Mainboard mainboard)
        {
            if (cpu.Sockel != mainboard.Sockel)
            {
                throw new ArgumentException($"Sockel nicht kompatibel: CPU {cpu.Sockel} <-> Board {mainboard.Sockel}");
            }
        }

        private static void RamTypPruefen(Ram ram, Mainboard mainboard)
        {
            if (ram.Typ != mainboard.RamTyp)
            {
                throw new ArgumentException($"RAM-Typ nicht kompatibel: RAM {ram.Typ} <-> Board {mainboard.RamTyp}");
            }
        }

        private static void RamModuleAnzahlPruefen(Ram ram, Mainboard mainboard)
        {
            if (ram.AnzahlModule > mainboard.RamSteckplaetze)
            {
                throw new ArgumentException($"Zu viele RAM-Module: {ram.AnzahlModule} Module <-> Board hat {mainboard.RamSteckplaetze} Steckplätze");
            }
        }

        private static void FormfaktorPruefen(Case @case, Mainboard mainboard)
        {
            var caseForm = @case.Formfaktor;
            var boardForm = mainboard.Formfaktor;

            if (caseForm == Formfaktor.ATX)
            {
                // ATX akzeptiert alles
            }
            else if (caseForm == Formfaktor.MicroATX)
            {
                if (boardForm != Formfaktor.MicroATX && boardForm != Formfaktor.MiniITX)
                {
                    throw new ArgumentException($"Formfaktor nicht kompatibel: Gehäuse {caseForm} <-> Board {boardForm}");
                }
            }
            else if (caseForm == Formfaktor.MiniITX)
            {
                if (boardForm != Formfaktor.MiniITX)
                {
                    throw new ArgumentException($"Formfaktor nicht kompatibel: Gehäuse {caseForm} <-> Board {boardForm}");
                }
            }
        }

        private static void MontagepauschalePruefen(decimal montagepauschale)
        {
            if (montagepauschale < 0)
            {
                throw new ArgumentException("Montagepauschale darf nicht negativ sein.");
            }
        }

        private static void NamePruefen(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Der Name darf nicht leer sein.");
            }
        }

        // Berechnete Eigenschaften
        public decimal Teilepreis => Case.VerkaufsPreis + Cpu.VerkaufsPreis + Mainboard.VerkaufsPreis + Ram.VerkaufsPreis + Ssd.VerkaufsPreis + Netzteil.VerkaufsPreis;
        public decimal Gesamtpreis => Teilepreis + Montagepauschale;

        // ToString Methode
        public override string ToString() => $"{Name} | {Cpu.Modell} | {Mainboard.Hersteller} {Mainboard.Modell} ({Mainboard.Formfaktor}) | {Case.Hersteller} {Case.Modell} – {Gesamtpreis:0.00} €";
    }
}
