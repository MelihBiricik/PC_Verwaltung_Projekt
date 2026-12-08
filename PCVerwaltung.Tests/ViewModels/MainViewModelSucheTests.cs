using System;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class MainViewModelSucheTests : IDisposable
    {
        private readonly MainViewModel _sut;
        private readonly Func<Ansicht, object> _factory = a => a;

        public MainViewModelSucheTests()
        {
            App.Kunden.Clear();
            App.Rechnungen.Clear();
            App.Angebote.Clear();
            App.Mahnungen.Clear();
            App.CPUs.Clear();

            _sut = new MainViewModel(_factory);
        }

        public void Dispose()
        {
            App.Kunden.Clear();
            App.Rechnungen.Clear();
            App.Angebote.Clear();
            App.Mahnungen.Clear();
            App.CPUs.Clear();
        }

        private readonly CPU cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
        private readonly Kunde kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");

        [Fact]
        public void KurzerSuchbegriff_ZeigtKeineTrefferliste()
        {
            // Arrange
            _sut.Suchbegriff = "A";

            // Act & Assert
            Assert.False(_sut.IstTrefferlisteOffen);
            Assert.Empty(_sut.Treffergruppen);
        }

        [Fact]
        public void Suchbegriff_GruppiertTrefferNachArt()
        {
            // Arrange
            App.CPUs.Add(cpu);
            App.Kunden.Add(kunde);
            _sut.Suchbegriff = "5600X";

            // Act & Assert
            Assert.Single(_sut.Treffergruppen);
            var group = _sut.Treffergruppen[0];
            Assert.Equal("Teile", group.Titel);
            Assert.Single(group.Treffer);
            Assert.True(_sut.HatTreffer);
            Assert.True(_sut.IstTrefferlisteOffen);
        }

        [Fact]
        public void KeineTreffer_ZeigtHinweis()
        {
            // Arrange
            _sut.Suchbegriff = "gibtesnicht";

            // Act & Assert
            Assert.True(_sut.KeineTrefferSichtbar);
        }

        [Fact]
        public void TrefferOeffnen_OeffnetZielansichtUndMeldetDatensatz()
        {
            // Arrange
            App.CPUs.Add(cpu);
            _sut.Suchbegriff = "5600X";
            var treffer = _sut.Treffergruppen[0].Treffer[0];

            object? gemeldeteAnsicht = null;
            object? gemeldeterDatensatz = null;
            _sut.DatensatzAuswahlAngefordert += (a, d) => { gemeldeteAnsicht = a; gemeldeterDatensatz = d; };

            // Act
            _sut.TrefferOeffnenCommand.Execute(treffer);

            // Assert
            Assert.Equal(Ansicht.Lager, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.Lager, gemeldeteAnsicht);
            Assert.Same(cpu, gemeldeterDatensatz);
            Assert.Equal("", _sut.Suchbegriff);
        }

        [Fact]
        public void SucheLeeren_LeertSuchbegriff()
        {
            // Arrange
            _sut.Suchbegriff = "Test";

            // Act
            _sut.SucheLeerenCommand.Execute(null);

            // Assert
            Assert.Equal("", _sut.Suchbegriff);
        }

        [Fact]
        public void SucheAufklappen_OeffnetNavigationUndFordertFokusAn()
        {
            // Arrange
            _sut.IstNavigationOffen = false;
            bool fokus = false;
            _sut.SuchfeldFokusAngefordert += () => fokus = true;

            // Act
            _sut.SucheAufklappenCommand.Execute(null);

            // Assert
            Assert.True(_sut.IstNavigationOffen);
            Assert.True(fokus);
        }
    }
}
