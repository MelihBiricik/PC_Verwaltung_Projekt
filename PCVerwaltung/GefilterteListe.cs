using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace PCVerwaltung
{
    public class GefilterteListe<T> where T : class
    {
        private readonly ObservableCollection<T> _quelle;
        private readonly Func<T, string> _suchtextWaehler;
        private readonly ObservableCollection<T> _anzeige;
        private string _suchtext;

        public GefilterteListe(ObservableCollection<T> quelle, Func<T, string> suchtextWaehler)
        {
            if (quelle == null)
            {
                throw new ArgumentNullException(nameof(quelle));
            }

            _quelle = quelle;
            _suchtextWaehler = suchtextWaehler;
            _anzeige = new ObservableCollection<T>();
            _suchtext = string.Empty;

            _quelle.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) => Aktualisieren();
            Aktualisieren();
        }

        public ObservableCollection<T> Anzeige => _anzeige;

        public string Suchtext
        {
            get => _suchtext;
            set
            {
                _suchtext = value ?? string.Empty;
                Aktualisieren();
            }
        }

        private void Aktualisieren()
        {
            _anzeige.Clear();

            string suchtext = _suchtext.Trim();

            foreach (T item in _quelle)
            {
                string itemText = _suchtextWaehler(item);
                if (Passt(itemText, suchtext))
                {
                    _anzeige.Add(item);
                }
            }
        }

        private static bool Passt(string? text, string? suchtext)
        {
            if (string.IsNullOrEmpty(suchtext))
            {
                return true;
            }

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            return text.Contains(suchtext, StringComparison.OrdinalIgnoreCase);
        }
    }
}
