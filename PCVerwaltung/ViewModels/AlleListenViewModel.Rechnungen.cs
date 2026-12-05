using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace PCVerwaltung.ViewModels
{
    public partial class AlleListenViewModel
    {
        private bool _rechnungenVerbunden;

        /// <summary>Alle Rechnungen (bezahlt, offen, überfällig, Storno), nach Datum sortiert.</summary>
        public ObservableCollection<RechnungExportZeile> Rechnungen { get; } = new();

        /// <summary>Event zum Anfordern des Zielpfades für den CSV-Export.</summary>
        public event Func<string, Task<string?>>? CsvZielAnfordern;

        /// <summary>Lädt die Rechnungen und aktualisiert sie bei Änderungen der Sammlung.</summary>
        public void RechnungenVerbinden()
        {
            if (_rechnungenVerbunden)
                return;

            _rechnungenVerbunden = true;
            App.Rechnungen.CollectionChanged += BeiRechnungenGeaendert;
            RechnungenAktualisieren();
        }

        private void RechnungenTrennen()
        {
            App.Rechnungen.CollectionChanged -= BeiRechnungenGeaendert;
            _rechnungenVerbunden = false;
        }

        private void BeiRechnungenGeaendert(object? sender, NotifyCollectionChangedEventArgs e) => RechnungenAktualisieren();

        private void RechnungenAktualisieren()
        {
            var zeilen = App.Rechnungen
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Rechnungsnummer)
                .Select(r => new RechnungExportZeile(r, DateTime.Today))
                .ToList();

            Rechnungen.Clear();
            foreach (var zeile in zeilen)
            {
                Rechnungen.Add(zeile);
            }
        }

        [RelayCommand]
        private async Task ExportierenRechnungen()
        {
            await CsvExport.ExportierenAsync(Rechnungen, CsvExport.RechnungenSpalten, "Rechnungen.csv", CsvZielAnfordern, MeldungAnzeigen);
        }
    }
}
