using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class AlleListenViewModelTests : IDisposable
    {
        private readonly AlleListenViewModel _vm;
        private readonly List<Case> _createdCases = new List<Case>();

        public AlleListenViewModelTests()
        {
            _vm = new AlleListenViewModel();
        }

        public void Dispose()
        {
            // Alle erstellten Cases aus App.Cases entfernen
            foreach (var c in _createdCases)
            {
                App.Cases.Remove(c);
            }
            _createdCases.Clear();

            // Trennen() aufrufen
            _vm.Trennen();
        }

        private Case CreateCase(string hersteller, string modell, decimal preis, Formfaktor formfaktor)
        {
            var c = new Case(hersteller, modell, preis, formfaktor);
            App.Cases.Add(c);
            _createdCases.Add(c);
            return c;
        }

        [Fact]
        public async Task Suchtext_FiltertAnzeige()
        {
            // Arrange
            CreateCase("Alpha", "X1", 100m, Formfaktor.ATX);
            CreateCase("Beta", "Y2", 200m, Formfaktor.MicroATX);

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
            var receivedTitle = string.Empty;
            _vm.MeldungAnzeigen += async (t, m) => { receivedTitle = t; await Task.CompletedTask; };

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Löschen", receivedTitle);
        }

        [Fact]
        public async Task Loeschen_MitBestaetigungNein_BehaeltEintrag()
        {
            // Arrange
            var testCase = CreateCase("Test", "T1", 50m, Formfaktor.ATX);
            _vm.AusgewaehltesGehaeuse = testCase;

            _vm.BestaetigungAnfordern += async (t, m) => await Task.FromResult(false);

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.True(App.Cases.Contains(testCase));
        }

        [Fact]
        public async Task Loeschen_MitBestaetigungJa_EntferntEintrag()
        {
            // Arrange
            var testCase = CreateCase("Test", "T2", 60m, Formfaktor.MicroATX);
            _vm.AusgewaehltesGehaeuse = testCase;

            _vm.BestaetigungAnfordern += async (t, m) => await Task.FromResult(true);

            // Act
            await _vm.LoeschenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.False(App.Cases.Contains(testCase));
        }

        [Fact]
        public async Task Bearbeiten_OhneAuswahl_ZeigtMeldung()
        {
            // Arrange
            var receivedTitle = string.Empty;
            _vm.MeldungAnzeigen += async (t, m) => { receivedTitle = t; await Task.CompletedTask; };

            // Act
            await _vm.BearbeitenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Bearbeiten", receivedTitle);
        }

        [Fact]
        public async Task Bearbeiten_MitAuswahl_LoestBearbeitenAngefordertAus()
        {
            // Arrange
            var testCase = CreateCase("Test", "T3", 70m, Formfaktor.ATX);
            _vm.AusgewaehltesGehaeuse = testCase;

            Case? replacementCase = null;
            _vm.BearbeitenAngefordert += (entry, replaceAction) =>
            {
                replacementCase = entry as Case;
                var newCase = new Case("Neu", "N1", 80m, Formfaktor.MicroATX);
                replaceAction(newCase);
                _createdCases.Add(newCase); // Für Dispose tracken
            };

            // Act
            await _vm.BearbeitenGehaeuseCommand.ExecuteAsync(null);

            // Assert
            Assert.NotNull(replacementCase);
            Assert.Equal(testCase, replacementCase);
            Assert.Contains(App.Cases, c => c.Hersteller == "Neu");
            Assert.False(App.Cases.Contains(testCase));
        }

        [Fact]
        public async Task Trennen_HebtAbonnementAuf()
        {
            // Arrange
            var testCase = CreateCase("Test", "T4", 90m, Formfaktor.ATX);
            var originalCount = _vm.Gehaeuse.Count;

            // Act
            _vm.Trennen();

            // Nach Trennen ein Case zu App.Cases hinzufügen
            var newCase = new Case("New", "N2", 100m, Formfaktor.ATX);
            App.Cases.Add(newCase);
            _createdCases.Add(newCase);

            // Assert
            Assert.Equal(originalCount, _vm.Gehaeuse.Count);
        }
    }
}
