using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using CommunityToolkit.Mvvm.Input;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class BestellungViewModelTests : IDisposable
    {
        private readonly Action _urspruenglicheSpeicheraktion = Lagerbuchung.Speicheraktion;

        public void Dispose()
        {
            Lagerbuchung.Speicheraktion = _urspruenglicheSpeicheraktion;
        }

        public BestellungViewModelTests()
        {
            App.Lieferanten.Clear();
            App.CPUs.Clear();
            App.Cases.Clear();
            App.Mainboards.Clear();
            App.Rams.Clear();
            App.SSDs.Clear();
            App.Netzteile.Clear();
            Lagerbuchung.Speicheraktion = () => { };
        }

        private readonly List<Bestellung> _gespeichert = new();

        private static CPU NeueCpu() => new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null, 2);
        private static Lieferant NeuerLieferant() => new Lieferant("Teile GmbH", "12345", "Berlin");

        private BestellungViewModel NeuesViewModel(out List<string> meldungen)
        {
            App.CPUs.Add(NeueCpu());
            var vm = new BestellungViewModel();
            var texte = new List<string>();
            meldungen = texte;
            vm.MeldungAnzeigen += (titel, msg) => { texte.Add(msg); return Task.CompletedTask; };
            vm.Gespeichert += b => _gespeichert.Add(b);
            return vm;
        }

        [Fact]
        public async Task Speichern_OhneLieferant_MeldetFehlerUndSpeichertNicht()
        {
            var vm = NeuesViewModel(out var meldungen);
            vm.AusgewaehltesTeil = vm.Teile[0];
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);
            await ((IAsyncRelayCommand)vm.SpeichernCommand).ExecuteAsync(null);

            Assert.Empty(_gespeichert);
            Assert.Contains(meldungen, m => m.Contains("Lieferant"));
        }

        [Fact]
        public async Task Speichern_OhnePositionen_MeldetFehler()
        {
            var vm = NeuesViewModel(out var meldungen);
            App.Lieferanten.Add(NeuerLieferant());
            vm.AusgewaehlterLieferant = vm.Lieferanten[0];
            await ((IAsyncRelayCommand)vm.SpeichernCommand).ExecuteAsync(null);

            Assert.Empty(_gespeichert);
            Assert.Contains(meldungen, m => m.Contains("Position"));
        }

        [Fact]
        public async Task PositionHinzufuegen_TeilWaehlen_VorbelegtEinkaufspreis()
        {
            var vm = NeuesViewModel(out var meldungen);
            vm.AusgewaehltesTeil = vm.Teile[0];

            var expectedPrice = 159m.ToString("0.00", CultureInfo.CurrentCulture);
            Assert.Equal(expectedPrice, vm.EinkaufspreisText);
        }

        [Fact]
        public async Task Gesamtbetrag_NachZweiPositionen_IstSumme()
        {
            var vm = NeuesViewModel(out var meldungen);
            vm.AusgewaehltesTeil = vm.Teile[0];
            vm.MengeText = "2";
            vm.EinkaufspreisText = "10";
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);

            vm.AusgewaehltesTeil = vm.Teile[0];
            vm.MengeText = "3";
            vm.EinkaufspreisText = "20";
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);

            Assert.Equal(80m, vm.Gesamtbetrag);
        }

        [Fact]
        public async Task PositionEntfernen_VerringertGesamtbetrag()
        {
            var vm = NeuesViewModel(out var meldungen);
            vm.AusgewaehltesTeil = vm.Teile[0];
            vm.MengeText = "2";
            vm.EinkaufspreisText = "10";
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);

            vm.AusgewaehltePosition = vm.Positionen[0];
            vm.PositionEntfernenCommand.Execute(null);

            Assert.Equal(0m, vm.Gesamtbetrag);
        }

        [Fact]
        public async Task Speichern_Gueltig_LoestGespeichertAusUndLeertFormular()
        {
            var vm = NeuesViewModel(out var meldungen);
            App.Lieferanten.Add(NeuerLieferant());
            vm.AusgewaehlterLieferant = vm.Lieferanten[0];
            vm.AusgewaehltesTeil = vm.Teile[0];
            vm.MengeText = "1";
            vm.EinkaufspreisText = "100";
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);

            await ((IAsyncRelayCommand)vm.SpeichernCommand).ExecuteAsync(null);

                        var gespeichert = Assert.Single(_gespeichert);
            Assert.Single(gespeichert.Positionen);
            Assert.Empty(vm.Positionen);
        }

        [Fact]
        public async Task PositionHinzufuegen_UngueltigeMenge_MeldetFehler()
        {
            var vm = NeuesViewModel(out var meldungen);
            vm.AusgewaehltesTeil = vm.Teile[0];
            vm.MengeText = "0";
            await ((IAsyncRelayCommand)vm.PositionHinzufuegenCommand).ExecuteAsync(null);

            Assert.Contains(meldungen, m => m.Contains("Menge"));
        }

        [Fact]
        public async Task MitTeilVorbelegen_SetztTeilUndMenge()
        {
            var vm = NeuesViewModel(out var meldungen);
            var cpu = App.CPUs[0];
            vm.MitTeilVorbelegen(cpu, 5);

            Assert.Same(cpu, vm.AusgewaehltesTeil?.Teil);
            Assert.Equal("5", vm.MengeText);
            Assert.NotEmpty(vm.EinkaufspreisText);
        }
    }
}
