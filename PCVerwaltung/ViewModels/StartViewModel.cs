using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    /// <summary>
    /// ViewModel für den Startbildschirm der Anwendung.
    /// </summary>
    public partial class StartViewModel : ObservableObject
    {
        private readonly Action<Ansicht> _oeffnen;
        private readonly Func<IEnumerable<Komponente>> _teileLiefern;
        private readonly IReadOnlyList<INotifyCollectionChanged> _weitereListen;
        private readonly ObservableCollection<Rechnung> _rechnungen;
        private readonly ObservableCollection<Bestellung> _bestellungen;
        private readonly ObservableCollection<Lagerbewegung> _lagerbewegungen;

        public StartViewModel(Action<Ansicht> oeffnen, ObservableCollection<Rechnung> rechnungen, ObservableCollection<Bestellung> bestellungen, ObservableCollection<Lagerbewegung> lagerbewegungen, Func<IEnumerable<Komponente>> teileLiefern, IReadOnlyList<INotifyCollectionChanged> weitereListen, ObservableCollection<Lagerwertstand>? lagerwerte = null)
        {
            _oeffnen = oeffnen;
            _teileLiefern = teileLiefern;
            _rechnungen = rechnungen;
            _bestellungen = bestellungen;
            _lagerbewegungen = lagerbewegungen;
            _weitereListen = weitereListen;
            Auswertungen = new AuswertungenViewModel(rechnungen, null, lagerwerte, true) { Voreinstellung = ZeitraumVoreinstellung.Letzte12Monate };
        }

        /// <summary>Kompakte Diagramme (letzte 12 Monate) mit derselben Logik wie die Auswertungen.</summary>
        public AuswertungenViewModel Auswertungen { get; }

        /// <summary>
        /// Erstellt das ViewModel mit den globalen Listen der Anwendung.
        /// </summary>
        public StartViewModel(Action<Ansicht> oeffnen)
            : this(oeffnen, App.Rechnungen, App.Bestellungen, App.Lagerbewegungen, AlleTeile,
                new INotifyCollectionChanged[] { App.Cases, App.CPUs, App.Mainboards, App.Rams, App.SSDs, App.Netzteile })
        {
        }

        private static IEnumerable<Komponente> AlleTeile() =>
            App.Cases.Cast<Komponente>().Concat(App.CPUs).Concat(App.Mainboards).Concat(App.Rams).Concat(App.SSDs).Concat(App.Netzteile);

        [ObservableProperty]
        private string _offeneRechnungenWert = "";

        [ObservableProperty]
        private string _offeneRechnungenUntertitel = "";

        [ObservableProperty]
        private string _umsatzWert = "";

        [ObservableProperty]
        private string _umsatzUntertitel = "";

        [ObservableProperty]
        private string _unterMindestbestandWert = "";

        [ObservableProperty]
        private string _unterMindestbestandUntertitel = "";

        [ObservableProperty]
        private string _offeneBestellungenWert = "";

        [ObservableProperty]
        private string _offeneBestellungenUntertitel = "";

        private void BeiListeGeaendert(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Aktualisieren();
        }

        /// <summary>
        /// Verbindet das ViewModel mit den Listen und berechnet die Werte neu.
        /// </summary>
        public void Verbinden()
        {
            Trennen();
            foreach (var liste in AlleListen())
            {
                liste.CollectionChanged += BeiListeGeaendert;
            }

            Auswertungen.Verbinden();
            Aktualisieren();
        }

        /// <summary>
        /// Trennt das ViewModel von den Listen.
        /// </summary>
        public void Trennen()
        {
            foreach (var liste in AlleListen())
            {
                liste.CollectionChanged -= BeiListeGeaendert;
            }

            Auswertungen.Trennen();
        }

        private IEnumerable<INotifyCollectionChanged> AlleListen()
        {
            yield return _rechnungen;
            yield return _bestellungen;
            yield return _lagerbewegungen;
            foreach (var liste in _weitereListen)
            {
                yield return liste;
            }
        }

        public void Aktualisieren()
        {
            var kachelwerte = KachelwerteBerechnung.Berechnen(_rechnungen, _bestellungen, _teileLiefern(), DateTime.Today);

            OffeneRechnungenWert = kachelwerte.OffeneRechnungenAnzahl.ToString();
            OffeneRechnungenUntertitel = $"{kachelwerte.OffeneRechnungenSumme:0.00} € offen";

            UmsatzWert = $"{kachelwerte.UmsatzDiesenMonat:0.00} €";
            UmsatzUntertitel = "Brutto, diesen Monat";

            UnterMindestbestandWert = kachelwerte.TeileUnterMindestbestand.ToString();
            UnterMindestbestandUntertitel = kachelwerte.TeileUnterMindestbestand == 0 ? "Alle Bestände ausreichend" : "Teile nachbestellen";

            OffeneBestellungenWert = kachelwerte.OffeneBestellungenAnzahl.ToString();
            OffeneBestellungenUntertitel = $"{kachelwerte.OffeneBestellungenSumme:0.00} € offen";
        }

        [RelayCommand]
        private void OffeneRechnungenOeffnen() => _oeffnen(Ansicht.OffeneRechnungen);

        [RelayCommand]
        private void UmsatzOeffnen() => _oeffnen(Ansicht.Umsatz);

        [RelayCommand]
        private void LagerOeffnen() => _oeffnen(Ansicht.Lager);

        [RelayCommand]
        private void NeueRechnung() => _oeffnen(Ansicht.Rechnung);

        [RelayCommand]
        private void OffeneBestellungenOeffnen() => _oeffnen(Ansicht.BestellungenListe);

        [RelayCommand]
        private void NeueBestellung() => _oeffnen(Ansicht.Bestellung);

        [RelayCommand]
        private void PcZusammenstellen() => _oeffnen(Ansicht.PcZusammenstellen);

        [RelayCommand]
        private void AuswertungenOeffnen() => _oeffnen(Ansicht.Auswertungen);
    }
}
