using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class DashboardTests
{
    [AvaloniaTheory]
    [InlineData(0, Ansicht.OffeneRechnungen)]
    [InlineData(1, Ansicht.Umsatz)]
    [InlineData(2, Ansicht.Lager)]
    [InlineData(3, Ansicht.BestellungenListe)]
    public void KachelKlickTest(int kachelIndex, Ansicht erwartet)
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();

            var vm = (MainViewModel)f.DataContext!;
            var startView = vm.AktuelleAnsicht;
            var start = Assert.IsType<StartView>(startView);

            var buttons = start.GetVisualDescendants().OfType<Button>().Where(b => b.Content is Border).ToList();
            Assert.Equal(4, buttons.Count);

            foreach (var kachel in buttons)
            {
                var textBlocks = kachel.GetVisualDescendants().OfType<TextBlock>();
                foreach (var tb in textBlocks)
                {
                    Assert.False(string.IsNullOrWhiteSpace(tb.Text));
                }
            }

            var button = buttons[kachelIndex];
            Assert.True(button.Command!.CanExecute(button.CommandParameter));
            button.Command!.Execute(button.CommandParameter);

            Dispatcher.UIThread.RunJobs();

            Assert.Equal(erwartet, vm.AktiveAnsicht);
            Assert.IsNotType<StartView>(vm.AktuelleAnsicht);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
