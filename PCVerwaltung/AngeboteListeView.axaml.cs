using Avalonia.Controls;
using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung
{
    public partial class AngeboteListeView : UserControl
    {
        private readonly AngeboteListeViewModel _viewModel;

        public AngeboteListeView()
        {
            InitializeComponent();
            _viewModel = new AngeboteListeViewModel(App.Angebote, App.Rechnungen, () => App.Firma.ZahlungszielTage, Datenspeicher.AngeboteSpeichern, Datenspeicher.KomponentenSpeichern);
            DataContext = _viewModel;

            // Events abonnieren
            _viewModel.MeldungAnzeigen += async (titel, text) => await Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += async (titel, text) => await Dialogs.Bestaetigen(this, titel, text);
            // CsvZielAnfordern nicht vorhanden
        }

        /// <summary>
        /// Wählt einen Datensatz aus, falls es sich um ein Angebot handelt.
        /// </summary>
        /// <param name="datensatz">Der auszuwählende Datensatz.</param>
        public void Auswaehlen(object datensatz)
        {
            if (datensatz is Angebot eintrag)
            {
                _viewModel.Auswaehlen(eintrag);
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (AngeboteTabelle.SelectedItem is { } gewaehlt) AngeboteTabelle.ScrollIntoView(gewaehlt, null); });
            }
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _viewModel.Trennen();
        }

        private async void BeimPdfSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            if (_viewModel.AusgewaehltesAngebot == null)
            {
                await Dialogs.ShowMessage(this, "Info", "Kein Angebot");
                return;
            }

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var options = new FilePickerSaveOptions
            {
                Title = "Angebot als PDF speichern",
                DefaultExtension = "pdf",
                SuggestedFileName = $"{_viewModel.AusgewaehltesAngebot.Angebotsnummer}.pdf",
                FileTypeChoices = new[] { new FilePickerFileType("PDF") { Patterns = new[] { "*.pdf" } } }
            };

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(options);
            if (file != null)
            {
                try
                {
                    new AngebotPdf(_viewModel.AusgewaehltesAngebot).Speichern(file.Path.LocalPath);
                    await Dialogs.ShowMessage(this, "Erfolg", "Angebot wurde erfolgreich als PDF gespeichert.");
                }
                catch (Exception ex)
                {
                    await Dialogs.ShowMessage(this, "Fehler", $"Das Speichern ist fehlgeschlagen: {ex.Message}");
                }
            }
        }
    }
}
