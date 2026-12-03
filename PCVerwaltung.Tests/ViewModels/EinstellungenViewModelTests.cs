using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class EinstellungenViewModelTests
    {
        [Fact]
        public async Task Datenordner_Erwartet_Den_Konstruktorwert()
        {
            // Arrange
            string expectedDatenordner = "TestDatenordner";
            var vm = new EinstellungenViewModel(expectedDatenordner, () => { }, () => { }, _ => { });

            // Act
            string actualDatenordner = vm.Datenordner;

            // Assert
            Assert.Equal(expectedDatenordner, actualDatenordner);
        }

        [Fact]
        public async Task DemoDatenLaden_WirdNichtAufgerufen_WennBestaetigungFalsch()
        {
            // Arrange
            int demoAufrufe = 0;
            List<string> meldungen = new List<string>();
            string datenordner = "Test";

            var vm = new EinstellungenViewModel(
                datenordner,
                () => demoAufrufe++,
                () => { },
                _ => { }
            );

            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(false);
            vm.MeldungAnzeigen += (t, x) => { meldungen.Add(x); return Task.CompletedTask; };

            // Act
            await vm.DemoDatenLadenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(0, demoAufrufe);
            Assert.Empty(meldungen);
        }

        [Fact]
        public async Task DemoDatenLaden_WirdAufgerufen_Einmal_MeldungAnzeigen()
        {
            // Arrange
            int demoAufrufe = 0;
            List<string> meldungen = new List<string>();
            string datenordner = "Test";

            var vm = new EinstellungenViewModel(
                datenordner,
                () => demoAufrufe++,
                () => { },
                _ => { }
            );

            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(true);
            vm.MeldungAnzeigen += (t, x) => { meldungen.Add(x); return Task.CompletedTask; };

            // Act
            await vm.DemoDatenLadenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(1, demoAufrufe);
            Assert.Contains("Demo-Daten wurden geladen.", meldungen);
        }

        [Fact]
        public async Task AlleDatenZuruecksetzen_WirdAufgerufen_Einmal_MeldungAnzeigen()
        {
            // Arrange
            int zuruecksetzenAufrufe = 0;
            List<string> meldungen = new List<string>();
            string datenordner = "Test";

            var vm = new EinstellungenViewModel(
                datenordner,
                () => { },
                () => zuruecksetzenAufrufe++,
                _ => { }
            );

            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(true);
            vm.MeldungAnzeigen += (t, x) => { meldungen.Add(x); return Task.CompletedTask; };

            // Act
            await vm.AlleDatenZuruecksetzenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(1, zuruecksetzenAufrufe);
            Assert.Contains("Alle Daten wurden zurückgesetzt.", meldungen);
        }

        [Fact]
        public async Task DemoDatenLaden_WirdNichtAufgerufen_WennKeineBestaetigungHandlerVorhanden()
        {
            // Arrange
            int demoAufrufe = 0;
            List<string> meldungen = new List<string>();
            string datenordner = "Test";

            var vm = new EinstellungenViewModel(
                datenordner,
                () => demoAufrufe++,
                () => { },
                _ => { }
            );

            // Kein BestaetigungAnfordern Event Subscriber

            // Act
            await vm.DemoDatenLadenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(0, demoAufrufe);
        }

        [Fact]
        public async Task OrdnerOeffnen_UebergebeDatenordnerAnAction()
        {
            // Arrange
            string datenordner = "TestDatenordner";
            string empfangenerOrdner = null;

            var vm = new EinstellungenViewModel(
                datenordner,
                () => { },
                () => { },
                ordner => empfangenerOrdner = ordner
            );

            // Act
            await vm.OrdnerOeffnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(datenordner, empfangenerOrdner);
        }

        [Fact]
        public async Task OrdnerOeffnen_MeldungBeiExceptionUndKeinThrow()
        {
            // Arrange
            string datenordner = "TestDatenordner";
            string exceptionMessage = "TestException";
            List<string> meldungen = new List<string>();

            var vm = new EinstellungenViewModel(
                datenordner,
                () => { },
                () => { },
                _ => throw new Exception(exceptionMessage)
            );

            vm.MeldungAnzeigen += (t, x) => { meldungen.Add(x); return Task.CompletedTask; };

            // Act & Assert - Kein Throw
            await vm.OrdnerOeffnenCommand.ExecuteAsync(null);

            Assert.Contains(exceptionMessage, meldungen);
        }
    }
}
