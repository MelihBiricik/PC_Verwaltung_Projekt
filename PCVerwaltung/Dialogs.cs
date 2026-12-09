using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace PCVerwaltung
{
    /// <summary>Einfacher Ersatz für WPF MessageBox.Show.</summary>
    public static partial class Dialogs
    {
        public static async Task ShowMessage(Visual owner, string title, string text)
        {
            var ok = new Button { Content = "OK", HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 80 };
            var dlg = new Window
            {
                Title = title,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 16,
                    MinWidth = 280,
                    Children =
                    {
                        new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxWidth = 420 },
                        ok
                    }
                }
            };
            ok.Click += (_, _) => dlg.Close();
            dlg.KeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; dlg.Close(); } };

            if (TopLevel.GetTopLevel(owner) is Window parent)
                await dlg.ShowDialog(parent);
            else
                dlg.Show();
        }

        /// <summary>Ja/Nein-Rückfrage; liefert true nur bei "Ja".</summary>
        public static async Task<bool> Bestaetigen(Visual besitzer, string titel, string text)
        {
            var ja = new Button { Content = "Ja", MinWidth = 80 };
            var nein = new Button { Content = "Nein", MinWidth = 80 };
            var dlg = new Window
            {
                Title = titel,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 16,
                    MinWidth = 280,
                    Children =
                    {
                        new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxWidth = 420 },
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            Spacing = 8,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Children = { ja, nein }
                        }
                    }
                }
            };
            ja.Click += (_, _) => dlg.Close(true);
            nein.Click += (_, _) => dlg.Close(false);
            dlg.KeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; dlg.Close(false); } };

            if (TopLevel.GetTopLevel(besitzer) is Window parent)
                return await dlg.ShowDialog<bool>(parent);
            return false;
        }

        private static Avalonia.Media.IBrush FehlerBrushHolen()
        {
            if (Application.Current != null
                && Application.Current.TryGetResource("FehlerBrush", Application.Current.ActualThemeVariant, out var res)
                && res is Avalonia.Media.IBrush brush)
                return brush;
            return Avalonia.Media.Brushes.Red;
        }

        /// <summary>Abfrage einer ganzen Zahl ungleich 0.</summary>
        public static async Task<int?> ZahlAbfragen(Visual besitzer, string titel, string text)
        {
            var ok = new Button { Content = "OK", MinWidth = 80 };
            var abbrechen = new Button { Content = "Abbrechen", MinWidth = 80 };
            var eingabe = new TextBox();
            var hinweis = new TextBlock { Foreground = FehlerBrushHolen() };
            var dlg = new Window
            {
                Title = titel,
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(20),
                    Spacing = 16,
                    MinWidth = 280,
                    Children =
                    {
                        new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxWidth = 420 },
                        eingabe,
                        hinweis,
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            Spacing = 8,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Children =
                            {
                                ok,
                                abbrechen
                            }
                        }
                    }
                }
            };

            ok.Click += (_, _) =>
            {
                if (int.TryParse(eingabe.Text, out int zahl) && zahl != 0)
                    dlg.Close(zahl);
                else
                    hinweis.Text = "Bitte eine ganze Zahl ungleich 0 eingeben.";
            };

            abbrechen.Click += (_, _) => dlg.Close(null);

            if (TopLevel.GetTopLevel(besitzer) is Window parent)
                return await dlg.ShowDialog<int?>(parent);
            else
                return null;
        }
    }
}
