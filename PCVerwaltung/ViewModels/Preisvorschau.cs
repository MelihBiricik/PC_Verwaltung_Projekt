using PCVerwaltung.Classes;

namespace PCVerwaltung.ViewModels;

/// <summary>
/// Stellt die gemeinsame Vorschaukalkulation für Preis, Rabatt und Finanzierung dar.
/// </summary>
public sealed class Preisvorschau
{
    private readonly decimal _betrag;
    private readonly decimal _rabattProzent;
    private readonly decimal _jahreszins;
    private readonly decimal _laufzeit;
    private readonly decimal _rabattBetrag;
    private readonly bool _rechenbar;

    /// <summary>
    /// Initialisiert eine neue Instanz der Preisvorschau-Klasse.
    /// </summary>
    /// <param name="betrag">Der Grundbetrag.</param>
    /// <param name="rabattProzent">Der Rabatt in Prozent.</param>
    /// <param name="jahreszins">Der Jahreszinssatz.</param>
    /// <param name="laufzeitMonate">Die Laufzeit in Monaten.</param>
    public Preisvorschau(decimal betrag, decimal rabattProzent, decimal jahreszins, decimal laufzeitMonate)
    {
        _betrag = betrag;
        _rabattProzent = rabattProzent;
        _jahreszins = jahreszins;
        _laufzeit = Math.Truncate(laufzeitMonate);
        _rabattBetrag = Math.Round(_betrag * _rabattProzent / 100m, 2);
        _rechenbar = _betrag > 0 && _laufzeit >= 1 && _laufzeit <= 120;
    }

    /// <summary>
    /// Der Grundbetrag.
    /// </summary>
    public decimal Betrag => _betrag;

    /// <summary>
    /// Der Rabatt in Prozent.
    /// </summary>
    public decimal RabattProzent => _rabattProzent;

    /// <summary>
    /// Der Jahreszinssatz.
    /// </summary>
    public decimal Jahreszins => _jahreszins;

    /// <summary>
    /// Die Laufzeit in Monaten (trunciert).
    /// </summary>
    public decimal Laufzeit => _laufzeit;

    /// <summary>
    /// Der berechnete Rabattbetrag.
    /// </summary>
    private decimal RabattBetrag => _rabattBetrag;

    /// <summary>
    /// Gibt an, ob die Berechnungen gültig sind.
    /// </summary>
    private bool Rechenbar => _rechenbar;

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
