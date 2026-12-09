using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class StartViewModelTests
    {
        private static Bestellung NeueBestellung()
        {
            return new Bestellung(new Lieferant("Teile GmbH", "12345", "Berlin"), new[] { new Bestellposition(new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4), 2, 100m) });
        }

        private static StartViewModel NeuesViewModel(ObservableCollection<Bestellung> bestellungen, Action<Ansicht>? oeffnen = null)
        {
            return new StartViewModel(
                oeffnen ?? (_ => { }),
                new ObservableCollection<Rechnung>(),
                bestellungen,
                new ObservableCollection<Lagerbewegung>(),
                () => new List<Komponente>(),
                new INotifyCollectionChanged[0]);
        }

        [Fact]
        public void Verbinden_BerechnetWerteNeuNachAenderungOhneListenEreignis()
        {
            var bestellung = NeueBestellung();
            var bestellungen = new ObservableCollection<Bestellung> { bestellung };
            var vm = NeuesViewModel(bestellungen);

            vm.Verbinden();
            Assert.Equal("1", vm.OffeneBestellungenWert);

            // Änderung am Objekt selbst löst kein CollectionChanged aus
            bestellung.Liefern();
            Assert.Equal("1", vm.OffeneBestellungenWert);

            vm.Verbinden();
            Assert.Equal("0", vm.OffeneBestellungenWert);
        }

        [Fact]
        public void OffeneBestellungenOeffnen_OeffnetBestellungenListe()
        {
            Ansicht? geoeffnet = null;
            var vm = NeuesViewModel(new ObservableCollection<Bestellung>(), a => geoeffnet = a);

            vm.OffeneBestellungenOeffnenCommand.Execute(null);

            Assert.Equal(Ansicht.BestellungenListe, geoeffnet);
        }

        [Fact]
        public void NeueBestellung_OeffnetBestellung()
        {
            Ansicht? geoeffnet = null;
            var vm = NeuesViewModel(new ObservableCollection<Bestellung>(), a => geoeffnet = a);

            vm.NeueBestellungCommand.Execute(null);

            Assert.Equal(Ansicht.Bestellung, geoeffnet);
        }
    
        [Fact]
        public void AuswertungenOeffnen_OeffnetAuswertungen()
        {
            Ansicht? geoeffnet = null;
            var vm = NeuesViewModel(new ObservableCollection<Bestellung>(), a => geoeffnet = a);

            vm.AuswertungenOeffnenCommand.Execute(null);

            Assert.Equal(Ansicht.Auswertungen, geoeffnet);
        }

        [Fact]
        public void Auswertungen_ZeigtLetzte12MonateKompakt()
        {
            var vm = NeuesViewModel(new ObservableCollection<Bestellung>());

            Assert.Equal(ZeitraumVoreinstellung.Letzte12Monate, vm.Auswertungen.Voreinstellung);
            Assert.Null(vm.Auswertungen.TeileXAchsen[0].Name);
        }
}
}
