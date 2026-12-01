using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Rechnungszaehler")]
    public class AlleListenViewModelTests : IDisposable
    {
        private readonly AlleListenViewModel _vm;
        private readonly List<Case> _erstellteGehaeuse = new List<Case>();

        public AlleListenViewModelTests()
        {
            _vm = new AlleListenViewModel();
        }

        public void Dispose()
        {
            // Alle erstellten Cases aus App.Cases entfernen
            foreach (var c in _erstellteGehaeuse)
            {
                App.Cases.Remove(c);
            }
            _erstellteGehaeuse.Clear();

            // Trennen() aufrufen
            _vm.Trennen();
        }

        private Case GehaeuseErstellen(string hersteller, string modell, decimal preis, Formfaktor formfaktor)
        {
            var c = new Case(hersteller, modell, 0m, preis, formfaktor);
            App.Cases.Add(c);
            _erstellteGehaeuse.Add(c);
            return c;
        }

        [Fact]
        public void Suchtext_FiltertAnzeige()
        {
            // Arrange
            GehaeuseErstellen("Alpha", "X1", 100m, Formfaktor.ATX);
            GehaeuseErstellen("Beta", "Y2", 200m, Formfaktor.MicroATX);

            // Act
            _vm.GehaeuseSuchtext = "alpha";

            // Assert
            Assert.Single(_vm.Gehaeuse);
            Assert.Contains(_vm.Gehaeuse, c => c.Hersteller == "Alpha");
            Assert.DoesNotContain(_vm.Gehaeuse, c => c.Hersteller == "Beta");
        }

        [Fact]
        public async Task Loeschen_OhneAuswahl_ZeigtMeldung()
        {
            // Arrange
            var empfangenerTitel = string.Empty;
            _vm.MeldungAnzeigen += (t, m) => { empfangenerTitel = t; return Task.CompletedTask; };

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Löschen", empfangenerTitel);
        }

        [Fact]
        public async Task Loeschen_MitBestaetigungNein_BehaeltEintrag()
        {
            // Arrange
            var testGehaeuse = GehaeuseErstellen("Test", "T1", 50m, Formfaktor.ATX);
            _vm.AusgewaehltesGehaeuse = testGehaeuse;

            _vm.BestaetigungAnfordern += (t, m) => Task.FromResult(false);

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.Contains(testGehaeuse, App.Cases);
        }

        [Fact]
        public async Task Loeschen_MitBestaetigungJa_EntferntEintrag()
        {
            // Arrange
            var testGehaeuse = GehaeuseErstellen("Test", "T2", 60m, Formfaktor.MicroATX);
            _vm.AusgewaehltesGehaeuse = testGehaeuse;

            _vm.BestaetigungAnfordern += (t, m) => Task.FromResult(true);

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.DoesNotContain(testGehaeuse, App.Cases);
        }

        [Fact]
        public async Task Bearbeiten_OhneAuswahl_ZeigtMeldung()
        {
            // Arrange
            var empfangenerTitel = string.Empty;
            _vm.MeldungAnzeigen += (t, m) => { empfangenerTitel = t; return Task.CompletedTask; };

            // Act
            await _vm.BearbeitenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Bearbeiten", empfangenerTitel);
        }

        [Fact]
        public async Task Bearbeiten_MitAuswahl_LoestBearbeitenAngefordertAus()
        {
            // Arrange
            var testGehaeuse = GehaeuseErstellen("Test", "T3", 70m, Formfaktor.ATX);
            _vm.AusgewaehltesGehaeuse = testGehaeuse;

            Case? ersatzGehaeuse = null;
            _vm.BearbeitenAngefordert += (entry, replaceAction) =>
            {
                ersatzGehaeuse = entry as Case;
                var neuesGehaeuse = new Case("Neu", "N1", 0m, 80m, Formfaktor.MicroATX);
                replaceAction(neuesGehaeuse);
                _erstellteGehaeuse.Add(neuesGehaeuse); // Für Dispose tracken
            };

            // Act
            await _vm.BearbeitenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.NotNull(ersatzGehaeuse);
            Assert.Equal(testGehaeuse, ersatzGehaeuse);
            Assert.Contains(App.Cases, c => c.Hersteller == "Neu");
            Assert.DoesNotContain(testGehaeuse, App.Cases);
        }

        [Fact]
        public void Trennen_HebtAbonnementAuf()
        {
            // Arrange
            var testGehaeuse = GehaeuseErstellen("Test", "T4", 90m, Formfaktor.ATX);
            var urspruenglicheAnzahl = _vm.Gehaeuse.Count;

            // Act
            _vm.Trennen();

            // Nach Trennen ein Case zu App.Cases hinzufügen
            var neuesGehaeuse = new Case("Neu", "N2", 0m, 100m, Formfaktor.ATX);
            App.Cases.Add(neuesGehaeuse);
            _erstellteGehaeuse.Add(neuesGehaeuse);

            // Assert
            Assert.Equal(urspruenglicheAnzahl, _vm.Gehaeuse.Count);
        }
    }
}
