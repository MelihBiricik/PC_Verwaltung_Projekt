using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class CpuViewModelTests
    {
        private static readonly SockelTyp ErsterSockel = Enum.GetValues<SockelTyp>()[0];

        private static CpuViewModel NeuesViewModel()
        {
            var vm = new CpuViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(CpuViewModel vm)
        {
            vm.Hersteller = "AMD";
            vm.Modell = "Ryzen 5";
            vm.VerkaufsPreisText = 199.5m.ToString(CultureInfo.CurrentCulture);
            vm.EinkaufsPreisText = "0";
            vm.Taktfrequenz = 3.6m;
            vm.Sockel = ErsterSockel;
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerCpuAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<CPU>();
            vm.Gespeichert += empfangen.Add;
            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var cpu = Assert.Single(empfangen);
            Assert.Equal("AMD", cpu.Hersteller);
            Assert.Equal("Ryzen 5", cpu.Modell);
            Assert.Equal(199.5m, cpu.VerkaufsPreis);
            Assert.Equal(3.6, cpu.Taktfrequenz);
        }

        [Fact]
        public async Task Bearbeiten_BehaeltDieId()
        {
            var vm = NeuesViewModel();
            var original = new CPU("Intel", "i5", 0m, 150m, 3.2, ErsterSockel);
            CPU? empfangen = null;
            vm.Gespeichert += c => empfangen = c;

            vm.ZumBearbeitenLaden(original);
            Assert.Equal("Änderungen speichern", vm.SpeichernText);
            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.NotNull(empfangen);
            Assert.Equal(original.Id, empfangen!.Id);
        }

        [Fact]
        public void Abbrechen_LeertDieFelder()
        {
            var vm = NeuesViewModel();
            GueltigeEingabeSetzen(vm);
            vm.ZumBearbeitenLaden(new CPU("Intel", "i5", 0m, 150m, 3.2, ErsterSockel));

            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("", vm.Hersteller);
            Assert.Equal("", vm.Modell);
            Assert.Equal("", vm.VerkaufsPreisText);
            Assert.Equal(0m, vm.Taktfrequenz);
            Assert.Equal("Speichern", vm.SpeichernText);
            Assert.False(vm.HasErrors);
        }

        [Fact]
        public async Task ZumBearbeitenLaden_NachFehlgeschlagenemSpeichern_LeertDieFehler()
        {
            var vm = NeuesViewModel();
            await vm.SpeichernCommand.ExecuteAsync(null);
            Assert.True(vm.HasErrors);

            vm.ZumBearbeitenLaden(new CPU("Intel", "i5", 0m, 150m, 3.2, ErsterSockel));

            Assert.False(vm.HasErrors);
        }
    }
}
