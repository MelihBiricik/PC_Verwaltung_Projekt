#!/usr/bin/env bash
# Baut unsignierte macOS-Pakete (.dmg) fuer osx-arm64 und osx-x64 nach artifacts/.
# Aufruf: scripts/paket-mac.sh [osx-arm64] [osx-x64]

# Fehlerbehandlung aktivieren
set -euo pipefail

# Pfad zum Skriptverzeichnis
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# Wurzel des Repositories (ein Verzeichnis höher)
ROOT_DIR="$(dirname "$SCRIPT_DIR")"

# Version aus der .csproj Datei lesen
VERSION=$(sed -n 's/.*<Version>\([^<]*\)<\/Version>.*/\1/p' "$ROOT_DIR/PCVerwaltung/PCVerwaltung.csproj" | head -n 1)
if [ -z "$VERSION" ]; then
    echo "Fehler: Version konnte nicht aus PCVerwaltung/PCVerwaltung.csproj gelesen werden."
    exit 1
fi

# Architekturen aus Argumenten lesen, Standard: beide
ARCHS=()
if [ $# -gt 0 ]; then
    ARCHS=("$@")
else
    ARCHS=("osx-arm64" "osx-x64")
fi

# Dotnet finden
if command -v dotnet &> /dev/null; then
    DOTNET="dotnet"
else
    DOTNET="$HOME/.dotnet/dotnet"
fi

# Funktion zum Erstellen der App und DMG
build_for_arch() {
    local rid="$1"
    local arch="${rid#osx-}"
    local publish_dir="$ROOT_DIR/artifacts/publish/${rid}"
    local app_bundle="$ROOT_DIR/artifacts/${rid}/PCVerwaltung.app"
    local staging="$ROOT_DIR/artifacts/staging-${arch}"
    local dmg_path="$ROOT_DIR/artifacts/PCVerwaltung-${VERSION}-${arch}.dmg"

    echo "Baue für Architektur: ${arch} (RID: ${rid})"

    rm -rf "$publish_dir" "$ROOT_DIR/artifacts/${rid}"
    # Dotnet publish
    "$DOTNET" publish "$ROOT_DIR/PCVerwaltung/PCVerwaltung.csproj" -c Release -r "$rid" --self-contained true -o "$publish_dir"

    # App Bundle erstellen
    mkdir -p "$app_bundle/Contents/MacOS"
    mkdir -p "$app_bundle/Contents/Resources"

    # Inhalte in MacOS kopieren
    cp -R "$publish_dir"/. "$app_bundle/Contents/MacOS/"

    # Icon kopieren
    cp "$ROOT_DIR/PCVerwaltung/Assets/app.icns" "$app_bundle/Contents/Resources/app.icns"

    # Info.plist erstellen (Placeholder ersetzen)
    sed "s/__VERSION__/$VERSION/g" "$ROOT_DIR/scripts/Info.plist" > "$app_bundle/Contents/Info.plist"

    # Ausführbar machen
    chmod +x "$app_bundle/Contents/MacOS/PCVerwaltung"

    # Alte DMG löschen
    rm -f "$dmg_path"

    # Staging Ordner bereinigen
    rm -rf "$staging"
    mkdir -p "$staging"

    # App und Symlink in Staging kopieren
    cp -R "$app_bundle" "$staging/"
    ln -s /Applications "$staging/Applications"

    # DMG erstellen
    hdiutil create -volname PCVerwaltung -srcfolder "$staging" -ov -format UDZO "$dmg_path"

    # Größe ausgeben
    SIZE=$(du -h "$dmg_path" | cut -f1)
    echo "Erstellte DMG: $dmg_path (Größe: $SIZE)"

    # Staging bereinigen
    rm -rf "$staging"
}

# Durchlaufen der Architekturen
for rid in "${ARCHS[@]}"; do
    build_for_arch "$rid"
done
