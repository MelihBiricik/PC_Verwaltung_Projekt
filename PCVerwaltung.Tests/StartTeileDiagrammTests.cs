using Xunit;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PCVerwaltung.Persistenz;
using PCVerwaltung.ViewModels;
using PCVerwaltung.Tests.UI;
using System.Linq;

namespace PCVerwaltung.Tests
{
    [Collection("Lagerbuch")]
    public class StartTeileDiagrammTests
    {
        [Fact]
        public void KompakteTeileSerie_MitDemoDaten_HatEinBisFuenfWerte()
        {
            try
            {
                Datenverwaltung.DemoDatenLaden();
                var vm = new AuswertungenViewModel(App.Rechnungen, null, App.Lagerwerte, true)
                {
                    Voreinstellung = ZeitraumVoreinstellung.Letzte12Monate
                };
                var werte = ((System.Collections.IEnumerable)vm.TeileSerien[0].Values!).Cast<decimal>().ToList();
                Assert.True(werte.Count >= 1 && werte.Count <= 5);
                Assert.True(vm.HatTeileDaten);
            }
            finally
            {
                Datenverwaltung.AlleDatenZuruecksetzen();
            }
        }

        [AvaloniaFact]
        public void StartTeileDiagramm_Angezeigt_HatGueltigeAbmessungen()
        {
            var f = UiTestHilfe.FensterOeffnen();
            try
            {
                f.Width = 1000;
                f.Height = 800;

                var vm = (MainViewModel)f.DataContext!;
                var start = Assert.IsType<StartView>(vm.AktuelleAnsicht);

                f.UpdateLayout();
                Dispatcher.UIThread.RunJobs();

                var diagrammControl = start.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == "TeileDiagramm");
                Assert.NotNull(diagrammControl);
                Assert.True(diagrammControl.Bounds.Height > 0);
                Assert.True(diagrammControl.Bounds.Width > 0);
            }
            finally
            {
                UiTestHilfe.Schliessen(f);
            }
        }
    }
}
