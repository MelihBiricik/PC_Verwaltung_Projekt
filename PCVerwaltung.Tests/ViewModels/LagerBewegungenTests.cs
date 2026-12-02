using System;
using System.Collections.ObjectModel;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class LagerBewegungenTests
    {
        private static Lagerbewegung Bewegung(DateTime datum, int menge, Lagergrund grund, string teil = "CPU AMD 5600X")
        {
            return new Lagerbewegung(datum, Guid.NewGuid(), teil, menge, grund);
        }

        private static LagerViewModel NeuesViewModel()
        {
            return new LagerViewModel(
                new ObservableCollection<Case>(),
                new ObservableCollection<CPU>(),
                new ObservableCollection<Mainboard>(),
                new ObservableCollection<Ram>(),
                new ObservableCollection<SSD>(),
                new ObservableCollection<Netzteil>()
            );
        }

        [Fact]
        public void Filtern_Sortierung_Neueste_Zuerst()
        {
            // Arrange
            var items = new[]
            {
                Bewegung(new DateTime(2026, 12, 01), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 03), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), 1, Lagergrund.Rechnung)
            };

            // Act
            var result = LagerViewModel.Filtern(items, null, "Alle", "Alle", null, null);

            // Assert
            Assert.Equal(3, result.Count());
            Assert.Equal(new DateTime(2026, 12, 03), result.First().Datum);
            Assert.Equal(new DateTime(2026, 12, 02), result.Skip(1).First().Datum);
            Assert.Equal(new DateTime(2026, 12, 01), result.Last().Datum);
        }

        [Fact]
        public void Filtern_Suchtext_Match()
        {
            // Arrange
            var items = new[] { Bewegung(new DateTime(2026, 12, 02), 5, Lagergrund.Rechnung, "Mainboard ASUS") };

            // Act
            var result = LagerViewModel.Filtern(items, "mainboard", "Alle", "Alle", null, null);

            // Assert
            Assert.Single(result);
            Assert.Equal("Mainboard ASUS", result.First().Teilbezeichnung);
        }

        [Fact]
        public void Filtern_Typ_Zugang_vs_Abgang()
        {
            // Arrange
            var items = new[]
            {
                Bewegung(new DateTime(2026, 12, 02), 5, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), -2, Lagergrund.Rechnung)
            };

            // Act
            var zugangResult = LagerViewModel.Filtern(items, null, "Zugang", "Alle", null, null);
            var abgangResult = LagerViewModel.Filtern(items, null, "Abgang", "Alle", null, null);

            // Assert
            Assert.Single(zugangResult);
            Assert.Equal(5, zugangResult.First().Menge);
            Assert.Single(abgangResult);
            Assert.Equal(-2, abgangResult.First().Menge);
        }

        [Fact]
        public void Filtern_Grund()
        {
            // Arrange
            var items = new[]
            {
                Bewegung(new DateTime(2026, 12, 02), 5, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), 5, Lagergrund.Storno)
            };

            // Act
            var result = LagerViewModel.Filtern(items, null, "Alle", "Rechnung", null, null);

            // Assert
            Assert.Single(result);
            Assert.Equal(Lagergrund.Rechnung, result.First().Grund);
        }

        [Fact]
        public void Filtern_Zeitraum_Inklusiv()
        {
            // Arrange
            var items = new[]
            {
                Bewegung(new DateTime(2026, 12, 01), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 03), 1, Lagergrund.Rechnung)
            };

            // Act
            var von = new DateTime(2026, 12, 02);
            var bis = new DateTime(2026, 12, 02);
            var result = LagerViewModel.Filtern(items, null, "Alle", "Alle", von, bis);

            // Assert
            Assert.Single(result);
            Assert.Equal(von, result.First().Datum);
        }

        [Fact]
        public void Filtern_Kombiniert()
        {
            // Arrange
            var items = new[]
            {
                Bewegung(new DateTime(2026, 12, 01), 5, Lagergrund.Rechnung, "Mainboard"),
                Bewegung(new DateTime(2026, 12, 02), -2, Lagergrund.Rechnung, "RAM")
            };

            // Act
            var result = LagerViewModel.Filtern(items, "ram", "Abgang", "Rechnung", new DateTime(2026, 12, 02), new DateTime(2026, 12, 02));

            // Assert
            Assert.Single(result);
            Assert.Equal(-2, result.First().Menge);
            Assert.Equal("RAM", result.First().Teilbezeichnung);
        }

        [Fact]
        public void BewegungenVerbinden_Neueste_Zuerst()
        {
            // Arrange
            var vm = NeuesViewModel();
            var liste = new ObservableCollection<Lagerbewegung>
            {
                Bewegung(new DateTime(2026, 12, 01), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 03), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), 1, Lagergrund.Rechnung)
            };
            vm.BewegungenVerbinden(liste);

            // Assert
            Assert.Equal(3, vm.Bewegungen.Count);
            Assert.Equal(new DateTime(2026, 12, 03), vm.Bewegungen[0].Datum);
            Assert.Equal(new DateTime(2026, 12, 02), vm.Bewegungen[1].Datum);
            Assert.Equal(new DateTime(2026, 12, 01), vm.Bewegungen[2].Datum);
        }

        [Fact]
        public void Hinzufuegen_Element_Liste_Neuobeliefert()
        {
            // Arrange
            var vm = NeuesViewModel();
            var liste = new ObservableCollection<Lagerbewegung>
            {
                Bewegung(new DateTime(2026, 12, 01), 1, Lagergrund.Rechnung)
            };
            vm.BewegungenVerbinden(liste);

            // Act
            var newItem = Bewegung(new DateTime(2026, 12, 03), 1, Lagergrund.Rechnung);
            liste.Add(newItem);

            // Assert
            Assert.Equal(2, vm.Bewegungen.Count);
            Assert.Equal(new DateTime(2026, 12, 03), vm.Bewegungen[0].Datum);
            Assert.Equal(new DateTime(2026, 12, 01), vm.Bewegungen[1].Datum);
        }

        [Fact]
        public void FilternNachTyp_Abgang_Nur_NegativeMenge()
        {
            // Arrange
            var vm = NeuesViewModel();
            var liste = new ObservableCollection<Lagerbewegung>
            {
                Bewegung(new DateTime(2026, 12, 01), 5, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), -2, Lagergrund.Rechnung)
            };
            vm.BewegungenVerbinden(liste);

            // Act
            vm.BewegungsTyp = "Abgang";

            // Assert
            Assert.Single(vm.Bewegungen);
            Assert.Equal(-2, vm.Bewegungen[0].Menge);
        }

        [Fact]
        public void FilternNachZeitraum_AeltereEntfernt()
        {
            // Arrange
            var vm = NeuesViewModel();
            var liste = new ObservableCollection<Lagerbewegung>
            {
                Bewegung(new DateTime(2026, 12, 01), 1, Lagergrund.Rechnung),
                Bewegung(new DateTime(2026, 12, 02), 1, Lagergrund.Rechnung)
            };
            vm.BewegungenVerbinden(liste);

            // Act
            vm.BewegungenVon = new DateTimeOffset(new DateTime(2026, 12, 02));

            // Assert
            Assert.Single(vm.Bewegungen);
            Assert.Equal(new DateTime(2026, 12, 02), vm.Bewegungen[0].Datum);
        }
    }
}
