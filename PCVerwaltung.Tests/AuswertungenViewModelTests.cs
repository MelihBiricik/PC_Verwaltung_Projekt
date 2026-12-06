using System;
using System.Collections.ObjectModel;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class AuswertungenViewModelTests
    {
        private static AuswertungenViewModel Neu() =>
            new AuswertungenViewModel(new ObservableCollection<Rechnung>(), () => new DateTime(2026, 12, 6));

        [Fact]
        public void Start_IstDiesesJahr()
        {
            var vm = Neu();
            Assert.Equal(ZeitraumVoreinstellung.DiesesJahr, vm.Voreinstellung);
            Assert.Equal(new DateTime(2026, 1, 1), vm.VonDatum!.Value.Date);
            Assert.Equal(new DateTime(2026, 12, 31), vm.BisDatum!.Value.Date);
            Assert.False(vm.HatDaten);
        }

        [Fact]
        public void Gesamt_LeertDatumsfelder()
        {
            var vm = Neu();
            vm.Voreinstellung = ZeitraumVoreinstellung.Gesamt;
            Assert.Null(vm.VonDatum);
            Assert.Null(vm.BisDatum);
        }

        [Fact]
        public void Letzte12Monate_SetztGrenzen()
        {
            var vm = Neu();
            vm.Voreinstellung = ZeitraumVoreinstellung.Letzte12Monate;
            Assert.Equal(new DateTime(2026, 1, 1), vm.VonDatum!.Value.Date);
            Assert.Equal(new DateTime(2026, 12, 6), vm.BisDatum!.Value.Date);
        }

        [Fact]
        public void ManuellesDatum_WechseltZuFrei()
        {
            var vm = Neu();
            vm.VonDatum = new DateTimeOffset(new DateTime(2026, 3, 1));
            Assert.Equal(ZeitraumVoreinstellung.Frei, vm.Voreinstellung);
        }

        [Fact]
        public void VonNachBis_ZeigtFehler()
        {
            var vm = Neu();
            vm.VonDatum = new DateTimeOffset(new DateTime(2027, 1, 1));
            Assert.NotEqual("", vm.FehlerText);
        }
    }
}
