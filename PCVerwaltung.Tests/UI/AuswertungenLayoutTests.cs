using Avalonia;
using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class AuswertungenLayoutTests
{
    [AvaloniaFact]
    public void DiagrammUndTabelleUeberschneidenSichNicht()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            f.Width = 1000;
            f.Height = 600;
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.Auswertungen);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var view = vm.AktuelleAnsicht as AuswertungenView;
            Assert.NotNull(view);

            var umsatzDiagramm = view.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == "UmsatzDiagramm");
            var gewinnTabelle = view.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == "GewinnTabelle");

            Assert.NotNull(umsatzDiagramm);
            Assert.NotNull(gewinnTabelle);

            var umsatzBounds = umsatzDiagramm.TranslatePoint(new Point(0, 0), view);
            var tabelleBounds = gewinnTabelle.TranslatePoint(new Point(0, 0), view);

            Assert.NotNull(umsatzBounds);
            Assert.NotNull(tabelleBounds);

            var umsatzUnten = umsatzBounds.Value.Y + umsatzDiagramm.Bounds.Height;
            var tabelleOben = tabelleBounds.Value.Y;

            Assert.True(umsatzUnten <= tabelleOben);
            Assert.True(view.GetVisualDescendants().OfType<ScrollViewer>().Any());
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
