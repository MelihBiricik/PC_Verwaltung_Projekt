namespace PCVerwaltung
{
    using Avalonia.Controls;
    using Avalonia.Interactivity;
    using Avalonia.Platform.Storage;
    using System;
    using System.Linq;
    using PCVerwaltung.Classes;
    using PCVerwaltung.ViewModels;

    public partial class AngebotView : UserControl
    {
        private readonly AngebotViewModel _viewModel;

        public AngebotView()
        {
            InitializeComponent();
            _viewModel = new AngebotViewModel(App.Angebote, App.Kunden, App.PCs, () => App.Firma, () => App.Einstellungen.AngebotGueltigkeitTage);
            DataContext = _viewModel;
            _viewModel.TeileQuelleSetzen(() => App.Cases.Cast<Komponente>().Concat(App.CPUs).Concat(App.Mainboards).Concat(App.Rams).Concat(App.SSDs).Concat(App.Netzteile));
            _viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
        }

        private async void BeimPdfSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            if (_viewModel.AusgewaehltesAngebot is null)
            {
                await Dialogs.ShowMessage(this, "Kein Angebot", "Bitte zuerst ein Angebot erstellen.");
                return;
            }

            var speicher = TopLevel.GetTopLevel(this)?.StorageProvider;
            if (speicher is null)
            {
                await Dialogs.ShowMessage(this, "Fehler", "Der Dateidialog ist nicht verfügbar.");
                return;
            }

            var datei = await speicher.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Angebot als PDF speichern",
                SuggestedFileName = $"{_viewModel.AusgewaehltesAngebot.Angebotsnummer}.pdf",
                DefaultExtension = "pdf",
                FileTypeChoices = new[] { new FilePickerFileType("PDF") { Patterns = new[] { "*.pdf" } } }
            });

            if (datei is null)
                return;

            try
            {
                new AngebotPdf(_viewModel.AusgewaehltesAngebot).Speichern(datei.Path.LocalPath);
                await Dialogs.ShowMessage(this, "Gespeichert", "Das Angebot wurde als PDF gespeichert.");
            }
            catch (Exception ex)
            {
                await Dialogs.ShowMessage(this, "Fehler", ex.Message);
            }
        }
    }
}
