using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace PCVerwaltung.Classes;

/// <summary>
/// Stellt ein Angebot für einen PC oder Artikel dar.
/// </summary>
public class Angebot
{
    private static int _zaehler;

    /// <summary>
    /// Die eindeutige Nummer des Angebots.
    /// </summary>
    public string Angebotsnummer { get; }

    /// <summary>
    /// Das Datum, an dem das Angebot erstellt wurde.
    /// </summary>
    public DateTime Datum { get; }

    /// <summary>
    /// Das Datum, bis zu dem das Angebot gültig ist (Datum plus Gültigkeit in Tagen).
    /// </summary>
    public DateTime GueltigBis { get; }

    /// <summary>
    /// Der Kunde, dem das Angebot gilt.
    /// </summary>
    public Kunde Kunde { get; }

    /// <summary>
    /// Der PC, der angeboten wird (kann null sein).
    /// </summary>
    public PC? PC { get; }

    /// <summary>
    /// Die Liste der Artikelpositionen (kann null sein).
    /// </summary>
    public IReadOnlyList<Artikelposition> Artikelpositionen { get; }

    /// <summary>
    /// Die Finanzierungsart.
    /// </summary>
    public Finanzierung Finanzierung { get; }

    /// <summary>
    /// Die Anzahl der angebotenen Einheiten.
    /// </summary>
    public int Anzahl { get; }

    /// <summary>
    /// Der Rabatt in Prozent.
    /// </summary>
    public decimal RabattProzent { get; }

    /// <summary>
    /// Der Jahreszinssatz.
    /// </summary>
    public decimal Jahreszins { get; }

    /// <summary>
    /// Die Laufzeit in Monaten.
    /// </summary>
    public int LaufzeitMonate { get; }

    /// <summary>
    /// Die umgewandelte Rechnungsnummer (wenn angekommen).
    /// </summary>
    public string? RechnungsnummerUmgewandelt { get; private set; }

    /// <summary>
    /// Der interne Status für die Persistenz.
    /// </summary>
    private Angebotsstatus _gespeicherterStatus;

    /// <summary>
    /// Erstellt ein neues Angebot.
    /// </summary>
    /// <param name="kunde">Der Kunde.</param>
    /// <param name="pc">Der PC (kann null sein).</param>
    /// <param name="finanzierung">Die Finanzierungsart.</param>
    /// <param name="anzahl">Anzahl der Einheiten.</param>
    /// <param name="rabattProzent">Rabatt in Prozent.</param>
    /// <param name="jahreszins">Jahreszinssatz.</param>
    /// <param name="laufzeitMonate">Laufzeit in Monaten.</param>
    /// <param name="artikelpositionen">Liste der Artikelpositionen (kann null sein).</param>
    public Angebot(Kunde kunde, PC? pc, Finanzierung finanzierung, int anzahl = 1, decimal rabattProzent = 0, decimal jahreszins = 0, int laufzeitMonate = 0, IEnumerable<Artikelposition>? artikelpositionen = null, int gueltigkeitTage = 14)
    {
        if (gueltigkeitTage < 1)
            throw new ArgumentException("Die Gültigkeit muss mindestens 1 Tag betragen.");

        Pruefen(kunde, pc, artikelpositionen, anzahl, rabattProzent, finanzierung, jahreszins, laufzeitMonate);

        Kunde = kunde;
        PC = pc;
        Finanzierung = finanzierung;
        Artikelpositionen = (artikelpositionen ?? Array.Empty<Artikelposition>()).ToList().AsReadOnly();
        Anzahl = anzahl;
        RabattProzent = rabattProzent;

        // Für Barkauf werden Werte auf 0 gesetzt
        if (finanzierung == Finanzierung.Barkauf)
        {
            Jahreszins = 0;
            LaufzeitMonate = 0;
        }
        else
        {
            Jahreszins = jahreszins;
            LaufzeitMonate = laufzeitMonate;
        }

        Datum = DateTime.Today;
        GueltigBis = Datum.Date.AddDays(gueltigkeitTage);
        int laufendeNummer = Interlocked.Increment(ref _zaehler);
        Angebotsnummer = $"AN-{Datum.Year}-{laufendeNummer:D4}";
        _gespeicherterStatus = Angebotsstatus.Offen;
    }

