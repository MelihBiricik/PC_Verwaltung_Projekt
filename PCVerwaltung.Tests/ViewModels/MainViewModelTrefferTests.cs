using System;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Lagerbuch")]
    public class MainViewModelTrefferTests : IDisposable
    {
        private readonly MainViewModel _sut;

        public MainViewModelTrefferTests()
        {
            ClearAllCollections();
            _sut = new MainViewModel(a => a);
        }

        public void Dispose()
        {
            ClearAllCollections();
        }

        private void ClearAllCollections()
        {
            App.Kunden.Clear();
            App.Rechnungen.Clear();
            App.Bestellungen.Clear();
            App.Lieferanten.Clear();
            App.PCs.Clear();
            App.Angebote.Clear();
            App.Mahnungen.Clear();
        }

        protected (object? Ansicht, object? Datensatz) Oeffnen(string begriff, Suchart art)
        {
            _sut.Suchbegriff = begriff;
            
            (object? Ansicht, object? Datensatz) captured = (null, null);
            _sut.DatensatzAuswahlAngefordert += (ansicht, datensatz) =>
            {
                captured.Ansicht = ansicht;
                captured.Datensatz = datensatz;
            };

            var treffer = _sut.Treffergruppen
                .SelectMany(g => g.Treffer)
                .FirstOrDefault(t => t.Art == art);
            
            _sut.TrefferOeffnenCommand.Execute(treffer);

            return captured;
        }

        [Fact]
        public void Kunde_Berlin_Sucht_KundenListe()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
            App.Kunden.Add(kunde);

            var (ansicht, datensatz) = Oeffnen("Berlin", Suchart.Kunde);

            Assert.Equal(Ansicht.KundenListe, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.KundenListe, ansicht);
            Assert.Same(kunde, datensatz);
        }

        [Fact]
        public void Lieferant_Hamburg_Sucht_LieferantenListe()
        {
            var lieferant = new Lieferant("Teile GmbH", "12345", "Hamburg", "", "info@teile.de");
            App.Lieferanten.Add(lieferant);

            var (ansicht, datensatz) = Oeffnen("Hamburg", Suchart.Lieferant);

            Assert.Equal(Ansicht.LieferantenListe, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.LieferantenListe, ansicht);
            Assert.Same(lieferant, datensatz);
        }

        [Fact]
        public void Bestellung_TeileGmbH_Sucht_BestellungenListe()
        {
            var lieferant = new Lieferant("Teile GmbH", "12345", "Hamburg", "", "info@teile.de");
            App.Lieferanten.Add(lieferant);

            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
            var bestellung = new Bestellung(lieferant, new[] { new Bestellposition(cpu, 5, 150m) });
            App.Bestellungen.Add(bestellung);

            var (ansicht, datensatz) = Oeffnen("Teile GmbH", Suchart.Bestellung);

            Assert.Equal(Ansicht.BestellungenListe, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.BestellungenListe, ansicht);
            Assert.Same(bestellung, datensatz);
        }

        [Fact]
        public void Rechnung_Offen_Sucht_OffeneRechnungen()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
            App.Kunden.Add(kunde);

            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
            var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });
            App.Rechnungen.Add(rechnung);

            var (ansicht, datensatz) = Oeffnen(rechnung.Rechnungsnummer, Suchart.Rechnung);

            Assert.Equal(Ansicht.OffeneRechnungen, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.OffeneRechnungen, ansicht);
            Assert.Same(rechnung, datensatz);
        }

        [Fact]
        public void Rechnung_Bezahlt_Sucht_Rechnung()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
            App.Kunden.Add(kunde);

            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
            var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });
            App.Rechnungen.Add(rechnung);

            rechnung.AlsBezahltMarkieren(DateTime.Today);

            var (ansicht, datensatz) = Oeffnen(rechnung.Rechnungsnummer, Suchart.Rechnung);

            Assert.Equal(Ansicht.Rechnung, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.Rechnung, ansicht);
            Assert.Same(rechnung, datensatz);
        }

        [Fact]
        public void Angebot_ANTEST1_Sucht_Angebote()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
            App.Kunden.Add(kunde);

            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
            var angebot = new Angebot(kunde, null, Finanzierung.Barkauf, "AN-TEST-1", DateTime.Today, Angebotsstatus.Offen, null, 1, 0, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });
            App.Angebote.Add(angebot);

            var (ansicht, datensatz) = Oeffnen("AN-TEST-1", Suchart.Angebot);

            Assert.Equal(Ansicht.Angebote, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.Angebote, ansicht);
            Assert.Same(angebot, datensatz);
        }

        [Fact]
        public void Mahnung_Sucht_OffeneRechnungen_Mit_Datensatz_Rechnung()
        {
            var kunde = new Kunde("Muster", "12345", "Berlin", "Max", "", "max@test.de", "0301234");
            App.Kunden.Add(kunde);

            var cpu = new CPU("AMD", "5600X", 159m, 199m, 3.7, SockelTyp.AM4, null);
            var rechnung = new Rechnung(kunde, null, Finanzierung.Barkauf, 1, 0, null, 0, 0, new[] { new Artikelposition(cpu, 1, 199m) });
            App.Rechnungen.Add(rechnung);

            var mahnung = new Mahnung(rechnung, 1, DateTime.Today, 5m, 1m, 100m);
            App.Mahnungen.Add(mahnung);

            var (ansicht, datensatz) = Oeffnen(rechnung.Rechnungsnummer, Suchart.Mahnung);

            Assert.Equal(Ansicht.OffeneRechnungen, _sut.AktiveAnsicht);
            Assert.Equal(Ansicht.OffeneRechnungen, ansicht);
            Assert.Same(rechnung, datensatz);
        }
    }
}
