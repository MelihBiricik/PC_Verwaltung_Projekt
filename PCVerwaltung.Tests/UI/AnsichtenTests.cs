using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class AnsichtenTests
{
    [AvaloniaTheory]
    [MemberData(nameof(AlleAnsichten))]
    public void JedeAnsichtOeffnetOhneAbsturz(Ansicht ansicht)
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var vm = (MainViewModel)f.DataContext!;
            vm.OeffnenCommand.Execute(ansicht);
            f.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            Assert.NotNull(vm.AktuelleAnsicht);
            Assert.Equal(ansicht, vm.AktiveAnsicht);
            if (ansicht != Ansicht.Start)
                Assert.IsNotType<StartView>(vm.AktuelleAnsicht);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    public static IEnumerable<object[]> AlleAnsichten =>
        Enum.GetValues<Ansicht>().Select(a => new object[] { a });
}
