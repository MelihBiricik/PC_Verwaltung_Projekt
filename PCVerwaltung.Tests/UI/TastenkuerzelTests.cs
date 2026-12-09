using Avalonia.Headless;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class TastenkuerzelTests
{
    [AvaloniaFact]
    public void HatEingaben_ErsterTest()
    {
        var vm = new CpuViewModel();
        Assert.False(Tastenkuerzel.HatEingaben(vm));
        
        vm.Hersteller = "AMD";
        Assert.True(Tastenkuerzel.HatEingaben(vm));
    }

    [AvaloniaFact]
    public void Strg_S_Speichern()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Cpu);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            
            f.KeyPress(Key.S, RawInputModifiers.Control, PhysicalKey.S, "s");
            
            var cpuView = (CpuView)vm.AktuelleAnsicht!;
            Assert.True(((CpuViewModel)cpuView.DataContext).HasErrors);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Strg_F_Navigation()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.IstNavigationOffen = false;
            
            f.KeyPress(Key.F, RawInputModifiers.Control, PhysicalKey.F, "f");
            
            Assert.True(vm.IstNavigationOffen);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void IstBefehlstaste_Control()
    {
        Assert.True(Tastenkuerzel.IstBefehlstaste(KeyModifiers.Control));
    }

    [AvaloniaFact]
    public void IstBefehlstaste_Meta()
    {
        Assert.True(Tastenkuerzel.IstBefehlstaste(KeyModifiers.Meta));
    }

    [AvaloniaFact]
    public void IstBefehlstaste_None()
    {
        Assert.False(Tastenkuerzel.IstBefehlstaste(KeyModifiers.None));
    }
}
