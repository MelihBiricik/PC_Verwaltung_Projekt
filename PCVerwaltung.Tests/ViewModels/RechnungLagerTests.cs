using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Rechnungszaehler")]
    public class RechnungLagerTests
    {
        private static PC NeuesPc(int bestand)
        {
            return new PC(
                new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX, null, bestand),
                new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, null, bestand),
                new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4, null, bestand),
                new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2, null, bestand),
                new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe, null, bestand),
                new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold, null, bestand),
                50m,
                "Test-PC"
            );
        }

        [Fact]
        public async Task Erstellen_MitAnzahl2_Bestand5_ErwartetBestand3_SaverEins()
        {
            int gespart = 0;
            var pcs = new ObservableCollection<PC> { NeuesPc(5) };
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var rechnungen = new ObservableCollection<Rechnung>();
            
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => gespart++);
            
            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            
            await vm.ErstellenCommand.ExecuteAsync(null);
            
            var pc = pcs[0];
            Assert.Equal(3, pc.Case.Bestand);
            Assert.Equal(3, pc.Cpu.Bestand);
            Assert.Equal(3, pc.Mainboard.Bestand);
            Assert.Equal(3, pc.Ram.Bestand);
            Assert.Equal(3, pc.Ssd.Bestand);
            Assert.Equal(3, pc.Netzteil.Bestand);
            
            Assert.Equal(1, gespart);
            
            Assert.Single(rechnungen);
        }

        [Fact]
        public async Task Erstellen_Bestand1_Anzahl2_NichtMöglich_Bestand1_BestandGenugMeldung()
        {
            int gespart = 0;
            var pcs = new ObservableCollection<PC> { NeuesPc(1) };
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var rechnungen = new ObservableCollection<Rechnung>();
            
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => gespart++);
            var meldungen = new List<(string, string)>();
            vm.MeldungAnzeigen += (t, x) => { meldungen.Add((t, x)); return Task.CompletedTask; };
            
            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            
            await vm.ErstellenCommand.ExecuteAsync(null);
            
            Assert.Empty(rechnungen);
            
            var pc = pcs[0];
            Assert.Equal(1, pc.Case.Bestand);
            Assert.Equal(1, pc.Cpu.Bestand);
            Assert.Equal(1, pc.Mainboard.Bestand);
            Assert.Equal(1, pc.Ram.Bestand);
            Assert.Equal(1, pc.Ssd.Bestand);
            Assert.Equal(1, pc.Netzteil.Bestand);
            
            Assert.Contains(meldungen, m => m.Item1 == "Bestand reicht nicht" && m.Item2.Contains("benötigt 2, vorhanden 1"));
        }

        [Fact]
        public async Task Stornieren_BestandWirdZurueckgesetzt()
        {
            int gespart = 0;
            var pcs = new ObservableCollection<PC> { NeuesPc(5) };
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var rechnungen = new ObservableCollection<Rechnung>();
            
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => gespart++);
            
            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            
            await vm.ErstellenCommand.ExecuteAsync(null);
            
            var pc = pcs[0];
            Assert.Equal(3, pc.Case.Bestand);
            
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(true);
            await vm.StornierenCommand.ExecuteAsync(null);
            
            Assert.Equal(5, pc.Case.Bestand);
            Assert.Equal(5, pc.Cpu.Bestand);
            Assert.Equal(5, pc.Mainboard.Bestand);
            Assert.Equal(5, pc.Ram.Bestand);
            Assert.Equal(5, pc.Ssd.Bestand);
            Assert.Equal(5, pc.Netzteil.Bestand);
        }

        [Fact]
        public void Lagerpruefung_Fehlmengen_LeerBeiGenugBestand()
        {
            var pcs = new ObservableCollection<PC> { NeuesPc(5) };
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var rechnungen = new ObservableCollection<Rechnung>();
            
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => { });
            
            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            
            var fehlmengen = Lagerpruefung.Fehlmengen(pcs[0], 2);
            Assert.Empty(fehlmengen);
        }
    }
}
