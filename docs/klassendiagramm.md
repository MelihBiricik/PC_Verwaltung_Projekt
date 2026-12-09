# Klassendiagramm

Dieses Diagramm beschreibt das Domänenmodell in `PCVerwaltung/Classes/`. Es muss bei jeder Modelländerung (neue Klasse, Property oder Beziehung) mit aktualisiert werden. Nullable-Typen (`DateTime?`, `string?`) stehen ohne `?`, weil Mermaid das Fragezeichen nicht zuverlässig verarbeitet: `Faellig`, `StornoVon`, `BezahltAm`, `PcEinkaufsPreis` und `Artikelposition.EinkaufsPreis` dürfen leer sein (leer = alte Rechnung ohne gespeicherten Einkaufspreis, `Gewinnberechnung` rechnet dann mit dem aktuellen EK und kennzeichnet das Ergebnis als Schätzung); `PC` ist bei Teile-Rechnungen leer (dann gibt es `Artikelpositionen`).

## Modell

```mermaid
classDiagram
    class Formfaktor {
        <<enumeration>>
        ATX
        MicroATX
        MiniITX
    }
    class RamTyp {
        <<enumeration>>
        DDR4
        DDR5
    }
    class Ranking {
        <<enumeration>>
        PRIME
        STANDARD
        LOW
    }
    class SsdSchnittstelle {
        <<enumeration>>
        SATA
        NVMe
    }
    class Effizienz {
        <<enumeration>>
        Bronze
        Silber
        Gold
        Platin
        Titan
    }
    class SockelTyp {
        <<enumeration>>
        AM4
        AM5
        LGA1200
        LGA1700
        LGA1151
        TR4
    }
    class Finanzierung {
        <<enumeration>>
        Barkauf
        Finanzierung
    }
    class Darstellung {
        <<enumeration>>
        Hell
        Dunkel
        System
    }
    class Mahnlaufmodus {
        <<enumeration>>
        Fragen
        Automatisch
        Aus
    }
    class Einstellungen {
        +Darstellung Darstellung
        +bool ErsterStartBeantwortet
        +decimal VerzugszinsProzent
        +Mahnlaufmodus Mahnlauf
        +int AngebotGueltigkeitTage
        +MitMahnlauf(Mahnlaufmodus) Einstellungen
        +MitDarstellung(Darstellung) Einstellungen
        +MitVerzugszinsProzent(decimal) Einstellungen
        +MitAngebotGueltigkeitTage(int) Einstellungen
        +MitErsterStartBeantwortet() Einstellungen
        +Standard Einstellungen$
    }
    class Mahnung {
        +Rechnung Rechnung
        +int Stufe
        +DateTime Datum
        +decimal Gebuehr
        +decimal Verzugszinsen
        +decimal OffenerBetrag
        +decimal Gesamtbetrag
        +string PdfDatei
    }
    class Angebot {
        +string Angebotsnummer
        +DateTime Datum
        +DateTime GueltigBis
        +Kunde Kunde
        +PC PC
        +Finanzierung Finanzierung
        +int Anzahl
        +decimal RabattProzent
        +decimal Jahreszins
        +int LaufzeitMonate
        +Angebotsstatus Status
        +string RechnungsnummerUmgewandelt
        +Ablehnen()
        +AlsAngenommenMarkieren(string)
        +UmwandlungZuruecknehmen()
        +UmwandlungWiederherstellen(string)
    }
    class Angebotsstatus {
        <<enumeration>>
        Offen
        Angenommen
        Abgelehnt
        Abgelaufen
    }
    class Bestellstatus {
        <<enumeration>>
        Bestellt
        Geliefert
        Storniert
    }
    class Lagergrund {
        <<enumeration>>
        Anfangsbestand
        Zubuchung
        Wareneingang
        Rechnung
        Storno
        Korrektur
        RechnungGeloescht
    }
    class Lagerbewegung {
        +DateTime Datum
        +Guid KomponenteId
        +string Teilbezeichnung
        +int Menge
        +Lagergrund Grund
        +string Referenz
        +string Bemerkung
    }
    class Lagerwertstand {
        +DateTime Datum
        +decimal Wert
    }
    class Komponente {
        <<abstract>>
        +Guid Id
        +string Hersteller
        +string Modell
        +decimal EinkaufsPreis
        +decimal VerkaufsPreis
        +int Bestand
        +int Mindestbestand
        +bool UnterMindestbestand
        +Entnehmen(int menge) void
        +Zubuchen(int menge) void
        +EinkaufspreisAendern(decimal neuerPreis) void
    }
    class CPU {
        +double Taktfrequenz
        +SockelTyp Sockel
    }
    class Case {
        +Formfaktor Formfaktor
    }
    class Mainboard {
        +Formfaktor Formfaktor
        +SockelTyp Sockel
        +RamTyp RamTyp
        +int RamSteckplaetze
    }
    class Ram {
        +int KapazitaetGb
        +RamTyp Typ
        +int TaktMhz
        +int AnzahlModule
        +int KapazitaetProModulGb
    }
    class SSD {
        +int KapazitaetGb
        +SsdSchnittstelle Schnittstelle
    }
    class Netzteil {
        +int LeistungWatt
        +Effizienz Zertifizierung
    }
    class PC {
        +Guid Id
        +string Name
        +Case Case
        +CPU Cpu
        +Mainboard Mainboard
        +Ram Ram
        +SSD Ssd
        +Netzteil Netzteil
        +decimal Montagepauschale
        +decimal Teilepreis
        +decimal Gesamtpreis
    }
    class Kunde {
        +Guid Id
        +string Vorname
        +string Nachname
        +string Strasse
        +string Plz
        +string Ort
        +string Email
        +string Telefon
        +Ranking Ranking
    }
    class Lieferant {
        +Guid Id
        +string Name
        +string Strasse
        +string Plz
        +string Ort
        +string Email
        +string Telefon
        +IstGueltigeEmail(email) bool$
    }
    class Bestellposition {
        +Komponente Komponente
        +int Menge
        +decimal Einkaufspreis
        +decimal Summe
    }
    class Bestellung {
        +string Nummer
        +DateTime Datum
        +Lieferant Lieferant
        +Bestellstatus Status
        +DateTime? GeliefertAm
        +decimal Gesamtbetrag
        +Liefern()
        +Stornieren()
        +ZaehlerFortsetzen(letzteNummer)$
    }
    class Rechnungsposition {
        +string Bezeichnung
        +decimal Preis
    }
    class Artikelposition {
        +Komponente Komponente
        +int Menge
        +decimal Einzelpreis
        +decimal EinkaufsPreis
        +decimal Summe
        +MitEinkaufsPreis(decimal) Artikelposition
    }
    class Rechnung {
        +string Rechnungsnummer
        +DateTime Datum
        +Kunde Kunde
        +PC PC
        +IReadOnlyList~Artikelposition~ Artikelpositionen
        +bool IstTeileRechnung
        +Finanzierung Finanzierung
        +IReadOnlyList~Rechnungsposition~ Positionen
        +int Anzahl
        +decimal RabattProzent
        +decimal Jahreszins
        +int LaufzeitMonate
        +DateTime Faellig
        +string StornoVon
        +DateTime BezahltAm
        +decimal PcEinkaufsPreis
        +bool IstStorno
        +bool IstFinanzierung
        +string RabattText
        +decimal Zwischensumme
        +decimal Rabattbetrag
        +decimal Bruttosumme
        +decimal MonatlicheRate
        +decimal Endpreis
        +decimal Zinsanteil
        +decimal Mehrwertsteuer
        +decimal Nettosumme
        +Neu(kunde, pc, finanzierung, firma, anzahl, laufzeitMonate, faellig, artikelpositionen) Rechnung$
        +StornoErstellen(Rechnung) Rechnung$
        +StornoSuchen(Rechnung, alle) Rechnung$
        +KannStorniertWerden(Rechnung, alle) bool$
        +AlsBezahltMarkieren(DateTime datum) void
        +ZaehlerFortsetzen(int letzteNummer) void$
        +IstOffen(alle) bool
        +IstUeberfaellig(DateTime) bool
    }
    class Firma {
        +string Name
        +string Strasse
        +string Plz
        +string Ort
        +string Steuernummer
        +string Iban
        +string Bank
        +string Email
        +string Telefon
        +int ZahlungszielTage
        +decimal RabattPrime
        +decimal RabattStandard
        +decimal RabattLow
        +decimal Jahreszins
        +int LaufzeitMonate
        +RabattFuer(Ranking) decimal
    }
    class Ratenrechner {
        <<static>>
        +MonatlicheRate(betrag, jahreszinsProzent, laufzeitMonate) decimal$
        +Endpreis(betrag, jahreszinsProzent, laufzeitMonate) decimal$
        +Zinsanteil(betrag, jahreszinsProzent, laufzeitMonate) decimal$
    }
    class Netzwerk {
        +string RouterAdresse
        +int PraefixLaenge
        +string Netz
        +string Broadcast
        +AdressenVergeben(int anzahlPcs) IReadOnlyList~string~
    }
    Komponente <|-- CPU
    Komponente <|-- Case
    Komponente <|-- Mainboard
    Komponente <|-- Ram
    Komponente <|-- SSD
    Komponente <|-- Netzteil
    PC "1" *-- "1" Case
    PC "1" *-- "1" CPU
    PC "1" *-- "1" Mainboard
    PC "1" *-- "1" Ram
    PC "1" *-- "1" SSD
    PC "1" *-- "1" Netzteil
    Lagerbewegung "*" --> "1" Lagergrund
    Bestellung "*" --> "1" Lieferant
    Bestellung "1" *-- "1..*" Bestellposition
    Bestellposition "*" --> "1" Komponente
    Bestellung --> Bestellstatus
    Rechnung "*" --> "1" Kunde
    Mahnung "*" --> "1" Rechnung
    Angebot "*" --> "1" Kunde
    Angebot "*" --> "0..1" PC
    Angebot "1" *-- "0..*" Artikelposition
    Angebot --> Angebotsstatus
    Rechnung "*" --> "0..1" PC : PC-Rechnung
    Rechnung "1" *-- "0..*" Artikelposition : Teile-Rechnung
    Artikelposition "*" --> "1" Komponente
    Rechnung "1" *-- "0..*" Rechnungsposition
    Rechnung ..> Ratenrechner : nutzt
    Rechnung ..> Firma : Neu() liest Konditionen
    Kunde --> Ranking
    Firma ..> Ranking
    Rechnung --> Finanzierung
    Einstellungen --> Darstellung
    Einstellungen --> Mahnlaufmodus
    CPU --> SockelTyp
    Mainboard --> SockelTyp
    Mainboard --> RamTyp
    Mainboard --> Formfaktor
    Case --> Formfaktor
    Ram --> RamTyp
    SSD --> SsdSchnittstelle
    Netzteil --> Effizienz
```

