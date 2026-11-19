---
name: new-component
description: Recipe for adding a new hardware type (e.g. SSD, Netzteil, RAM details) or entity (Kunde, Rechnung) end-to-end in PCVerwaltung — model class, sample data, input view and menu entry. Use when the user wants a new component/entity or wants to finish a stub class.
---

# Add a component end-to-end

Existing pattern to copy: **Case → `Classes/Case.cs` + `App.Cases` + `GehaeuseView` + `MainView.OnMenuGehaeuse`**.
Stub classes still waiting for this: `SSD`, `Netzteil`, `Kunde`, `Rechnung` (all empty, `internal`).

## Steps
1. **Model** `PCVerwaltung/Classes/<Name>.cs` — `public class`, namespace `PCVerwaltung.Classes`, German property names, constructor with all required values (like `Case`). New enums go in `Classes/Enums.cs`.
2. **Data** `PCVerwaltung/App.axaml.cs` — add `public static ObservableCollection<<Name>> <Names> { get; }` with ~5 realistic sample entries, and a matching pass-through property in `AppData`.
3. **View** `PCVerwaltung/<Name>View.axaml` + `.axaml.cs` — copy the structure of `GehaeuseView`: Grid form, `x:Name` fields, `Saved` event, validation with `SetError/ClearError`, `Dialogs.ShowMessage` on save, `ResetFields`.
4. **Menu** `PCVerwaltung/MainView.axaml` + `.axaml.cs` — add a `MenuItem` under "Hardware einpflegen" and a handler that subscribes to `Saved` and adds to the `App` collection.
5. **List** (optional) `PCVerwaltung/AllListsView.axaml` — add a DataGrid/section bound to `App.Data.<Names>`.
6. **Build** with the `build-check` skill.

## Who does what
- Main session decides the properties/enums (step 1 design).
- `free-coder` generates steps 1–5, passing `Classes/Case.cs`, `GehaeuseView.axaml(.cs)`, `App.axaml.cs`, `MainView.axaml(.cs)` as examples.
- `code-reviewer` checks, `github-manager` commits and moves the Taskboard card.
