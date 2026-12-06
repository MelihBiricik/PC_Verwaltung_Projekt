#!/usr/bin/env bash
# Erzeugt app.icns (macOS) und app.ico (Windows) aus PCVerwaltung/Images/logo.png.
# Benoetigt macOS (sips, iconutil) und python3 oder ImageMagick fuer die .ico-Datei.
set -euo pipefail

wurzel="$(cd "$(dirname "$0")/.." && pwd)"
quelle="$wurzel/PCVerwaltung/Images/logo.png"
ziel="$wurzel/PCVerwaltung/Assets"
temp="$(mktemp -d)"
trap 'rm -rf "$temp"' EXIT

mkdir -p "$ziel"
mkdir -p "$temp/app.iconset" "$temp/png"

# Quadratische PNG-Datei in der gewuenschten Groesse erzeugen
verkleinern() {
    sips -z "$1" "$1" "$quelle" --out "$2" > /dev/null
}

# macOS-Symbol
verkleinern 16 "$temp/app.iconset/icon_16x16.png"
verkleinern 32 "$temp/app.iconset/icon_16x16@2x.png"
verkleinern 32 "$temp/app.iconset/icon_32x32.png"
verkleinern 64 "$temp/app.iconset/icon_32x32@2x.png"
verkleinern 128 "$temp/app.iconset/icon_128x128.png"
verkleinern 256 "$temp/app.iconset/icon_128x128@2x.png"
verkleinern 256 "$temp/app.iconset/icon_256x256.png"
verkleinern 512 "$temp/app.iconset/icon_256x256@2x.png"
verkleinern 512 "$temp/app.iconset/icon_512x512.png"
verkleinern 1024 "$temp/app.iconset/icon_512x512@2x.png"
iconutil -c icns "$temp/app.iconset" -o "$ziel/app.icns"

# Windows-Symbol (16 bis 256 px)
groessen=(16 24 32 48 64 128 256)
for g in "${groessen[@]}"; do
    verkleinern "$g" "$temp/png/$g.png"
done

if command -v magick > /dev/null 2>&1; then
    magick "${groessen[@]/#/$temp/png/}" "$ziel/app.ico" 2>/dev/null \
        || magick $(for g in "${groessen[@]}"; do echo "$temp/png/$g.png"; done) "$ziel/app.ico"
else
    # Ohne ImageMagick: PNG-in-ICO mit der Standardbibliothek von Python schreiben
    python3 - "$temp/png" "$ziel/app.ico" "${groessen[@]}" <<'PY'
import struct, sys
ordner, ausgabe, groessen = sys.argv[1], sys.argv[2], [int(g) for g in sys.argv[3:]]
daten = [open(f"{ordner}/{g}.png", "rb").read() for g in groessen]
kopf = struct.pack("<HHH", 0, 1, len(groessen))
offset = 6 + 16 * len(groessen)
eintraege = b""
for g, d in zip(groessen, daten):
    eintraege += struct.pack("<BBBBHHII", g % 256, g % 256, 0, 0, 1, 32, len(d), offset)
    offset += len(d)
with open(ausgabe, "wb") as f:
    f.write(kopf + eintraege + b"".join(daten))
PY
fi

echo "Symbole erzeugt"
