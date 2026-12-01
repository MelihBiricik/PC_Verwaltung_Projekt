---
name: new-component
description: Recipe for adding a new hardware type (e.g. SSD, Netzteil, RAM) or entity (Kunde, Rechnung) end-to-end in PCVerwaltung — model class, sample data, input view and menu entry. Use when the user wants a new component/entity, wants to finish a stub class or placeholder view, or when writing the spec for such a Taskboard issue.
---

# Add a component end-to-end

Existing pattern to copy: **Case → `Classes/Case.cs` + `App.Cases` + `GehaeuseView` + `MainView.OnMenuGehaeuse`**.

Current state:
- Empty `internal` stub classes: `Ram`, `SSD`, `Netzteil`, `Kunde`, `Rechnung` — replace their body, keep the file.
- Placeholder views ("[ToDo]"): `CpuView`, `MainboardView`, `RamView`, `InvoiceView` — fill them in, don't create new files.
- `CPU` and `Mainboard` models are done; their views are not.

## Code language
All new code is German: class/property/method/variable/event names, `x:Name`, comments, UI texts (ae/oe/ue/ss in identifiers, umlauts fine in strings). Examples: event `Gespeichert`, handlers `BeimSpeichernKlicken`/`BeimAbbrechenKlicken`, method `FelderZuruecksetzen`, fields `txtHersteller`, `cmbSockel`, `numKapazitaetGb`. Existing English members in `GehaeuseView` stay as they are.

## Steps
1. **Model** `PCVerwaltung/Classes/<Name>.cs` — `public class`, namespace `PCVerwaltung.Classes`, German property names, constructor with all required values that validates like `Mainboard` (throws on empty Hersteller/Modell), `ToString()`. New enums go in `Classes/Enums.cs`.
2. **Data** `PCVerwaltung/App.axaml.cs` — add `public static ObservableCollection<<Name>> <Names> { get; }` with ~5 realistic sample entries, and a matching pass-through property in `AppData`.
3. **View** `PCVerwaltung/<Name>View.axaml` + `.axaml.cs` — structure of `GehaeuseView`: Grid form, `x:Name` fields, `public event Action<<Name>>? Gespeichert`, validation with `SetError/ClearError`, `Dialogs.ShowMessage` on save, reset. Enums into ComboBoxes via `Enum.GetValues<T>()`, numbers via `NumericUpDown`.
4. **Menu** `PCVerwaltung/MainView.axaml` + `.axaml.cs` — `MenuItem` under "Hardware einpflegen" (or "Kunden"), handler like `OnMenuGehaeuse`: create the view, subscribe to `Gespeichert`, add to the `App` collection.
5. **List** `PCVerwaltung/AllListsView.axaml` — add a section/DataGrid bound to `<Names>` with `x:DataType="klassen:<Name>"` on each `DataGridTextColumn` (compiled bindings are on — the build catches typos). New views that bind need `xmlns:local="using:PCVerwaltung"`, `xmlns:klassen="using:PCVerwaltung.Classes"` and `x:DataType="local:AppData"`.
6. **Docs** `docs/klassendiagramm.md` — add the new class (properties, enums, relationships) to the Mermaid class diagram.
7. **Build** with the `build-check` skill.

## Who does what
- Main session decides properties/enums (step 1 design) and writes them into the issue.
- `free-coder` generates steps 1–5, passing the files to change plus `Classes/Mainboard.cs`, `GehaeuseView.axaml(.cs)` as examples.
- `code-reviewer` checks; the `work-task` pipeline opens/merges the PR and moves the card.
