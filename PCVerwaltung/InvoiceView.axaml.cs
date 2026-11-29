using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung
{
    public partial class InvoiceView : UserControl
    {
        private Rechnung? _aktuelleRechnung;
        private bool _listeWirdAktualisiert;

        public InvoiceView()
        {
            InitializeComponent();
            DataContext = App.Data;
            CmbZahlungsart.ItemsSource = Enum.GetValues<Finanzierung>();
            CmbZahlungsart.SelectedItem = Finanzierung.Rechnung;
            ListeAktualisieren(null);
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
                ListeAktualisieren(rechnung);
                RechnungAnzeigen(rechnung);
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Fehler", ex.Message);
            }
        }

        private void ListeAktualisieren(Rechnung? auswahl)
        {
            _listeWirdAktualisiert = true;
            LstRechnungen.ItemsSource = App.Rechnungen
                .OrderByDescending(r => r.Datum)
                .ThenByDescending(r => r.Rechnungsnummer)
                .ToList();
            LstRechnungen.SelectedItem = auswahl;
            _listeWirdAktualisiert = false;
        }

        private void BeiRechnungAusgewaehlt(object? sender, SelectionChangedEventArgs e)
        {
            if (_listeWirdAktualisiert) return;
            if (LstRechnungen.SelectedItem is Rechnung rechnung)
            {
                RechnungAnzeigen(rechnung);
            }
        }

        private void StornoHinweisAnzeigen(Rechnung r)
        {
            string text = "";
            var storno = Rechnung.StornoSuchen(r, App.Rechnungen);
            if (r.IstStorno)
            {
                text = $"Storno zu {r.StornoVon}";
            }
            else if (storno != null)
            {
                text = $"storniert durch {storno.Rechnungsnummer}";
            }
            TxtStornoHinweis.Text = text;
            TxtStornoHinweis.IsVisible = text.Length > 0;
            BtnStornieren.IsEnabled = Rechnung.KannStorniertWerden(r, App.Rechnungen);
        }

        private async void BeimStornierenKlick(object? sender, RoutedEventArgs e)
        {
            if (_aktuelleRechnung is null || !Rechnung.KannStorniertWerden(_aktuelleRechnung, App.Rechnungen)) return;

            bool ja = await Dialogs.Bestaetigen(this, "Stornieren",
                $"Rechnung {_aktuelleRechnung.Rechnungsnummer} wirklich stornieren? Es wird eine Stornorechnung erstellt.");
            if (!ja) return;

            try
            {
                var storno = Rechnung.StornoErstellen(_aktuelleRechnung);
                App.Rechnungen.Add(storno);
                ListeAktualisieren(storno);
                RechnungAnzeigen(storno);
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
            StornoHinweisAnzeigen(r);

            var k = r.Kunde;
            var adresszeilen = new[] { $"{k.Vorname} {k.Nachname}".Trim(), k.Strasse, $"{k.Plz} {k.Ort}".Trim() };
            TxtKunde.Text = string.Join(Environment.NewLine, adresszeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));

            DgPositionen.ItemsSource = r.Positionen;
            TxtZwischensumme.Text = $"Zwischensumme ({r.Anzahl} ×): {r.Zwischensumme:0.00} €";
            TxtRabatt.IsVisible = r.RabattProzent > 0;
            TxtRabatt.Text = $"Rabatt {r.RabattProzent:0.##} %: {-r.Rabattbetrag:0.00} €";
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
