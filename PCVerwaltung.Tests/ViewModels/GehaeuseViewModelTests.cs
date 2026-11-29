using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung.Tests.ViewModels
{
    public class CaseViewModelTests
    {
        private static readonly Formfaktor Erster = Enum.GetValues<Formfaktor>()[0];

        private static GehaeuseViewModel NeuesViewModel()
        {
            var vm = new GehaeuseViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
        }

        private static void GueltigeEingabeSetzen(GehaeuseViewModel vm)
        {
            vm.Hersteller = "Fractal";
            vm.Modell = "Define 7";
            vm.VerkaufsPreisText = "150";
            vm.EinkaufsPreisText = "0";
            vm.Formfaktor = Erster;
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerCaseAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Case>();
            vm.Gespeichert += c => empfangen.Add(c);

            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.False(vm.HasErrors);
            Assert.Single(empfangen);
            var caseObj = empfangen[0];
            Assert.Equal("Fractal", caseObj.Hersteller);
            Assert.Equal("Define 7", caseObj.Modell);
            Assert.Equal(150m, caseObj.VerkaufsPreis);
            Assert.Equal(Erster, caseObj.Formfaktor);
        }

        [Fact]
        public async Task Bearbeiten_BehaeltId()
        {
            var vm = NeuesViewModel();
            var id = Guid.NewGuid();
            var originalCase = new Case("Fractal", "Define 7", 0m, 150m, Erster, id);
            var empfangen = new List<Case>();
            vm.Gespeichert += c => empfangen.Add(c);
            vm.ZumBearbeitenLaden(originalCase);

            GueltigeEingabeSetzen(vm);

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.False(vm.HasErrors);
            Assert.Single(empfangen);
            var savedCase = empfangen[0];
            Assert.Equal(id, savedCase.Id);
        }

        [Fact]
        public void Abbrechen_LegtFelderZurueck()
        {
            var vm = NeuesViewModel();
            GueltigeEingabeSetzen(vm);

            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("Speichern", vm.SpeichernText);
            Assert.False(vm.HasErrors);
        }
    }
}
