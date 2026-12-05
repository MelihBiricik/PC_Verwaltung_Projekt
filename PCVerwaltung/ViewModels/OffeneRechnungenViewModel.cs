using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class OffeneRechnungenViewModel : ObservableObject
    {
        private readonly ObservableCollection<Rechnung> _rechnungen;

        public OffeneRechnungenViewModel(ObservableCollection<Rechnung> rechnungen)
        {
            _rechnungen = rechnungen;
        }

        public void Verbinden()
        {
            _rechnungen.CollectionChanged -= BeiSammlungGeaendert;
            _rechnungen.CollectionChanged += BeiSammlungGeaendert;
            Aktualisieren();
        }

        private void BeiSammlungGeaendert(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Aktualisieren();
        }

        public void Trennen()
        {
            _rechnungen.CollectionChanged -= BeiSammlungGeaendert;
        }

        private void Aktualisieren()
        {
            var zeilen = _rechnungen
                .Where(r => r.IstOffen(_rechnungen))
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Rechnungsnummer)
                .Select(r => new OffeneRechnungZeile(r, DateTime.Today))
                .ToList();

            Zeilen.Clear();
            foreach (var zeile in zeilen)
            {
                Zeilen.Add(zeile);
            }

            HatDaten = Zeilen.Count > 0;
            HatKeineDaten = !HatDaten;

            decimal summe = Zeilen.Sum(z => z.Betrag);
            int anzahl = Zeilen.Count;
            int ueberfaellig = Zeilen.Count(z => z.IstUeberfaellig);

            SummeText = $"Offene Summe: {summe:0.00} € ({anzahl} Rechnung(en), davon {ueberfaellig} überfällig)";
        }

        /// <summary>
        /// Die offenen Rechnungen.
        /// </summary>
        public ObservableCollection<OffeneRechnungZeile> Zeilen { get; } = new();

        [ObservableProperty]
        private OffeneRechnungZeile? _ausgewaehlteZeile;

        [ObservableProperty]
        private bool _hatDaten;

        [ObservableProperty]
        private bool _hatKeineDaten = true;

        [ObservableProperty]
        private string _summeText = "";

        public event Func<string, string, Task>? MeldungAnzeigen;

        private async Task MeldungAnzeigenAsync(string titel, string text)
        {
            if (MeldungAnzeigen != null)
            {
                await MeldungAnzeigen(titel, text);
            }
        }

        /// <summary>
        /// Event zum Anfordern des Zielpfades für den CSV-Export.
        /// </summary>
        public event Func<string, Task<string?>>? CsvZielAnfordern;

        /// <summary>
        /// Exportiert die Daten in eine CSV-Datei.
        /// </summary>
        [RelayCommand]
        private async Task Exportieren()
        {
            // Wenn kein Event-Handler vorhanden ist, abbrechen
            if (CsvZielAnfordern == null)
            {
                return;
            }

            // Zielpfad anfordern
            string? ziel = await CsvZielAnfordern("Rechnungen.csv");

            // Wenn kein Ziel zurückgegeben wurde, abbrechen
            if (ziel == null)
            {
                return;
            }

            try
            {
                // CSV-Export durchführen
                CsvExport.Schreiben(Zeilen, CsvExport.RechnungenSpalten, ziel);

                // Erfolgsmeldung anzeigen
                int n = Zeilen.Count;
                await MeldungAnzeigenAsync("Export", $"{n} Einträge nach '{ziel}' exportiert.");
            }
            catch (System.IO.IOException ex)
            {
                await MeldungAnzeigenAsync("Export fehlgeschlagen", ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                await MeldungAnzeigenAsync("Export fehlgeschlagen", ex.Message);
            }
        }

        [RelayCommand]
        private async Task BezahltMarkieren()
        {
            if (AusgewaehlteZeile is null)
            {
                await MeldungAnzeigenAsync("Offene Rechnungen", "Bitte zuerst eine Rechnung auswählen.");
                return;
            }

            var rechnung = AusgewaehlteZeile.Rechnung;
            try
            {
                rechnung.AlsBezahltMarkieren(DateTime.Today);
            }
            catch (ArgumentException ex)
            {
                await MeldungAnzeigenAsync("Fehler", ex.Message);
                return;
            }

            int index = _rechnungen.IndexOf(rechnung);
            if (index >= 0)
            {
                // Ersetzen löst CollectionChanged aus und aktualisiert die Liste.
                _rechnungen[index] = rechnung;
            }
        }
    }
}
