# PC_Verwaltung_Projekt

A cross-platform desktop application for managing PC hardware, assembling complete PC systems from compatible parts, handling stock and purchasing, and creating invoices (with PDF export) for customers.

Built with **Avalonia 11** on **.NET 8** and styled with **Material.Avalonia**. The user interface and the domain model are in German.

![Logo](PCVerwaltung/Images/logo.png)

## Features

- **Hardware management:** add cases (Gehäuse), mainboards, CPUs, RAM, SSDs and power supplies (Netzteile) through validated input forms; browse and edit everything in the overview lists.
- **PC builder:** combine one part of each type into a complete PC. The app checks compatibility automatically:
  - CPU socket must match the mainboard socket (AM4, AM5, LGA1700, …)
  - RAM type must match the mainboard (DDR4 / DDR5)
  - The mainboard form factor must fit into the case (ATX ⊃ Micro-ATX ⊃ Mini-ITX)
- **Price calculation:** parts price plus an optional assembly fee (Montagepauschale) gives the total price.
- **Customers (Kunden):** create and edit customers with validated address and e-mail data.
- **Invoices (Rechnungen):** invoice a built PC or single parts, with discount, financing and cancellation (Storno); PDF export (QuestPDF), list of open invoices and a revenue report (Umsatz).
- **Stock (Lager):** stock levels per part, minimum stock warnings, stock movements and a reorder button.
- **Purchasing (Einkauf):** manage suppliers (Lieferanten) and purchase orders (Bestellungen).
- **Dashboard:** start screen with key figures and shortcuts.
- **Side navigation** and a **light / dark / system theme** switch (persisted).
- **IP address tool:** small helper for IP address calculations.
- **Company data (Firmendaten)** used on invoices, and a **Settings** view (data folder, demo data, reset).

## Data

All data is stored as JSON files in the user profile and is saved automatically. It is never stored in the repository.

| OS | Location |
| --- | --- |
| Windows | `%APPDATA%\PCVerwaltung` |
| macOS | `~/Library/Application Support/PCVerwaltung` |
| Linux | `~/.config/PCVerwaltung` (or `$XDG_CONFIG_HOME/PCVerwaltung` if set) |

The folder can be overridden with the environment variable `PCVERWALTUNG_DATENORDNER`.

On the first start the app asks whether demo data should be loaded. The Settings view shows the data folder, can load the demo data later and can reset all data.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows, macOS or Linux

## Getting started

```bash
git clone https://github.com/MelihBiricik/PC_Verwaltung_Projekt.git
cd PC_Verwaltung_Projekt

# build
dotnet build PCVerwaltung.sln

# run
dotnet run --project PCVerwaltung/PCVerwaltung.csproj
```

Alternatively use the helper script, which also finds a .NET SDK installed in `~/.dotnet`:

```bash
.claude/scripts/build.sh        # build
.claude/scripts/build.sh run    # build and start the app
```

## Documentation

- [Class diagram (UML, Mermaid)](docs/klassendiagramm.md) - domain model, persistence and ViewModels overview

## Project structure

```
PCVerwaltung.sln
PCVerwaltung/
├── Classes/            Domain model: Komponente, Case, CPU, Mainboard, Ram, SSD, Netzteil,
│                       PC, Kunde, Rechnung, Rechnungsposition, Firma, Lieferant, Bestellung, Enums
├── Persistenz/         JSON storage: JsonSpeicher, Datenspeicher*, *Datensatz DTOs, Demodaten
├── ViewModels/         One ViewModel per screen (CommunityToolkit.Mvvm)
├── *View.axaml(.cs)    One screen each (CpuView, PcBuilderView, InvoiceView, LagerView, …)
├── MainView.axaml      Main window with side navigation; swaps screens into the content area
├── Helpers             Dialogs, GefilterteListe, RechnungsPdf, Umsatzauswertung,
│                       Verwendungspruefung, Themenwechsel
└── Images/             Logo and other assets
PCVerwaltung.Tests/     xUnit tests
docs/                   Class diagram
```

## Tests

```bash
.claude/scripts/build.sh        # builds the solution and runs the xUnit tests in PCVerwaltung.Tests
dotnet test PCVerwaltung.sln    # tests only
```

## Design principles

- **Always-valid objects:** every model class receives its required values in the constructor and throws an `ArgumentException` (with a German message) for invalid input, e.g. empty manufacturer, price ≤ 0 or an invalid postal code.
- **Encapsulation:** properties instead of public fields; setters only where really needed.
- **Separation of concerns:** model classes contain data and validation only; ViewModels (MVVM) hold the screen logic; the views only wire events such as dialogs.
- **German code:** class, property and method names, comments and UI texts are in German (e.g. `Gesamtpreis`, `SockelPruefen`).

## Development workflow

Work is tracked on a GitHub Project board. The `.claude/` folder contains the Claude Code setup used for development (agents, skills and scripts for planning issues, implementing them, building, reviewing and opening pull requests).

## Roadmap

- [x] Hardware components with validation
- [x] PC builder with compatibility checks and total price
- [x] Customer management
- [x] Invoice creation with PDF export
- [x] Persistent storage (JSON)
- [x] Stock management and purchasing
- [x] Dashboard and light/dark themes
- [ ] Send invoices by e-mail
- [ ] Optional database backend

## App-Symbol

`scripts/icons-erzeugen.sh` erzeugt `app.icns` und `app.ico` aus `PCVerwaltung/Images/logo.png` (macOS: `sips`/`iconutil`; die `.ico` nutzt ImageMagick, falls vorhanden, sonst Python 3).

## Pakete bauen

Lokale Skripte erzeugen installierbare Pakete in `artifacts/` (steht in `.gitignore`). Die Version kommt aus `<Version>` in `PCVerwaltung/PCVerwaltung.csproj`.

Voraussetzungen:

- .NET 8 SDK
- macOS: `hdiutil` (ist im System enthalten)
- Windows: [Inno Setup 6](https://jrsoftware.org/isinfo.php)

**macOS** - zwei getrennte Pakete (keine Universal-App):

```bash
scripts/paket-mac.sh               # osx-arm64 und osx-x64
scripts/paket-mac.sh osx-arm64     # nur Apple Silicon
```

Ergebnis: `artifacts/PCVerwaltung-<Version>-arm64.dmg` bzw. `-x64.dmg` (App aus der `.dmg` in den Ordner "Programme" ziehen).

**Windows:**

```powershell
scripts/paket-win.ps1
```

Ergebnis: `artifacts/PCVerwaltung-Setup-<Version>.exe` (Startmenue-Eintrag, optionales Desktop-Symbol, Deinstallation).

Hinweise:

- Die Builds sind **nicht signiert**. macOS Gatekeeper blockiert die App beim ersten Start (Rechtsklick auf die App, "Oeffnen", bzw. Systemeinstellungen > Datenschutz & Sicherheit > "Trotzdem oeffnen"); Windows SmartScreen zeigt eine Warnung ("Weitere Informationen" > "Trotzdem ausfuehren").
- `scripts/paket-win.ps1` und `scripts/PCVerwaltung.iss` sind **ungetestet** (kein Windows-Rechner verfuegbar).
