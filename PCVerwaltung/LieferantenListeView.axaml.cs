using System;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class LieferantenListeView : UserControl
    {
        private readonly LieferantenListeViewModel _viewModel;

        public LieferantenListeView()
        {
            InitializeComponent();
            _viewModel = new LieferantenListeViewModel();
            DataContext = _viewModel;

            // Events abonnieren
            _viewModel.MeldungAnzeigen += async (titel, text) => await Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += async (titel, text) => await Dialogs.Bestaetigen(this, titel, text);
            _viewModel.BearbeitenAngefordert += BeiBearbeitenAngefordert;
            _viewModel.NeuAngefordert += BeiNeuAngefordert;
            _viewModel.CsvZielAnfordern += name => Dateiauswahl.CsvZielWaehlenAsync(this, name);
        }

        /// <summary>Wählt den angegebenen Datensatz aus.</summary>
        public void Auswaehlen(object datensatz)
        {
            if (datensatz is Lieferant eintrag)
            {
                _viewModel.Auswaehlen(eintrag);
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (LieferantenTabelle.SelectedItem is { } gewaehlt) LieferantenTabelle.ScrollIntoView(gewaehlt, null); });
            }
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _viewModel.Trennen();
        }

        private void BeiBearbeitenAngefordert(object eintrag, Action<object> ersetzen)
        {
            var hauptfenster = TopLevel.GetTopLevel(this) as MainView;
            if (hauptfenster == null) return;

            if (eintrag is Lieferant lieferant)
            {
                var ansicht = new LieferantView();
                ansicht.ZumBearbeitenLaden(lieferant);
                ansicht.Gespeichert += neu =>
                {
                    ersetzen(neu);
                    hauptfenster.LieferantenListeOeffnen();
                };
                hauptfenster.FormularOeffnen(ansicht);
            }
        }

        private void BeiNeuAngefordert()
        {
            var hauptfenster = TopLevel.GetTopLevel(this) as MainView;
            if (hauptfenster == null) return;

            var ansicht = new LieferantView();
            ansicht.Gespeichert += neu =>
            {
                App.Lieferanten.Add(neu);
                hauptfenster.LieferantenListeOeffnen();
            };
            hauptfenster.FormularOeffnen(ansicht);
        }
    }
}
