using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class ErsteAnsichtTests
{
    [AvaloniaFact]
    public void KundeFormular_BeimOeffnen_ZeigtKeineFehler()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.KundeEinpflegen);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var ansicht = (Control)vm.AktuelleAnsicht!;
            Assert.False(DataValidationErrors.GetHasErrors(UiTestHilfe.TextFeld(ansicht, "PLZ:")));
            Assert.False(DataValidationErrors.GetHasErrors(UiTestHilfe.TextFeld(ansicht, "Ort:")));
        }
        finally { UiTestHilfe.Schliessen(f); }
    }

    [Fact]
    public void NeueViewModels_HabenKeineFehler()
    {
        Assert.False(new GehaeuseViewModel().HasErrors);
        Assert.False(new KundeViewModel().HasErrors);
    }
}
