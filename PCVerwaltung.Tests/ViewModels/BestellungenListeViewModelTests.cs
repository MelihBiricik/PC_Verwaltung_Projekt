using System;
using System.Linq;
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
        public BestellungenListeViewModelTests()
        {
            App.Bestellungen.Clear();
            Lagerbuchung.Speicheraktion = () => { };
        }

        private int _speicherAufrufe;

        private BestellungenListeViewModel NeuesViewModel(bool bestaetigen = true)
        {
            var vm = new BestellungenListeViewModel(() => _speicherAufrufe++);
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
            Assert.True(_speicherAufrufe >= 1);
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
            Assert.Equal(0, _speicherAufrufe);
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
            Assert.True(_speicherAufrufe >= 1);
        }

        [Fact]
        public async Task Befehle_NurBeiOffenerBestellungAktiv()
        {
            var cpu = NeueCpu(1);
            var bestellung = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            // Before delivering
            Assert.True(vm.LieferungBuchenCommand.CanExecute(null));
            Assert.True(vm.StornierenCommand.CanExecute(null));
            Assert.Empty(vm.BuchenTooltip);

            // Deliver via model
            bestellung.Liefern();

            // After delivering
            Assert.False(vm.LieferungBuchenCommand.CanExecute(null));
            Assert.False(vm.StornierenCommand.CanExecute(null));
            Assert.NotEmpty(vm.BuchenTooltip);
        }

        [Fact]
        public async Task Statusfilter_ZeigtNurPassendeBestellungen()
        {
            var cpu = NeueCpu(1);
            var bestellung1 = NeueBestellung(cpu, 5, 100m);
            var bestellung2 = NeueBestellung(cpu, 5, 100m);
            App.Bestellungen.Add(bestellung1);
            App.Bestellungen.Add(bestellung2);

            var vm = NeuesViewModel();
            vm.AusgewaehlteBestellung = vm.Bestellungen[0];

            // Deliver one
            bestellung1.Liefern();

            // Filter Geliefert
            vm.AusgewaehlterStatus = "Geliefert";
            Assert.Single(vm.Bestellungen);

            // Filter Alle
            vm.AusgewaehlterStatus = "Alle";
            Assert.Equal(2, vm.Bestellungen.Count);
        }

        [Fact]
        public async Task Positionen_EntsprechenAusgewaehlterBestellung()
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
    }
}
