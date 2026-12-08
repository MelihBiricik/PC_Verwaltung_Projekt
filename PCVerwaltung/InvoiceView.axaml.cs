using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class InvoiceView : UserControl
    {
        private readonly RechnungViewModel _viewModel;

        public InvoiceView()
        {
            InitializeComponent();
            _viewModel = new RechnungViewModel(App.Rechnungen, App.Kunden, App.PCs, () => App.Firma.ZahlungszielTage);
            DataContext = _viewModel;
            // Alle Teile-Typen für die Teile-Rechnung bereitstellen
            _viewModel.TeileQuelleSetzen(() => App.Cases.Cast<Komponente>().Concat(App.CPUs).Concat(App.Mainboards).Concat(App.Rams).Concat(App.SSDs).Concat(App.Netzteile));
            _viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        /// <summary>Wählt einen Datensatz aus.</summary>
        public void Auswaehlen(object datensatz)
        {
            if (datensatz is Rechnung eintrag)
            {
                _viewModel.Auswaehlen(eintrag);
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (RechnungenListe.SelectedItem is { } gewaehlt) RechnungenListe.ScrollIntoView(gewaehlt); });
            }
        }

        private async void BeimPdfSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            if (_viewModel.AusgewaehlteRechnung is null)
            {
                await Dialogs.ShowMessage(this, "Keine Rechnung", "Bitte zuerst eine Rechnung erstellen.");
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
                Title = "Rechnung als PDF speichern",
                SuggestedFileName = $"{_viewModel.AusgewaehlteRechnung.Rechnungsnummer}.pdf",
                DefaultExtension = "pdf",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("PDF")
                    {
                        Patterns = new[] { "*.pdf" }
                    }
                }
            });

            if (datei is null) return;

            try
            {
                new RechnungsPdf(_viewModel.AusgewaehlteRechnung).Speichern(datei.Path.LocalPath);
                await Dialogs.ShowMessage(this, "Gespeichert", "Die Rechnung wurde als PDF gespeichert.");
            }
            catch (Exception ex)
            {
                await Dialogs.ShowMessage(this, "Fehler", ex.Message);
            }
        }
    }
}
