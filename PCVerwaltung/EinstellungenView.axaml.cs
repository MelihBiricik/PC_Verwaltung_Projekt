using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Persistenz;
using PCVerwaltung.ViewModels;
using System.IO;
using System.Threading.Tasks;

namespace PCVerwaltung
{
    public partial class EinstellungenView : UserControl
    {
        public EinstellungenView()
        {
            InitializeComponent();

            var viewModel = new EinstellungenViewModel(
                JsonSpeicher.Ordner,
                Datenverwaltung.DemoDatenLaden,
                Datenverwaltung.AlleDatenZuruecksetzen,
                OrdnerAnzeigen
            );

            DataContext = viewModel;

            viewModel.MeldungAnzeigen += (titel, text) => Dialogs.ShowMessage(this, titel, text);
            viewModel.BestaetigungAnfordern += (titel, text) => Dialogs.Bestaetigen(this, titel, text);
        }

        private async void OrdnerAnzeigen(string pfad)
        {
            if (!Directory.Exists(pfad))
            {
                Directory.CreateDirectory(pfad);
            }

            var launcher = TopLevel.GetTopLevel(this)?.Launcher;
            if (launcher != null)
                await launcher.LaunchUriAsync(new System.Uri(Path.GetFullPath(pfad)));
        }
    }
}
