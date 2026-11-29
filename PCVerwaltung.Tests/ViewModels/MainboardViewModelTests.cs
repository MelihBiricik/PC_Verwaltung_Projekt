using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class MainboardViewModelTests
    {
        private static readonly Formfaktor ErsterFormfaktor = Enum.GetValues<Formfaktor>()[0];
        private static readonly SockelTyp ErsterSockel = Enum.GetValues<SockelTyp>()[0];
        private static readonly RamTyp ErsterRamTyp = Enum.GetValues<RamTyp>()[0];

        private static MainboardViewModel NeuesViewModel()
        {
            var vm = new MainboardViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(MainboardViewModel vm)
        {
            vm.Hersteller = "ASUS";
            vm.Modell = "B650";
            vm.VerkaufsPreisText = 120.00m.ToString(CultureInfo.CurrentCulture);
            vm.EinkaufsPreisText = "0";
            vm.RamSteckplaetzeText = "4";
            vm.Formfaktor = ErsterFormfaktor;
            vm.Sockel = ErsterSockel;
            vm.RamTyp = ErsterRamTyp;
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerMainboardAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Mainboard>();
            vm.Gespeichert += empfangen.Add;
            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var mainboard = Assert.Single(empfangen);
            Assert.Equal("ASUS", mainboard.Hersteller);
            Assert.Equal("B650", mainboard.Modell);
            Assert.Equal(120.00m, mainboard.VerkaufsPreis);
            Assert.Equal(4, mainboard.RamSteckplaetze);
            Assert.Equal(ErsterFormfaktor, mainboard.Formfaktor);
            Assert.Equal(ErsterSockel, mainboard.Sockel);
            Assert.Equal(ErsterRamTyp, mainboard.RamTyp);
        }

        [Fact]
        public async Task Speichern_PreisIstUngueltigHatFehler()
        {
            var vm = NeuesViewModel();
            GueltigeEingabeSetzen(vm);
            vm.VerkaufsPreisText = "abc";
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }

        [Fact]
        public async Task Speichern_RamSteckplaetzeIstNullOderLeerHatFehler()
        {
            var vm = NeuesViewModel();
            GueltigeEingabeSetzen(vm);
            vm.RamSteckplaetzeText = "0";
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }

        [Fact]
        public async Task ZumBearbeitenLaden_BehaeltDieId()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Mainboard>();
            vm.Gespeichert += empfangen.Add;
            var id = Guid.NewGuid();
            var mainboard = new Mainboard("ASUS", "B650", 0m, 120m, ErsterFormfaktor, ErsterSockel, ErsterRamTyp, 4, id);
            vm.ZumBearbeitenLaden(mainboard);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var result = Assert.Single(empfangen);
            Assert.Equal(id, result.Id);
        }
    }
}
