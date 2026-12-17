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
        public static ObservableCollection<Ram> Rams { get; } = new();

        public static ObservableCollection<SSD> SSDs { get; } = new();

        public static ObservableCollection<Netzteil> Netzteile { get; } = new();

        public static ObservableCollection<Case> Cases { get; } = new();

        public static ObservableCollection<CPU> CPUs { get; } = new();

        public static ObservableCollection<Mainboard> Mainboards { get; } = new();

        public static ObservableCollection<Kunde> Kunden { get; } = new();

        public static ObservableCollection<Lieferant> Lieferanten { get; } = new();

        public static ObservableCollection<Bestellung> Bestellungen { get; } = new();

        public static ObservableCollection<Mahnung> Mahnungen { get; } = new();

        public static ObservableCollection<Angebot> Angebote { get; } = new();

        public static ObservableCollection<Lagerwertstand> Lagerwerte { get; } = new();

        public static ObservableCollection<PC> PCs { get; } = new();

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

        private static Einstellungen _einstellungen = Einstellungen.Standard;

        /// <summary>Gibt die aktuellen Einstellungen zurück.</summary>
        public static Einstellungen Einstellungen
        {
            get => _einstellungen;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Einstellungen sind Pflicht.");
                }
                _einstellungen = value;
                Datenspeicher.EinstellungenSpeichern(value);
                Themenwechsel.Anwenden(value.Darstellung);
            }
        }

        internal static void EinstellungenOhneSpeichern(Einstellungen einstellungen) => _einstellungen = einstellungen;

        private static void FehlerAnzeigen(string meldung)
        {
            Dispatcher.UIThread.Post(async () =>
            {
                if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } fenster })
                    await Dialogs.ShowMessage(fenster, "Speicherfehler", meldung);
            });
        }

        /// <summary>Schreibt den Demo-Ordner; ein Schreibfehler wird gemeldet statt die App zu beenden.</summary>
        private static void DemoOrdnerBereitstellen()
        {
            try
            {
                Demodaten.DemoOrdnerSchreiben();
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
            {
                Datenspeicher.Meldungen.Add($"Demo-Daten konnten nicht bereitgestellt werden: {ex.Message}");
            }
        }

        private static async Task MeldungenAnzeigen(MainView fenster)
        {
            if (Datenspeicher.Meldungen.Count == 0)
                return;

            await Dialogs.ShowMessage(fenster, "Hinweis", string.Join("\n", Datenspeicher.Meldungen));
            Datenspeicher.Meldungen.Clear();
        }

        public override void Initialize()
        {
            // Fehler sollen nur vom ViewModel (INotifyDataErrorInfo) kommen, nicht schon beim Öffnen leerer Formulare
            AvaloniaXamlLoader.Load(this);
            var validatoren = Avalonia.Data.Core.Plugins.BindingPlugins.DataValidators;
            for (int i = validatoren.Count - 1; i >= 0; i--)
            {
                if (validatoren[i] is Avalonia.Data.Core.Plugins.DataAnnotationsValidationPlugin)
                {
                    validatoren.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Führt ein automatisches Backup durch.
        /// </summary>
        private static void AutomatischesBackup()
        {
            try
            {
                Datensicherung.AutomatischesBackupErstellen();
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or System.IO.InvalidDataException)
            {
                Datenspeicher.Meldungen.Add($"Automatisches Backup fehlgeschlagen: {ex.Message}");
            }
        }

        public override void OnFrameworkInitializationCompleted()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                AutomatischesBackup();
                Datenspeicher.AllesLaden();
                EinstellungenOhneSpeichern(Datenspeicher.EinstellungenLaden());
                Themenwechsel.Anwenden(Einstellungen.Darstellung);
                DemoOrdnerBereitstellen();
                bool ersterStartFrage = Demodaten.ErstenStartFragen(Einstellungen);
                Datenspeicher.AenderungenVerbinden();
                // Beim ersten Start erst nach der Demo-Frage, sonst wäre der Tageswert 0.
                if (!ersterStartFrage)
                    Lagerwertverlauf.HeutigenSchnappschussAnlegen();
                Datenspeicher.FehlerAufgetreten += FehlerAnzeigen;

                var fenster = new MainView();
                fenster.Opened += async (_, _) => await FensterGeoeffnet(fenster, ersterStartFrage);
                desktop.MainWindow = fenster;
            }

            base.OnFrameworkInitializationCompleted();
        }

        private static async Task FensterGeoeffnet(MainView fenster, bool ersterStartFrage)
        {
            if (ersterStartFrage)
                await ErstenStartBehandeln(fenster);
            await MahnlaufBehandeln(fenster);
            await MeldungenAnzeigen(fenster);
        }

        /// <summary>
        /// Verarbeitet den Mahnlauf basierend auf den Einstellungen.
        /// </summary>
        private static async Task MahnlaufBehandeln(MainView fenster)
        {
            var modus = Einstellungen.Mahnlauf;
            if (modus == Mahnlaufmodus.Aus)
                return;

            var faellige = Mahnwesen.FaelligeMahnungen(DateTime.Today);
            if (faellige.Count == 0)
                return;

            if (modus == Mahnlaufmodus.Fragen)
            {
                bool ja = await Dialogs.Bestaetigen(fenster, "Mahnlauf", $"{faellige.Count} Mahnungen sind fällig. Jetzt erstellen?");
                if (!ja)
                    return;
            }

            var erstellt = new System.Collections.Generic.List<Mahnung>();
            try
            {
                Mahnwesen.MahnlaufFuerStart(modus, DateTime.Today, null, erstellt);
                Datenspeicher.Meldungen.Add($"{erstellt.Count} Mahnungen erstellt");
            }
            catch (Exception ex)
            {
                Datenspeicher.Meldungen.Add($"Mahnlauf fehlgeschlagen nach {erstellt.Count} erstellten Mahnungen: {ex.Message}");
            }
        }

        /// <summary>Fragt, ob mit Demo-Daten gestartet werden soll; Schließen des Dialogs zählt als Nein. Danach gilt die Frage als beantwortet.</summary>
        internal static async Task ErstenStartBehandeln(MainView fenster)
        {
            bool demo = await Dialogs.Bestaetigen(fenster, "Erster Start", "Mit Demo-Daten starten?\nBei Nein startet die App mit leeren Listen.");
            if (demo)
            {
                Datenverwaltung.DemoDatenLaden();
            }
            Einstellungen = Einstellungen.MitErsterStartBeantwortet();
            Lagerwertverlauf.HeutigenSchnappschussAnlegen();
        }
    }
}
