using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels
{
    public partial class LagerViewModel
    {
        public static readonly string[] BewegungsTypen = { "Alle", "Zugang", "Abgang" };
        public static readonly string[] BewegungsGruende = new[] { "Alle" }.Concat(Enum.GetNames<Lagergrund>()).ToArray();

        public ObservableCollection<Lagerbewegung> Bewegungen { get; } = new ObservableCollection<Lagerbewegung>();

        private ObservableCollection<Lagerbewegung>? _bewegungsQuelle;

        [ObservableProperty]
        private string _bewegungsSuchtext = "";

        partial void OnBewegungsSuchtextChanged(string value)
        {
            BewegungenAktualisieren();
        }

        [ObservableProperty]
        private string _bewegungsTyp = "Alle";

        partial void OnBewegungsTypChanged(string value)
        {
            BewegungenAktualisieren();
        }

        [ObservableProperty]
        private string _bewegungsGrund = "Alle";

        partial void OnBewegungsGrundChanged(string value)
        {
            BewegungenAktualisieren();
        }

        [ObservableProperty]
        private DateTimeOffset? _bewegungenVon;

        partial void OnBewegungenVonChanged(DateTimeOffset? value)
        {
            BewegungenAktualisieren();
        }

        [ObservableProperty]
        private DateTimeOffset? _bewegungenBis;

        partial void OnBewegungenBisChanged(DateTimeOffset? value)
        {
            BewegungenAktualisieren();
        }

        public void BewegungenVerbinden(ObservableCollection<Lagerbewegung> quelle)
        {
            if (_bewegungsQuelle != null)
            {
                _bewegungsQuelle.CollectionChanged -= _bewegungsQuelle_CollectionChanged;
            }

            _bewegungsQuelle = quelle;
            _bewegungsQuelle.CollectionChanged += _bewegungsQuelle_CollectionChanged;
            BewegungenAktualisieren();
        }

        private void _bewegungsQuelle_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            BewegungenAktualisieren();
        }

        public void BewegungenTrennen()
        {
            if (_bewegungsQuelle != null)
            {
                _bewegungsQuelle.CollectionChanged -= _bewegungsQuelle_CollectionChanged;
                _bewegungsQuelle = null;
            }
        }

        public void BewegungenAktualisieren()
        {
            if (_bewegungsQuelle == null) return;

            Bewegungen.Clear();
            var gefilterteBewegungen = Filtern(
                _bewegungsQuelle,
                BewegungsSuchtext,
                BewegungsTyp,
                BewegungsGrund,
                BewegungenVon?.DateTime,
                BewegungenBis?.DateTime
            );

            foreach (var bewegung in gefilterteBewegungen)
            {
                Bewegungen.Add(bewegung);
            }
        }

        public static IEnumerable<Lagerbewegung> Filtern(
            IEnumerable<Lagerbewegung> quelle,
            string suchtext,
            string typ,
            string grund,
            DateTime? von,
            DateTime? bis)
        {
            return quelle.Where(bewegung =>
            {
                // Suchtext (Teilbezeichnung)
                if (!string.IsNullOrEmpty(suchtext) &&
                    !bewegung.Teilbezeichnung.Contains(suchtext, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                // Typ (Zugang/Abgang)
                if (typ == "Zugang" && bewegung.Menge <= 0) return false;
                if (typ == "Abgang" && bewegung.Menge >= 0) return false;

                // Grund
                if (grund != "Alle" && bewegung.Grund.ToString() != grund) return false;

                // Datum Von
                if (von.HasValue && bewegung.Datum.Date < von.Value.Date) return false;

                // Datum Bis
                if (bis.HasValue && bewegung.Datum.Date > bis.Value.Date) return false;

                return true;
            }).OrderByDescending(bewegung => bewegung.Datum);
        }
    }
}
