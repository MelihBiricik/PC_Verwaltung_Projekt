using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace PCVerwaltung
{
    public static class Dateiauswahl
    {
        private static readonly FilePickerFileType CsvTyp = new("CSV-Datei")
        {
            Patterns = new[] { "*.csv" }
        };

        public static async Task<string?> CsvZielWaehlenAsync(Control ansicht, string vorschlagsname)
        {
            var speicher = TopLevel.GetTopLevel(ansicht)?.StorageProvider;
            if (speicher == null)
            {
                return null;
            }

            var datei = await speicher.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "CSV exportieren",
                SuggestedFileName = vorschlagsname,
                DefaultExtension = "csv",
                FileTypeChoices = new[] { CsvTyp }
            });

            return datei?.Path.LocalPath;
        }
    }
}
