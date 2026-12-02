using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    [Collection("Rechnungszaehler")]
    public class RechnungViewModelTests
    {
        private static PC NeuesPc()
        {
            return new PC(
                new Case("NZXT", "H5", 0m, 100m, Formfaktor.ATX, null, 10),
                new CPU("AMD", "5600X", 0m, 200m, 3.7, SockelTyp.AM4, null, 10),
                new Mainboard("MSI", "B550", 0m, 50m, Formfaktor.ATX, SockelTyp.AM4, RamTyp.DDR4, 4, null, 10),
                new Ram("Corsair", "Vengeance", 0m, 80m, 16, RamTyp.DDR4, 3200, 2, null, 10),
                new SSD("Samsung", "980", 0m, 70m, 1000, SsdSchnittstelle.NVMe, null, 10),
                new Netzteil("be quiet!", "Pure Power", 0m, 90m, 650, Effizienz.Gold, null, 10),
                50m,
                "Test-PC"
            );
        }

        [Fact]
        public async Task Erstellen_OhneKundeUndPC_MeldungAnzeigen()
        {
            var rechnungen = new ObservableCollection<Rechnung>();
            var kunden = new ObservableCollection<Kunde>();
            var pcs = new ObservableCollection<PC>();
            var meldungen = new List<(string, string)>();
            var antwort = true;
            var zahlungszielTage = () => 14;

            var vm = new RechnungViewModel(rechnungen, kunden, pcs, zahlungszielTage, null, () => { });

            vm.MeldungAnzeigen += (t, x) => { meldungen.Add((t, x)); return Task.CompletedTask; };
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(antwort);

            await vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Contains(("Auswahl unvollständig", "Bitte Kunde und PC auswählen."), meldungen);
            Assert.Empty(rechnungen);
        }

        [Fact]
        public async Task Erstellen_MitKundeUndPC_ErstelltRechnung()
        {
            var rechnungen = new ObservableCollection<Rechnung>();
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var pcs = new ObservableCollection<PC> { NeuesPc() };
            var meldungen = new List<(string, string)>();
            var antwort = true;
            var zahlungszielTage = () => 14;

            var vm = new RechnungViewModel(rechnungen, kunden, pcs, zahlungszielTage, null, () => { });

            vm.MeldungAnzeigen += (t, x) => { meldungen.Add((t, x)); return Task.CompletedTask; };
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(antwort);

            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            vm.AusgewaehlteZahlungsart = Finanzierung.Finanzierung;

            await vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Empty(meldungen);
            Assert.Single(rechnungen);
            var rechnung = rechnungen[0];
            Assert.Equal(2, rechnung.Anzahl);
            Assert.Equal(0, rechnung.RabattProzent);
            Assert.True(rechnung.IstFinanzierung);
            Assert.Equal(vm.AusgewaehlteRechnung, rechnung);
            Assert.True(vm.KannPdfSpeichern);
            Assert.Equal(DateTime.Today.AddDays(14), rechnung.Faellig);

            vm.AusgewaehlteZahlungsart = Finanzierung.Barkauf;
            await vm.ErstellenCommand.ExecuteAsync(null);

            Assert.Equal(2, rechnungen.Count);
            var barRechnung = rechnungen[1];
            Assert.Null(barRechnung.Faellig);
        }

        [Fact]
        public async Task Stornieren_StorniertRechnung()
        {
            var rechnungen = new ObservableCollection<Rechnung>();
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var pcs = new ObservableCollection<PC> { NeuesPc() };
            var meldungen = new List<(string, string)>();
            var antwort = true;
            var zahlungszielTage = () => 14;

            var vm = new RechnungViewModel(rechnungen, kunden, pcs, zahlungszielTage, null, () => { });

            vm.MeldungAnzeigen += (t, x) => { meldungen.Add((t, x)); return Task.CompletedTask; };
            vm.BestaetigungAnfordern += (t, x) => Task.FromResult(antwort);

            vm.AusgewaehlterKunde = kunden[0];
            vm.AusgewaehlterPc = pcs[0];
            vm.Anzahl = 2;
            vm.AusgewaehlteZahlungsart = Finanzierung.Barkauf;

            await vm.ErstellenCommand.ExecuteAsync(null);
            var originalRechnung = rechnungen[0];
            vm.AusgewaehlteRechnung = originalRechnung;

            antwort = false;
            await vm.StornierenCommand.ExecuteAsync(null);
            Assert.Single(rechnungen);

            antwort = true;
            await vm.StornierenCommand.ExecuteAsync(null);
            Assert.Equal(2, rechnungen.Count);
            Assert.True(vm.AusgewaehlteRechnung.IstStorno);
            Assert.False(vm.KannStornieren);

            vm.AusgewaehlteRechnung = originalRechnung;
            Assert.StartsWith("storniert durch", vm.StornoHinweis);
        }

        [Fact]
        public void KannStornieren_FalseWennNichtsAusgewaehlt()
        {
            var rechnungen = new ObservableCollection<Rechnung>();
            var kunden = new ObservableCollection<Kunde> { new Kunde("Muster", "12345", "Berlin") };
            var pcs = new ObservableCollection<PC> { NeuesPc() };
            var vm = new RechnungViewModel(rechnungen, kunden, pcs, () => 14, null, () => { });

            Assert.False(vm.KannStornieren);
        }

        [Fact]
        public void Vorschau_Laufzeit46_RateUndEndpreis()
        {
            var firma = new Firma("Test GmbH", "Weg 1", "12345", "Berlin", jahreszins: 6m, laufzeitMonate: 24);
            var kundeStandard = new Kunde("Muster", "12345", "Berlin");
            var rechnungen = new ObservableCollection<Rechnung>();
            var pcs = new ObservableCollection<PC> { NeuesPc() };
            var vm = new RechnungViewModel(rechnungen, new ObservableCollection<Kunde> { kundeStandard }, pcs, () => 14, () => firma, () => { });

            Assert.Equal(24, vm.LaufzeitMonate);

            vm.AusgewaehlterPc = pcs[0];
            vm.AusgewaehlterKunde = kundeStandard;
            vm.AusgewaehlteZahlungsart = Finanzierung.Finanzierung;
            vm.LaufzeitMonate = 46;

            var rate = Ratenrechner.MonatlicheRate(pcs[0].Gesamtpreis, 6m, 46);
            var endpreis = Ratenrechner.Endpreis(pcs[0].Gesamtpreis, 6m, 46);

            Assert.Equal($"Monatliche Rate: {rate:0.00} €", vm.VorschauRateText);
            Assert.Equal($"Endpreis: {endpreis:0.00} €", vm.VorschauEndpreisText);
        }

        [Fact]
        public void LowKunde_SperrtFinanzierung()
        {
            var kundeLow = new Kunde("Low", "12345", "Berlin", ranking: Ranking.LOW);
            var vm = new RechnungViewModel(new ObservableCollection<Rechnung>(), new ObservableCollection<Kunde> { kundeLow }, new ObservableCollection<PC>(), () => 14, null, () => { });

            vm.AusgewaehlteZahlungsart = Finanzierung.Finanzierung;
            vm.AusgewaehlterKunde = kundeLow;

            Assert.True(vm.FinanzierungGesperrt);
            Assert.True(vm.IstBarkauf);
        }

        [Fact]
        public void Finanzierung_OhnePc_VorschauFaelltZurueck()
        {
            var vm = new RechnungViewModel(new ObservableCollection<Rechnung>(), new ObservableCollection<Kunde>(), new ObservableCollection<PC>(), () => 14, null, () => { });

            vm.AusgewaehlteZahlungsart = Finanzierung.Finanzierung;

            Assert.Equal("Monatliche Rate: –", vm.VorschauRateText);
            Assert.Equal("Endpreis: –", vm.VorschauEndpreisText);
        }
    }
}
