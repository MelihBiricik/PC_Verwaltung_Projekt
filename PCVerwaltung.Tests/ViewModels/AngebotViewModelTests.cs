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
    public class AngebotViewModelTests : IDisposable
    {
        private readonly ObservableCollection<Angebot> _angebote;
        private readonly ObservableCollection<Kunde> _kunden;
        private readonly ObservableCollection<PC> _pcs;
        private readonly AngebotViewModel _vm;

        public AngebotViewModelTests()
        {
            _angebote = new ObservableCollection<Angebot>();
            _kunden = new ObservableCollection<Kunde>();
            _pcs = new ObservableCollection<PC>();
            _vm = NeuesViewModel(_angebote, _kunden, _pcs, 14);
        }

        public void Dispose()
        {
            _angebote.Clear();
            _kunden.Clear();
            _pcs.Clear();
        }

        private static PC NeuesPc() => new PC(new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX, null, 10),
            new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, null, 10),
            new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4, null, 10),
            new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2, null, 10),
            new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe, null, 10),
            new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold, null, 10),
            50m, "Test-PC");

        private static Firma NeueFirma() => new Firma("Test GmbH", "Musterstrasse 1", "10115", "Berlin");

        private static AngebotViewModel NeuesViewModel(ObservableCollection<Angebot> angebote, ObservableCollection<Kunde> kunden, ObservableCollection<PC> pcs, int tage = 14) => new AngebotViewModel(angebote, kunden, pcs, NeueFirma, () => tage);

        [Fact]
        public async Task Erstellen_OhneAuswahl_ZeigtMeldungUndSpeichertNichts()
        {
            var meldungen = new List<(string, string)>();
            _vm.MeldungAnzeigen += (t, x) =>
            {
                meldungen.Add((t, x));
                return Task.CompletedTask;
            };

            await _vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Contains(("Auswahl unvollständig", "Bitte Kunde und PC auswählen."), meldungen);
            Assert.Empty(_angebote);
        }

        [Fact]
        public async Task Erstellen_MitKundeUndPc_LegtAngebotAnOhneLagerbewegung()
        {
            var kunde = new Kunde("Test-Kunde", "12345", "Berlin");
            var pc = NeuesPc();

            _kunden.Add(kunde);
            _pcs.Add(pc);

            _vm.AusgewaehlterKunde = kunde;
            _vm.AusgewaehlterPc = pc;

            int initialCaseBestand = pc.Case.Bestand;

            await _vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Single(_angebote);
            Assert.Equal(initialCaseBestand, pc.Case.Bestand);
        }

        [Fact]
        public async Task Erstellen_GueltigBisAusEinstellung()
        {
            int tage = 30;
            var vm = new AngebotViewModel(_angebote, _kunden, _pcs, NeueFirma, () => tage);
            var kunde = new Kunde("Test-Kunde", "12345", "Berlin");
            var pc = NeuesPc();

            _kunden.Add(kunde);
            _pcs.Add(pc);

            vm.AusgewaehlterKunde = kunde;
            vm.AusgewaehlterPc = pc;

            await vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Single(_angebote);
            var angebot = _angebote[0];
            Assert.Equal(DateTime.Today.AddDays(30), angebot.GueltigBis);
        }

        [Fact]
        public async Task GespeichertesGueltigBis_BleibtNachAenderungDerEinstellungGleich()
        {
            int tage = 30;
            var vm = new AngebotViewModel(_angebote, _kunden, _pcs, NeueFirma, () => tage);
            var kunde = new Kunde("Test-Kunde", "12345", "Berlin");
            var pc = NeuesPc();

            _kunden.Add(kunde);
            _pcs.Add(pc);

            vm.AusgewaehlterKunde = kunde;
            vm.AusgewaehlterPc = pc;

            await vm.ErstellenCommand.ExecuteAsync(null);

            var angebot = _angebote[0];
            var originalGueltigBis = angebot.GueltigBis;
            tage = 90;

            var datensatz = AngebotDatensatz.AusModell(angebot);
            var restored = datensatz.ZuModell(new[] { kunde }, new[] { pc }, new List<Komponente>());

            Assert.Equal(originalGueltigBis, angebot.GueltigBis);
            Assert.Equal(DateTime.Today.AddDays(30), angebot.GueltigBis);
            Assert.Equal(originalGueltigBis, restored.GueltigBis);
        }

        [Fact]
        public void AltesAngebotOhneGueltigBis_ErgibtDatumPlus14()
        {
            var kunde = new Kunde("Test-Kunde", "12345", "Berlin");
            var pc = NeuesPc();

            var datensatz = new AngebotDatensatz("AN-2020-0001", new DateTime(2020, 1, 1), kunde.Id, pc.Id, Finanzierung.Barkauf);

            var restored = datensatz.ZuModell(new[] { kunde }, new[] { pc }, new List<Komponente>());

            Assert.Equal(new DateTime(2020, 1, 15), restored.GueltigBis);
        }

        [Fact]
        public void Erstellen_LowKundeMitFinanzierung_WirdAufBarkaufUmgestellt()
        {
            var kunde = new Kunde("Low", "12345", "Berlin", ranking: Ranking.LOW);

            _kunden.Add(kunde);

            _vm.AusgewaehlteZahlungsart = Finanzierung.Finanzierung;
            _vm.AusgewaehlterKunde = kunde;

            Assert.Equal(Finanzierung.Barkauf, _vm.AusgewaehlteZahlungsart);
        }

        [Fact]
        public async Task Erstellen_Teilemodus_LegtAngebotMitPositionenAn()
        {
            var kunde = new Kunde("Test-Kunde", "12345", "Berlin");
            var pc = NeuesPc();

            _kunden.Add(kunde);
            _pcs.Add(pc);

            _vm.IstTeileModus = true;
            _vm.TeileQuelleSetzen(() => new Komponente[] { pc.Case });
            _vm.AusgewaehltesTeil = _vm.Teilauswahl.First();
            _vm.TeileMenge = 2;
            _vm.PositionHinzufuegenCommand.Execute(null);

            _vm.AusgewaehlterKunde = kunde;

            await _vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Single(_angebote);
            var angebot = _angebote[0];
            Assert.Single(angebot.Artikelpositionen);
            Assert.Equal(2, angebot.Artikelpositionen[0].Menge);
            Assert.Equal(pc.Case.Bestand, 10);
            Assert.Empty(_vm.ArtikelPositionen);
        }

        [Fact]
        public void Einstellungen_GueltigkeitMussMindestensEinsSein()
        {
            Assert.Throws<ArgumentException>(() => new Einstellungen(Darstellung.System, false, 5m, Mahnlaufmodus.Fragen, 0));
            Assert.Equal(14, Einstellungen.Standard.AngebotGueltigkeitTage);
            Assert.Equal(30, Einstellungen.Standard.MitAngebotGueltigkeitTage(30).AngebotGueltigkeitTage);
        }
    }
}
