; PCVerwaltung.iss - Inno-Setup-Skript (ungetestet, siehe paket-win.ps1)

; Wird von paket-win.ps1 per /D uebergeben; Vorgaben fuer manuellen Aufruf
#ifndef Version
  #define Version "1.0.0"
#endif
#ifndef Quellordner
  #define Quellordner "..\artifacts\publish\win-x64"
#endif
#ifndef Ausgabeordner
  #define Ausgabeordner "..\artifacts"
#endif

[Setup]
AppName=PCVerwaltung
AppVersion={#Version}
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}}
DefaultDirName={autopf}\PCVerwaltung
DefaultGroupName=PCVerwaltung
OutputDir={#Ausgabeordner}
OutputBaseFilename=PCVerwaltung-Setup-{#Version}
ArchitecturesInstallIn64BitMode=x64compatible
ArchitecturesAllowed=x64compatible
Compression=lzma2
SetupIconFile=..\PCVerwaltung\Assets\app.ico
UninstallDisplayIcon={app}\PCVerwaltung.exe

[Languages]
Name: "german"; MessagesFile: "compiler:Languages\German.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Quellordner}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\PCVerwaltung"; Filename: "{app}\PCVerwaltung.exe"
Name: "{group}\{cm:UninstallProgram,PCVerwaltung}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\PCVerwaltung"; Filename: "{app}\PCVerwaltung.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PCVerwaltung.exe"; Description: "{cm:LaunchProgram,PCVerwaltung}"; Flags: nowait postinstall skipifsilent
