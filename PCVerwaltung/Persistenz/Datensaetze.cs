using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record GehaeuseDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, Formfaktor Formfaktor, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        public static GehaeuseDatensatz AusModell(Case m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.Formfaktor, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public Case ZuModell() => new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), Formfaktor, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
    }

    public sealed record CpuDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, double Taktfrequenz, SockelTyp Sockel, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        public static CpuDatensatz AusModell(CPU m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.Taktfrequenz, m.Sockel, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public CPU ZuModell() => new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), Taktfrequenz, Sockel, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
    }

    public sealed record MainboardDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, Formfaktor Formfaktor, SockelTyp Sockel, RamTyp RamTyp, int RamSteckplaetze, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        private const int StandardRamSteckplaetzeMiniItx = 2; // Fallback für alte JSON-Dateien
        private const int StandardRamSteckplaetzeAnderes = 4;

        public static MainboardDatensatz AusModell(Mainboard m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.Formfaktor, m.Sockel, m.RamTyp, m.RamSteckplaetze, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public Mainboard ZuModell() 
        {
            int steckplaetze = RamSteckplaetze > 0 ? RamSteckplaetze : (Formfaktor == Formfaktor.MiniITX ? StandardRamSteckplaetzeMiniItx : StandardRamSteckplaetzeAnderes);
            return new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), Formfaktor, Sockel, RamTyp, steckplaetze, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
        }
    }

    public sealed record RamDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, int KapazitaetGb, RamTyp Typ, int TaktMhz, int AnzahlModule, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        public static RamDatensatz AusModell(Ram m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.KapazitaetGb, m.Typ, m.TaktMhz, m.AnzahlModule, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public Ram ZuModell() 
        {
            int module = AnzahlModule > 0 ? AnzahlModule : 2;
            return new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), KapazitaetGb, Typ, TaktMhz, module, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
        }
    }

    public sealed record SsdDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, int KapazitaetGb, SsdSchnittstelle Schnittstelle, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        public static SsdDatensatz AusModell(SSD m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.KapazitaetGb, m.Schnittstelle, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public SSD ZuModell() => new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), KapazitaetGb, Schnittstelle, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
    }

    public sealed record NetzteilDatensatz(Guid Id, string Hersteller, string Modell, decimal VerkaufsPreis, int LeistungWatt, Effizienz Zertifizierung, decimal EinkaufsPreis = 0, int? Bestand = null, int? Mindestbestand = null)
    {
        /// <summary>Früheres Einzelpreis-Feld alter JSON-Dateien (gilt als Verkaufspreis).</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Preis { get; init; }

        public static NetzteilDatensatz AusModell(Netzteil m) => new(m.Id, m.Hersteller, m.Modell, m.VerkaufsPreis, m.LeistungWatt, m.Zertifizierung, m.EinkaufsPreis, m.Bestand, m.Mindestbestand);
        public Netzteil ZuModell() => new(Hersteller, Modell, EinkaufsPreis, PreisHilfe.Verkaufspreis(VerkaufsPreis, Preis), LeistungWatt, Zertifizierung, IdHilfe.IdOderNeu(Id), Bestand ?? 0, Mindestbestand ?? 0);
    }

    public sealed record KundeDatensatz(Guid Id, string Vorname, string Nachname, string Strasse, string Plz, string Ort, string Email, string Telefon, Ranking Ranking = Ranking.STANDARD)
    {
        public static KundeDatensatz AusModell(Kunde m) => new(m.Id, m.Vorname, m.Nachname, m.Strasse, m.Plz, m.Ort, m.Email, m.Telefon, m.Ranking);
        public Kunde ZuModell() => new(Nachname, Plz, Ort, Vorname, Strasse, Email, Telefon, Ranking, IdHilfe.IdOderNeu(Id));
    }

    public sealed record PcDatensatz(Guid Id, Guid CaseId, Guid CpuId, Guid MainboardId, Guid RamId, Guid SsdId, Guid NetzteilId, decimal Montagepauschale, string? Name = null)
    {
        public static PcDatensatz AusModell(PC p) => new(p.Id, p.Case.Id, p.Cpu.Id, p.Mainboard.Id, p.Ram.Id, p.Ssd.Id, p.Netzteil.Id, p.Montagepauschale, p.Name);
    }

    public sealed record RechnungDatensatz(string Rechnungsnummer, DateTime Datum, Guid KundeId, Guid? PcId, [property: System.Text.Json.Serialization.JsonConverter(typeof(FinanzierungJsonConverter))] Finanzierung Finanzierung, int Anzahl = 1, decimal RabattProzent = 0, DateTime? Faellig = null, string? StornoVon = null, decimal Jahreszins = 0, int LaufzeitMonate = 0, DateTime? BezahltAm = null, List<ArtikelpositionDatensatz>? Artikelpositionen = null, decimal? PcEinkaufsPreis = null)
    {
        public static RechnungDatensatz AusModell(Rechnung r) => new(r.Rechnungsnummer, r.Datum, r.Kunde.Id, r.PC?.Id, r.Finanzierung, r.Anzahl, r.RabattProzent, r.Faellig, r.StornoVon, r.Jahreszins, r.LaufzeitMonate, r.BezahltAm, r.Artikelpositionen.Select(ArtikelpositionDatensatz.AusModell).ToList(), r.PcEinkaufsPreis);
    }

    internal static class IdHilfe
    {
        internal static Guid IdOderNeu(Guid id) => id == Guid.Empty ? Guid.NewGuid() : id;
    }
}
