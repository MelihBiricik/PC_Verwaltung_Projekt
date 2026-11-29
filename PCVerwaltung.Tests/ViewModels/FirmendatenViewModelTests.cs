using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class FirmendatenViewModelTests
    {
        private static (FirmendatenViewModel vm, List<(string title, string text)> meldungen, List<Firma> gespeichert) CreateVm()
        {
            var firma = new Firma("Test GmbH", "Weg 1", "10115", "Berlin", 14);
            var meldungen = new List<(string title, string text)>();
            var gespeichert = new List<Firma>();

            Action<Firma> speichern = gespeichert.Add;

            var vm = new FirmendatenViewModel(firma, speichern);

            vm.MeldungAnzeigen += (titel, text) =>
            {
                meldungen.Add((titel, text));
                return Task.CompletedTask;
            };

            return (vm, meldungen, gespeichert);
        }

        [Fact]
        public void Ctor_Fills_Name_And_Zahlungsziel()
        {
            var (vm, _, _) = CreateVm();

            Assert.Equal("Test GmbH", vm.Name);
            Assert.Equal("14", vm.Zahlungsziel);
        }

        [Fact]
        public async Task Zahlungsziel_Abc_Invalid_Message_Speichern_NotCalled()
        {
            var (vm, meldungen, gespeichert) = CreateVm();

            vm.Zahlungsziel = "abc";
            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Single(meldungen);
            Assert.Equal("Bitte ein Zahlungsziel in ganzen Tagen angeben.", meldungen[0].text);
            Assert.Empty(gespeichert);
        }

        [Fact]
        public async Task Name_NeuGmbH_Zahlungsziel_30_Speichern_Called_With_Data()
        {
            var (vm, meldungen, gespeichert) = CreateVm();

            vm.Name = "Neu GmbH";
            vm.Zahlungsziel = "30";
            await vm.SpeichernCommand.ExecuteAsync(null);

            var savedFirma = Assert.Single(gespeichert);
            Assert.Equal("Neu GmbH", savedFirma.Name);
            Assert.Equal(30, savedFirma.ZahlungszielTage);
            Assert.Single(meldungen);
            Assert.Equal("Firmendaten gespeichert.", meldungen[0].text);
        }

        [Fact]
        public async Task Name_Empty_FirmaCtorThrows_Exception_Message_NotSuccess()
        {
            var (vm, meldungen, gespeichert) = CreateVm();

            vm.Name = "";
            await vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Empty(gespeichert);
            Assert.Single(meldungen);
            Assert.NotEqual("Firmendaten gespeichert.", meldungen[0].text);
        }
    }
}
