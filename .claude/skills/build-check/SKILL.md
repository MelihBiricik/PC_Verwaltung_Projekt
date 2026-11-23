---
name: build-check
description: Build PCVerwaltung and explain/fix compile errors. Use after any code change, before committing, or when the user asks to build or run the app.
---

# Build & check

```bash
.claude/scripts/build.sh        # build (finds ~/.dotnet/dotnet even if it is not on PATH)
.claude/scripts/build.sh run    # start the app
```
Exit code 0 = green. Exit code 2 = .NET SDK missing: install it without sudo with
`curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 8.0` — never report a build as passed that did not run.

## Reading errors
- `AVLN…` errors come from XAML: check `x:Class`, `x:Name`, element names, namespaces.
- `CS0103/CS1061` on a control name: the `x:Name` in `.axaml` and the code-behind don't match.
- `CS0246` type not found: missing `using PCVerwaltung.Classes;` or a WPF-only type (`System.Windows.*`, `MessageBox`) — replace with Avalonia equivalents / `Dialogs.ShowMessage`.
- Compiled bindings are on: `AVLN2000 Unable to resolve property …` = binding typo or wrong `x:DataType`. `AVLN2100 … without an explicit x:DataType` = add `x:DataType` (`local:AppData` on the view, `klassen:<Model>` on DataTemplates/DataGrid columns, not on the DataGrid itself).
- Warnings about nullable are fine unless they hide a real bug.

Simple errors → send back to `free-coder`. Confusing ones → fix in the main session.
