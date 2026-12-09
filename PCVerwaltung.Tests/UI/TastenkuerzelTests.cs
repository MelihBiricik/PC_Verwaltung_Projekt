using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class TastenkuerzelTests
{
    /// <summary>Sendet Esc direkt an das Fenster (der Headless-Tastaturpfad geht sonst an das Hauptfenster).</summary>
    private static void EscAnFensterSenden(Window fenster)
    {
        fenster.RaiseEvent(new KeyEventArgs
        {
            RoutedEvent = InputElement.KeyDownEvent,
            Key = Key.Escape,
            PhysicalKey = PhysicalKey.Escape
        });
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public async Task Esc_MitEingabe_VerwirftNurNachJa()
    {
        var anzahlFragen = 0;
        var antwort = false;
        var vm = new CpuViewModel();
        vm.BestaetigungAnfordern += (_, _) =>
        {
            anzahlFragen++;
            return Task.FromResult(antwort);
        };
        vm.Hersteller = "AMD";

        await vm.VerwerfenAnfragenCommand.ExecuteAsync(null);
        Assert.Equal(1, anzahlFragen);
        Assert.Equal("AMD", vm.Hersteller);

        antwort = true;
        await vm.VerwerfenAnfragenCommand.ExecuteAsync(null);
        Assert.Equal("", vm.Hersteller);
    }

    [Fact]
    public async Task Esc_OhneEingabe_FragtNicht()
    {
        var anzahlFragen = 0;
        var vm = new CpuViewModel();
        vm.BestaetigungAnfordern += (_, _) =>
        {
            anzahlFragen++;
            return Task.FromResult(true);
        };

        await vm.VerwerfenAnfragenCommand.ExecuteAsync(null);
        Assert.Equal(0, anzahlFragen);
    }

    [Fact]
    public void HatEingaben()
    {
        var vm = new CpuViewModel();
        Assert.False(vm.HatEingaben);
        vm.Hersteller = "AMD";
        Assert.True(vm.HatEingaben);

        var kundeVm = new KundeViewModel();
        Assert.False(kundeVm.HatEingaben);
        kundeVm.Nachname = "Müller";
        Assert.True(kundeVm.HatEingaben);

        var bestellungVm = new BestellungViewModel();
        Assert.False(bestellungVm.HatEingaben);
        bestellungVm.MengeText = "5";
        Assert.True(bestellungVm.HatEingaben);
    }

    [AvaloniaFact]
    public void Strg_S_FuehrtSpeichernAus()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            var ansicht = (CpuView)vm.AktuelleAnsicht!;
            var cpuVm = (CpuViewModel)ansicht.DataContext!;

            cpuVm.Hersteller = "AMD";
            cpuVm.Modell = "Ryzen 5";
            cpuVm.EinkaufsPreisText = "100";
            cpuVm.VerkaufsPreisText = "150";
            cpuVm.Taktfrequenz = 3.5m;

            App.CPUs.Clear();

            f.KeyPress(Key.S, RawInputModifiers.Control, PhysicalKey.S, "s");
            Dispatcher.UIThread.RunJobs();

            Assert.Single(f.OwnedWindows);
            var dialog = f.OwnedWindows[0];
            EscAnFensterSenden(dialog);
            Dispatcher.UIThread.RunJobs();

            Assert.Single(App.CPUs);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Meta_S_FuehrtSpeichernAus()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            var ansicht = (CpuView)vm.AktuelleAnsicht!;
            var cpuVm = (CpuViewModel)ansicht.DataContext!;

            cpuVm.Hersteller = "AMD";
            cpuVm.Modell = "Ryzen 5";
            cpuVm.EinkaufsPreisText = "100";
            cpuVm.VerkaufsPreisText = "150";
            cpuVm.Taktfrequenz = 3.5m;

            App.CPUs.Clear();

            f.KeyPress(Key.S, RawInputModifiers.Meta, PhysicalKey.S, "s");
            Dispatcher.UIThread.RunJobs();

            Assert.Single(f.OwnedWindows);
            var dialog = f.OwnedWindows[0];
            EscAnFensterSenden(dialog);
            Dispatcher.UIThread.RunJobs();

            Assert.Single(App.CPUs);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Esc_ImFormular_FragtNachBestaetigung()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            var ansicht = (CpuView)vm.AktuelleAnsicht!;
            var cpuVm = (CpuViewModel)ansicht.DataContext!;

            cpuVm.Hersteller = "AMD";

            f.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Dispatcher.UIThread.RunJobs();

            Assert.Single(f.OwnedWindows);

            var dialog = f.OwnedWindows[0];
            EscAnFensterSenden(dialog);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal("AMD", cpuVm.Hersteller);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Strg_F_OeffnetNavigationUndFokussiertSuche()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;

            vm.IstNavigationOffen = false;

            f.KeyPress(Key.F, RawInputModifiers.Control, PhysicalKey.F, "f");
            Dispatcher.UIThread.RunJobs();

            Assert.True(vm.IstNavigationOffen);
            var suchFeld = f.FindControl<TextBox>("SuchFeld");
            Assert.NotNull(suchFeld);
            Assert.True(suchFeld.IsFocused);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Esc_LeertSuchfeld()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.Suchbegriff = "ab";

            var suchFeld = f.FindControl<TextBox>("SuchFeld");
            Assert.NotNull(suchFeld);
            suchFeld.Focus();

            f.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Dispatcher.UIThread.RunJobs();

            Assert.Empty(vm.Suchbegriff);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
