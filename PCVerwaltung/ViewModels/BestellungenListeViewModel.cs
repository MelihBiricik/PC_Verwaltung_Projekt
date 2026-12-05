using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.ViewModels
{
    public partial class BestellungenListeViewModel : ObservableObject
    {
        #region Events

        public event Func<string, string, Task>? MeldungAnzeigen;
        public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

        #endregion

        #region Hilfsmethoden

        private async Task MeldungZeigenAsync(string titel, string nachricht)
        {
            if (MeldungAnzeigen is not null) await MeldungAnzeigen(titel, nachricht);
        }

        private async Task<bool> BestaetigenAsync(string titel, string nachricht)
        {
            if (BestaetigungAnfordern is not null) return await BestaetigungAnfordern(titel, nachricht);
            return false;
        }

        #endregion

        #region Felder

        private readonly Action _bestellungenSpeichern;
        private readonly Action _komponentenSpeichern;
        private readonly NotifyCollectionChangedEventHandler _collectionChangedHandler;

        #endregion

        #region Konstruktor

        public BestellungenListeViewModel(Action? bestellungenSpeichern = null, Action? komponentenSpeichern = null)
        {
            _bestellungenSpeichern = bestellungenSpeichern ?? Datenspeicher.BestellungenSpeichern;
            _komponentenSpeichern = komponentenSpeichern ?? Datenspeicher.KomponentenSpeichern;
            _collectionChangedHandler = (s, e) => ListeAktualisieren();
            App.Bestellungen.CollectionChanged += _collectionChangedHandler;
            ListeAktualisieren();
        }

        #endregion

        #region Eigenschaften

        public string[] Statusfilter { get; } = { "Alle", "Bestellt", "Geliefert", "Storniert" };

        [ObservableProperty]
        private string _ausgewaehlterStatus = "Alle";

        partial void OnAusgewaehlterStatusChanged(string value)
        {
            ListeAktualisieren();
        }

        public ObservableCollection<Bestellung> Bestellungen { get; } = new();

        [ObservableProperty]
        private Bestellung? _ausgewaehlteBestellung;

        partial void OnAusgewaehlteBestellungChanged(Bestellung? value)
        {
            OnPropertyChanged(nameof(Positionen));
            OnPropertyChanged(nameof(IstOffen));
            OnPropertyChanged(nameof(BuchenTooltip));
            LieferungBuchenCommand.NotifyCanExecuteChanged();
            StornierenCommand.NotifyCanExecuteChanged();
        }

        public System.Collections.Generic.IReadOnlyList<Bestellposition>? Positionen => AusgewaehlteBestellung?.Positionen;

        public bool IstOffen => AusgewaehlteBestellung?.Status == Bestellstatus.Bestellt;

        public string BuchenTooltip
        {
            get
            {
                if (IstOffen) return "";
                if (AusgewaehlteBestellung is null) return "Bitte zuerst eine Bestellung auswählen.";
                return "Nur offene Bestellungen (Status Bestellt) können geliefert oder storniert werden.";
            }
        }

        #endregion

        #region Befehle

        [RelayCommand(CanExecute = nameof(IstOffen))]
        private async Task LieferungBuchen()
        {
            if (AusgewaehlteBestellung is null) return;
            var bestellung = AusgewaehlteBestellung;
            if (!await BestaetigenAsync("Lieferung buchen", $"Bestellung {AusgewaehlteBestellung.Nummer} als geliefert buchen? Der Bestand wird erhöht.")) return;

            try
            {
                AusgewaehlteBestellung.Liefern();
                _bestellungenSpeichern();
                _komponentenSpeichern();
            }
            catch (InvalidOperationException ex)
            {
                await MeldungZeigenAsync("Lieferung buchen", ex.Message);
                return;
            }

            BestellungErsetzen(bestellung);
            StatusAktualisieren();
            await MeldungZeigenAsync("Lieferung buchen", "Lieferung gebucht und Bestand erhöht.");
        }

        [RelayCommand(CanExecute = nameof(IstOffen))]
        private async Task Stornieren()
        {
            if (AusgewaehlteBestellung is null) return;
            var bestellung = AusgewaehlteBestellung;
            if (!await BestaetigenAsync("Bestellung stornieren", $"Bestellung {AusgewaehlteBestellung.Nummer} wirklich stornieren?")) return;

            try
            {
                AusgewaehlteBestellung.Stornieren();
                _bestellungenSpeichern();
            }
            catch (InvalidOperationException ex)
            {
                await MeldungZeigenAsync("Bestellung stornieren", ex.Message);
                return;
            }

            BestellungErsetzen(bestellung);
            StatusAktualisieren();
            await MeldungZeigenAsync("Bestellung stornieren", "Bestellung storniert.");
        }

        #endregion

        #region Methoden

        private void ListeAktualisieren()
        {
            var alteAuswahl = AusgewaehlteBestellung;
            Bestellungen.Clear();
            foreach (var bestellung in App.Bestellungen.OrderByDescending(b => b.Nummer))
            {
                if (AusgewaehlterStatus == "Alle" || bestellung.Status.ToString() == AusgewaehlterStatus)
                {
                    Bestellungen.Add(bestellung);
                }
            }
            if (alteAuswahl != null && Bestellungen.Contains(alteAuswahl))
            {
                AusgewaehlteBestellung = alteAuswahl;
            }
        }

        private static void BestellungErsetzen(Bestellung bestellung)
        {
            int index = App.Bestellungen.IndexOf(bestellung);
            if (index >= 0)
            {
                // Ersetzen löst CollectionChanged aus und aktualisiert Liste und Dashboard.
                App.Bestellungen[index] = bestellung;
            }
        }

        private void StatusAktualisieren()
        {
            ListeAktualisieren();
            OnPropertyChanged(nameof(Positionen));
            OnPropertyChanged(nameof(IstOffen));
            OnPropertyChanged(nameof(BuchenTooltip));
            LieferungBuchenCommand.NotifyCanExecuteChanged();
            StornierenCommand.NotifyCanExecuteChanged();
        }

        public void Trennen()
        {
            App.Bestellungen.CollectionChanged -= _collectionChangedHandler;
        }

        /// <summary>
        /// Event zum Abfragen des Zielpfades für den CSV-Export.
        /// </summary>
        public event Func<string, Task<string?>>? CsvZielAnfordern;

        /// <summary>
        /// Asynchroner Befehl zum Exportieren der Bestellungen.
        /// </summary>
        [RelayCommand]
        private async Task Exportieren()
        {
            // Prüfen, ob der Event-Handler gesetzt ist
            if (CsvZielAnfordern == null)
            {
                return;
            }

            // Ziel-Datei anfordern
            var ziel = await CsvZielAnfordern("Bestellungen.csv");

            // Prüfen, ob ein Ziel gewählt wurde
            if (ziel == null)
            {
                return;
            }

            try
            {
                // Export durchführen
                CsvExport.Schreiben(Bestellungen, CsvExport.BestellungenSpalten, ziel);

                // Anzahl der exportierten Einträge
                var anzahl = Bestellungen.Count;

                // Erfolgsmeldung anzeigen
                await MeldungZeigenAsync("Export", $"{anzahl} Einträge nach '{ziel}' exportiert.");
            }
            catch (System.IO.IOException ex)
            {
                await MeldungZeigenAsync("Export fehlgeschlagen", ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                await MeldungZeigenAsync("Export fehlgeschlagen", ex.Message);
            }
        }

        #endregion
    }
}
