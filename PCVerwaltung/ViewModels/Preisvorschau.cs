using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>
/// Stellt die gemeinsame Vorschaukalkulation für Preis, Rabatt und Finanzierung dar.
/// </summary>
public sealed class Preisvorschau
{

    /// <summary>
    /// Initialisiert eine neue Instanz der Preisvorschau-Klasse.
    /// </summary>
    /// <param name="betrag">Der Grundbetrag.</param>
    /// <param name="rabattProzent">Der Rabatt in Prozent.</param>
    /// <param name="jahreszins">Der Jahreszinssatz.</param>
    /// <param name="laufzeitMonate">Die Laufzeit in Monaten.</param>
    public Preisvorschau(decimal betrag, decimal rabattProzent, decimal jahreszins, decimal laufzeitMonate)
    {
        Betrag = betrag;
        RabattProzent = rabattProzent;
        Jahreszins = jahreszins;
        Laufzeit = Math.Truncate(laufzeitMonate);
        RabattBetrag = Math.Round(Betrag * RabattProzent / 100m, 2);
        Rechenbar = Betrag > 0 && Laufzeit >= 1 && Laufzeit <= 120;
    }

    /// <summary>
    /// Der Grundbetrag.
    /// </summary>
    public decimal Betrag { get; }

    /// <summary>
    /// Der Rabatt in Prozent.
    /// </summary>
    public decimal RabattProzent { get; }

    /// <summary>
    /// Der Jahreszinssatz.
    /// </summary>
    public decimal Jahreszins { get; }

    /// <summary>
    /// Die Laufzeit in Monaten (trunciert).
    /// </summary>
    public decimal Laufzeit { get; }

    /// <summary>
    /// Der berechnete Rabattbetrag.
    /// </summary>
    private decimal RabattBetrag { get; }

    /// <summary>
    /// Gibt an, ob die Berechnungen gültig sind.
    /// </summary>
    private bool Rechenbar { get; }

    /// <summary>
    /// Text für den Barkaufpreis.
    /// </summary>
    public string BarkaufpreisText => $"Barkaufpreis: {Betrag:0.00} €";

    /// <summary>
    /// Text für den Rabatt.
    /// </summary>
    public string RabattText => $"Rabatt {RabattProzent:0.##} %: -{RabattBetrag:0.00} €";

    /// <summary>
    /// Text für den Kundenpreis.
    /// </summary>
    public string KundenpreisText => $"Preis für den Kunden: {Betrag - RabattBetrag:0.00} €";

    /// <summary>
    /// Text für den Zinssatz.
    /// </summary>
    public string ZinssatzText => $"Zinssatz: {Jahreszins:0.##} % p. a.";

    /// <summary>
    /// Text für die monatliche Rate.
    /// </summary>
    public string RateText => Rechenbar ? $"Monatliche Rate: {Ratenrechner.MonatlicheRate(Betrag, Jahreszins, (int)Laufzeit):0.00} €" : "Monatliche Rate: –";

    /// <summary>
    /// Text für den Endpreis.
    /// </summary>
    public string EndpreisText => Rechenbar ? $"Endpreis: {Ratenrechner.Endpreis(Betrag, Jahreszins, (int)Laufzeit):0.00} €" : "Endpreis: –";
}
