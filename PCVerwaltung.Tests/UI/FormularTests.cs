using System.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI
{
    [Collection("Lagerbuch")]
    public class FormularTests
    {
        private static void MeldungSchliessen(MainView f)
        {
            Assert.Single(f.OwnedWindows);
            f.OwnedWindows[0].Close();
            Dispatcher.UIThread.RunJobs();
        }

        [AvaloniaFact]
        public void CpuFormular_Speichern_FuegtCpuHinzu()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.Cpu);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var cpuVm = (CpuViewModel)((CpuView)vm.AktuelleAnsicht!).DataContext!;
                cpuVm.Hersteller = "AMD";
                cpuVm.Modell = "Ryzen 5";
                cpuVm.EinkaufsPreisText = "100";
                cpuVm.VerkaufsPreisText = "150";
                cpuVm.Taktfrequenz = 3.5m;

                App.CPUs.Clear();

                var aufgabe = cpuVm.SpeichernCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                MeldungSchliessen(f);

                Assert.True(aufgabe.IsCompleted);
                Assert.Single(App.CPUs);
                Assert.Equal("AMD", App.CPUs[0].Hersteller);
                Assert.Equal("Ryzen 5", App.CPUs[0].Modell);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }

        [AvaloniaFact]
        public void CpuFormular_UngueltigeEingabe_SpeichertNicht()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.Cpu);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var cpuVm = (CpuViewModel)((CpuView)vm.AktuelleAnsicht!).DataContext!;
                cpuVm.Hersteller = "";
                cpuVm.Modell = "Ryzen 5";
                cpuVm.EinkaufsPreisText = "100";
                cpuVm.VerkaufsPreisText = "150";
                cpuVm.Taktfrequenz = 3.5m;

                App.CPUs.Clear();

                var aufgabe = cpuVm.SpeichernCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                Assert.Empty(f.OwnedWindows);
                Assert.True(aufgabe.IsCompleted);
                Assert.Empty(App.CPUs);
                Assert.True(cpuVm.HasErrors);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }

        [AvaloniaFact]
        public void KundeFormular_Speichern_FuegtKundeHinzu()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.KundeEinpflegen);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var kundeVm = (KundeViewModel)((KundeView)vm.AktuelleAnsicht!).DataContext!;
                int vorher = App.Kunden.Count;

                kundeVm.Vorname = "Max";
                kundeVm.Nachname = "Mustermann";
                kundeVm.Strasse = "Hauptstr. 1";
                kundeVm.Plz = "12345";
                kundeVm.Ort = "Berlin";

                var aufgabe = kundeVm.SpeichernCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                MeldungSchliessen(f);

                Assert.Equal(vorher + 1, App.Kunden.Count);
                Assert.Contains(App.Kunden, k => k.Nachname == "Mustermann" && k.Ort == "Berlin");
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }

        [AvaloniaFact]
        public void KundeFormular_UngueltigePlz_SpeichertNicht()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.KundeEinpflegen);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var kundeVm = (KundeViewModel)((KundeView)vm.AktuelleAnsicht!).DataContext!;
                int vorher = App.Kunden.Count;

                kundeVm.Vorname = "Max";
                kundeVm.Nachname = "Mustermann";
                kundeVm.Strasse = "Hauptstr. 1";
                kundeVm.Plz = "12";
                kundeVm.Ort = "Berlin";

                var aufgabe = kundeVm.SpeichernCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                Assert.Empty(f.OwnedWindows);
                Assert.True(aufgabe.IsCompleted);
                Assert.Equal(vorher, App.Kunden.Count);
                Assert.True(kundeVm.HasErrors);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }

        [AvaloniaFact]
        public void RechnungFormular_Erstellen_FuegtRechnungHinzu()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.Rechnung);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var rechnungVm = (RechnungViewModel)((InvoiceView)vm.AktuelleAnsicht!).DataContext!;

                rechnungVm.AusgewaehlterKunde = App.Kunden.First(k => k.Ranking == Ranking.STANDARD);
                rechnungVm.AusgewaehlterPc = App.PCs.First(p => Lagerpruefung.Fehlmengen(p, 1).Count == 0);
                rechnungVm.AusgewaehlteZahlungsart = Finanzierung.Barkauf;
                rechnungVm.Anzahl = 1;

                int vorher = App.Rechnungen.Count;

                var aufgabe = rechnungVm.ErstellenCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                Assert.True(aufgabe.IsCompleted);
                Assert.Equal(vorher + 1, App.Rechnungen.Count);
                Assert.Empty(f.OwnedWindows);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }

        [AvaloniaFact]
        public void RechnungFormular_OhneKunde_ZeigtMeldung()
        {
            MainView f = null!;
            MainViewModel vm = null!;

            try
            {
                f = UiTestHilfe.FensterOeffnen();
                vm = (MainViewModel)f.DataContext;

                vm.OeffnenCommand.Execute(Ansicht.Rechnung);
                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var rechnungVm = (RechnungViewModel)((InvoiceView)vm.AktuelleAnsicht!).DataContext!;

                int vorher = App.Rechnungen.Count;

                var aufgabe = rechnungVm.ErstellenCommand.ExecuteAsync(null);
                Dispatcher.UIThread.RunJobs();

                Assert.Single(f.OwnedWindows);
                MeldungSchliessen(f);

                Assert.True(aufgabe.IsCompleted);
                Assert.Equal(vorher, App.Rechnungen.Count);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }
    }
}