    /// <summary>
    /// Stellt ein Angebot aus gespeicherten Daten wiederher.
    /// </summary>
    /// <param name="kunde">Der Kunde.</param>
    /// <param name="pc">Der PC (kann null sein).</param>
    /// <param name="finanzierung">Die Finanzierungsart.</param>
    /// <param name="angebotsnummer">Die Angebotsnummer.</param>
    /// <param name="datum">Das Erstellungsdatum.</param>
    /// <param name="status">Der Status.</param>
    /// <param name="rechnungsnummerUmgewandelt">Die Rechnungsnummer.</param>
    /// <param name="anzahl">Anzahl der Einheiten.</param>
    /// <param name="rabattProzent">Rabatt in Prozent.</param>
    /// <param name="jahreszins">Jahreszinssatz.</param>
    /// <param name="laufzeitMonate">Laufzeit in Monaten.</param>
    /// <param name="artikelpositionen">Liste der Artikelpositionen (kann null sein).</param>
    public Angebot(Kunde kunde, PC? pc, Finanzierung finanzierung, string angebotsnummer, DateTime datum, Angebotsstatus status, string? rechnungsnummerUmgewandelt = null, int anzahl = 1, decimal rabattProzent = 0, decimal jahreszins = 0, int laufzeitMonate = 0, IEnumerable<Artikelposition>? artikelpositionen = null, DateTime? gueltigBis = null)
    {
        if (string.IsNullOrEmpty(angebotsnummer))
        {
            throw new ArgumentException("Angebotsnummer darf nicht leer sein.");
        }

        if (gueltigBis.HasValue && gueltigBis.Value.Date < datum.Date)
        {
            throw new ArgumentException("Gültig bis darf nicht vor dem Angebotsdatum liegen.");
        }

        Pruefen(kunde, pc, artikelpositionen, anzahl, rabattProzent, finanzierung, jahreszins, laufzeitMonate);

        Kunde = kunde;
        PC = pc;
        Finanzierung = finanzierung;
        Artikelpositionen = (artikelpositionen ?? Array.Empty<Artikelposition>()).ToList().AsReadOnly();
        Anzahl = anzahl;
        RabattProzent = rabattProzent;

        // Für Barkauf werden Werte auf 0 gesetzt
        if (finanzierung == Finanzierung.Barkauf)
        {
            Jahreszins = 0;
            LaufzeitMonate = 0;
        }
        else
        {
            Jahreszins = jahreszins;
            LaufzeitMonate = laufzeitMonate;
        }

        Angebotsnummer = angebotsnummer;
        Datum = datum;
        GueltigBis = (gueltigBis ?? datum.Date.AddDays(14)).Date;

        // Wenn Status Abgelaufen ist, wird er als Offen gespeichert (Ablauf wird berechnet)
        if (status == Angebotsstatus.Abgelaufen)
        {
            _gespeicherterStatus = Angebotsstatus.Offen;
        }
        else
        {
            _gespeicherterStatus = status;
        }

        RechnungsnummerUmgewandelt = rechnungsnummerUmgewandelt;
    }

    private static void Pruefen(Kunde kunde, PC? pc, IEnumerable<Artikelposition>? artikelpositionen, int anzahl, decimal rabattProzent, Finanzierung finanzierung, decimal jahreszins, int laufzeitMonate)
    {
        if (kunde == null)
        {
            throw new ArgumentException("Kunde ist Pflicht.");
        }

        if (pc == null && (artikelpositionen == null || !artikelpositionen.Any()))
        {
            throw new ArgumentException("Ein Angebot braucht einen PC oder mindestens eine Artikelposition.");
        }

        if (pc != null && artikelpositionen != null && artikelpositionen.Any())
        {
            throw new ArgumentException("Ein Angebot darf nicht gleichzeitig PC und Artikelpositionen enthalten.");
        }

        if (anzahl < 1)
        {
            throw new ArgumentException("Anzahl muss mindestens 1 sein.");
        }

        if (rabattProzent < 0 || rabattProzent > 100)
        {
            throw new ArgumentException("Rabatt muss zwischen 0 und 100 Prozent liegen.");
        }

        if (finanzierung == Finanzierung.Finanzierung)
        {
            if (laufzeitMonate < 1 || laufzeitMonate > 120)
            {
                throw new ArgumentException("Laufzeit muss zwischen 1 und 120 Monaten liegen.");
            }
            if (jahreszins < 0 || jahreszins > 100)
            {
                throw new ArgumentException("Jahreszins muss zwischen 0 und 100 Prozent liegen.");
            }
        }
    }

    /// <summary>
    /// Gibt den aktuellen Status des Angebots zurück.
    /// </summary>
    public Angebotsstatus Status => StatusAm(DateTime.Today);

    /// <summary>
    /// Ermittelt den Status zu einem bestimmten Datum.
    /// </summary>
    /// <param name="heute">Das aktuelle Datum.</param>
    /// <returns>Der Status.</returns>
    public Angebotsstatus StatusAm(DateTime heute)
    {
        if (_gespeicherterStatus == Angebotsstatus.Offen && GueltigBis.Date < heute.Date)
        {
            return Angebotsstatus.Abgelaufen;
        }
        return _gespeicherterStatus;
    }

