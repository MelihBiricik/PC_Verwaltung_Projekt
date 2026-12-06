using PCVerwaltung.ViewModels;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests.UI;

internal static class UiTestHilfe
{
    public static MainView FensterOeffnen()
    {
        Datenverwaltung.DemoDatenLaden();
        var fenster = new MainView();
        fenster.Show();
        return fenster;
    }

    public static void Schliessen(MainView f)
    {
        f.Close();
    }
}
