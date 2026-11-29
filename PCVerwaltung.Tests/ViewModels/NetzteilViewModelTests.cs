using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class NetzteilViewModelTests
    {
        private static NetzteilViewModel NeuesViewModel()
        {
            var vm = new NetzteilViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(NetzteilViewModel vm)
        {
            vm.Hersteller = "Corsair";
            vm.Modell = "RM750e";
            vm.VerkaufsPreisText = 129.99m.ToString(CultureInfo.CurrentCulture);
            vm.EinkaufsPreisText = "0";
            vm.LeistungWattText = "750";
            vm.Zertifizierung = Effizienz.Gold;
        }

        [Fact]
        public async Task Speichern_MitLeerenPflichtfeldern_MeldetFehlerOhneGespeichert()
        {
            var vm = NeuesViewModel();
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }

        [Fact]
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerNetzteilAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Netzteil>();
            vm.Gespeichert += empfangen.Add;
            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var netzteil = Assert.Single(empfangen);
            Assert.Equal("Corsair", netzteil.Hersteller);
            Assert.Equal("RM750e", netzteil.Modell);
            Assert.Equal(129.99m, netzteil.VerkaufsPreis);
            Assert.Equal(750, netzteil.LeistungWatt);
            Assert.Equal(Effizienz.Gold, netzteil.Zertifizierung);
        }

        [Fact]
        public async Task Bearbeiten_BehaeltDieId()
        {
            var vm = NeuesViewModel();
            var originalId = Guid.NewGuid();
            var originalNetzteil = new Netzteil("Test", "Test", 0m, 100, 500, Effizienz.Bronze, originalId);

            vm.ZumBearbeitenLaden(originalNetzteil);
            vm.MeldungAnzeigen += (t, s) => Task.CompletedTask;

            var empfangen = new List<Netzteil>();
            vm.Gespeichert += empfangen.Add;

            vm.VerkaufsPreisText = 150.00m.ToString(CultureInfo.CurrentCulture);

            vm.EinkaufsPreisText = "0";

            await vm.SpeichernCommand.ExecuteAsync(null);

            var netzteil = Assert.Single(empfangen);
            Assert.Equal(originalId, netzteil.Id);
        }

        [Fact]
        public void Abbrechen_LegtFelderLeerUndSpeichernTextIstSpeichern()
        {
            var vm = NeuesViewModel();
            vm.MeldungAnzeigen += (t, s) => Task.CompletedTask;

            vm.Hersteller = "BeQuiet";
            vm.Modell = "System Power 9";
            vm.VerkaufsPreisText = "99.99";
            vm.EinkaufsPreisText = "0";

            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("", vm.Hersteller);
            Assert.Equal("", vm.Modell);
            Assert.Equal("", vm.VerkaufsPreisText);
            Assert.Equal("Speichern", vm.SpeichernText);
        }

        [Fact]
        public void LeistungWattTextIstNullOderNullStringHatFehler()
        {
            var vm = NeuesViewModel();
            vm.LeistungWattText = "0";

            Assert.True(vm.HasErrors);
        }
    }
}
