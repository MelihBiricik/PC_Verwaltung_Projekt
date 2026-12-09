using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

public record HistorienAngebot(Angebot Angebot)
{
    public string Angebotsnummer => Angebot.Angebotsnummer;
    public string DatumText => Angebot.Datum.ToString("dd.MM.yyyy");
    public string BetragText => $"{Angebot.Endpreis:0.00} €";
    public string StatusText => Angebot.Status.ToString();
}

public record HistorienMahnung(Mahnung Mahnung)
{
    public string Rechnungsnummer => Mahnung.Rechnung.Rechnungsnummer;
    public int Stufe => Mahnung.Stufe;
    public string DatumText => Mahnung.Datum.ToString("dd.MM.yyyy");
    public string GesamtbetragText => $"{Mahnung.Gesamtbetrag:0.00} €";
}

public partial class KundenListeViewModel : ObservableObject
{
    /// <summary>
    /// Sammlung der Historienrechnungen für den ausgewählten Kunden.
    /// </summary>
    public ObservableCollection<HistorienRechnung> HistorienRechnungen { get; } = new();

    /// <summary>
    /// Sammlung der Historienangebote für den ausgewählten Kunden.
    /// </summary>
    public ObservableCollection<HistorienAngebot> HistorienAngebote { get; } = new();

    /// <summary>
    /// Sammlung der Historienmahnungen für den ausgewählten Kunden.
    /// </summary>
    public ObservableCollection<HistorienMahnung> HistorienMahnungen { get; } = new();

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
        HistorienAngebote.Clear();
        HistorienMahnungen.Clear();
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

        // Historienangebote füllen
        foreach (var a in Kundenhistorie.AngeboteVon(AusgewaehlterKunde, App.Angebote))
        {
            HistorienAngebote.Add(new HistorienAngebot(a));
        }

        // Historienmahnungen füllen
        foreach (var m in Kundenhistorie.MahnungenAn(AusgewaehlterKunde, App.Mahnungen))
        {
            HistorienMahnungen.Add(new HistorienMahnung(m));
        }

        // Gesamtumsatz berechnen
        GesamtumsatzText = $"{Kundenhistorie.Gesamtumsatz(AusgewaehlterKunde, App.Rechnungen):0.00} €";

        // Offenen Betrag berechnen
        OffenerBetragText = $"{Kundenhistorie.OffenerBetrag(AusgewaehlterKunde, App.Rechnungen):0.00} €";
    }
}
