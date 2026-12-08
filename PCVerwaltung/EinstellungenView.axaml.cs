using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using PCVerwaltung.Persistenz;
using PCVerwaltung.ViewModels;
using System.IO;
using System.Threading.Tasks;

namespace PCVerwaltung
{
    public partial class EinstellungenView : UserControl
    {
        public EinstellungenView()
        {
            InitializeComponent();

            var viewModel = new EinstellungenViewModel(
                JsonSpeicher.Ordner,
                Datenverwaltung.DemoDatenLaden,
                Datenverwaltung.AlleDatenZuruecksetzen,
                OrdnerAnzeigen
            );

            DataContext = viewModel;

            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
            viewModel.ExportOrdnerAnfordern += ExportOrdnerWaehlenAsync;
            viewModel.BackupZielAnfordern += BackupZielWaehlenAsync;
            viewModel.BackupQuelleAnfordern += BackupQuelleWaehlenAsync;
        }

        private static readonly FilePickerFileType ZipTyp = new("ZIP-Backup") { Patterns = new[] { "*.zip" } };

        private async Task<string?> BackupZielWaehlenAsync()
        {
            var speicher = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (speicher == null) return null;

            var datei = await speicher.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Backup speichern",
                SuggestedFileName = $"PCVerwaltung-Backup-{System.DateTime.Now:yyyy-MM-dd-HHmm}.zip",
                DefaultExtension = "zip",
                FileTypeChoices = new[] { ZipTyp }
            });
            return datei?.Path.LocalPath;
        }

        private async Task<string?> ExportOrdnerWaehlenAsync()
        {
            var speicher = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (speicher == null) return null;

            var ordner = await speicher.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Zielordner für den Export wählen",
                AllowMultiple = false
            });
            return ordner.Count > 0 ? ordner[0].Path.LocalPath : null;
        }

        private async Task<string?> BackupQuelleWaehlenAsync()
        {
            var speicher = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (speicher == null) return null;

            var dateien = await speicher.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Backup auswählen",
                AllowMultiple = false,
                FileTypeFilter = new[] { ZipTyp }
            });
            return dateien.Count > 0 ? dateien[0].Path.LocalPath : null;
        }

        private async void OrdnerAnzeigen(string pfad)
        {
            if (!Directory.Exists(pfad))
            {
                Directory.CreateDirectory(pfad);
            }

            var launcher = TopLevel.GetTopLevel(this)?.Launcher;
            if (launcher != null)
                await launcher.LaunchUriAsync(new System.Uri(Path.GetFullPath(pfad)));
        }
    }
}
