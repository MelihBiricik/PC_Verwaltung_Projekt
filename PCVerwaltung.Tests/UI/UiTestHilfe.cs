using PCVerwaltung.Persistenz;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Automation.Peers;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Data;
using Xunit;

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
        // Schreibt nur in den temporären Ordner der TestUmgebung.
        Datenverwaltung.AlleDatenZuruecksetzen();
    }

    public static void KnopfKlicken(Control wurzel, string text)
    {
        var knopf = wurzel.GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(b => Equals(b.Content, text));

        Assert.NotNull(knopf);
        Assert.True(knopf.IsEffectivelyEnabled);

        new ButtonAutomationPeer(knopf).Invoke();
        Dispatcher.UIThread.RunJobs();
    }

    public static TextBox TextFeld(Control wurzel, string beschriftung)
    {
        var textBlock = wurzel.GetVisualDescendants().OfType<TextBlock>()
            .FirstOrDefault(tb => tb.Text == beschriftung);

        if (textBlock == null)
        {
            throw new InvalidOperationException($"TextBlock mit Beschriftung '{beschriftung}' nicht gefunden.");
        }

        var parentGrid = textBlock.GetVisualParent() as Grid;
        if (parentGrid == null)
        {
            throw new InvalidOperationException($"Elternteil des TextBlocks ist kein Grid.");
        }

        int row = Grid.GetRow(textBlock);

        var textBox = wurzel.GetVisualDescendants().OfType<TextBox>()
            .First(tb => tb.GetVisualParent() == parentGrid && Grid.GetRow(tb) == row);

        return textBox;
    }

    public static void TextSetzen(Control wurzel, string beschriftung, string text)
    {
        var tf = TextFeld(wurzel, beschriftung);
        tf.Text = text;
        Dispatcher.UIThread.RunJobs();
    }
}
