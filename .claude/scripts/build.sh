#!/usr/bin/env bash
# Build PCVerwaltung. Finds dotnet even when it is not on PATH (~/.dotnet install).
# Usage: .claude/scripts/build.sh [run]
set -o pipefail
cd "$(dirname "$0")/../.." || exit 1
DOTNET="$(command -v dotnet || true)"
[ -z "$DOTNET" ] && [ -x "$HOME/.dotnet/dotnet" ] && DOTNET="$HOME/.dotnet/dotnet" && export DOTNET_ROOT="$HOME/.dotnet"
if [ -z "$DOTNET" ]; then
  echo "build: .NET SDK not found (install: curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 8.0)" >&2
  exit 2
fi
if [ "$1" = "run" ]; then
  exec "$DOTNET" run --project PCVerwaltung/PCVerwaltung.csproj
fi
"$DOTNET" build PCVerwaltung.sln -nologo -v q 2>&1 | grep -vE '^\s*$' | tail -40 || exit 1
# Unit tests (PCVerwaltung.Tests): a failing test fails the build gate.
if [ -d PCVerwaltung.Tests ]; then
  echo "--- tests ---"
  "$DOTNET" test PCVerwaltung.sln --no-build -nologo -v q 2>&1 | grep -E 'Passed!|Failed!|Failed |error' | tail -40
  [ "${PIPESTATUS[0]}" -eq 0 ] || { echo "TESTS FAILED"; exit 1; }
fi
