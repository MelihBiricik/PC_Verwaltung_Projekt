using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>
/// ViewModel für die Kundenliste.
/// </summary>
public partial class KundenListeViewModel : ObservableObject
{
    #region Events

    public event Func<string, string, Task>? MeldungAnzeigen;
    public event Func<string, string, Task<bool>>? BestaetigungAnfordern;
    public event Action<object, Action<object>>? BearbeitenAngefordert;
    public event Action? NeuAngefordert;

    #endregion

    #region Fields

    private readonly GefilterteListe<Kunde> _kundenListe = new(App.Kunden, e => $"{e.Vorname} {e.Nachname} {e.Ort}");

    #endregion

    #region Properties

    public ObservableCollection<Kunde> Kunden => _kundenListe.Anzeige;

    [ObservableProperty]
    private string _suchtext = "";

    partial void OnSuchtextChanged(string value)
    {
        _kundenListe.Suchtext = value;
    }

    [ObservableProperty]
    private Kunde? _ausgewaehlterKunde;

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
        if (AusgewaehlterKunde is null)
        {
            await MeldungZeigenAsync("Löschen", "Bitte zuerst einen Eintrag auswählen.");
            return;
        }

        var verwendung = Verwendungspruefung.WoVerwendet(AusgewaehlterKunde);
        if (verwendung.Count > 0)
        {
            await MeldungZeigenAsync("Löschen", "Kann nicht gelöscht werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
            return;
        }

        if (await BestaetigenAsync("Löschen", $"'{AusgewaehlterKunde}' wirklich löschen?"))
        {
            App.Kunden.Remove(AusgewaehlterKunde);
        }
    }

    /// <summary>Bearbeitet einen Eintrag nach Prüfung.</summary>
    private async Task EintragBearbeitenAsync()
    {
        if (AusgewaehlterKunde is null)
        {
            await MeldungZeigenAsync("Bearbeiten", "Bitte zuerst einen Eintrag auswählen.");
            return;
        }

        var verwendung = Verwendungspruefung.WoVerwendet(AusgewaehlterKunde);
        if (verwendung.Count > 0)
        {
            await MeldungZeigenAsync("Bearbeiten", "Kann nicht bearbeitet werden, wird verwendet in:" + Environment.NewLine + string.Join(Environment.NewLine, verwendung));
            return;
        }

        var alterKunde = AusgewaehlterKunde;
        BearbeitenAngefordert?.Invoke(alterKunde, neu => Listenhelfer.Ersetzen(App.Kunden, alterKunde, (Kunde)neu));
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
    private void NeuerKunde()
    {
        NeuAngefordert?.Invoke();
    }

    #endregion

    #region Methods

    /// <summary>Trennt die Liste.</summary>
    public void Trennen()
    {
        _kundenListe.Trennen();
    }

    /// <summary>
    /// Event zum Abfragen des Ziels für den CSV-Export.
    /// </summary>
    public event Func<string, Task<string?>>? CsvZielAnfordern;

    /// <summary>
    /// Asynchroner Befehl zum Exportieren der Kundendaten.
    /// </summary>
    [RelayCommand]
    private async Task Exportieren()
    {
        if (CsvZielAnfordern == null)
        {
            return;
        }

        string? ziel = await CsvZielAnfordern("Kunden.csv");

        if (ziel == null)
        {
            return;
        }

        try
        {
            CsvExport.Schreiben(Kunden, CsvExport.KundenSpalten, ziel);
            int anzahl = Kunden.Count;
            await MeldungZeigenAsync("Export", $"{anzahl} Einträge nach '{ziel}' exportiert.");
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
