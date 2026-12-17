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
public class BestellungenLayoutTests
{
    [AvaloniaFact]
    public void PositionenTabelleIstVollstaendigSichtbar()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            f.Width = 1000;
            f.Height = 600;
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(Ansicht.BestellungenListe);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var view = vm.AktuelleAnsicht as BestellungenListeView;
            Assert.NotNull(view);

            var positionenTabelle = view.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == "PositionenTabelle");
            var bestellungenTabelle = view.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => c.Name == "BestellungenTabelle");

            Assert.NotNull(positionenTabelle);
            Assert.NotNull(bestellungenTabelle);

            var positionenBounds = positionenTabelle.TranslatePoint(new Point(0, 0), view);
            var bestellungenBounds = bestellungenTabelle.TranslatePoint(new Point(0, 0), view);

            Assert.NotNull(positionenBounds);
            Assert.NotNull(bestellungenBounds);

            var positionenUnten = positionenBounds.Value.Y + positionenTabelle.Bounds.Height;
            var positionenOben = positionenBounds.Value.Y;
            var bestellungenUnten = bestellungenBounds.Value.Y + bestellungenTabelle.Bounds.Height;

            Assert.True(positionenUnten <= view.Bounds.Height);
            Assert.True(positionenTabelle.Bounds.Height >= 100);
            Assert.True(bestellungenUnten <= positionenOben);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
