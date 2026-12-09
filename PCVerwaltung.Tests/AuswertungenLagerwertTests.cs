using System;
using System.Collections.ObjectModel;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class AuswertungenLagerwertTests
    {
        private static AuswertungenViewModel Neu(ObservableCollection<Lagerwertstand> lagerwerte) =>
            new AuswertungenViewModel(new ObservableCollection<Rechnung>(), () => new DateTime(2026, 12, 6), lagerwerte);

        [Fact]
        public void EmptyCollection_HatKeineLagerwertDaten()
        {
            var vm = Neu(new ObservableCollection<Lagerwertstand>());
            Assert.False(vm.HatLagerwertDaten);
        }

        [Fact]
        public void EinPunktImJahr_HatKeineLagerwertDaten()
        {
            var lagerwerte = new ObservableCollection<Lagerwertstand>
            {
                new Lagerwertstand(new DateTime(2026, 1, 1), 100.0m)
            };
            var vm = Neu(lagerwerte);
            Assert.False(vm.HatLagerwertDaten);
        }

        [Fact]
        public void ZweiPunkteImJahr_HatLagerwertDaten()
        {
            var lagerwerte = new ObservableCollection<Lagerwertstand>
            {
                new Lagerwertstand(new DateTime(2026, 1, 1), 100.0m),
                new Lagerwertstand(new DateTime(2026, 2, 1), 200.0m)
            };
            var vm = Neu(lagerwerte);
            Assert.True(vm.HatLagerwertDaten);
            Assert.Single(vm.LagerSerien);
        }

        [Fact]
        public void ZweiPunkteEinAusserhalb_HatKeineLagerwertDaten()
        {
            var lagerwerte = new ObservableCollection<Lagerwertstand>
            {
                new Lagerwertstand(new DateTime(2025, 1, 1), 100.0m),
                new Lagerwertstand(new DateTime(2026, 1, 1), 200.0m)
            };
            var vm = Neu(lagerwerte);
            Assert.False(vm.HatLagerwertDaten);
        }

        [Fact]
        public void HinzufuegenEinesPunktes_MachtDatenVorhanden()
        {
            var lagerwerte = new ObservableCollection<Lagerwertstand>
            {
                new Lagerwertstand(new DateTime(2026, 1, 1), 100.0m)
            };
            var vm = Neu(lagerwerte);
            Assert.False(vm.HatLagerwertDaten);

            lagerwerte.Add(new Lagerwertstand(new DateTime(2026, 2, 1), 200.0m));
            Assert.True(vm.HatLagerwertDaten);
        }
    }
}
