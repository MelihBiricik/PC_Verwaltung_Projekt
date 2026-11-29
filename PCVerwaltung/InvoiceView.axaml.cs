using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class InvoiceView : UserControl
    {
        private Rechnung? _aktuelleRechnung;

        public InvoiceView()
        {
            InitializeComponent();
            DataContext = App.Data;
            CmbZahlungsart.ItemsSource = Enum.GetValues<Finanzierung>();
            CmbZahlungsart.SelectedItem = Finanzierung.Rechnung;
        }

        private async void BeimErstellenKlick(object? sender, RoutedEventArgs e)
        {
            var kunde = CmbKunde.SelectedItem as Kunde;
            var pc = CmbPc.SelectedItem as PC;
            var finanzierung = CmbZahlungsart.SelectedItem as Finanzierung?;

            if (kunde == null || pc == null)
            {
                await Dialogs.ShowMessage(this, "Auswahl unvollständig", "Bitte Kunde und PC auswählen.");
                return;
            }

            try
            {
                var zahlungsart = finanzierung ?? Finanzierung.Rechnung;
                int anzahl = (int)(NudAnzahl.Value ?? 1);
                decimal rabattProzent = NudRabatt.Value ?? 0;
                DateTime? faellig = zahlungsart == Finanzierung.Bar ? null : DateTime.Today.AddDays(App.Firma.ZahlungszielTage);
                var rechnung = new Rechnung(kunde, pc, zahlungsart, anzahl, rabattProzent, faellig);
                App.Rechnungen.Add(rechnung);
                RechnungAnzeigen(rechnung);
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Fehler", ex.Message);
            }
        }

        private void RechnungAnzeigen(Rechnung r)
        {
            _aktuelleRechnung = r;
            BtnPdf.IsEnabled = true;
            
            RechnungsBereich.IsVisible = true;
            TxtNummer.Text = $"Rechnungsnummer: {r.Rechnungsnummer}";
            TxtDatum.Text = $"Datum: {r.Datum:dd.MM.yyyy}";

            var k = r.Kunde;
            var adresszeilen = new[] { $"{k.Vorname} {k.Nachname}".Trim(), k.Strasse, $"{k.Plz} {k.Ort}".Trim() };
            TxtKunde.Text = string.Join(Environment.NewLine, adresszeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));

            DgPositionen.ItemsSource = r.Positionen;
            TxtZwischensumme.Text = $"Zwischensumme ({r.Anzahl} ×): {r.Zwischensumme:0.00} €";
            TxtRabatt.IsVisible = r.RabattProzent > 0;
            TxtRabatt.Text = $"Rabatt {r.RabattProzent:0.##} %: -{r.Rabattbetrag:0.00} €";
            TxtFaellig.IsVisible = r.Faellig.HasValue;
            TxtFaellig.Text = r.Faellig.HasValue ? $"Zahlbar bis {r.Faellig:dd.MM.yyyy}" : "";
            TxtNetto.Text = $"Netto: {r.Nettosumme:0.00} €";
            TxtMwst.Text = $"MwSt 19 %: {r.Mehrwertsteuer:0.00} €";
            TxtBrutto.Text = $"Brutto: {r.Bruttosumme:0.00} €";
            TxtZahlungsart.Text = $"Zahlungsart: {r.Finanzierung}";
        }

        private async void BeimPdfSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            if (_aktuelleRechnung is null)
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
                SuggestedFileName = $"{_aktuelleRechnung.Rechnungsnummer}.pdf",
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
                new RechnungsPdf(_aktuelleRechnung).Speichern(datei.Path.LocalPath);
                await Dialogs.ShowMessage(this, "Gespeichert", "Die Rechnung wurde als PDF gespeichert.");
            }
            catch (Exception ex)
            {
                await Dialogs.ShowMessage(this, "Fehler", ex.Message);
            }
        }
    }
}
