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
    [Collection("Lagerbuch")]
    public class RechnungTeileEingabeTests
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
            vm.IstTeileModus = true;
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
        public async Task Hinzufuegen_ZweiMalGleichesTeil_SummiertMenge()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            vm.TeileQuelleSetzen(() => new Komponente[] { cpu });

            vm.AusgewaehltesTeil = vm.Teilauswahl[0];
            vm.TeileMenge = 2;
            vm.PositionHinzufuegenCommand.Execute(null);

            Assert.Single(vm.ArtikelPositionen);
            Assert.Equal(2, vm.ArtikelPositionen[0].Menge);

            vm.TeileMenge = 3;
            vm.PositionHinzufuegenCommand.Execute(null);

            Assert.Single(vm.ArtikelPositionen);
            Assert.Equal(5, vm.ArtikelPositionen[0].Menge);
            Assert.Equal(1000m, vm.TeileSumme);
        }

        [Fact]
        public async Task Hinzufuegen_ZweiTeile_SummeStimmt()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu1 = NeueCpu(10);
            var cpu2 = new CPU("Intel", "13600K", 0m, 250m, 5.1, SockelTyp.LGA1700, null, 5);
            vm.TeileQuelleSetzen(() => new Komponente[] { cpu1, cpu2 });

            vm.AusgewaehltesTeil = vm.Teilauswahl[0];
            vm.TeileMenge = 2;
            vm.PositionHinzufuegenCommand.Execute(null);

            vm.AusgewaehltesTeil = vm.Teilauswahl[1];
            vm.TeileMenge = 3;
            vm.PositionHinzufuegenCommand.Execute(null);

            Assert.Equal(2, vm.ArtikelPositionen.Count);
            Assert.Equal(2, vm.ArtikelPositionen[0].Menge);
            Assert.Equal(3, vm.ArtikelPositionen[1].Menge);
            Assert.Equal(1150m, vm.TeileSumme);
        }

        [Fact]
        public async Task Entfernen_EntferntPosition()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            vm.TeileQuelleSetzen(() => new Komponente[] { cpu });

            vm.AusgewaehltesTeil = vm.Teilauswahl[0];
            vm.TeileMenge = 2;
            vm.PositionHinzufuegenCommand.Execute(null);

            Assert.Single(vm.ArtikelPositionen);

            vm.AusgewaehltePosition = vm.ArtikelPositionen[0];
            vm.PositionEntfernenCommand.Execute(null);

            Assert.Empty(vm.ArtikelPositionen);
        }

        [Fact]
        public void Umschalten_IstTeileModusTrue_IstPcModusFalse_und_zurueck()
        {
            var (vm, _, _, _) = CreateVmContext();
            vm.IstTeileModus = false;

            Assert.True(vm.IstPcModus);
            Assert.False(vm.IstTeileModus);

            vm.IstTeileModus = true;
            Assert.True(vm.IstTeileModus);
            Assert.False(vm.IstPcModus);

            vm.IstPcModus = true;
            Assert.False(vm.IstTeileModus);
            Assert.True(vm.IstPcModus);
        }

        [Fact]
        public async Task KannErstellen_OhnePositionen_False_MitPosition_True()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            vm.TeileQuelleSetzen(() => new Komponente[] { cpu });

            Assert.False(vm.KannErstellen);
            Assert.NotEmpty(vm.ErstellenHinweis);

            vm.AusgewaehltesTeil = vm.Teilauswahl[0];
            vm.TeileMenge = 1;
            vm.PositionHinzufuegenCommand.Execute(null);

            Assert.True(vm.KannErstellen);
            Assert.Equal("Speichern (Strg+S / Cmd+S)", vm.ErstellenHinweis);
        }

        [Fact]
        public async Task Erstellen_Teilemodus_GleichesTeilZweiMal_BestandSinkt_PositionenLeer()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            var sicherung = PCVerwaltung.App.Lagerbewegungen.ToList();

            try
            {
                vm.TeileQuelleSetzen(() => new Komponente[] { cpu });
                vm.AusgewaehltesTeil = vm.Teilauswahl[0];
                vm.TeileMenge = 3;
                vm.PositionHinzufuegenCommand.Execute(null);

                vm.AusgewaehltesTeil = vm.Teilauswahl[0];
                vm.TeileMenge = 2;
                vm.PositionHinzufuegenCommand.Execute(null);

                Assert.Single(vm.ArtikelPositionen);

                await vm.ErstellenCommand.ExecuteAsync(null);

                Assert.Equal(5, cpu.Bestand);
                Assert.Single(rechnungen);
                Assert.True(rechnungen[0].IstTeileRechnung);
                Assert.Empty(vm.ArtikelPositionen);
            }
            finally
            {
                Wiederherstellen(sicherung);
            }
        }

        [Fact]
        public async Task Anzeige_EnthaeltBestand()
        {
            var (vm, rechnungen, kunden, zaehler) = CreateVmContext();
            var cpu = NeueCpu(10);
            vm.TeileQuelleSetzen(() => new Komponente[] { cpu });

            Assert.Contains("Bestand 10", vm.Teilauswahl[0].Anzeige);
        }
    }
}
