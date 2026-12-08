using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz
{
    public sealed record AngebotDatensatz(string Angebotsnummer, DateTime Datum, Guid KundeId, Guid? PcId, [property: System.Text.Json.Serialization.JsonConverter(typeof(FinanzierungJsonConverter))] Finanzierung Finanzierung, Angebotsstatus Status = Angebotsstatus.Offen, string? RechnungsnummerUmgewandelt = null, int Anzahl = 1, decimal RabattProzent = 0, decimal Jahreszins = 0, int LaufzeitMonate = 0, List<ArtikelpositionDatensatz>? Artikelpositionen = null, DateTime? GueltigBis = null)
    {
        /// <summary>Erstellt einen Datensatz aus einem Angebot-Modell.</summary>
        public static AngebotDatensatz AusModell(Angebot a)
        {
            return new AngebotDatensatz(
                a.Angebotsnummer,
                a.Datum,
                a.Kunde.Id,
                a.PC?.Id,
                a.Finanzierung,
                a.GespeicherterStatus,
                a.RechnungsnummerUmgewandelt,
                a.Anzahl,
                a.RabattProzent,
                a.Jahreszins,
                a.LaufzeitMonate,
                a.Artikelpositionen.Select(ArtikelpositionDatensatz.AusModell).ToList(),
                a.GueltigBis
            );
        }

        /// <summary>Erstellt ein Angebot-Modell aus diesem Datensatz.</summary>
        public Angebot ZuModell(IEnumerable<Kunde> kunden, IEnumerable<PC> pcs, IEnumerable<Komponente> komponenten)
        {
            var kunde = kunden.FirstOrDefault(k => k.Id == KundeId);
            var pc = PcId.HasValue ? pcs.FirstOrDefault(p => p.Id == PcId.Value) : null;

            if (kunde == null || (PcId.HasValue && pc == null))
            {
                throw new ArgumentException("Kunde oder PC nicht gefunden.");
            }

            var artikelpositionen = (Artikelpositionen ?? new List<ArtikelpositionDatensatz>())
                .Select(x => x.ZuModell(komponenten))
                .ToList();

            return new Angebot(
                kunde,
                pc,
                Finanzierung,
                Angebotsnummer,
                Datum,
                Status,
                RechnungsnummerUmgewandelt,
                Anzahl < 1 ? 1 : Anzahl,
                RabattProzent,
                Jahreszins,
                LaufzeitMonate,
                artikelpositionen,
                gueltigBis: GueltigBis
            );
        }
    }
}
