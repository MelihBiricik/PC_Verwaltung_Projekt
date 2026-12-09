using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Threading;
using PCVerwaltung;
using PCVerwaltung.Classes;
using PCVerwaltung.Persistenz;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.UI;

[Collection("Lagerbuch")]
public class DialogTests
{
    /// <summary>Findet den Button mit dem angegebenen Text im Dialog und klickt ihn.</summary>
    private static void KnopfKlicken(Window dialog, string text)
    {
        var knopf = dialog.GetVisualDescendants().OfType<Button>().First(b => Equals(b.Content, text));
        knopf.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Öffnet das Hauptfenster und setzt die Daten zurück.</summary>
    private static MainView FensterOhneDaten()
    {
        var f = UiTestHilfe.FensterOeffnen();
        Datenverwaltung.AlleDatenZuruecksetzen();
        App.Einstellungen = Einstellungen.Standard;
        return f;
    }

    /// <summary>Wartet auf den Dialog und gibt ihn zurück.</summary>
    private static Window DialogHolen(MainView f)
    {
        f.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        Assert.Single(f.OwnedWindows);
        return f.OwnedWindows[0];
    }

    [AvaloniaFact]
    public void ErsterStart_Ja_LaedtDemoDaten()
    {
        var f = FensterOhneDaten();
        try
        {
            var aufgabe = App.ErstenStartBehandeln(f);
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Erster Start", dialog.Title);

            KnopfKlicken(dialog, "Ja");

            Assert.True(aufgabe.IsCompleted);
            Assert.NotEmpty(App.Kunden);
            Assert.True(App.Einstellungen.ErsterStartBeantwortet);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void ErsterStart_Nein_BleibtLeer()
    {
        var f = FensterOhneDaten();
        try
        {
            var aufgabe = App.ErstenStartBehandeln(f);
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Erster Start", dialog.Title);

            KnopfKlicken(dialog, "Nein");

            Assert.True(aufgabe.IsCompleted);
            Assert.Empty(App.Kunden);
            Assert.True(App.Einstellungen.ErsterStartBeantwortet);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void ErsterStart_Schliessen_ZaehltAlsNein()
    {
        var f = FensterOhneDaten();
        try
        {
            var aufgabe = App.ErstenStartBehandeln(f);
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Erster Start", dialog.Title);

            dialog.Close();
            Dispatcher.UIThread.RunJobs();

            Assert.True(aufgabe.IsCompleted);
            Assert.Empty(App.Kunden);
            Assert.True(App.Einstellungen.ErsterStartBeantwortet);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Bestaetigung_Ja_LiefertTrue()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var aufgabe = Dialogs.Bestaetigen(f, "Löschen?", "Wirklich löschen?");
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Löschen?", dialog.Title);

            KnopfKlicken(dialog, "Ja");

            Assert.True(aufgabe.IsCompleted);
            Assert.True(aufgabe.Result);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Bestaetigung_Nein_LiefertFalse()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var aufgabe = Dialogs.Bestaetigen(f, "Löschen?", "Wirklich löschen?");
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Löschen?", dialog.Title);

            KnopfKlicken(dialog, "Nein");

            Assert.True(aufgabe.IsCompleted);
            Assert.False(aufgabe.Result);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }

    [AvaloniaFact]
    public void Bestaetigung_Esc_LiefertFalse()
    {
        var f = UiTestHilfe.FensterOeffnen();
        try
        {
            var aufgabe = Dialogs.Bestaetigen(f, "Löschen?", "Wirklich löschen?");
            Dispatcher.UIThread.RunJobs();

            var dialog = DialogHolen(f);
            Assert.Equal("Löschen?", dialog.Title);

            dialog.Close();
            Dispatcher.UIThread.RunJobs();

            Assert.True(aufgabe.IsCompleted);
            Assert.False(aufgabe.Result);
            Assert.Empty(f.OwnedWindows);
        }
        finally
        {
            UiTestHilfe.Schliessen(f);
        }
    }
}
