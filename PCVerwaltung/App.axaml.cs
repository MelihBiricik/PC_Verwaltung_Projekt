using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung
{
    public partial class App : Application
    {
        public static ObservableCollection<Ram> Rams { get; } = new()
        {
            new Ram("Corsair",   "Vengeance LPX", 39.92m, 49.90m, 16, RamTyp.DDR4, 3200, 2, bestand: 10),
            new Ram("G.Skill",   "Ripjaws V",      71.92m, 89.90m, 32, RamTyp.DDR4, 3600, 2, bestand: 10),
            new Ram("Kingston",  "Fury Beast",     79.92m, 99.90m, 16, RamTyp.DDR5, 5600, 2, bestand: 10),
            new Ram("Crucial",   "Pro",            95.92m, 119.90m, 32, RamTyp.DDR5, 6000, 2, bestand: 10),
            new Ram("Corsair",   "Dominator",      199.92m, 249.90m, 64, RamTyp.DDR5, 6400, 2, bestand: 10),
        };

        public static ObservableCollection<SSD> SSDs { get; } = new()
        {
            new SSD("Samsung", "980 Pro", 95.92m, 119.90m, 1000, SsdSchnittstelle.NVMe, bestand: 10),
            new SSD("Western Digital", "Black SN850X", 119.92m, 149.90m, 1000, SsdSchnittstelle.NVMe, bestand: 10),
            new SSD("Crucial", "P3 Plus", 55.92m, 69.90m, 500, SsdSchnittstelle.SATA, bestand: 10),
            new SSD("Kingston", "KC3000", 159.92m, 199.90m, 2000, SsdSchnittstelle.NVMe, bestand: 10),
            new SSD("ADATA", "XPG S11 Pro", 71.92m, 89.90m, 1000, SsdSchnittstelle.NVMe, bestand: 10),
        };

        public static ObservableCollection<Netzteil> Netzteile { get; } = new()
        {
            new Netzteil("be quiet!", "Pure Power 12 M", 79.92m, 99.90m, 750, Effizienz.Gold, bestand: 10),
            new Netzteil("Corsair", "RM750e", 95.92m, 119.90m, 750, Effizienz.Gold, bestand: 10),
            new Netzteil("Seasonic", "Focus GX-750", 103.92m, 129.90m, 750, Effizienz.Gold, bestand: 10),
            new Netzteil("MSI", "Mag A750BN", 63.92m, 79.90m, 750, Effizienz.Bronze, bestand: 10),
            new Netzteil("Cooler Master", "V750 Gold", 87.92m, 109.90m, 750, Effizienz.Gold, bestand: 10),
        };

        public static ObservableCollection<Case> Cases { get; } = new()
        {
            new Case("Fractal Design", "Meshify 2", 95.92m, 119.90m, Formfaktor.ATX, bestand: 10),
            new Case("Cooler Master",  "NR400", 71.92m, 89.90m, Formfaktor.MicroATX, bestand: 10),
            new Case("NZXT",           "H1", 143.92m, 179.90m, Formfaktor.MiniITX, bestand: 10),
            new Case("be quiet!",      "Pure Base 500DX", 103.92m, 129.90m, Formfaktor.ATX, bestand: 10),
            new Case("Lian Li",        "O11 Dynamic", 95.92m, 119.90m, Formfaktor.ATX, bestand: 10),
        };

        public static ObservableCollection<CPU> CPUs { get; } = new()
        {
            new CPU("AMD", "Ryzen 7 7800X3D", 383.92m, 479.90m, 4.2, SockelTyp.AM5, bestand: 10),
            new CPU("Intel", "Core i5-13600K", 287.92m, 359.90m, 3.5, SockelTyp.LGA1700, bestand: 10),
            new CPU("AMD", "Ryzen 5 5600", 135.92m, 169.90m, 3.5, SockelTyp.AM4, bestand: 10),
            new CPU("Intel", "Core i7-12700F", 239.92m, 299.90m, 2.1, SockelTyp.LGA1700, bestand: 10),
            new CPU("AMD", "Ryzen 7 5700G", 183.92m, 229.90m, 3.8, SockelTyp.AM4, bestand: 10),
        };

        public static ObservableCollection<Mainboard> Mainboards { get; } = new()
        {
            new Mainboard("ASUS",     "TUF GAMING B650-PLUS", 119.92m, 149.90m, Formfaktor.ATX,      SockelTyp.AM5, RamTyp.DDR5, 4, bestand: 10),
            new Mainboard("MSI",      "PRO B760M-A",          95.92m, 119.90m, Formfaktor.MicroATX, SockelTyp.LGA1700, RamTyp.DDR5, 4, bestand: 10),
            new Mainboard("Gigabyte", "B550I AORUS PRO AX",   79.92m, 99.90m, Formfaktor.MiniITX,  SockelTyp.AM4, RamTyp.DDR4, 2, bestand: 10),
            new Mainboard("ASRock",   "B650M Pro RS",         103.92m, 129.90m, Formfaktor.MicroATX, SockelTyp.AM5, RamTyp.DDR5, 4, bestand: 10),
            new Mainboard("ASUS",     "ROG Strix Z690-A",     199.92m, 249.90m, Formfaktor.ATX,      SockelTyp.LGA1700, RamTyp.DDR5, 4, bestand: 10),
        };

        public static ObservableCollection<Kunde> Kunden { get; } = new()
        {
            new Kunde("Müller", "10115", "Berlin", "Anna", "Hauptstraße 1", "anna.mueller@example.de", "030 123456"),
            new Kunde("Schmidt", "80331", "München", "Jonas", "Marienplatz 5", "jonas.schmidt@example.de", "089 654321"),
            new Kunde("Weber", "20095", "Hamburg", "Lea", "Mönckebergstraße 12", "lea.weber@example.de", "040 111222"),
            new Kunde("Fischer", "50667", "Köln", "Paul", "Domstraße 3", "paul.fischer@example.de", "0221 333444"),
        };

        public static ObservableCollection<Lieferant> Lieferanten { get; } = new();

        public static ObservableCollection<Bestellung> Bestellungen { get; } = new();

        public static ObservableCollection<PC> PCs { get; } = new()
        {
            new PC(Cases[0], CPUs[0], Mainboards[0], Rams[2], SSDs[0], Netzteile[0], 49.90m, name: "Büro-PC"),
            new PC(Cases[1], CPUs[1], Mainboards[1], Rams[3], SSDs[1], Netzteile[1], 0m, name: "Gaming-PC"),
            new PC(Cases[2], CPUs[2], Mainboards[2], Rams[0], SSDs[2], Netzteile[2], 0m, name: "Workstation"),
            new PC(Cases[3], CPUs[3], Mainboards[4], Rams[4], SSDs[3], Netzteile[3], 0m, name: "Home-Office-PC"),
            new PC(Cases[4], CPUs[0], Mainboards[3], Rams[2], SSDs[4], Netzteile[4], 0m, name: "Einsteiger-PC"),
        };

        public static ObservableCollection<Rechnung> Rechnungen { get; } = new();

        public static ObservableCollection<Lagerbewegung> Lagerbewegungen { get; } = new();

        private static Firma _firma = new("PC-Verwaltung GmbH", "Musterstraße 1", "10115", "Berlin", 14);

        /// <summary>Die eigenen Firmendaten (Rechnungskopf); Setzen speichert in firma.json.</summary>
        public static Firma Firma
        {
            get => _firma;
            set
            {
                _firma = value ?? throw new ArgumentException("Firma ist Pflicht.");
                Datenspeicher.FirmaSpeichern(_firma);
            }
        }

        /// <summary>Setzt die Firmendaten ohne zu speichern (beim Laden).</summary>
        internal static void FirmaOhneSpeichern(Firma firma) => _firma = firma;

        private static void FehlerAnzeigen(string meldung)
        {
            Dispatcher.UIThread.Post(async () =>
            {
                if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } fenster })
                    await Dialogs.ShowMessage(fenster, "Speicherfehler", meldung);
            });
        }

        private static async Task MeldungenAnzeigen(MainView fenster)
        {
            if (Datenspeicher.Meldungen.Count == 0)
                return;

            await Dialogs.ShowMessage(fenster, "Hinweis", string.Join("\n", Datenspeicher.Meldungen));
            Datenspeicher.Meldungen.Clear();
        }

        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void OnFrameworkInitializationCompleted()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                Datenspeicher.AllesLaden();
                Datenspeicher.AenderungenVerbinden();
                Datenspeicher.FehlerAufgetreten += FehlerAnzeigen;

                var fenster = new MainView();
                fenster.Opened += async (_, _) => await MeldungenAnzeigen(fenster);
                desktop.MainWindow = fenster;
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
