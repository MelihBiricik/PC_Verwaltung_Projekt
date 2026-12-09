using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace PCVerwaltung.ViewModels
{

    /// <summary>
    /// Definiert die verfügbaren Ansichten in der PC-Verwaltung.
    /// </summary>
    public enum Ansicht
    {
        Start,
        AlleListen,
        Gehaeuse,
        Cpu,
        Mainboard,
        Ram,
        Ssd,
        Netzteil,
        PcZusammenstellen,
        Rechnung,
        Firmendaten,
        Einstellungen,
        Umsatz,
        KundeEinpflegen,
        KundenListe,
        IpAdressen,
        OffeneRechnungen,
        Lager,
        LieferantenListe,
        LieferantEinpflegen,
        Bestellung,
        BestellungenListe,
        AngebotErstellen,
        Angebote,
        Auswertungen
    }

    /// <summary>
    /// ViewModel für die Hauptansicht.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly Func<Ansicht, object> _ansichtErstellen;

        /// <summary>
        /// Initialisiert eine neue Instanz der MainViewModel-Klasse.
        /// </summary>
        /// <param name="ansichtErstellen">Eine Funktion, die zu einer Ansicht das passende Steuerelement erstellt.</param>
        public MainViewModel(Func<Ansicht, object> ansichtErstellen)
        {
            _ansichtErstellen = ansichtErstellen;
            AktuelleAnsicht = _ansichtErstellen(Ansicht.Start);
        }

        /// <summary>
        /// Ruft die aktuelle Ansicht ab oder legt diese fest.
        /// </summary>
        [ObservableProperty]
        private object? _aktuelleAnsicht;

        /// <summary>
        /// Ruft die aktive Ansicht ab oder legt diese fest.
        /// </summary>
        [ObservableProperty]
        private Ansicht _aktiveAnsicht = Ansicht.Start;

        /// <summary>
        /// Ruft ab, ob die Navigation offen ist, oder legt dies fest.
        /// </summary>
        [ObservableProperty]
        private bool _istNavigationOffen = true;

        /// <summary>
        /// Öffnet die angegebene Ansicht.
        /// </summary>
        /// <param name="ansicht">Die zu öffnende Ansicht.</param>
        [RelayCommand]
        private void Oeffnen(Ansicht ansicht)
        {
            AktiveAnsicht = ansicht;
            AktuelleAnsicht = _ansichtErstellen(ansicht);
        }

        /// <summary>
        /// Öffnet ein Formular.
        /// </summary>
        /// <param name="ansicht">Das zu öffnende Formular.</param>
        public void FormularOeffnen(object ansicht) => AktuelleAnsicht = ansicht;

        /// <summary>
        /// Öffnet die Liste aller Einträge.
        /// </summary>
        public void AlleListenOeffnen() => Oeffnen(Ansicht.AlleListen);

        /// <summary>
        /// Öffnet die Kundenliste.
        /// </summary>
        public void KundenListeOeffnen() => Oeffnen(Ansicht.KundenListe);

        /// <summary>
        /// Öffnet die Lieferantenliste.
        /// </summary>
        public void LieferantenListeOeffnen() => Oeffnen(Ansicht.LieferantenListe);

        /// <summary>Ruft den Text der Snackbar ab.</summary>
        [ObservableProperty]
        private string _snackbarText = "";

        /// <summary>Ruft ab, ob die Snackbar sichtbar ist.</summary>
        [ObservableProperty]
        private bool _istSnackbarSichtbar;

        /// <summary>Ruft ab, ob der Rückgängig-Knopf sichtbar ist.</summary>
        [ObservableProperty]
        private bool _istRueckgaengigSichtbar;

        /// <summary>
        /// Aktualisiert den Snackbar-Status basierend auf der Rückgängig-Funktion.
        /// </summary>
        public void SnackbarAktualisieren()
        {
            IstSnackbarSichtbar = Rueckgaengig.IstVerfuegbar;
            IstRueckgaengigSichtbar = Rueckgaengig.IstVerfuegbar;
            SnackbarText = Rueckgaengig.IstVerfuegbar ? $"{Rueckgaengig.Bezeichnung} gelöscht" : "";
        }

        /// <summary>
        /// Macht die letzte Löschung rückgängig.
        /// </summary>
        [RelayCommand]
        private void LoeschungRueckgaengigMachen()
        {
            bool erfolgreich = Rueckgaengig.Ausfuehren();
            SnackbarAktualisieren();

            if (!erfolgreich)
            {
                SnackbarText = "Wiederherstellen nicht mehr möglich";
                IstSnackbarSichtbar = true;
            }
        }

        /// <summary>
        /// Blendet den Snackbar aus.
        /// </summary>
        public void SnackbarAusblenden()
        {
            IstSnackbarSichtbar = false;
            IstRueckgaengigSichtbar = false;
        }

        /// <summary>
        /// Schaltet die Navigation an oder aus.
        /// </summary>
        [RelayCommand]
        private void NavigationUmschalten() => IstNavigationOffen = !IstNavigationOffen;

        [ObservableProperty]
        private string _suchbegriff = "";
        partial void OnSuchbegriffChanged(string value) => TrefferAktualisieren();

        public ObservableCollection<Suchtreffergruppe> Treffergruppen { get; } = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(KeineTrefferSichtbar))]
        private bool _istTrefferlisteOffen;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(KeineTrefferSichtbar))]
        private bool _hatTreffer;

        public bool KeineTrefferSichtbar => IstTrefferlisteOffen && !HatTreffer;

        /// <summary>
        /// Aktualisiert die Suchergebnisse basierend auf dem aktuellen Suchbegriff.
        /// </summary>
        private void TrefferAktualisieren()
        {
            Treffergruppen.Clear();
            IstTrefferlisteOffen = Suchbegriff.Trim().Length >= 2;
            var treffer = Suche.Ausfuehren(Suchbegriff);
            var grouped = treffer.GroupBy(t => t.Art);
            foreach (var group in grouped)
            {
                Treffergruppen.Add(new Suchtreffergruppe(group.First().Artbezeichnung, group));
            }
            HatTreffer = Treffergruppen.Count > 0;
        }

        /// <summary>
        /// Wird ausgelöst, wenn ein Datensatz aus der Suchergebnisliste ausgewählt werden soll.
        /// </summary>
        public event Action<object?, object>? DatensatzAuswahlAngefordert;

        /// <summary>
        /// Öffnet die angegebene Ansicht und meldet die Auswahl des Datensatzes.
        /// </summary>
        /// <param name="treffer">Das Suchergebnis, das geöffnet werden soll.</param>
        [RelayCommand]
        private void TrefferOeffnen(Suchtreffer treffer)
        {
            Oeffnen(treffer.Ziel);
            DatensatzAuswahlAngefordert?.Invoke(AktuelleAnsicht, treffer.Objekt);
            Suchbegriff = "";
        }

        /// <summary>
        /// Leert das Suchfeld.
        /// </summary>
        [RelayCommand]
        private void SucheLeeren() => Suchbegriff = "";

        /// <summary>
        /// Wird ausgelöst, wenn das Suchfeld den Fokus erhalten soll.
        /// </summary>
        public event Action? SuchfeldFokusAngefordert;

        /// <summary>
        /// Öffnet die Suchergebnisliste und fordert den Fokus auf das Suchfeld an.
        /// </summary>
        [RelayCommand]
        private void SucheAufklappen()
        {
            IstNavigationOffen = true;
            SuchfeldFokusAngefordert?.Invoke();
        }
    }
}
