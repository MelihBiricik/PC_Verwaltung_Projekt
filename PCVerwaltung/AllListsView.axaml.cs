using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class AllListsView : UserControl
    {
        private readonly AlleListenViewModel _viewModel;

        public AllListsView()
        {
            InitializeComponent();
            _viewModel = new AlleListenViewModel();
            DataContext = _viewModel;

            // Events abonnieren
            _viewModel.MeldungAnzeigen += async (titel, text) => await Dialogs.ShowMessage(this, titel, text);
            _viewModel.BestaetigungAnfordern += async (titel, text) => await Dialogs.Bestaetigen(this, titel, text);
            _viewModel.BearbeitenAngefordert += BeiBearbeitenAngefordert;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _viewModel.Trennen();
        }

        private void BeiBearbeitenAngefordert(object eintrag, Action<object> ersetzen)
        {
            var hauptfenster = TopLevel.GetTopLevel(this) as MainView;
            if (hauptfenster == null)
                return;

            UserControl? formular = null;

            switch (eintrag)
            {
                case Case gehaeuse:
                    formular = GehaeuseFormularErstellen(gehaeuse, neu => ersetzen(neu), hauptfenster);
                    break;
                case CPU cpu:
                    formular = CpuFormularErstellen(cpu, neu => ersetzen(neu), hauptfenster);
                    break;
                case Mainboard mainboard:
                    formular = MainboardFormularErstellen(mainboard, neu => ersetzen(neu), hauptfenster);
                    break;
                case Ram ram:
                    formular = RamFormularErstellen(ram, neu => ersetzen(neu), hauptfenster);
                    break;
                case SSD ssd:
                    formular = SsdFormularErstellen(ssd, neu => ersetzen(neu), hauptfenster);
                    break;
                case Netzteil netzteil:
                    formular = NetzteilFormularErstellen(netzteil, neu => ersetzen(neu), hauptfenster);
                    break;
                case Kunde kunde:
                    formular = KundeFormularErstellen(kunde, neu => ersetzen(neu), hauptfenster);
                    break;
            }

            if (formular != null)
            {
                hauptfenster.FormularOeffnen(formular);
            }
        }

        private UserControl GehaeuseFormularErstellen(Case eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new GehaeuseView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl CpuFormularErstellen(CPU eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new CpuView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl MainboardFormularErstellen(Mainboard eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new MainboardView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl RamFormularErstellen(Ram eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new RamView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl SsdFormularErstellen(SSD eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new SsdView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl NetzteilFormularErstellen(Netzteil eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new NetzteilView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }

        private UserControl KundeFormularErstellen(Kunde eintrag, Action<object> ersetzen, MainView hauptfenster)
        {
            var ansicht = new KundeView();
            ansicht.ZumBearbeitenLaden(eintrag);
            ansicht.Gespeichert += neu =>
            {
                ersetzen(neu);
                hauptfenster.AlleListenOeffnen();
            };
            return ansicht;
        }
    }
}
