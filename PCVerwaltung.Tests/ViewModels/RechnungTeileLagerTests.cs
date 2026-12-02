using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Rechnungszaehler")]
    public class RechnungTeileLagerTests
    {
        private class Zaehler
        {
            public int Anzahl;
        }

        private CPU NeueCpu(int bestand) => new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, null, bestand);

        private (RechnungViewModel vm, ObservableCollection<Rechnung> rechnungen, ObservableCollection<Kunde> kunden, Zaehler zaehler) CreateVmContext()
        {
            var zaehler = new Zaehler();
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var rechnungen = new ObservableCollection<Rechnung>();
            var pcs = new ObservableCollection<PC>();
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => zaehler.Anzahl++);
            vm.AusgewaehlterKunde = kunden[0];
            return (vm, rechnungen, kunden, zaehler);
        }

        private static void Wiederherstellen(List<Lagerbewegung> sicherung)
        {
            PCVerwaltung.App.Lagerbewegungen.Clear();
            foreach (var b in sicherung)
            {
                PCVerwaltung.App.Lagerbewegungen.Add(b);
            }
        }

        [Fact]
        public async Task Erstellen_MitAnzahl3_Bestand10_ErwartetBestand7_ZaehlerEins_EineRechnung_Lagerbewegung()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            var sicherung = PCVerwaltung.App.Lagerbewegungen.ToList();

            try
            {
            await vm.TeileRechnungErstellen(new[] { new Artikelposition(cpu, 3, 200m) });

            Assert.Equal(7, cpu.Bestand);
            Assert.Equal(1, zaehler.Anzahl);
            Assert.Single(rechnungen);
            var rechnung = rechnungen[0];
            Assert.True(PCVerwaltung.App.Lagerbewegungen.Any(b => b.Referenz == rechnung.Rechnungsnummer));
            }
            finally
            {
                Wiederherstellen(sicherung);
            }
        }

        [Fact]
        public async Task Erstellen_MitAnzahl3_Bestand2_ErwartetBestand2_ZaehlerNull_RechnungenLeer_Meldung()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(2);
            var meldungen = new List<string>();

            vm.MeldungAnzeigen += (t, x) => { meldungen.Add(x); return Task.CompletedTask; };

            await vm.TeileRechnungErstellen(new[] { new Artikelposition(cpu, 3, 200m) });

            Assert.Equal(2, cpu.Bestand);
            Assert.Equal(0, zaehler.Anzahl);
            Assert.Empty(rechnungen);
            Assert.NotEmpty(meldungen);
        }

        [Fact]
        public async Task Storno_EineTeileRechnung_ErwartetBestandZurueck_ZaehlerZwei_RechnungenZwei()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            var sicherung = PCVerwaltung.App.Lagerbewegungen.ToList();

            try
            {
            await vm.TeileRechnungErstellen(new[] { new Artikelposition(cpu, 3, 200m) });

            Assert.Single(rechnungen);
            vm.AusgewaehlteRechnung = rechnungen[0];
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(true);
            await vm.StornierenCommand.ExecuteAsync(null);

            Assert.Equal(10, cpu.Bestand);
            Assert.Equal(2, zaehler.Anzahl);
            Assert.Equal(2, rechnungen.Count);
            }
            finally
            {
                Wiederherstellen(sicherung);
            }
        }

        [Fact]
        public async Task Erstellen_ZweiPositionenGleichesTeil_UeberBestand_Blockiert()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(3);
            var sicherung = PCVerwaltung.App.Lagerbewegungen.ToList();
            vm.MeldungAnzeigen += (t, x) => Task.CompletedTask;

            try
            {
                await vm.TeileRechnungErstellen(new[] { new Artikelposition(cpu, 2, 200m), new Artikelposition(cpu, 2, 200m) });

                Assert.Equal(3, cpu.Bestand);
                Assert.Empty(rechnungen);
                Assert.Equal(0, zaehler.Anzahl);
                Assert.Equal(sicherung.Count, PCVerwaltung.App.Lagerbewegungen.Count);
            }
            finally
            {
                Wiederherstellen(sicherung);
            }
        }

        [Fact]
        public async Task Storno_ZweiPositionen_BuchtJedeExaktZurueck()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu1 = NeueCpu(10);
            var cpu2 = NeueCpu(10);
            var sicherung = PCVerwaltung.App.Lagerbewegungen.ToList();

            try
            {
                await vm.TeileRechnungErstellen(new[] { new Artikelposition(cpu1, 3, 200m), new Artikelposition(cpu2, 2, 200m) });
                Assert.Equal(7, cpu1.Bestand);
                Assert.Equal(8, cpu2.Bestand);

                vm.AusgewaehlteRechnung = rechnungen[0];
                vm.BestaetigungAnfordern += (t, x) => Task.FromResult(true);
                await vm.StornierenCommand.ExecuteAsync(null);

                Assert.Equal(10, cpu1.Bestand);
                Assert.Equal(10, cpu2.Bestand);
                var stornoNummer = rechnungen[1].Rechnungsnummer;
                var stornos = PCVerwaltung.App.Lagerbewegungen.Where(b => b.Grund == Lagergrund.Storno && b.Referenz == stornoNummer).ToList();
                Assert.Equal(2, stornos.Count);
                Assert.Contains(stornos, b => b.KomponenteId == cpu1.Id && b.Menge == 3);
                Assert.Contains(stornos, b => b.KomponenteId == cpu2.Id && b.Menge == 2);
            }
            finally
            {
                Wiederherstellen(sicherung);
            }
        }

        [Fact]
        public void Persistence_Roundtrip_RechnungDatensatz_AusModell_AusDatensatz_IstTeileRechnung_Artikelpositionen()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var cpu = NeueCpu(10);

            try
            {
                PCVerwaltung.App.Kunden.Add(kunde);
                PCVerwaltung.App.CPUs.Add(cpu);

                var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 2, 200m) });

                var datensatz = RechnungDatensatz.AusModell(rechnung);
                var rekonstruiert = Datenspeicher.RechnungAusDatensatz(datensatz);

                Assert.True(rekonstruiert.IstTeileRechnung);
                Assert.Single(rekonstruiert.Artikelpositionen);
                Assert.Equal(2, rekonstruiert.Artikelpositionen[0].Menge);
            }
            finally
            {
                PCVerwaltung.App.Kunden.Remove(kunde);
                PCVerwaltung.App.CPUs.Remove(cpu);
            }
        }

        [Fact]
        public void Verwendungspruefung_WoVerwendet_EnthaeltRechnungsnummer()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin");
            var cpu = NeueCpu(10);
            var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 2, 200m) });

            try
            {
                PCVerwaltung.App.Kunden.Add(kunde);
                PCVerwaltung.App.CPUs.Add(cpu);
                PCVerwaltung.App.Rechnungen.Add(rechnung);

                var verwendung = Verwendungspruefung.WoVerwendet(cpu);
                Assert.Contains("Rechnung " + rechnung.Rechnungsnummer, verwendung);
            }
            finally
            {
                PCVerwaltung.App.Kunden.Remove(kunde);
                PCVerwaltung.App.CPUs.Remove(cpu);
                PCVerwaltung.App.Rechnungen.Remove(rechnung);
            }
        }
    }
}
