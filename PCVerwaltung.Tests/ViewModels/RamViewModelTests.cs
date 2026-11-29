using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class RamViewModelTests
    {
        private static readonly RamTyp ErsterTyp = Enum.GetValues<RamTyp>()[0];

        private static RamViewModel NeuesViewModel()
        {
            var vm = new RamViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(RamViewModel vm)
        {
            vm.Hersteller = "G.Skill";
            vm.Modell = "Trident Z5 RGB";
            vm.VerkaufsPreisText = 149.99m.ToString(CultureInfo.CurrentCulture);
            vm.EinkaufsPreisText = "0";
            vm.KapazitaetGbText = "32";
            vm.Typ = ErsterTyp;
            vm.TaktMhzText = "6000";
            vm.AnzahlModuleText = "2";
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerRamAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Ram>();
            vm.Gespeichert += empfangen.Add;
            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var ram = Assert.Single(empfangen);
            Assert.Equal("G.Skill", ram.Hersteller);
            Assert.Equal("Trident Z5 RGB", ram.Modell);
            Assert.Equal(149.99m, ram.VerkaufsPreis);
            Assert.Equal(32, ram.KapazitaetGb);
            Assert.Equal(ErsterTyp, ram.Typ);
            Assert.Equal(6000, ram.TaktMhz);
            Assert.Equal(2, ram.AnzahlModule);
        }

        [Fact]
        public async Task Bearbeiten_BehaeltDieId()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Ram>();
            vm.Gespeichert += empfangen.Add;
            var id = Guid.NewGuid();
            var ram = new Ram("Kingston", "Vengeance", 0m, 89.99m, 16, RamTyp.DDR4, 3200, 2, id);
            vm.ZumBearbeitenLaden(ram);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var result = Assert.Single(empfangen);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public void Abbrechen_EntferntEingabenUndSetztSpeichernText()
        {
            var vm = NeuesViewModel();
            vm.Hersteller = "Corsair";
            vm.Modell = "Vengeance LPX";
            vm.VerkaufsPreisText = "79.99";
            vm.EinkaufsPreisText = "0";
            vm.KapazitaetGbText = "16";
            vm.Typ = RamTyp.DDR4;
            vm.TaktMhzText = "3200";
            vm.AnzahlModuleText = "1";

            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("", vm.Hersteller);
            Assert.Equal("", vm.Modell);
            Assert.Equal("", vm.VerkaufsPreisText);
            Assert.Equal("", vm.KapazitaetGbText);
            Assert.Equal(vm.Typliste[0], vm.Typ);
            Assert.Equal("", vm.TaktMhzText);
            Assert.Equal("", vm.AnzahlModuleText);
            Assert.Equal("Speichern", vm.SpeichernText);
        }

        [Fact]
        public async Task Speichern_KapazitaetGbTextIstNullOderLeerHatFehler()
        {
            var vm = NeuesViewModel();
            vm.KapazitaetGbText = "0";
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }
    }
}
