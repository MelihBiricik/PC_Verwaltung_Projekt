using System;
using PCVerwaltung.Classes;

namespace PCVerwaltung.Persistenz;

public sealed record GehaeuseDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, Formfaktor Formfaktor)
{
    public static GehaeuseDatensatz AusModell(Case m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.Formfaktor);
    public Case ZuModell() => new(Hersteller, Modell, Preis, Formfaktor, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}

public sealed record CpuDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, double Taktfrequenz, SockelTyp Sockel)
{
    public static CpuDatensatz AusModell(CPU m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.Taktfrequenz, m.Sockel);
    public CPU ZuModell() => new(Hersteller, Modell, Preis, Taktfrequenz, Sockel, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}

public sealed record MainboardDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, Formfaktor Formfaktor, SockelTyp Sockel, RamTyp RamTyp)
{
    public static MainboardDatensatz AusModell(Mainboard m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.Formfaktor, m.Sockel, m.RamTyp);
    public Mainboard ZuModell() => new(Hersteller, Modell, Preis, Formfaktor, Sockel, RamTyp, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}

public sealed record RamDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, int KapazitaetGb, RamTyp Typ, int TaktMhz)
{
    public static RamDatensatz AusModell(Ram m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.KapazitaetGb, m.Typ, m.TaktMhz);
    public Ram ZuModell() => new(Hersteller, Modell, Preis, KapazitaetGb, Typ, TaktMhz, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}

public sealed record SsdDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, int KapazitaetGb, SsdSchnittstelle Schnittstelle)
{
    public static SsdDatensatz AusModell(SSD m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.KapazitaetGb, m.Schnittstelle);
    public SSD ZuModell() => new(Hersteller, Modell, Preis, KapazitaetGb, Schnittstelle, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}

public sealed record NetzteilDatensatz(Guid Id, string Hersteller, string Modell, decimal Preis, int LeistungWatt, Effizienz Zertifizierung)
{
    public static NetzteilDatensatz AusModell(Netzteil m) => new(m.Id, m.Hersteller, m.Modell, m.Preis, m.LeistungWatt, m.Zertifizierung);
    public Netzteil ZuModell() => new(Hersteller, Modell, Preis, LeistungWatt, Zertifizierung, (Id == Guid.Empty ? Guid.NewGuid() : Id));
}
