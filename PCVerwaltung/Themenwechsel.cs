using Avalonia;
using Avalonia.Styling;
using Material.Styles.Themes;
using Material.Styles.Themes.Base;
using PCVerwaltung.Classes;
using System.Linq;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Hilfsklasse zum Verwalten von Darstellungsthemen in der Anwendung.
    /// </summary>
    public static class Themenwechsel
    {
        /// <summary>
        /// Wendet das angegebene Darstellungsthema auf die Anwendung an.
        /// </summary>
        /// <param name="darstellung">Das zu verwendende Darstellungsthema (Hell, Dunkel oder System).</param>
        public static void Anwenden(Darstellung darstellung)
        {
            if (Application.Current is null) return;

            // Setzen des Avalonia-Theme-Variants
            switch (darstellung)
            {
                case Darstellung.Hell:
                    Application.Current.RequestedThemeVariant = ThemeVariant.Light;
                    break;
                case Darstellung.Dunkel:
                    Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
                    break;
                case Darstellung.System:
                    Application.Current.RequestedThemeVariant = ThemeVariant.Default;
                    break;
            }

            // Suchen und Anpassen des MaterialTheme
            var materialTheme = Application.Current.Styles.OfType<MaterialTheme>().FirstOrDefault();
            if (materialTheme != null)
            {
                switch (darstellung)
                {
                    case Darstellung.Hell:
                        materialTheme.BaseTheme = BaseThemeMode.Light;
                        break;
                    case Darstellung.Dunkel:
                        materialTheme.BaseTheme = BaseThemeMode.Dark;
                        break;
                    case Darstellung.System:
                        materialTheme.BaseTheme = BaseThemeMode.Inherit;
                        break;
                }
            }
        }

        /// <summary>
        /// Ermittelt, ob das aktuelle Darstellungsthema dunkel ist.
        /// </summary>
        /// <returns><c>true</c>, wenn das aktuelle Thema dunkel ist, andernfalls <c>false</c>.</returns>
        public static bool IstDunkel()
        {
            return Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
        }
    }
}
