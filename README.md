# PC_Verwaltung_Projekt

A cross-platform desktop application for managing PC hardware, assembling complete PC systems from compatible parts and (soon) creating invoices for customers.

Built with **Avalonia 11** on **.NET 8** and styled with **Material.Avalonia**. The user interface and the domain model are in German.

![Logo](PCVerwaltung/Images/logo.png)

## Features

- **Hardware management:** add cases (Gehäuse), mainboards, CPUs, RAM, SSDs and power supplies (Netzteile) through validated input forms.
- **Overview lists:** browse all stored components in one place ("Liste anzeigen").
- **PC builder:** combine one part of each type into a complete PC. The app checks compatibility automatically:
  - CPU socket must match the mainboard socket (AM4, AM5, LGA1700, …)
  - RAM type must match the mainboard (DDR4 / DDR5)
  - The mainboard form factor must fit into the case (ATX ⊃ Micro-ATX ⊃ Mini-ITX)
- **Price calculation:** parts price plus an optional assembly fee (Montagepauschale) gives the total price.
- **Customers (Kunden):** create and edit customers with validated address and e-mail data.
- **Invoices (Rechnungen):** planned, the invoice screen is still a placeholder.

> Data is currently kept in memory only (sample data is loaded on startup). There is no database yet, so changes are lost when the app is closed.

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
├── Classes/            Domain model
│   ├── Komponente.cs   Abstract base class (manufacturer, model, price)
│   ├── Case.cs, CPU.cs, Mainboard.cs, Ram.cs, SSD.cs, Netzteil.cs
│   ├── PC.cs           Assembled system with compatibility checks and pricing
│   ├── Kunde.cs        Customer
│   ├── Rechnung.cs     Invoice (stub)
│   └── Enums.cs        Form factor, socket, RAM type, SSD interface, efficiency, payment
├── App.axaml(.cs)      App setup and in-memory sample data
├── MainView.axaml      Main window with menu; swaps screens into the content area
├── *View.axaml(.cs)    One screen per task (GehaeuseView, CpuView, PcBuilderView, KundeView, …)
├── Dialogs.cs          Simple message dialogs
└── Images/             Logo and other assets
```

## Design principles

- **Always-valid objects:** every model class receives its required values in the constructor and throws an `ArgumentException` (with a German message) for invalid input, e.g. empty manufacturer, price ≤ 0 or an invalid postal code.
- **Encapsulation:** properties instead of public fields; setters only where really needed.
- **Separation of concerns:** model classes contain data and validation only; the views handle user input and messages.
- **German code:** class, property and method names, comments and UI texts are in German (e.g. `Gesamtpreis`, `SockelPruefen`).

## Development workflow

Work is tracked on a GitHub Project board. The `.claude/` folder contains the Claude Code setup used for development (agents, skills and scripts for planning issues, implementing them, building, reviewing and opening pull requests).

## Roadmap

- [x] Hardware components with validation
- [x] PC builder with compatibility checks and total price
- [x] Customer management
- [ ] Invoice creation
- [ ] Persistent storage (database)
