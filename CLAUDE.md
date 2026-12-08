# PCVerwaltung

Avalonia 11 desktop app (.NET 8, Material.Avalonia) to manage PC hardware, assemble PC systems and create invoices. UI and domain names are German.

## Structure
- `PCVerwaltung/Classes/` — model classes: parts derive from `Komponente` (`Case`, `CPU`, `Mainboard`, `Ram`, `SSD`, `Netzteil`), plus `PC`, `Kunde`, `Rechnung`, `Rechnungsposition`, `Firma`, `Enums.cs`.
- `PCVerwaltung/Persistenz/` — JSON storage (`JsonSpeicher`, `Datenspeicher*.cs`, `*Datensatz` DTOs with `AusModell`/`ZuModell`). `App.axaml.cs` holds the static `ObservableCollection`s (`App.Cases`, `App.PCs`, `App.Rechnungen`, …) and `App.Firma`; changes are saved automatically.
- `PCVerwaltung/ViewModels/` — one ViewModel per screen (pattern from #59, `CpuViewModel`): `[ObservableProperty]` inputs, `ObservableValidator` validation, `[RelayCommand]`s, events `MeldungAnzeigen`/`Gespeichert`/`BestaetigungAnfordern` instead of UI calls. Shared input checks in `Eingabepruefung` (static).
- `PCVerwaltung/*View.axaml(.cs)` — one UserControl per screen; each view creates its own ViewModel, sets `DataContext`, and only wires events (dialogs, file pickers). `MainView` is the window: `MainViewModel.AktuelleAnsicht` + `OeffnenCommand(Ansicht)`, views created by the factory in `MainView.axaml.cs`; `MainView.FormularOeffnen`/`AlleListenOeffnen` open forms (used by `AllListsView` for Bearbeiten).
- Helpers: `Dialogs` (`ShowMessage`, `Bestaetigen`; replaces WPF `MessageBox`), `GefilterteListe<T>`, `RechnungsPdf` (QuestPDF), `Umsatzauswertung`, `Verwendungspruefung`.

## Code language
- **Code is German:** new class/property/method/variable/event names, `x:Name`, comments and UI texts (ae/oe/ue/ss in identifiers, umlauts fine in strings), e.g. `Gespeichert`, `BeimSpeichernKlicken`, `FelderZuruecksetzen`.
- Existing English members (`OnSaveClick`, `ResetFields`, `Saved`, `OnMenu…`) stay until an issue asks to rename them.
- **English:** agents, skills, scripts, commit messages, PR titles.

## OOP and clean code
- **Constructor validates:** model classes take every required value in the constructor and reject invalid input with `ArgumentException` and a German message (empty `Hersteller`/`Modell`, numbers ≤ 0, wrong PLZ format), like `Mainboard`. An object is never in an invalid state.
- **Encapsulation:** properties, no public fields; give a property a public setter only when the UI or another class must change it.
- **One job per class:** models in `Classes/` hold data and their own validation, no UI code (`Dialogs`, controls); views handle input and messages.
- **Small and clear:** short methods with German names that say what they do; extract repeated code into a helper instead of copying it; override `ToString()` in model classes.
- **No inheritance on your own:** don't add base classes or interfaces unless an issue asks for it. Decided exceptions: `Komponente` as the base of all parts (#6), and ViewModels in `PCVerwaltung/ViewModels/` inheriting `ObservableObject`/`ObservableValidator` from CommunityToolkit.Mvvm (#47, pattern set by #59).

## Build
`.claude/scripts/build.sh` (or `build.sh run`) builds the solution and runs the xUnit tests in `PCVerwaltung.Tests/` (a failing test fails the gate), see `build-check` skill. .NET 8 SDK lives in `~/.dotnet`.

## Work routing (Claude + free models)
- **Main session (Claude):** planning (`plan-feature`), specs and design decisions, hard debugging.
- **`free-coder` agent:** ad-hoc coding outside the pipeline via free OmniRoute models (`free-model` skill); haiku is only its thin wrapper.
- **`code-reviewer` agent (sonnet):** reviews every change; its `VERDICT: OK to commit` is the gate for auto-merge.
- **Board / git / PRs:** `.claude/scripts/taskboard.py` (`taskboard` skill) — no LLM.
- **`issue-runner` agent (sonnet):** for one issue it writes the spec, has the free models write the code (calls `omniroute.py` itself), builds and opens the PR. The main session only coordinates (agents stay one level deep, because nested agents' reports don't reach their parent).
- **Automatic pipeline:** `/work-task` takes the next To Do issue → issue-runner (spec + free models) → build → review → PR → auto-merge → Done. `/loop /work-task` processes the whole queue. Issues labelled `needs-design` are skipped until a decision is made; issues whose `Depends on #n` are still open are skipped until those are closed (no label needed); label `last` puts an issue behind the others of its priority. Once every issue with `Teil von #p` is merged, `merge` closes the idea card #p.
- New component/entity → follow the `new-component` skill.
- Model changes (new class, property or relationship in `Classes/`) → update the class diagram in `docs/klassendiagramm.md` in the same PR.

Never send secrets to free models. `OMNIROUTE_API_KEY` lives only in `.claude/settings.local.json`.
