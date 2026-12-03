using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using CommunityToolkit.Mvvm.Input;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class BestellungenListeViewModelTests
    {
        private int _bestellungenSpeichern;
        private int _komponentenSpeichern;

        public BestellungenListeViewModelTests()
        {
            App.Bestellungen.Clear();
        }

        private BestellungenListeViewModel NeuesViewModel(bool bestaetigen = true)
        {
            var vm = new BestellungenListeViewModel(() => _bestellungenSpeichern++, () => _komponentenSpeichern++);
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(bestaetigen);
            vm.MeldungAnzeigen += (t, x) => Task.CompletedTask;
            return vm;
        }

        private CPU NeueCpu(int bestand)
        {
            return new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, bestand);
        }

        private Bestellung NeueBestellung(CPU cpu, int menge, decimal preis)
        {
            return new Bestellung(
                new Lieferant("Teile GmbH", "12345", "Berlin"),
                new[] { new Bestellposition(cpu, menge, preis) }
            );
        }

        [Fact]
        public async Task LieferungBuchen_ErhoehtBestandUndSpeichert()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            await ((IAsyncRelayCommand)vm.LieferungBuchenCommand).ExecuteAsync(null);

            Assert.Equal(6, cpu.Bestand);
            Assert.Equal(Bestellstatus.Geliefert, bestellung.Status);
            Assert.Equal(1, _bestellungenSpeichern);
            Assert.Equal(1, _komponentenSpeichern);
        }

        [Fact]
        public async Task LieferungBuchen_OhneBestaetigung_AendertNichts()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel(false);
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            await ((IAsyncRelayCommand)vm.LieferungBuchenCommand).ExecuteAsync(null);

            Assert.Equal(1, cpu.Bestand);
            Assert.Equal(Bestellstatus.Bestellt, bestellung.Status);
            Assert.Equal(0, _bestellungenSpeichern);
            Assert.Equal(0, _komponentenSpeichern);
        }

        [Fact]
        public async Task Stornieren_SetztStatusUndSpeichert()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            await ((IAsyncRelayCommand)vm.StornierenCommand).ExecuteAsync(null);

            Assert.Equal(Bestellstatus.Storniert, bestellung.Status);
            Assert.Equal(1, cpu.Bestand);
            Assert.Equal(1, _bestellungenSpeichern);
            Assert.Equal(0, _komponentenSpeichern);
        }

        [Fact]
        public void Befehle_NurBeiOffenerBestellungAktiv()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            // Vor der Lieferung
            Assert.True(vm.LieferungBuchenCommand.CanExecute(null));
            Assert.True(vm.StornierenCommand.CanExecute(null));
            Assert.Empty(vm.BuchenTooltip);

            // Lieferung über das Modell
            bestellung.Liefern();

            // Nach der Lieferung
            Assert.False(vm.LieferungBuchenCommand.CanExecute(null));
            Assert.False(vm.StornierenCommand.CanExecute(null));
            Assert.NotEmpty(vm.BuchenTooltip);
        }

        [Fact]
        public void Statusfilter_ZeigtNurPassendeBestellungen()
        {
            var cpu = NeueCpu(1);
            var bestellung1 = NeueBestellung(cpu, 5, 100m);
            var bestellung2 = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung1);
            App.Bestellungen.Add(bestellung2);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            // Eine Bestellung liefern
            bestellung1.Liefern();

            // Filter Geliefert setzen
            vm.AusgewaehlterStatus = "Geliefert";
            Assert.Single(vm.Bestellungen);

            // Filter Alle setzen
            vm.AusgewaehlterStatus = "Alle";
            Assert.Equal(2, vm.Bestellungen.Count);
        }

        [Fact]
        public void Positionen_EntsprechenAusgewaehlterBestellung()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            Assert.Single(vm.AusgewaehlteBestellung.Positionen);
            Assert.Equal(5, vm.AusgewaehlteBestellung.Positionen[0].Menge);
            Assert.Equal(100m, vm.AusgewaehlteBestellung.Positionen[0].Einkaufspreis);
        }

        [Fact]
        public async Task LieferungBuchen_ErsetztBestellungInListe()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            var events = new List<NotifyCollectionChangedEventArgs>();
            var collectionChangedHandler = new NotifyCollectionChangedEventHandler((s, e) => events.Add(e));
            App.Bestellungen.CollectionChanged += collectionChangedHandler;

            await ((IAsyncRelayCommand)vm.LieferungBuchenCommand).ExecuteAsync(null);

            App.Bestellungen.CollectionChanged -= collectionChangedHandler;

            Assert.Single(events);
            Assert.Equal(NotifyCollectionChangedAction.Replace, events[0].Action);
        }

        [Fact]
        public async Task Stornieren_ErsetztBestellungInListe()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            var events = new List<NotifyCollectionChangedEventArgs>();
            var collectionChangedHandler = new NotifyCollectionChangedEventHandler((s, e) => events.Add(e));
            App.Bestellungen.CollectionChanged += collectionChangedHandler;

            await ((IAsyncRelayCommand)vm.StornierenCommand).ExecuteAsync(null);

            App.Bestellungen.CollectionChanged -= collectionChangedHandler;

            Assert.Single(events);
            Assert.Equal(NotifyCollectionChangedAction.Replace, events[0].Action);
        }
    }
}