## Persistenz

Gespeichert wird als JSON (`PCVerwaltung/Persistenz/`). Die Modellklassen werden dabei über Datensatz-DTOs (`AusModell`/`ZuModell`) abgebildet:

- `JsonSpeicher` (static): liest und schreibt die JSON-Dateien.
- `Datenspeicher` (static partial, `Datenspeicher*.cs`): lädt und speichert die Daten der statischen Listen in `App`.
- `Demodaten` (static partial, `Demodaten*.cs`) mit `DemoBestand`: erzeugt den erfundenen Beispielbestand nur im Code (`Erzeugen()`); `DemoOrdnerSchreiben()` legt bei jedem Start `<Datenordner>/Demo/*.json` neu an; `Datenverwaltung.DemoDatenLaden()` übernimmt sie über `Datenspeicher.AusOrdnerLaden`; `ErstenStartFragen` = Flag nicht gesetzt und alle Listen leer.
- Bauteile: `GehaeuseDatensatz`, `CpuDatensatz`, `MainboardDatensatz`, `RamDatensatz`, `SsdDatensatz`, `NetzteilDatensatz`.
- `KundeDatensatz`, `LieferantDatensatz` (`lieferanten.json`), `BestellungDatensatz`/`BestellpositionDatensatz` (`bestellungen.json`, Teile per Id), `FirmaDatensatz`, `EinstellungenDatensatz` (`einstellungen.json`, fehlende Datei = System, fehlendes `ErsterStartBeantwortet` = false, fehlendes `VerzugszinsProzent` = 5, fehlender `Mahnlauf` = Fragen, fehlendes `AngebotGueltigkeitTage` = 14), `MahnungDatensatz` (`mahnungen.json`, Rechnung per Rechnungsnummer), `AngebotDatensatz` (`angebote.json`, Kunde/PC/Teile per Id, gespeicherter Status; Abgelaufen wird berechnet; `GueltigBis` wird pro Angebot gespeichert, fehlendes `GueltigBis` = Datum + 14 Tage).
- `NummernkreisDatensatz` (`zaehler.json`): zuletzt vergebene Rechnungs-, Bestell- und Angebotsnummer; beim Laden zählt der Wert max(gespeichert, höchste vorhandene Nummer), damit gelöschte Nummern nie wiederverwendet werden; fehlende Datei = höchste vorhandene Nummer.
- `PcDatensatz` verweist per `Guid` auf die sechs Bauteile.
- `RechnungDatensatz` verweist per `Guid` auf Kunde und (optional) PC; Teile-Rechnungen speichern `ArtikelpositionDatensatz` (Teil-Id, Menge, Einzelpreis, optional EinkaufsPreis); PC-Rechnungen speichern optional `PcEinkaufsPreis` (EK-Summe pro PC zum Verkaufszeitpunkt), alte Rechnungen ohne dieses Feld laden als PC-Rechnung.
- Hilfsklassen: `Gewinnberechnung` (static: `Gewinn`, `Einkaufskosten`, `IstGeschaetzt`), `FinanzierungJsonConverter`, `PreisHilfe`, `Mahnwesen` (static: `Gebuehr`, `Verzugszinsen`, `AktuelleStufe`; `Rechnung.AktuelleMahnstufe` wird daraus abgeleitet).

## ViewModels

`PCVerwaltung/ViewModels/` enthält pro Ansicht ein ViewModel (CommunityToolkit.Mvvm, `ObservableObject`/`ObservableValidator`) mit den Events `MeldungAnzeigen`, `Gespeichert` und `BestaetigungAnfordern`:

- `MainViewModel` (Navigation)
- Hardware: `CpuViewModel`, `GehaeuseViewModel`, `MainboardViewModel`, `RamViewModel`, `SsdViewModel`, `NetzteilViewModel`
- `KundeViewModel`, `LieferantViewModel`, `PcBuilderViewModel`, `RechnungViewModel`, `FirmendatenViewModel`
- Listen und Auswertungen: `AlleListenViewModel`, `KundenListeViewModel`, `LieferantenListeViewModel`, `OffeneRechnungenViewModel` (mit `OffeneRechnungZeile`), `UmsatzViewModel`
- `IpAdressenViewModel`
- Hilfsklasse `Eingabepruefung` (static) für gemeinsame Eingabeprüfungen
