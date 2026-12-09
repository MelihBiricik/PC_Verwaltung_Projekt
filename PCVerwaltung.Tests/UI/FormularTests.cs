using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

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
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            int vorher = App.CPUs.Count;
            UiTestHilfe.TextSetzen(ansicht, "Hersteller:", "AMD");
            UiTestHilfe.TextSetzen(ansicht, "Modell:", "Ryzen 5");
            UiTestHilfe.TextSetzen(ansicht, "Einkaufspreis (€):", "100");
            UiTestHilfe.TextSetzen(ansicht, "Verkaufspreis (€):", "150");
            var numericUpDown = ansicht.GetVisualDescendants().OfType<NumericUpDown>().First();
            numericUpDown.Value = 3.5m;
            UiTestHilfe.KnopfKlicken(ansicht, "Speichern");
            MeldungSchliessen(f);
            Assert.Equal(vorher + 1, App.CPUs.Count);
            Assert.Equal("AMD", App.CPUs.Last().Hersteller);
            Assert.Equal("Ryzen 5", App.CPUs.Last().Modell);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void CpuFormular_UngueltigeEingabe_SpeichertNicht()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            int vorher = App.CPUs.Count;
            UiTestHilfe.TextSetzen(ansicht, "Hersteller:", "");
            UiTestHilfe.KnopfKlicken(ansicht, "Speichern");
            Assert.Empty(f.OwnedWindows);
            Assert.Equal(vorher, App.CPUs.Count);
            var herstellerFeld = UiTestHilfe.TextFeld(ansicht, "Hersteller:");
            Assert.True(DataValidationErrors.GetHasErrors(herstellerFeld));
            // Rückmeldung des Formulars: Validierungsfehler direkt am Feld, kein Meldungsfenster
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void KundeFormular_Speichern_FuegtKundeHinzu()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.KundeEinpflegen);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            int vorher = App.Kunden.Count;
            UiTestHilfe.TextSetzen(ansicht, "Vorname:", "Max");
            UiTestHilfe.TextSetzen(ansicht, "Nachname:", "Mustermann");
            UiTestHilfe.TextSetzen(ansicht, "Straße:", "Hauptstr. 1");
            UiTestHilfe.TextSetzen(ansicht, "PLZ:", "12345");
            UiTestHilfe.TextSetzen(ansicht, "Ort:", "Berlin");
            UiTestHilfe.KnopfKlicken(ansicht, "Speichern");
            MeldungSchliessen(f);
            Assert.Equal(vorher + 1, App.Kunden.Count);
            Assert.Equal("Mustermann", App.Kunden.Last().Nachname);
            Assert.Equal("Berlin", App.Kunden.Last().Ort);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void KundeFormular_UngueltigePlz_SpeichertNicht()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.KundeEinpflegen);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            int vorher = App.Kunden.Count;
            UiTestHilfe.TextSetzen(ansicht, "PLZ:", "12");
            UiTestHilfe.KnopfKlicken(ansicht, "Speichern");
            Assert.Empty(f.OwnedWindows);
            Assert.Equal(vorher, App.Kunden.Count);
            var plzFeld = UiTestHilfe.TextFeld(ansicht, "PLZ:");
            Assert.True(DataValidationErrors.GetHasErrors(plzFeld));
            // Rückmeldung des Formulars: Validierungsfehler direkt am Feld, kein Meldungsfenster
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void RechnungFormular_Erstellen_FuegtRechnungHinzu()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Rechnung);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            var kunde = App.Kunden.First(k => k.Ranking == Ranking.STANDARD);
            var pc = App.PCs.First(p => Lagerpruefung.Fehlmengen(p, 1).Count == 0);
            int vorher = App.Rechnungen.Count;
            var bestaende = Lagerpruefung.Teile(pc).Select(t => (t, t.Bestand)).ToList();
            
            var comboBoxes = ansicht.GetVisualDescendants().OfType<ComboBox>().ToList();
            var kundeCombo = comboBoxes.First(c => c.PlaceholderText == "Kunde wählen");
            var pcCombo = comboBoxes.First(c => c.PlaceholderText == "PC wählen");
            
            kundeCombo.SelectedItem = kunde;
            pcCombo.SelectedItem = pc;
            Dispatcher.UIThread.RunJobs();
            
            var numericUpDown = ansicht.GetVisualDescendants().OfType<NumericUpDown>().First();
            Assert.Equal(1, numericUpDown.Value);
            
            UiTestHilfe.KnopfKlicken(ansicht, "Rechnung erstellen");
            Assert.Empty(f.OwnedWindows);
            Assert.Equal(vorher + 1, App.Rechnungen.Count);
            
            var r = App.Rechnungen.Last();
            Assert.Same(kunde, r.Kunde);
            Assert.Same(pc, r.PC);
            Assert.Equal(1, r.Anzahl);
            
            foreach (var (teil, vorherBestand) in bestaende)
            {
                Assert.Equal(vorherBestand - 1, teil.Bestand);
            }
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void RechnungFormular_OhneKunde_ErstellenGesperrt()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Rechnung);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            int vorher = App.Rechnungen.Count;

            // Rückmeldung des Formulars: Ohne Auswahl ist der Knopf gesperrt (Hinweis als Tooltip), es gibt kein Meldungsfenster.
            var knopf = ansicht.GetVisualDescendants().OfType<Button>().First(b => Equals(b.Content, "Rechnung erstellen"));
            Assert.False(knopf.IsEffectivelyEnabled);
            Assert.Empty(f.OwnedWindows);
            Assert.Equal(vorher, App.Rechnungen.Count);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
