using System.Collections.ObjectModel;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class LagerNachbestellenTests
    {
        private static (LagerViewModel Vm, CPU Knapp, CPU Genug) ErstelleViewModel()
        {
            var knapp = new CPU("AMD", "7700", 50m, 100m, 3.5, SockelTyp.AM4, null, 2, mindestbestand: 5);
            var genug = new CPU("AMD", "5600X", 100m, 199m, 3.7, SockelTyp.AM4, null, 8, mindestbestand: 2);
            var cpus = new ObservableCollection<CPU> { knapp, genug };
            var vm = new LagerViewModel(new ObservableCollection<Case>(), cpus, new ObservableCollection<Mainboard>(),
                new ObservableCollection<Ram>(), new ObservableCollection<SSD>(), new ObservableCollection<Netzteil>());
            return (vm, knapp, genug);
        }

        [Fact]
        public void Vorschlagsmenge_IstMindestbestandMinusBestand()
        {
            var (vm, knapp, _) = ErstelleViewModel();
            Assert.Equal(3, vm.Zeilen.Single(z => z.Teil == knapp).Vorschlagsmenge);
        }

        [Fact]
        public void Vorschlagsmenge_IstMindestensEins()
        {
            var (vm, _, genug) = ErstelleViewModel();
            Assert.Equal(1, vm.Zeilen.Single(z => z.Teil == genug).Vorschlagsmenge);
        }

        [Fact]
        public void Nachbestellen_OhneAuswahl_NichtAusfuehrbar()
        {
            var (vm, _, _) = ErstelleViewModel();
            Assert.False(vm.NachbestellenCommand.CanExecute(null));
        }

        [Fact]
        public void Nachbestellen_MitAuswahl_LoestEreignisMitVorschlagsmengeAus()
        {
            var (vm, knapp, _) = ErstelleViewModel();
            Komponente? teil = null;
            var menge = 0;
            vm.NachbestellenAngefordert += (t, m) => { teil = t; menge = m; };
            vm.AusgewaehlteZeile = vm.Zeilen.Single(z => z.Teil == knapp);

            vm.NachbestellenCommand.Execute(null);

            Assert.Same(knapp, teil);
            Assert.Equal(3, menge);
        }
    }
}
