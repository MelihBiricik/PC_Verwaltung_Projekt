using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace PCVerwaltung
{
    /// <summary>filtert eine Quell-Collection nach Suchtext, ohne sie zu veraendern.</summary>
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

            if (suchtextWaehler == null)
            {
                throw new ArgumentNullException(nameof(suchtextWaehler));
            }

            _quelle = quelle;
            _suchtextWaehler = suchtextWaehler;
            _anzeige = new ObservableCollection<T>();
            _suchtext = string.Empty;

            _quelle.CollectionChanged += BeiQuelleGeaendert;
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

        /// <summary>
        /// Baut die Anzeige neu auf (z. B. nach Änderung eines Eintrags ohne Änderung der Sammlung).
        /// </summary>
        public void Aktualisieren()
        {
            _anzeige.Clear();

            string suchtext = _suchtext.Trim();

            foreach (T eintrag in _quelle)
            {
                string eintragText = _suchtextWaehler(eintrag);
                if (Passt(eintragText, suchtext))
                {
                    _anzeige.Add(eintrag);
                }
            }
        }

        private void BeiQuelleGeaendert(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Aktualisieren();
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

        /// <summary>Hebt das Abonnement des Änderungsereignisses auf.</summary>
        public void Trennen()
        {
            _quelle.CollectionChanged -= BeiQuelleGeaendert;
        }
    }
}
