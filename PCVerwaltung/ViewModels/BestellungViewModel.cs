using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using PCVerwaltung.Classes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PCVerwaltung.ViewModels;

/// <summary>ViewModel für das Erfassen einer Bestellung.</summary>
public partial class BestellungViewModel : ObservableObject
{
    public event Action<Bestellung>? Gespeichert;
    public event Func<string, string, Task>? MeldungAnzeigen;

    public ObservableCollection<Lieferant> Lieferanten => App.Lieferanten;

    public ObservableCollection<LagerZeile> Teile { get; }

    public ObservableCollection<Bestellposition> Positionen { get; } = new();

    public decimal Gesamtbetrag => Positionen.Sum(p => p.Summe);

    [ObservableProperty]
    private Lieferant? ausgewaehlterLieferant;

    [ObservableProperty]
    private LagerZeile? ausgewaehltesTeil;

    [ObservableProperty]
    private string mengeText = "1";

    [ObservableProperty]
    private string einkaufspreisText = "";

    [ObservableProperty]
    private Bestellposition? ausgewaehltePosition;

    public BestellungViewModel()
    {
        Teile = new ObservableCollection<LagerZeile>();
        foreach (var t in App.Cases) Teile.Add(new LagerZeile("Gehäuse", t));
        foreach (var t in App.CPUs) Teile.Add(new LagerZeile("CPU", t));
        foreach (var t in App.Mainboards) Teile.Add(new LagerZeile("Mainboard", t));
        foreach (var t in App.Rams) Teile.Add(new LagerZeile("RAM", t));
        foreach (var t in App.SSDs) Teile.Add(new LagerZeile("SSD", t));
        foreach (var t in App.Netzteile) Teile.Add(new LagerZeile("Netzteil", t));

        Positionen.CollectionChanged += (s, e) => OnPropertyChanged(nameof(Gesamtbetrag));
    }

    partial void OnAusgewaehltesTeilChanged(LagerZeile? value)
    {
        if (value != null)
        {
            EinkaufspreisText = value.Teil.EinkaufsPreis.ToString("0.00", CultureInfo.CurrentCulture);
        }
    }

    public void MitTeilVorbelegen(Komponente teil, int menge)
    {
        var zeile = Teile.FirstOrDefault(z => ReferenceEquals(z.Teil, teil));
        if (zeile != null)
        {
            AusgewaehltesTeil = zeile;
            MengeText = menge.ToString();
        }
    }

    [RelayCommand]
    private async Task PositionHinzufuegen()
    {
        if (AusgewaehltesTeil == null)
        {
            await MeldungZeigenAsync("Bestellung", "Bitte zuerst ein Teil auswählen.");
            return;
        }

        if (!int.TryParse(MengeText, out int menge) || menge <= 0)
        {
            await MeldungZeigenAsync("Bestellung", "Menge muss eine ganze Zahl größer als 0 sein.");
            return;
        }

        if (!decimal.TryParse(EinkaufspreisText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal preis) || preis <= 0)
        {
            await MeldungZeigenAsync("Bestellung", "Einkaufspreis muss größer als 0 sein.");
            return;
        }

        try
        {
            var position = new Bestellposition(AusgewaehltesTeil.Teil, menge, preis);
            Positionen.Add(position);
            MengeText = "1";
            EinkaufspreisText = "";
            AusgewaehltesTeil = null;
        }
        catch (ArgumentException ex)
        {
            await MeldungZeigenAsync("Bestellung", ex.Message);
        }
    }

    [RelayCommand]
    private void PositionEntfernen()
    {
        if (AusgewaehltePosition != null)
        {
            Positionen.Remove(AusgewaehltePosition);
            AusgewaehltePosition = null;
        }
    }

    [RelayCommand]
    private async Task Speichern()
    {
        if (AusgewaehlterLieferant == null)
        {
            await MeldungZeigenAsync("Bestellung", "Bitte einen Lieferanten wählen.");
            return;
        }

        if (Positionen.Count == 0)
        {
            await MeldungZeigenAsync("Bestellung", "Bitte mindestens eine Position hinzufügen.");
            return;
        }

        try
        {
            var b = new Bestellung(AusgewaehlterLieferant, Positionen.ToList());
            Gespeichert?.Invoke(b);
            await MeldungZeigenAsync("Bestellung", $"Bestellung {b.Nummer} gespeichert.");
            FelderZuruecksetzen();
        }
        catch (ArgumentException ex)
        {
            await MeldungZeigenAsync("Bestellung", ex.Message);
        }
    }

    [RelayCommand]
    private void Abbrechen()
    {
        FelderZuruecksetzen();
    }

    // Event für die Bestätigung von Aktionen
    public event Func<string, string, Task<bool>>? BestaetigungAnfordern;

    // Gibt an, ob Eingaben vorhanden sind
    public bool HatEingaben => Positionen.Count > 0 || AusgewaehlterLieferant != null || AusgewaehltesTeil != null || MengeText != "1" || EinkaufspreisText != "";

    // Eingaben verworfen werden
    [RelayCommand]
    private async Task VerwerfenAnfragen()
    {
        if (!HatEingaben || BestaetigungAnfordern == null) return;
        if (await BestaetigungAnfordern("Eingaben verwerfen?", "Sollen die Eingaben im Formular verworfen werden?"))
        {
            FelderZuruecksetzen();
        }
    }
    private async Task MeldungZeigenAsync(string titel, string nachricht)
    {
        if (MeldungAnzeigen != null)
        {
            await MeldungAnzeigen(titel, nachricht);
        }
    }

    private void FelderZuruecksetzen()
    {
        Positionen.Clear();
        AusgewaehlterLieferant = null;
        AusgewaehltesTeil = null;
        MengeText = "1";
        EinkaufspreisText = "";
        AusgewaehltePosition = null;
    }
}
