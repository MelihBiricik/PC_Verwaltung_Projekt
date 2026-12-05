using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public partial class KundenListeViewModel : ObservableObject
{
    /// <summary>
    /// Sammlung der Historienrechnungen für den ausgewählten Kunden.
    /// </summary>
    public ObservableCollection<HistorienRechnung> HistorienRechnungen { get; } = new();

    /// <summary>
    /// Sammlung der gekauften PCs für den ausgewählten Kunden.
    /// </summary>
    public ObservableCollection<PC> GekauftePcs { get; } = new();

    /// <summary>
    /// Textanzeige für den Gesamtumsatz.
    /// </summary>
    [ObservableProperty]
    private string _gesamtumsatzText = "";

    /// <summary>
    /// Textanzeige für den offenen Betrag.
    /// </summary>
    [ObservableProperty]
    private string _offenerBetragText = "";

    /// <summary>
    /// Gibt an, ob der Kunde eine Historie hat.
    /// </summary>
    [ObservableProperty]
    private bool _hatHistorie;

    /// <summary>
    /// Wird aufgerufen, wenn sich der ausgewählte Kunde ändert.
    /// </summary>
    partial void OnAusgewaehlterKundeChanged(Kunde? value)
    {
        HistorieAktualisieren();
    }

    /// <summary>
    /// Aktualisiert die Historie, die gekauften PCs und die Finanzdaten basierend auf dem ausgewählten Kunden.
    /// </summary>
    private void HistorieAktualisieren()
    {
        // Sammlungen leeren
        HistorienRechnungen.Clear();
        GekauftePcs.Clear();

        // Wenn kein Kunde ausgewählt ist
        if (AusgewaehlterKunde is null)
        {
            HatHistorie = false;
            GesamtumsatzText = "";
            OffenerBetragText = "";
            return;
        }

        // Historie vorhanden setzen
        HatHistorie = true;

        // Historienrechnungen füllen
        foreach (var rechnung in Kundenhistorie.Zeilen(AusgewaehlterKunde, App.Rechnungen, DateTime.Today))
        {
            HistorienRechnungen.Add(rechnung);
        }

        // Gekaufte PCs füllen
        foreach (var pc in Kundenhistorie.GekauftePcs(AusgewaehlterKunde, App.Rechnungen))
        {
            GekauftePcs.Add(pc);
        }

        // Gesamtumsatz berechnen
        GesamtumsatzText = $"{Kundenhistorie.Gesamtumsatz(AusgewaehlterKunde, App.Rechnungen):0.00} €";

        // Offenen Betrag berechnen
        OffenerBetragText = $"{Kundenhistorie.OffenerBetrag(AusgewaehlterKunde, App.Rechnungen):0.00} €";
    }
}
