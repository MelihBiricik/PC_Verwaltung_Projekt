using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCVerwaltung.Classes
{
    public enum Formfaktor { ATX, MicroATX, MiniITX }
    public enum RamTyp { DDR4, DDR5 }
    public enum Ranking { PRIME, STANDARD, LOW }
    public enum SsdSchnittstelle { SATA, NVMe }
    public enum Effizienz { Bronze, Silber, Gold, Platin, Titan }
    public enum SockelTyp
    {
        AM4,
        AM5,
        LGA1200,
        LGA1700,
        LGA1151,
        TR4
    }

    public enum Finanzierung
    {
        Barkauf,
        Finanzierung
    }

    /// <summary>
    /// Verhalten des Mahnlaufs beim Start.
    /// </summary>
    public enum Mahnlaufmodus
    {
        Fragen,
        Automatisch,
        Aus
    }

    /// <summary>
    /// Darstellungseinstellung.
    /// </summary>
    public enum Darstellung
    {
        Hell,
        Dunkel,
        System
    }

    /// <summary>
    /// Bestellstatus.
    /// </summary>
    public enum Bestellstatus
    {
        Bestellt,
        Geliefert,
        Storniert
    }

    /// <summary>
    /// Grund für die Lagerbuchung.
    /// </summary>
    public enum Lagergrund
    {
        Anfangsbestand,
        Zubuchung,
        Wareneingang,
        Rechnung,
        Storno,
        Korrektur,
        RechnungGeloescht
    }

    /// <summary>
    /// Status eines Angebots.
    /// </summary>
    public enum Angebotsstatus
    {
        Offen,
        Angenommen,
        Abgelehnt,
        Abgelaufen
    }
}
