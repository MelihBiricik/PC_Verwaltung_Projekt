using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace PCVerwaltung.ViewModels
{

    /// <summary>
    /// Definiert die verfügbaren Ansichten in der PC-Verwaltung.
    /// </summary>
    public enum Ansicht
    {
        Start,
        AlleListen,
        Gehaeuse,
        Cpu,
        Mainboard,
        Ram,
        Ssd,
        Netzteil,
        PcZusammenstellen,
        Rechnung,
        Firmendaten,
        Umsatz,
        KundeEinpflegen,
        IpAdressen,
        OffeneRechnungen
    }

    /// <summary>
    /// ViewModel für die Hauptansicht.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly Func<Ansicht, object> _ansichtErstellen;

        /// <summary>
        /// Initialisiert eine neue Instanz der MainViewModel-Klasse.
        /// </summary>
        /// <param name="ansichtErstellen">Eine Funktion, die zu einer Ansicht das passende Steuerelement erstellt.</param>
        public MainViewModel(Func<Ansicht, object> ansichtErstellen)
        {
            _ansichtErstellen = ansichtErstellen;
            AktuelleAnsicht = _ansichtErstellen(Ansicht.Start);
        }

        /// <summary>
        /// Ruft die aktuelle Ansicht ab oder legt diese fest.
        /// </summary>
        [ObservableProperty]
        private object? _aktuelleAnsicht;

        /// <summary>
        /// Tritt auf, um eine Meldung anzuzeigen.
        /// </summary>
        public event Func<string, string, Task>? MeldungAnzeigen;

        /// <summary>
        /// Öffnet die angegebene Ansicht.
        /// </summary>
        /// <param name="ansicht">Die zu öffnende Ansicht.</param>
        [RelayCommand]
        private void Oeffnen(Ansicht ansicht) => AktuelleAnsicht = _ansichtErstellen(ansicht);

        /// <summary>
        /// Öffnet ein Formular.
        /// </summary>
        /// <param name="ansicht">Das zu öffnende Formular.</param>
        public void FormularOeffnen(object ansicht) => AktuelleAnsicht = ansicht;

        /// <summary>
        /// Öffnet die Liste aller Einträge.
        /// </summary>
        public void AlleListenOeffnen() => Oeffnen(Ansicht.AlleListen);

        /// <summary>
        /// Bearbeitet einen Kunden.
        /// </summary>
        /// <returns>Eine Aufgabe, die den asynchronen Vorgang darstellt.</returns>
        [RelayCommand]
        private async Task KundeBearbeiten()
        {
            if (MeldungAnzeigen != null)
                await MeldungAnzeigen("Kunden", "Noch nicht verfügbar.");
        }
    }
}
