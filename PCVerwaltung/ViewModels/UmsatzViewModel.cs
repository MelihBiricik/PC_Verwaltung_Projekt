using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{

    public partial class UmsatzViewModel : ObservableObject
    {
        private readonly ObservableCollection<Rechnung> _rechnungen;

        public UmsatzViewModel(ObservableCollection<Rechnung> rechnungen)
        {
            _rechnungen = rechnungen;
            Aktualisieren();
        }

        public void Verbinden()
        {
            _rechnungen.CollectionChanged -= UmsatzViewModelOnCollectionChanged;
            _rechnungen.CollectionChanged += UmsatzViewModelOnCollectionChanged;
            Aktualisieren();
        }

        private void UmsatzViewModelOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Aktualisieren();
        }

        public void Trennen()
        {
            _rechnungen.CollectionChanged -= UmsatzViewModelOnCollectionChanged;
        }

        private void Aktualisieren()
        {
            var monate = Umsatzauswertung.NachMonatGruppieren(_rechnungen);
            Monate = monate;
            HatDaten = monate.Count > 0;
            HatKeineDaten = !HatDaten;
            var g = Umsatzauswertung.Gesamtsumme(monate);
            GesamtText = $"Gesamt: {g.AnzahlRechnungen} Rechnung(en), Netto {g.SummeNetto:0.00} €, MwSt {g.SummeMwSt:0.00} €, Brutto {g.SummeBrutto:0.00} €";
        }

        [ObservableProperty]
        private List<Monatsumsatz> monate = new();

        [ObservableProperty]
        private bool hatDaten;

        [ObservableProperty]
        private bool hatKeineDaten = true;

        [ObservableProperty]
        private string gesamtText = "";
    }
}
