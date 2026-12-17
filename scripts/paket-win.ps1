# Fehlerbehandlung aktivieren
$ErrorActionPreference = 'Stop'

# Ungetestet: Dieses Skript wurde auf keinem Windows-Rechner ausgefuehrt.
# Immer vom Repository-Wurzelordner aus arbeiten
Set-Location (Split-Path -Parent $PSScriptRoot)

# Pfad zur Projektdatei
$projektPfad = "PCVerwaltung/PCVerwaltung.csproj"

# 1. Version aus der Projektdatei lesen
if (-not (Test-Path $projektPfad)) {
    throw "Projektdatei nicht gefunden: $projektPfad"
}

$versionNode = Select-Xml -Path $projektPfad -XPath "//Version" | Select-Object -First 1

if ($null -eq $versionNode -or [string]::IsNullOrWhiteSpace($versionNode.Node.InnerText)) {
    throw "Version wurde nicht in der Projektdatei gefunden."
}

$version = $versionNode.Node.InnerText.Trim()
Write-Host "Version gefunden: $version"

# 2. Dotnet Publish ausführen
$publishOutput = "artifacts/publish/win-x64"
Write-Host "Starte Dotnet Publish..."
dotnet publish "PCVerwaltung/PCVerwaltung.csproj" -c Release -r win-x64 --self-contained true -o $publishOutput

# 3. ISCC.exe finden
$isccExe = $null
$suchePfade = @(
    (Get-Command ISCC.exe -ErrorAction SilentlyContinue).Source,
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
)

foreach ($pfad in $suchePfade) {
    if ($pfad -and (Test-Path $pfad)) {
        $isccExe = $pfad
        break
    }
}

if (-not $isccExe) {
    throw "ISCC.exe nicht gefunden. Bitte installieren Sie Inno Setup 6 und fügen Sie den Pfad zum System hinzu."
}

# 4. Inno Setup Compiler ausführen
$issPfad = "scripts/PCVerwaltung.iss"
$artifactsPfad = "artifacts"

# Absolute Pfade für Inno Setup Variablen aufbereiten
New-Item -ItemType Directory -Force -Path $artifactsPfad | Out-Null
$absPublishPfad = Resolve-Path $publishOutput
$absArtifactsPfad = Resolve-Path $artifactsPfad

Write-Host "Starte Inno Setup Compiler..."
& $isccExe "/DVersion=$version" "/DQuellordner=$absPublishPfad" "/DAusgabeordner=$absArtifactsPfad" $issPfad

# 5. Ergebnis prüfen und ausgeben
$setupExe = "artifacts/PCVerwaltung-Setup-$version.exe"
if (-not (Test-Path $setupExe)) {
    throw "Setup wurde nicht am erwarteten Ort gefunden: $setupExe"
}
Write-Host "Erfolg: Setup wurde erstellt: $setupExe"

