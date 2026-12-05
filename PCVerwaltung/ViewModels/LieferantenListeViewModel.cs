using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>ViewModel für die Lieferantenliste.</summary>
public partial class LieferantenListeViewModel : ObservableObject
{
    #region Events

    public event Func<string, string, Task>? MeldungAnzeigen;
    public event Func<string, string, Task<bool>>? BestaetigungAnfordern;
    public event Action<object, Action<object>>? BearbeitenAngefordert;
    public event Action? NeuAngefordert;

    #endregion

    #region Fields

    private readonly GefilterteListe<Lieferant> _lieferantenListe = new(App.Lieferanten, e => $"{e.Name} {e.Ort}");

    #endregion

    #region Properties

    public ObservableCollection<Lieferant> Lieferanten => _lieferantenListe.Anzeige;

    [ObservableProperty]
    private string _suchtext = "";

    partial void OnSuchtextChanged(string value)
    {
        _lieferantenListe.Suchtext = value;
    }

    [ObservableProperty]
    private Lieferant? _ausgewaehlterLieferant;

    #endregion

    #region Hilfsmethoden

    /// <summary>Zeigt eine Meldung an, falls vorhanden.</summary>
    private async Task MeldungZeigenAsync(string titel, string text)
    {
        if (MeldungAnzeigen != null)
        {
            await MeldungAnzeigen(titel, text);
        }
    }

    /// <summary>Fordert eine Bestätigung an, falls vorhanden.</summary>
    private async Task<bool> BestaetigenAsync(string titel, string text)
    {
        return BestaetigungAnfordern != null && await BestaetigungAnfordern(titel, text);
    }

    /// <summary>Löscht einen Eintrag nach Prüfung.</summary>
    private async Task EintragLoeschenAsync()
    {
        if (AusgewaehlterLieferant is null)
        {
            await MeldungZeigenAsync("Löschen", "Bitte zuerst einen Eintrag auswählen.");
            return;
        }

        var verwendung = Verwendungspruefung.WoVerwendet(AusgewaehlterLieferant);
        if (verwendung.Count > 0)
        {
            await MeldungZeigenAsync("Löschen", "Kann nicht gelöscht werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
            return;
        }

        if (await BestaetigenAsync("Löschen", $"'{AusgewaehlterLieferant}' wirklich löschen?"))
        {
            App.Lieferanten.Remove(AusgewaehlterLieferant);
        }
    }

    /// <summary>Bearbeitet einen Eintrag nach Prüfung.</summary>
    private async Task EintragBearbeitenAsync()
    {
        if (AusgewaehlterLieferant is null)
        {
            await MeldungZeigenAsync("Bearbeiten", "Bitte zuerst einen Eintrag auswählen.");
            return;
        }

        var verwendung = Verwendungspruefung.WoVerwendet(AusgewaehlterLieferant);
        if (verwendung.Count > 0)
        {
            await MeldungZeigenAsync("Bearbeiten", "Kann nicht bearbeitet werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
            return;
        }

        var alterLieferant = AusgewaehlterLieferant;
        BearbeitenAngefordert?.Invoke(alterLieferant, neu => Listenhelfer.Ersetzen(App.Lieferanten, alterLieferant, (Lieferant)neu));
    }

    #endregion

    #region Commands

    [RelayCommand]
    private async Task Loeschen()
    {
        await EintragLoeschenAsync();
    }

    [RelayCommand]
    private async Task Bearbeiten()
    {
        await EintragBearbeitenAsync();
    }

    [RelayCommand]
    private void NeuerLieferant()
    {
        NeuAngefordert?.Invoke();
    }

    #endregion

    #region Methods

    /// <summary>Trennt die Liste.</summary>
    public void Trennen()
    {
        _lieferantenListe.Trennen();
    }

    /// <summary>
    /// Event zum Anfordern eines Zielpfades für den CSV-Export.
    /// </summary>
    public event Func<string, Task<string?>>? CsvZielAnfordern;

    /// <summary>
    /// Asynchroner Befehl zum Exportieren der Lieferantenliste.
    /// </summary>
    [RelayCommand]
    private async Task Exportieren()
    {
        // Prüfen, ob der Event-Handler für das Anfordern des Ziels gesetzt ist.
        if (CsvZielAnfordern == null)
            return;

        // Anfordern des Zielpfades.
        var ziel = await CsvZielAnfordern("Lieferanten.csv");

        // Prüfen, ob ein Pfad zurückgegeben wurde.
        if (ziel == null)
            return;

        try
        {
            // Ausführen des Exports.
            CsvExport.Schreiben(Lieferanten, CsvExport.LieferantenSpalten, ziel);

            // Anzeigen der Erfolgsmeldung.
            var n = Lieferanten.Count;
            await MeldungZeigenAsync("Export", $"{n} Einträge nach '{ziel}' exportiert.");
        }
        catch (System.IO.IOException ex)
        {
            await MeldungZeigenAsync("Export fehlgeschlagen", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await MeldungZeigenAsync("Export fehlgeschlagen", ex.Message);
        }
    }

    #endregion
}
