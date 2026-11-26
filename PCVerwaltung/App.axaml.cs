using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class App : Application
    {
        public static ObservableCollection<Ram> Rams { get; } = new()
        {
            new Ram("Corsair",   "Vengeance LPX", 49.90m, 16, RamTyp.DDR4, 3200),
            new Ram("G.Skill",   "Ripjaws V",      89.90m, 32, RamTyp.DDR4, 3600),
            new Ram("Kingston",  "Fury Beast",     99.90m, 16, RamTyp.DDR5, 5600),
            new Ram("Crucial",   "Pro",            119.90m, 32, RamTyp.DDR5, 6000),
            new Ram("Corsair",   "Dominator",      249.90m, 64, RamTyp.DDR5, 6400),
        };

        public static ObservableCollection<Case> Cases { get; } = new()
        {
            new Case("Fractal Design", "Meshify 2", 119.90m, Formfaktor.ATX),
            new Case("Cooler Master",  "NR400", 89.90m, Formfaktor.MicroATX),
            new Case("NZXT",           "H1", 179.90m, Formfaktor.MiniITX),
            new Case("be quiet!",      "Pure Base 500DX", 129.90m, Formfaktor.ATX),
            new Case("Lian Li",        "O11 Dynamic", 119.90m, Formfaktor.ATX),
        };

        public static ObservableCollection<CPU> CPUs { get; } = new()
        {
            new CPU("AMD", "Ryzen 7 7800X3D", 479.90m, 4.2, SockelTyp.AM5),
            new CPU("Intel", "Core i5-13600K", 359.90m, 3.5, SockelTyp.LGA1700),
            new CPU("AMD", "Ryzen 5 5600", 169.90m, 3.5, SockelTyp.AM4),
            new CPU("Intel", "Core i7-12700F", 299.90m, 2.1, SockelTyp.LGA1700),
            new CPU("AMD", "Ryzen 7 5700G", 229.90m, 3.8, SockelTyp.AM4),
        };

        public static ObservableCollection<Mainboard> Mainboards { get; } = new()
        {
            new Mainboard("ASUS",     "TUF GAMING B650-PLUS", 149.90m, Formfaktor.ATX,      SockelTyp.AM5, RamTyp.DDR5),
            new Mainboard("MSI",      "PRO B760M-A",          119.90m, Formfaktor.MicroATX, SockelTyp.LGA1700, RamTyp.DDR5),
            new Mainboard("Gigabyte", "B550I AORUS PRO AX",   99.90m, Formfaktor.MiniITX,  SockelTyp.AM4, RamTyp.DDR4),
            new Mainboard("ASRock",   "B650M Pro RS",         129.90m, Formfaktor.MicroATX, SockelTyp.AM5, RamTyp.DDR5),
            new Mainboard("ASUS",     "ROG Strix Z690-A",     249.90m, Formfaktor.ATX,      SockelTyp.LGA1700, RamTyp.DDR5),
        };

        public static ObservableCollection<PC> PCs { get; } = new()
        {
            new PC(Cases[0], CPUs[0], Mainboards[0]),
            new PC(Cases[1], CPUs[1], Mainboards[1]),
            new PC(Cases[2], CPUs[2], Mainboards[2]),
            new PC(Cases[3], CPUs[3], Mainboards[4]),
            new PC(Cases[4], CPUs[0], Mainboards[3]),
        };

        /// <summary>DataContext für die Views (Bindings brauchen Instanz-Properties).</summary>
        public static AppData Data { get; } = new();

        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainView();

            base.OnFrameworkInitializationCompleted();
        }
    }

    public class AppData
    {
        public ObservableCollection<Case> Cases => App.Cases;
        public ObservableCollection<Ram> Rams => App.Rams;
        public ObservableCollection<CPU> CPUs => App.CPUs;
        public ObservableCollection<Mainboard> Mainboards => App.Mainboards;
        public ObservableCollection<PC> PCs => App.PCs;
    }
}