    /// <summary>
    /// Lehnt das Angebot ab.
    /// </summary>
    public void Ablehnen()
    {
        if (Status != Angebotsstatus.Offen)
        {
            throw new ArgumentException("Nur offene Angebote können abgelehnt werden.");
        }
        _gespeicherterStatus = Angebotsstatus.Abgelehnt;
    }

    /// <summary>
    /// Markiert das Angebot als angenommen.
    /// </summary>
    /// <param name="rechnungsnummer">Die Rechnungsnummer.</param>
    public void AlsAngenommenMarkieren(string rechnungsnummer)
    {
        if (Status != Angebotsstatus.Offen)
        {
            throw new ArgumentException("Nur offene Angebote können angenommen werden.");
        }
        if (string.IsNullOrEmpty(rechnungsnummer))
        {
            throw new ArgumentException("Rechnungsnummer ist Pflicht.");
        }
        _gespeicherterStatus = Angebotsstatus.Angenommen;
        RechnungsnummerUmgewandelt = rechnungsnummer;
    }

    /// <summary>
    /// Nimmt die Umwandlung in eine Rechnung zurück (das Angebot wird wieder offen).
    /// </summary>
    public void UmwandlungZuruecknehmen()
    {
        _gespeicherterStatus = Angebotsstatus.Offen;
        RechnungsnummerUmgewandelt = null;
    }

    /// <summary>
    /// Stellt die Umwandlung in eine Rechnung wieder her (Angebot ist wieder angenommen).
    /// </summary>
    /// <param name="rechnungsnummer">Die Rechnungsnummer.</param>
    public void UmwandlungWiederherstellen(string rechnungsnummer)
    {
        if (string.IsNullOrEmpty(rechnungsnummer))
        {
            throw new ArgumentException("Rechnungsnummer ist Pflicht.");
        }
        _gespeicherterStatus = Angebotsstatus.Angenommen;
        RechnungsnummerUmgewandelt = rechnungsnummer;
    }

    /// <summary>
    /// Gibt den internen Status für die Persistenz zurück.
    /// </summary>
    internal Angebotsstatus GespeicherterStatus => _gespeicherterStatus;

    /// <summary>
    /// Gibt den aktuellen Zählerstand zurück.
    /// </summary>
    internal static int ZaehlerStand() => Volatile.Read(ref _zaehler);

    /// <summary>
    /// Setzt den Zählerstand zurück.
    /// </summary>
    /// <param name="stand">Der neue Stand.</param>
    internal static void ZaehlerWiederherstellen(int stand) => Volatile.Write(ref _zaehler, stand);

    /// <summary>
    /// Erhöht den Zähler auf den angegebenen Wert, falls dieser höher ist.
    /// </summary>
    /// <param name="letzteNummer">Die letzte Nummer.</param>
    public static void ZaehlerFortsetzen(int letzteNummer)
    {
        int aktuell = Volatile.Read(ref _zaehler);
        while (aktuell < letzteNummer)
        {
            int erwartet = aktuell;
            int gewuenscht = letzteNummer;
            int vorgefunden = Interlocked.CompareExchange(ref _zaehler, gewuenscht, erwartet);
            if (vorgefunden == erwartet) break;
            aktuell = vorgefunden;
        }
    }

    /// <summary>
    /// Die Zwischensumme des Angebots.
    /// </summary>
    public decimal Zwischensumme => PC != null ? PC.Gesamtpreis * Anzahl : Artikelpositionen.Sum(x => x.Summe);

    /// <summary>
    /// Der berechnete Rabattbetrag.
    /// </summary>
    public decimal Rabattbetrag => Math.Round(Zwischensumme * RabattProzent / 100m, 2);

    /// <summary>
    /// Die Bruttosumme nach Rabatt.
    /// </summary>
    public decimal Bruttosumme => Zwischensumme - Rabattbetrag;

    /// <summary>
    /// Gibt an, ob eine Finanzierung vorliegt.
    /// </summary>
    public bool IstFinanzierung => Finanzierung == Finanzierung.Finanzierung;

    /// <summary>
    /// Die monatliche Rate.
    /// </summary>
    public decimal MonatlicheRate => IstFinanzierung && Bruttosumme != 0 ? Ratenrechner.MonatlicheRate(Bruttosumme, Jahreszins, LaufzeitMonate) : 0;

    /// <summary>
    /// Der Endpreis.
    /// </summary>
    public decimal Endpreis => IstFinanzierung && Bruttosumme != 0 ? Ratenrechner.Endpreis(Bruttosumme, Jahreszins, LaufzeitMonate) : Bruttosumme;

    /// <summary>
    /// Gibt eine Zeichenfolgendarstellung des Angebots zurück.
    /// </summary>
    public override string ToString() => $"{Angebotsnummer} – {Kunde.Nachname} – {Bruttosumme:0.00} €";
}
