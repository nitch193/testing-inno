[Setup]
AppName=Simple WinUI 3 App
AppVersion=2.0.0.0
DefaultDirName={localappdata}\SimpleWinUI
DefaultGroupName=Simple WinUI 3 App
; Bypasses Admin requirement, enabling truly silent install
PrivilegesRequired=lowest
OutputDir=.
OutputBaseFilename=Setup_v2.0.0.0
Compression=lzma2
SolidCompression=yes
; If your app is running, Inno Setup attempts to close it, 
; though we manually call Environment.Exit(0) in code to be safe.
CloseApplications=force
RestartApplications=yes

[Files]
; IMPORTANT: adjust the source path to match where your `dotnet publish` actually outputs
Source: "bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Simple WinUI 3 App"; Filename: "{app}\SimpleWinUI.exe"
Name: "{userdesktop}\Simple WinUI 3 App"; Filename: "{app}\SimpleWinUI.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked

[Run]
Filename: "{app}\SimpleWinUI.exe"; Description: "Launch Simple WinUI 3 App"; Flags: nowait postinstall skipifsilent
