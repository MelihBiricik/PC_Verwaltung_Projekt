using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class KundeViewModelTests
    {
        private static KundeViewModel NeuesViewModel()
        {
            var vm = new KundeViewModel();
            vm.MeldungAnzeigen += (titel, text) => Task.CompletedTask;
            return vm;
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
        public async Task Speichern_MitGueltigerEingabe_LoestGespeichertMitRichtigerKundeAus()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Kunde>();
            vm.Gespeichert += empfangen.Add;
            vm.Nachname = "Muster";
            vm.Plz = "12345";
            vm.Ort = "Berlin";

            await vm.SpeichernCommand.ExecuteAsync(null);

            var kunde = Assert.Single(empfangen);
            Assert.Equal("Muster", kunde.Nachname);
            Assert.Equal("12345", kunde.Plz);
            Assert.Equal("Berlin", kunde.Ort);
        }

        [Fact]
        public async Task Speichern_PlzIstNichtZehnstelligHatFehler()
        {
            var vm = NeuesViewModel();
            vm.Plz = "abc12";
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }

        [Fact]
        public async Task Speichern_PlzIstZuKurzHatFehler()
        {
            var vm = NeuesViewModel();
            vm.Plz = "1234";
            int aufrufe = 0;
            vm.Gespeichert += _ => aufrufe++;

            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.True(vm.HasErrors);
            Assert.Equal(0, aufrufe);
        }

        [Fact]
        public async Task ZumBearbeitenLaden_BehaeltDieIdUndSetztSpeichernText()
        {
            var vm = NeuesViewModel();
            var empfangen = new List<Kunde>();
            vm.Gespeichert += empfangen.Add;
            var kunde = new Kunde("Muster", "12345", "Berlin");
            vm.ZumBearbeitenLaden(kunde);
            Assert.Equal("Änderungen speichern", vm.SpeichernText);

            await vm.SpeichernCommand.ExecuteAsync(null);

            var result = Assert.Single(empfangen);
            Assert.Equal(kunde.Id, result.Id);
        }

        [Fact]
        public void Abbrechen_EntferntEingabenUndSetztSpeichernText()
        {
            var vm = NeuesViewModel();
            vm.Vorname = "Max";
            vm.Nachname = "Mustermann";
            vm.Strasse = "Musterstraße";
            vm.Plz = "12345";
            vm.Ort = "Musterstadt";
            vm.Email = "max@muster.de";
            vm.Telefon = "0123456789";

            vm.AbbrechenCommand.Execute(null);

            Assert.Equal("", vm.Vorname);
            Assert.Equal("", vm.Nachname);
            Assert.Equal("", vm.Strasse);
            Assert.Equal("", vm.Plz);
            Assert.Equal("", vm.Ort);
            Assert.Equal("", vm.Email);
            Assert.Equal("", vm.Telefon);
            Assert.Equal("Speichern", vm.SpeichernText);
        }
    }
}
