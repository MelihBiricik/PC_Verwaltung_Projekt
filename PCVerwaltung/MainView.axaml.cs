using Darstellung = PCVerwaltung.Classes.Darstellung;
using Einstellungen = PCVerwaltung.Classes.Einstellungen;
using Avalonia.Controls;
using Avalonia.Threading;
using PCVerwaltung.ViewModels;

namespace PCVerwaltung
{
    public partial class MainView : Window
    {
        private readonly MainViewModel _vm;
        private readonly DispatcherTimer _snackbarZeitgeber;

        public MainView()
        {
            InitializeComponent();
            _vm = new MainViewModel(AnsichtErstellen);
            DataContext = _vm;
            _snackbarZeitgeber = new DispatcherTimer { Interval = Rueckgaengig.Gueltigkeit };
            _snackbarZeitgeber.Tick += (_, _) =>
            {
                _snackbarZeitgeber.Stop();
                _vm.SnackbarAusblenden();
            };
            Rueckgaengig.Geaendert += BeiRueckgaengigGeaendert;
            _vm.DatensatzAuswahlAngefordert += BeiDatensatzAuswahlAngefordert;
            _vm.SuchfeldFokusAngefordert += () => Dispatcher.UIThread.Post(() => SuchFeld.Focus());
            Closed += (_, _) =>
            {
                _snackbarZeitgeber.Stop();
                Rueckgaengig.Geaendert -= BeiRueckgaengigGeaendert;
            };
            AddHandler(KeyDownEvent, BeiTasteGedrueckt, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        }

        /// <summary>Verarbeitet die globalen Tastenkürzel Strg/Cmd+S, Strg/Cmd+F und Esc.</summary>
        private async void BeiTasteGedrueckt(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            var ansicht = _vm.AktuelleAnsicht as Avalonia.Controls.Control;
            if (e.Key == Avalonia.Input.Key.S && Tastenkuerzel.IstBefehlstaste(e.KeyModifiers))
            {
                if (Tastenkuerzel.BefehlAusfuehren(ansicht?.DataContext, "SpeichernCommand")) e.Handled = true;
            }
            else if (e.Key == Avalonia.Input.Key.F && Tastenkuerzel.IstBefehlstaste(e.KeyModifiers))
            {
                _vm.SucheAufklappenCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Avalonia.Input.Key.Escape && e.KeyModifiers == Avalonia.Input.KeyModifiers.None)
            {
                await BeiEscapeAsync(e, ansicht);
            }
        }

        /// <summary>Esc-Reihenfolge: Suchfeld/Trefferliste leeren, sonst Formular nach Rückfrage leeren.</summary>
        private async System.Threading.Tasks.Task BeiEscapeAsync(Avalonia.Input.KeyEventArgs e, Avalonia.Controls.Control? ansicht)
        {
            if (FocusManager?.GetFocusedElement() is Avalonia.Controls.ComboBox { IsDropDownOpen: true })
            {
                return; // offene Auswahlliste schließt sich selbst
            }
            if (SuchFeld.IsKeyboardFocusWithin)
            {
                return; // das Suchfeld leert sich über sein eigenes KeyBinding
            }
            if (_vm.IstTrefferlisteOffen || _vm.Suchbegriff.Length > 0 && SuchFeld.IsFocused)
            {
                _vm.SucheLeerenCommand.Execute(null);
                e.Handled = true;
                return;
            }
            var datenkontext = ansicht?.DataContext;
            if (!Tastenkuerzel.HatBefehl(datenkontext, "AbbrechenCommand") || !Tastenkuerzel.HatEingaben(datenkontext))
            {
                return;
            }
            e.Handled = true;
            if (await Dialogs.Bestaetigen(this, "Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
            {
                Tastenkuerzel.BefehlAusfuehren(datenkontext, "AbbrechenCommand");
            }
        }

        /// <summary>
        /// Wird aufgerufen, wenn der ViewModel eine Datensatzauswahl von einer Unteransicht anfordert.
        /// </summary>
        /// <param name="ansicht">Die Ansicht, die den Datensatz auswählen soll.</param>
        /// <param name="datensatz">Der auszuwählende Datensatz.</param>
        private void BeiDatensatzAuswahlAngefordert(object? ansicht, object datensatz)
        {
            Dispatcher.UIThread.Post(() =>
            {
                switch (ansicht)
                {
                    case LagerView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case KundenListeView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case OffeneRechnungenView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case InvoiceView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case BestellungenListeView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case LieferantenListeView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case AllListsView v:
                        v.Auswaehlen(datensatz);
                        break;
                    case AngeboteListeView v:
                        v.Auswaehlen(datensatz);
                        break;
                }
            }, DispatcherPriority.Loaded);
        }

        /// <summary>
        /// Wird aufgerufen, wenn auf einen Suchtreffer-Button geklickt wird.
        /// </summary>
        /// <param name="sender">Der Absender des Ereignisses.</param>
        /// <param name="e">Die Ereignisargumente.</param>
        private void BeimTrefferKlicken(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is Button { DataContext: Suchtreffer treffer })
            {
                _vm.TrefferOeffnenCommand.Execute(treffer);
            }
        }

        /// <summary>Zeigt die Snackbar nach einer Löschung und startet die Ablaufzeit neu; der Zeitgeber blendet auch den Hinweis „Wiederherstellen nicht mehr möglich“ wieder aus.</summary>
        private void BeiRueckgaengigGeaendert()
        {
            _vm.SnackbarAktualisieren();
            _snackbarZeitgeber.Stop();
            _snackbarZeitgeber.Interval = Rueckgaengig.Gueltigkeit;
            _snackbarZeitgeber.Start();
        }

        /// <summary>
        /// Öffnet ein Formular in der Hauptansicht.
        /// </summary>
        /// <param name="ansicht">Die anzuzeigende UserControl.</param>
        public void FormularOeffnen(UserControl ansicht) => _vm.FormularOeffnen(ansicht);

        /// <summary>
        /// Öffnet die Übersicht aller Listen.
        /// </summary>
        public void AlleListenOeffnen() => _vm.AlleListenOeffnen();

        /// <summary>
        /// Öffnet die Kundenliste.
        /// </summary>
        public void KundenListeOeffnen() => _vm.KundenListeOeffnen();

        /// <summary>
        /// Öffnet die Lieferantenliste.
        /// </summary>
        public void LieferantenListeOeffnen() => _vm.LieferantenListeOeffnen();

        /// <summary>Schaltet zwischen hellem und dunklem Design um und speichert die Wahl.</summary>
        private void BeimThemaUmschaltenKlicken(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var neu = Themenwechsel.IstDunkel() ? Darstellung.Hell : Darstellung.Dunkel;
            App.Einstellungen = App.Einstellungen.MitDarstellung(neu);
        }

        private object AnsichtErstellen(Ansicht ansicht)
        {
            switch (ansicht)
            {
                // _vm erst beim Klick lesen: die erste Startseite entsteht schon im Konstruktor von MainViewModel
                case Ansicht.Start: return new StartView(ansicht => _vm.OeffnenCommand.Execute(ansicht));
                case Ansicht.Gehaeuse:
                    var gehaeuse = new GehaeuseView();
                    gehaeuse.Gespeichert += daten => App.Cases.Add(daten);
                    return gehaeuse;
                case Ansicht.Mainboard:
                    var mainboard = new MainboardView();
                    mainboard.Gespeichert += daten => App.Mainboards.Add(daten);
                    return mainboard;
                case Ansicht.Cpu:
                    var cpu = new CpuView();
                    cpu.Gespeichert += daten => App.CPUs.Add(daten);
                    return cpu;
                case Ansicht.Ram:
                    var ram = new RamView();
                    ram.Gespeichert += daten => App.Rams.Add(daten);
                    return ram;
                case Ansicht.Ssd:
                    var ssd = new SsdView();
                    ssd.Gespeichert += daten => App.SSDs.Add(daten);
                    return ssd;
                case Ansicht.Netzteil:
                    var netzteil = new NetzteilView();
                    netzteil.Gespeichert += daten => App.Netzteile.Add(daten);
                    return netzteil;
                case Ansicht.KundeEinpflegen:
                    var kunde = new KundeView();
                    kunde.Gespeichert += daten => App.Kunden.Add(daten);
                    return kunde;
                case Ansicht.KundenListe: return new KundenListeView();
                case Ansicht.PcZusammenstellen: return new PcBuilderView();
                case Ansicht.Rechnung: return new InvoiceView();
                case Ansicht.AngebotErstellen: return new AngebotView();
                case Ansicht.Angebote: return new AngeboteListeView();
                case Ansicht.Firmendaten: return new FirmendatenView();
                case Ansicht.Einstellungen: return new EinstellungenView();
                case Ansicht.Umsatz: return new UmsatzView();
                case Ansicht.Auswertungen: return new AuswertungenView();
                case Ansicht.IpAdressen: return new IpAdressenView();
                case Ansicht.OffeneRechnungen: return new OffeneRechnungenView();
                case Ansicht.Lager: return new LagerView();
                case Ansicht.LieferantenListe: return new LieferantenListeView();
                case Ansicht.LieferantEinpflegen:
                    var lieferant = new LieferantView();
                    lieferant.Gespeichert += daten => App.Lieferanten.Add(daten);
                    return lieferant;
                case Ansicht.Bestellung:
                    var bestellung = new BestellungView();
                    bestellung.Gespeichert += daten => App.Bestellungen.Add(daten);
                    return bestellung;
                case Ansicht.BestellungenListe:
                    return new BestellungenListeView();
                default: return new AllListsView();
            }
        }
    }
}
