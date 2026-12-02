using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using System.Threading.Tasks;

namespace PCVerwaltung
{
    public static partial class Dialogs
    {
        public static async Task<(int Bestand, string Bemerkung)?> KorrekturAbfragen(Visual besitzer, string titel, string text)
        {
            var dlg = new Window
            {
                Title = titel,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 16,
                    MinWidth = 280,
                    Children =
                    {
                        new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxWidth = 420 },
                        new TextBox { Name = "stockBox", Watermark = "Neuer Bestand" },
                        new TextBox { Name = "remarkBox", Watermark = "Bemerkung (Pflicht)" },
                        new TextBlock { Name = "hinweis" },
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            Spacing = 8,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Children =
                            {
                                new Button { Name = "ok", Content = "OK" },
                                new Button { Name = "abbrechen", Content = "Abbrechen" }
                            }
                        }
                    }
                }
            };

            var stockBox = dlg.FindControl<TextBox>("stockBox");
            var remarkBox = dlg.FindControl<TextBox>("remarkBox");
            var hinweis = dlg.FindControl<TextBlock>("hinweis");
            var ok = dlg.FindControl<Button>("ok");
            var abbrechen = dlg.FindControl<Button>("abbrechen");

            ok.Click += (_, _) =>
            {
                if (int.TryParse(stockBox.Text, out int bestand) && bestand >= 0)
                {
                    if (string.IsNullOrWhiteSpace(remarkBox.Text))
                    {
                        hinweis.Text = "Bitte eine Bemerkung eingeben.";
                    }
                    else
                    {
                        hinweis.Text = "";
                        dlg.Close((bestand, remarkBox.Text.Trim()));
                    }
                }
                else
                {
                    hinweis.Text = "Bitte einen Bestand von 0 oder mehr eingeben.";
                }
            };

            abbrechen.Click += (_, _) => dlg.Close(null);

            if (TopLevel.GetTopLevel(besitzer) is Window parent)
                return await dlg.ShowDialog<(int Bestand, string Bemerkung)?>(parent);
            else
                return null;
        }
    }
}
