# PCVerwaltung

Avalonia 11 desktop app (.NET 8, Material.Avalonia) to manage PC hardware, assemble PC systems and create invoices. UI and domain names are German.

## Structure
- `PCVerwaltung/Classes/` — model classes (`Case`, `CPU`, `Mainboard`, `PC`; empty stubs: `Ram`, `SSD`, `Netzteil`, `Kunde`, `Rechnung`) and `Enums.cs`.
- `PCVerwaltung/App.axaml.cs` — in-memory sample data as static `ObservableCollection`s on `App`, exposed to bindings via `AppData` (`App.Data`). No database yet.
- `PCVerwaltung/*View.axaml(.cs)` — one UserControl per screen; `MainView` is the window with the menu and swaps views into `ContentHost`. Real forms: `GehaeuseView`, `PcBuilderView`, `AllListsView`. Placeholders ("[ToDo]"): `CpuView`, `MainboardView`, `RamView`, `InvoiceView`.
- `Dialogs.ShowMessage` replaces WPF `MessageBox`.

## Code language
- **Code is German:** new class/property/method/variable/event names, `x:Name`, comments and UI texts (ae/oe/ue/ss in identifiers, umlauts fine in strings), e.g. `Gespeichert`, `BeimSpeichernKlicken`, `FelderZuruecksetzen`.
- Existing English members (`OnSaveClick`, `ResetFields`, `Saved`, `OnMenu…`) stay until an issue asks to rename them.
- **English:** agents, skills, scripts, commit messages, PR titles.

## Build
`.claude/scripts/build.sh` (or `build.sh run`), see `build-check` skill. .NET 8 SDK lives in `~/.dotnet`.

## Work routing (Claude + free models)
- **Main session (Claude):** planning (`plan-feature`), specs and design decisions, hard debugging.
- **`free-coder` agent:** ad-hoc coding outside the pipeline via free OmniRoute models (`free-model` skill); haiku is only its thin wrapper.
- **`code-reviewer` agent (sonnet):** reviews every change; its `VERDICT: OK to commit` is the gate for auto-merge.
- **Board / git / PRs:** `.claude/scripts/taskboard.py` (`taskboard` skill) — no LLM.
- **`issue-runner` agent (sonnet):** for one issue it writes the spec, has the free models write the code (calls `omniroute.py` itself), builds and opens the PR. The main session only coordinates (agents stay one level deep, because nested agents' reports don't reach their parent).
- **Automatic pipeline:** `/work-task` takes the next To Do issue → issue-runner (spec + free models) → build → review → PR → auto-merge → Done. `/loop /work-task` processes the whole queue. Issues labelled `needs-design` are skipped until a decision is made.
- New component/entity → follow the `new-component` skill.

Never send secrets to free models. `OMNIROUTE_API_KEY` lives only in `.claude/settings.local.json`.
