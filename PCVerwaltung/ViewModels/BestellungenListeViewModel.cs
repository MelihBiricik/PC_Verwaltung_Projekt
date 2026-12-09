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
            LoeschenCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(LoeschenTooltip));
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

        [RelayCommand(CanExecute = nameof(KannLoeschen))]
        private async Task Loeschen()
        {
            if (AusgewaehlteBestellung is null) return;
            var bestellung = AusgewaehlteBestellung;
            if (!await BestaetigenAsync("Bestellung löschen", $"Bestellung {bestellung.Nummer} wirklich löschen? Der Bestand wird nicht verändert.")) return;

            try
            {
                Belegloeschung.BestellungLoeschen(bestellung);
            }
            catch (InvalidOperationException ex)
            {
                await MeldungZeigenAsync("Bestellung löschen", ex.Message);
                return;
            }

            AusgewaehlteBestellung = null;
            ListeAktualisieren();
        }

        public bool KannLoeschen => AusgewaehlteBestellung != null && Belegloeschung.KannBestellungGeloeschtWerden(AusgewaehlteBestellung);

        public string LoeschenTooltip => AusgewaehlteBestellung == null ? "Erst eine Bestellung auswählen" : KannLoeschen ? "Bestellung löschen" : "Gelieferte Bestellungen können nicht gelöscht werden";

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
            LoeschenCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(LoeschenTooltip));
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
            await CsvExport.ExportierenAsync(Bestellungen, CsvExport.BestellungenSpalten, "Bestellungen.csv", CsvZielAnfordern, MeldungAnzeigen);
        }

        /// <summary>
        /// Legt den ausgewählten Status auf 'Alle' fest und setzt die ausgewählte Bestellung.
        /// </summary>
        /// <param name="bestellung">Die auszuwählende Bestellung.</param>
        public void Auswaehlen(Bestellung bestellung)
        {
            AusgewaehlterStatus = "Alle";
            AusgewaehlteBestellung = Bestellungen.FirstOrDefault(b => b == bestellung);
        }

        #endregion
    }
}
