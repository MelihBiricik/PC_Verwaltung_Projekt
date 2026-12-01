using System.Collections.ObjectModel;
using System.Globalization;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class PcBuilderViewModelTests
    {
        private sealed class Aufbau
        {
            public required PcBuilderViewModel Vm { get; init; }
            public required ObservableCollection<PC> PcListe { get; init; }
            public required List<(string Titel, string Text)> Meldungen { get; init; }
        }

        private static Aufbau NeuerAufbau()
        {
            var pcListe = new ObservableCollection<PC>();
            var meldungen = new List<(string Titel, string Text)>();
            var vm = new PcBuilderViewModel(
                new ObservableCollection<Case> { new Case("Fractal", "Define", 0m, 100m, Formfaktor.ATX) },
                new ObservableCollection<CPU> { new CPU("AMD", "Ryzen", 0m, 200m, 3.5, SockelTyp.AM5) },
                new ObservableCollection<Mainboard> { new Mainboard("ASUS", "Prime", 0m, 150m, Formfaktor.ATX, SockelTyp.AM5, RamTyp.DDR5, 4) },
                new ObservableCollection<Ram> { new Ram("G.Skill", "Trident", 0m, 50m, 32, RamTyp.DDR5, 6000, 2) },
                new ObservableCollection<SSD> { new SSD("Samsung", "980", 0m, 80m, 1000, SsdSchnittstelle.NVMe) },
                new ObservableCollection<Netzteil> { new Netzteil("Corsair", "RM750", 0m, 120m, 750, Effizienz.Gold) },
                pcListe);
            vm.PcName = "Test-PC";
            vm.MeldungAnzeigen += (titel, text) =>
            {
                meldungen.Add((titel, text));
                return Task.CompletedTask;
            };
            return new Aufbau { Vm = vm, PcListe = pcListe, Meldungen = meldungen };
        }

        [Fact]
        public void Konstruktor_WaehltErsteElementeVorUndBerechnetGesamtpreis()
        {
            var vm = NeuerAufbau().Vm;

            Assert.NotNull(vm.AusgewaehltesGehaeuse);
            Assert.NotNull(vm.AusgewaehlteCpu);
            Assert.NotNull(vm.AusgewaehltesMainboard);
            Assert.NotNull(vm.AusgewaehlterRam);
            Assert.NotNull(vm.AusgewaehlteSsd);
            Assert.NotNull(vm.AusgewaehltesNetzteil);
            Assert.Equal($"Gesamtpreis: {700m:F2} €", vm.GesamtpreisText);
        }

        [Fact]
        public void Montagepauschale_WirdZumGesamtpreisAddiert()
        {
            var vm = NeuerAufbau().Vm;
            vm.MontagepauschaleText = 49.90m.ToString(CultureInfo.CurrentCulture);

            Assert.Equal($"Gesamtpreis: {749.90m:F2} €", vm.GesamtpreisText);
        }

        [Fact]
        public void UngueltigePauschale_LeertGesamtpreis()
        {
            var vm = NeuerAufbau().Vm;
            vm.MontagepauschaleText = "abc";

            Assert.Equal("", vm.GesamtpreisText);
        }

        [Fact]
        public void PauschaleAendern_LoestPropertyChangedFuerGesamtpreisAus()
        {
            var vm = NeuerAufbau().Vm;
            var geaendert = new List<string?>();
            vm.PropertyChanged += (_, e) => geaendert.Add(e.PropertyName);

            vm.MontagepauschaleText = 10m.ToString(CultureInfo.CurrentCulture);

            Assert.Contains(nameof(PcBuilderViewModel.GesamtpreisText), geaendert);
        }

        [Fact]
        public async Task Speichern_MitGueltigerAuswahl_FuegtPcHinzu()
        {
            var a = NeuerAufbau();
            await a.Vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Single(a.PcListe);
            Assert.Equal("Gespeichert", Assert.Single(a.Meldungen).Titel);
        }

        [Fact]
        public async Task Speichern_OhneName_MeldetNameFehlt()
        {
            var a = NeuerAufbau();
            a.Vm.PcName = "  ";
            await a.Vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Empty(a.PcListe);
            Assert.Equal("Name fehlt", Assert.Single(a.Meldungen).Titel);
        }

        [Fact]
        public async Task Speichern_OhneGehaeuse_MeldetUnvollstaendig()
        {
            var a = NeuerAufbau();
            a.Vm.AusgewaehltesGehaeuse = null;

            await a.Vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Empty(a.PcListe);
            Assert.Equal("Auswahl unvollständig", Assert.Single(a.Meldungen).Titel);
        }

        [Fact]
        public async Task Speichern_MitUngueltigerPauschale_MeldetFehler()
        {
            var a = NeuerAufbau();
            a.Vm.MontagepauschaleText = "abc";

            await a.Vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Empty(a.PcListe);
            Assert.Equal("Montagepauschale ungültig", Assert.Single(a.Meldungen).Titel);
        }

        [Fact]
        public async Task Speichern_MitInkompatiblerCpu_MeldetInkompatibel()
        {
            var a = NeuerAufbau();
            a.Vm.AusgewaehlteCpu = new CPU("Intel", "i5", 0m, 150m, 3.0, SockelTyp.LGA1700);

            await a.Vm.SpeichernCommand.ExecuteAsync(null);

            Assert.Empty(a.PcListe);
            Assert.Equal("Inkompatibel", Assert.Single(a.Meldungen).Titel);
        }
    }
}
