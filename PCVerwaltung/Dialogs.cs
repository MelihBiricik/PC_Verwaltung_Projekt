using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace PCVerwaltung
{
    /// <summary>Einfacher Ersatz für WPF MessageBox.Show.</summary>
    public static class Dialogs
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

            if (TopLevel.GetTopLevel(owner) is Window parent)
                await dlg.ShowDialog(parent);
            else
                dlg.Show();
        }
    }
}
