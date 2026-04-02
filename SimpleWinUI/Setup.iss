[Setup]
AppName=Simple WinUI 3 App
AppVersion=2.0.0.0
DefaultDirName={autopf}\SimpleWinUI
DefaultGroupName=Simple WinUI 3 App
; Requires Admin to install Windows Services
PrivilegesRequired=admin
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
Source: "..\SimpleWinUIService\bin\Release\net8.0\win-x64\publish\*"; DestDir: "{app}\Service"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Simple WinUI 3 App"; Filename: "{app}\SimpleWinUI.exe"
Name: "{userdesktop}\Simple WinUI 3 App"; Filename: "{app}\SimpleWinUI.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked

[Run]
Filename: "{sys}\sc.exe"; Parameters: "create SimpleWinUIService binPath= ""{app}\Service\SimpleWinUIService.exe"" start= auto"; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "start SimpleWinUIService"; Flags: runhidden
Filename: "{app}\SimpleWinUI.exe"; Description: "Launch Simple WinUI 3 App"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{sys}\sc.exe"; Parameters: "stop SimpleWinUIService"; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "delete SimpleWinUIService"; Flags: runhidden
