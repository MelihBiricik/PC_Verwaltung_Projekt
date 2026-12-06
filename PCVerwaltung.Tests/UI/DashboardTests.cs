using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;
using Xunit;
using System.Reflection;
using System.Windows.Input;

namespace PCVerwaltung.Tests.UI
{
    [Collection("Lagerbuch")]
    public class DashboardTests
    {
        [AvaloniaTheory]
        [InlineData("OffeneRechnungenOeffnenCommand", Ansicht.OffeneRechnungen)]
        [InlineData("UmsatzOeffnenCommand", Ansicht.Umsatz)]
        [InlineData("LagerOeffnenCommand", Ansicht.Lager)]
        [InlineData("OffeneBestellungenOeffnenCommand", Ansicht.BestellungenListe)]
        public void JederKachelKlickOeffnetErwarteteAnsicht(string commandName, Ansicht erwartet)
        {
            var f = UiTestHilfe.FensterOeffnen();
            try
            {
                var vm = (MainViewModel)f.DataContext!;
                var start = Assert.IsType<StartView>(vm.AktuelleAnsicht);
                var startVm = (StartViewModel)start.DataContext!;

                // Per Reflection Eigenschaft commandName von startVm holen
                var command = (ICommand)typeof(StartViewModel).GetProperty(commandName)!.GetValue(startVm);
                command.Execute(null);

                Dispatcher.UIThread.RunJobs();

                Assert.Equal(erwartet, vm.AktiveAnsicht);
                Assert.NotNull(vm.AktuelleAnsicht);
                Assert.IsNotType<StartView>(vm.AktuelleAnsicht);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }
    }
}
