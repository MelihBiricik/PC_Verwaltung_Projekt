---
name: build-check
description: Build PCVerwaltung and explain/fix compile errors. Use after any code change, before committing, or when the user asks to build or run the app.
---

# Build & check

```bash
dotnet build PCVerwaltung.sln -nologo -v q 2>&1 | tail -40
```
Run the app: `dotnet run --project PCVerwaltung/PCVerwaltung.csproj`.

If `dotnet` is not found: the .NET 8 SDK is missing — tell the user to install it (`brew install --cask dotnet-sdk`) and skip the build; don't pretend it passed.

## Reading errors
- `AVLN…` errors come from XAML: check `x:Class`, `x:Name`, element names, namespaces.
- `CS0103/CS1061` on a control name: the `x:Name` in `.axaml` and the code-behind don't match.
- `CS0246` type not found: missing `using PCVerwaltung.Classes;` or a WPF-only type (`System.Windows.*`, `MessageBox`) — replace with Avalonia equivalents / `Dialogs.ShowMessage`.
- Warnings about nullable are fine unless they hide a real bug.

Simple errors → send back to `free-coder`. Confusing ones → fix in the main session.
