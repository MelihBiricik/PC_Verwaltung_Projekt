using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class AngeboteListeViewModel : ObservableObject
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

        #region Konstruktor

        private ObservableCollection<Angebot> _angebote;
        private ObservableCollection<Rechnung> _rechnungen;
        private Func<int> _zahlungszielTage;
        private Action _angeboteSpeichern;
        private Action _komponentenSpeichern;
        private string[] _statusfilter = { "Alle", "Offen", "Angenommen", "Abgelehnt", "Abgelaufen" };

        public AngeboteListeViewModel(ObservableCollection<Angebot> angebote, ObservableCollection<Rechnung> rechnungen, Func<int> zahlungszielTage, Action angeboteSpeichern, Action komponentenSpeichern)
        {
            _angebote = angebote;
            _rechnungen = rechnungen;
            _zahlungszielTage = zahlungszielTage;
            _angeboteSpeichern = angeboteSpeichern;
            _komponentenSpeichern = komponentenSpeichern;

            _angebote.CollectionChanged += Angebote_CollectionChanged;
            UpdateAngeboteListe();
        }

        private void Angebote_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            UpdateAngeboteListe();
        }

        public void Trennen()
        {
            _angebote.CollectionChanged -= Angebote_CollectionChanged;
        }

        #endregion

        #region Eigenschaften

        public string[] Statusfilter => _statusfilter;

        [ObservableProperty]
        private string _ausgewaehlterStatus = "Alle";

        public ObservableCollection<Angebot> Angebote { get; } = new();

        [ObservableProperty]
        private Angebot? _ausgewaehltesAngebot;

        partial void OnAusgewaehlterStatusChanged(string value)
        {
            UpdateAngeboteListe();
        }

        partial void OnAusgewaehltesAngebotChanged(Angebot? value)
        {
            OnPropertyChanged(nameof(IstOffen));
            OnPropertyChanged(nameof(KannPdfSpeichern));
            OnPropertyChanged(nameof(AktionTooltip));
            AblehnenCommand.NotifyCanExecuteChanged();
            InRechnungUmwandelnCommand.NotifyCanExecuteChanged();
        }

        public bool IstOffen => AusgewaehltesAngebot?.Status == Angebotsstatus.Offen;

        public bool KannPdfSpeichern => AusgewaehltesAngebot != null;

        public string AktionTooltip
        {
            get
            {
                if (AusgewaehltesAngebot == null) return "Bitte zuerst ein Angebot auswählen.";
                if (IstOffen) return string.Empty;
                return "Nur offene Angebote können abgelehnt oder umgewandelt werden.";
            }
        }

        #endregion

        #region Befehle

        [RelayCommand]
        private async Task Loeschen()
        {
            if (AusgewaehltesAngebot is null) return;
            var angebot = AusgewaehltesAngebot;
            if (!await BestaetigenAsync("Angebot löschen", $"Angebot {angebot.Angebotsnummer} wirklich löschen? Der Bestand wird nicht verändert.")) return;

            Belegloeschung.AngebotLoeschen(angebot);
            AusgewaehltesAngebot = null;
        }

        [RelayCommand(CanExecute = nameof(IstOffen))]
        private async Task Ablehnen()
        {
            if (AusgewaehltesAngebot == null) return;

            var nummer = AusgewaehltesAngebot.Angebotsnummer;
            var bestaetigt = await BestaetigenAsync("Angebot ablehnen", $"Möchten Sie das Angebot {nummer} wirklich ablehnen?");

            if (!bestaetigt) return;

            try
            {
                AusgewaehltesAngebot.Ablehnen();
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
                return;
            }
            _angeboteSpeichern();

            var index = _angebote.IndexOf(AusgewaehltesAngebot);
            if (index >= 0)
            {
                _angebote[index] = AusgewaehltesAngebot;
            }

            OnPropertyChanged(nameof(IstOffen));
            OnPropertyChanged(nameof(KannPdfSpeichern));
            OnPropertyChanged(nameof(AktionTooltip));
            AblehnenCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(IstOffen))]
        private async Task InRechnungUmwandeln()
        {
            if (AusgewaehltesAngebot == null) return;

            var angebot = AusgewaehltesAngebot;

            var fehlmengen = Angebotsumwandlung.Fehlmengen(angebot);
            if (fehlmengen != null && fehlmengen.Any())
            {
                var fehlText = "Nicht genug Bestand:" + Environment.NewLine + string.Join(Environment.NewLine, fehlmengen);
                await MeldungZeigenAsync("Bestand reicht nicht", fehlText);
                return;
            }

            var alt = angebot.Bruttosumme;
            var neu = Angebotsumwandlung.NeuerBetrag(angebot);

            var nummer = angebot.Angebotsnummer;
            var nachricht = $"Angebot {nummer} in eine Rechnung umwandeln? Der Bestand wird gebucht.";
            if (alt != neu)
            {
                nachricht += Environment.NewLine + $"Die Preise haben sich geändert: {alt:0.00} € → {neu:0.00} €.";
            }

            var bestaetigt = await BestaetigenAsync("In Rechnung umwandeln", nachricht);
            if (!bestaetigt) return;

            try
            {
                var rechnung = Angebotsumwandlung.Umwandeln(angebot, _rechnungen, _zahlungszielTage(), _komponentenSpeichern);
                _angeboteSpeichern();

                var index = _angebote.IndexOf(angebot);
                if (index >= 0)
                {
                    _angebote[index] = angebot;
                }

                await MeldungZeigenAsync("Rechnung erstellt", $"Rechnung {rechnung.Rechnungsnummer} wurde erstellt.");
            }
            catch (ArgumentException ex)
            {
                await MeldungZeigenAsync("Fehler", ex.Message);
            }
        }

        #endregion

        /// <summary>
        /// Wählt ein Angebot aus.
        /// </summary>
        /// <param name="angebot">Das auszuwählende Angebot.</param>
        public void Auswaehlen(Angebot angebot)
        {
            AusgewaehlterStatus = "Alle";
            AusgewaehltesAngebot = Angebote.FirstOrDefault(a => a == angebot);
        }

        #region Listenaufbau

        private void UpdateAngeboteListe()
        {
            var currentSelection = AusgewaehltesAngebot;

            Angebote.Clear();

            var filtered = _angebote
                .Where(a => AusgewaehlterStatus == "Alle" || a.Status.ToString() == AusgewaehlterStatus)
                .OrderByDescending(a => a.Datum)
                .ThenByDescending(a => a.Angebotsnummer)
                .ToList();

            foreach (var item in filtered)
            {
                Angebote.Add(item);
            }

            if (currentSelection != null && Angebote.Contains(currentSelection))
            {
                AusgewaehltesAngebot = currentSelection;
            }
        }

        #endregion
    }
}
