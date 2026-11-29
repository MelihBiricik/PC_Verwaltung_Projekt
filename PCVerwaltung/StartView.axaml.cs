using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PCVerwaltung;

public partial class StartView : UserControl
{
    public StartView()
    {
        InitializeComponent();
    }

    private void BeimBeendenKlicken(object? sender, RoutedEventArgs e)
    {
        // Schließt das besitzende Fenster
        (TopLevel.GetTopLevel(this) as Window)?.Close();
    }
}
