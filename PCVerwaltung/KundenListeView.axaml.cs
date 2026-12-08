using System;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class KundenListeView : UserControl
    {
        private readonly KundenListeViewModel _viewModel;

        public KundenListeView()
        {
            InitializeComponent();
            _viewModel = new KundenListeViewModel();
            DataContext = _viewModel;

            // Events abonnieren
            _viewModel.MeldungAnzeigen += async (titel, text) => await Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += async (titel, text) => await Dialogs.Bestaetigen(this, titel, text);
            _viewModel.BearbeitenAngefordert += BeiBearbeitenAngefordert;
            _viewModel.NeuAngefordert += BeiNeuAngefordert;
            _viewModel.CsvZielAnfordern += name => Dateiauswahl.CsvZielWaehlenAsync(this, name);
        }

        /// <summary>
        /// Wählt einen Datensatz aus.
        /// </summary>
        /// <param name="datensatz">Der auszuwählende Datensatz.</param>
        public void Auswaehlen(object datensatz)
        {
            if (datensatz is Kunde eintrag)
            {
                _viewModel.Auswaehlen(eintrag);
                Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (KundenTabelle.SelectedItem is { } gewaehlt) KundenTabelle.ScrollIntoView(gewaehlt, null); });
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

            if (eintrag is Kunde kunde)
            {
                var ansicht = new KundeView();
                ansicht.ZumBearbeitenLaden(kunde);
                ansicht.Gespeichert += neu =>
                {
                    ersetzen(neu);
                    hauptfenster.KundenListeOeffnen();
                };
                hauptfenster.FormularOeffnen(ansicht);
            }
        }

        private void BeiNeuAngefordert()
        {
            var hauptfenster = TopLevel.GetTopLevel(this) as MainView;
            if (hauptfenster == null) return;

            var ansicht = new KundeView();
            ansicht.Gespeichert += neu =>
            {
                App.Kunden.Add(neu);
                hauptfenster.KundenListeOeffnen();
            };
            hauptfenster.FormularOeffnen(ansicht);
        }
    }
}
