using System.Collections.ObjectModel;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Rechnungszaehler")]
    public class UmsatzViewModelTests
    {
        private PC CreateTestPC()
        {
            var gehaeuse = new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX);
            var cpu = new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4);
            var mainboard = new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4);
            var ram = new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2);
            var ssd = new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe);
            var netzteil = new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold);
            var kunde = new Kunde("Muster", "12345", "Berlin");
            return new PC(gehaeuse, cpu, mainboard, ram, ssd, netzteil, 50m, "Test-PC");
        }

        [Fact]
        public void EmptyCollection_HatDatenFalse_HatKeineDatenTrue()
        {
            var collection = new ObservableCollection<Rechnung>();
            var viewModel = new UmsatzViewModel(collection);

            Assert.False(viewModel.HatDaten);
            Assert.True(viewModel.HatKeineDaten);
        }

        [Fact]
        public void WithOneRechnung_Construction_HatDatenTrue_MonateCount1_GesamtTextCorrect()
        {
            var pc = CreateTestPC();
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 2, 10m);
            var collection = new ObservableCollection<Rechnung> { rechnung };
            var viewModel = new UmsatzViewModel(collection);

            Assert.True(viewModel.HatDaten);
            Assert.Single(viewModel.Monate);
            Assert.StartsWith("Gesamt: 1 Rechnung(en)", viewModel.GesamtText);
        }

        [Fact]
        public void AfterVerbinden_AddingRechnung_UpdatesMonateAndHatDaten()
        {
            var pc = CreateTestPC();
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 2, 10m);
            var collection = new ObservableCollection<Rechnung> { rechnung };
            var viewModel = new UmsatzViewModel(collection);

            viewModel.Verbinden();
            var newRechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 3, 15m);
            collection.Add(newRechnung);

            Assert.True(viewModel.HatDaten);
            Assert.Single(viewModel.Monate);
            Assert.StartsWith("Gesamt: 2 Rechnung(en)", viewModel.GesamtText);
        }

        [Fact]
        public void AfterTrennen_AddingFurtherRechnung_DoesNotChangeGesamtText()
        {
            var pc = CreateTestPC();
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var rechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 2, 10m);
            var collection = new ObservableCollection<Rechnung> { rechnung };
            var viewModel = new UmsatzViewModel(collection);

            viewModel.Verbinden();
            var newRechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 3, 15m);
            collection.Add(newRechnung);
            viewModel.Trennen();
            var anotherRechnung = new Rechnung(kunde, pc, Finanzierung.Barkauf, 4, 20m);
            collection.Add(anotherRechnung);

            Assert.StartsWith("Gesamt: 2 Rechnung(en)", viewModel.GesamtText);
        }
    }
}
