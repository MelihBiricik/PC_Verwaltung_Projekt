using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using CommunityToolkit.Mvvm.Input;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class LagerViewModelTests : System.IDisposable
    {
        private LagerViewModel _vm;

        private readonly System.Action _urspruenglicheSpeicheraktion = Lagerbuchung.Speicheraktion;

    public void Dispose()
    {
        Lagerbuchung.Speicheraktion = _urspruenglicheSpeicheraktion;
    }

    public LagerViewModelTests()
        {
            Lagerbuchung.Speicheraktion = () => { };
            InitializeViewModel();
        }

        private void InitializeViewModel()
        {
            var cases = new ObservableCollection<Case>();
            var cpus = new ObservableCollection<CPU>();
            var mainboards = new ObservableCollection<Mainboard>();
            var rams = new ObservableCollection<Ram>();
            var ssds = new ObservableCollection<SSD>();
            var netzteile = new ObservableCollection<Netzteil>();

            _vm = new LagerViewModel(cases, cpus, mainboards, rams, ssds, netzteile);

            var cpu1 = new CPU("AMD", "5600X", 100m, 199m, 3.7, SockelTyp.AM4, null, 3, mindestbestand: 2);
            var cpu2 = new CPU("AMD", "7700", 50m, 100m, 3.5, SockelTyp.AM4, null, 2, mindestbestand: 5);

            cpus.Add(cpu1);
            cpus.Add(cpu2);
        }

        [Fact]
        public void Zeilen_Contains_All_Parts_Typ_CPU()
        {
            Assert.Equal(2, _vm.Zeilen.Count);
            Assert.All(_vm.Zeilen, line => Assert.Equal("CPU", line.Typ));
        }

        [Fact]
        public void Filter_GewaehlterTyp_SSD_Gives_0_Rows_CPU_Gives_All()
        {
            _vm.GewaehlterTyp = "SSD";
            Assert.Empty(_vm.Zeilen);

            _vm.GewaehlterTyp = "CPU";
            Assert.Equal(2, _vm.Zeilen.Count);
        }

        [Fact]
        public void Suchtext_5600_Filters_By_Name()
        {
            _vm.Suchtext = "7700";
            Assert.Single(_vm.Zeilen);
            Assert.Contains("7700", _vm.Zeilen[0].Bezeichnung);
        }

        [Fact]
        public void Lagerwert_Calculation()
        {
            // 100 * 3 + 50 * 2 = 300 + 100 = 400
            Assert.Equal(400m, _vm.GesamtLagerwert);
            Assert.Equal(400m, _vm.LagerwertJeTyp.Single(t => t.Typ == "CPU").Wert);
        }

        [Fact]
        public void AnzahlUnterMindestbestand_Check()
        {
            Assert.Equal(1, _vm.AnzahlUnterMindestbestand);
            Assert.Equal("1 Teile unter Mindestbestand", _vm.HinweisText);
        }

        [Fact]
        public async Task Zubuchen_Increases_Bestand_And_Creates_Movement()
        {
            var part = _vm.Zeilen[0].Teil as CPU;
            var oldBestand = part.Bestand;
            var partId = part.Id;

            _vm.AusgewaehlteZeile = _vm.Zeilen[0];

            int? result = null;
            _vm.ZahlAbfragen += (t, x) =>
            {
                result = 4;
                return Task.FromResult<int?>(4);
            };

            await ((IAsyncRelayCommand)_vm.ZubuchenCommand).ExecuteAsync(null);

            Assert.Equal(oldBestand + 4, part.Bestand);
            Assert.Equal(4, result);

            var movement = App.Lagerbewegungen.FirstOrDefault(m => m.KomponenteId == partId && m.Menge == 4 && m.Grund == Lagergrund.Zubuchung);
            Assert.NotNull(movement);
        }

        [Fact]
        public async Task Korrigieren_Without_Comment_Blocks_And_Records_Message()
        {
            var part = _vm.Zeilen[1].Teil as CPU;
            var oldBestand = part.Bestand;
            var partId = part.Id;

            _vm.AusgewaehlteZeile = _vm.Zeilen[1];

            string message = null;
            _vm.MeldungAnzeigen += (t, m) => { message = m; return Task.CompletedTask; };

            _vm.KorrekturAbfragen += (t, x) => Task.FromResult<(int Bestand, string Bemerkung)?>((9, " "));

            await ((IAsyncRelayCommand)_vm.KorrigierenCommand).ExecuteAsync(null);

            Assert.Equal(oldBestand, part.Bestand);
            Assert.NotNull(message);
        }

        [Fact]
        public async Task Korrigieren_With_Comment_Changes_Bestand_And_Creates_Movement()
        {
            var part = _vm.Zeilen[1].Teil as CPU;
            var oldBestand = part.Bestand;
            var partId = part.Id;

            _vm.AusgewaehlteZeile = _vm.Zeilen[1];

            _vm.KorrekturAbfragen += (t, x) => Task.FromResult<(int Bestand, string Bemerkung)?>((9, "Inventur"));

            await ((IAsyncRelayCommand)_vm.KorrigierenCommand).ExecuteAsync(null);

            Assert.Equal(9, part.Bestand);

            var movement = App.Lagerbewegungen.FirstOrDefault(m => m.KomponenteId == partId && m.Menge == (9 - oldBestand) && m.Grund == Lagergrund.Korrektur);
            Assert.NotNull(movement);
        }
    }
}
