using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class SsdViewModelTests
    {
        private static SsdViewModel NeuesViewModel()
        {
            var vm = new SsdViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(SsdViewModel vm)
        {
            vm.Hersteller = "Samsung";
            vm.Modell = "980 Pro";
            vm.VerkaufsPreisText = 299.99m.ToString(CultureInfo.CurrentCulture);
            vm.EinkaufsPreisText = "0";
            vm.KapazitaetGbText = "1000";
            vm.Schnittstelle = SsdSchnittstelle.NVMe;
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerSsdAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<SSD>();
            vm.Gespeichert += empfangen.Add;
            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var ssd = Assert.Single(empfangen);
            Assert.Equal("Samsung", ssd.Hersteller);
            Assert.Equal("980 Pro", ssd.Modell);
            Assert.Equal(299.99m, ssd.VerkaufsPreis);
            Assert.Equal(1000, ssd.KapazitaetGb);
            Assert.Equal(SsdSchnittstelle.NVMe, ssd.Schnittstelle);
        }

        [Fact]
        public async Task Bearbeiten_BehaeltDieId()
        {
            var id = Guid.NewGuid();
            var ssd = new SSD("Samsung", "980 Pro", 0m, 299.99m, 1000, SsdSchnittstelle.NVMe, id);
            var vm = NeuesViewModel();
            vm.ZumBearbeitenLaden(ssd);
            var empfangen = new List<SSD>();
            vm.Gespeichert += empfangen.Add;

            await vm.SpeichernCommand.ExecuteAsync(null);

            var gespeicherteSsd = Assert.Single(empfangen);
            Assert.Equal(id, gespeicherteSsd.Id);
        }

        [Fact]
        public void Abbrechen_LegtFelderLeerUndSpeichernTextAufSpeichern()
        {
            var vm = NeuesViewModel();
            GueltigeEingabeSetzen(vm);
            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("", vm.Hersteller);
            Assert.Equal("", vm.Modell);
            Assert.Equal("", vm.VerkaufsPreisText);
            Assert.Equal("", vm.KapazitaetGbText);
            Assert.Equal("Speichern", vm.SpeichernText);
        }

        [Fact]
        public async Task KapazitaetGbTextIstNullOderNullstringHatFehler()
        {
            var vm = NeuesViewModel();
            vm.KapazitaetGbText = "0";
            await vm.SpeichernCommand.ExecuteAsync(null);
            Assert.True(vm.HasErrors);
        }
    }
}
