; ROC-V Trainer - Inno Setup Script
; Version: 2.0.0
; Author: Ernesto J. Martinez-Santiago
; 
; This script creates a professional installer for ROC-V Trainer
; Download Inno Setup from: https://jrsoftware.org/isinfo.php

#define MyAppName "ROC-V Trainer"
#define MyAppVersion "2.0.0"
#define MyAppPublisher "Ernesto J. Martinez-Santiago"
#define MyAppURL "https://github.com/yourusername/roc-v-trainer"
#define MyAppExeName "ROC.exe"
#define MyAppDescription "Recognition of Combatants - Vehicles Training System"

[Setup]
; NOTE: Generate a new GUID for AppId using Tools > Generate GUID in Inno Setup
AppId={{A5B6C7D8-E9F0-4A5B-8C7D-9E0F1A2B3C4D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=LICENSE.txt
InfoBeforeFile=INSTALLATION_INFO.txt
OutputDir=Installers
OutputBaseFilename=ROC-V_Trainer_v{#MyAppVersion}_x64_Setup
SetupIconFile=app_icon.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x64
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#MyAppExeName}
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppDescription}
VersionInfoCopyright=Copyright (C) 2025 {#MyAppPublisher}
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1; Check: not IsAdminInstallMode

[Files]
; Main application
Source: "bin\Release\x64\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\x64\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\x64\*.config"; DestDir: "{app}"; Flags: ignoreversion

; Documentation
Source: "README.md"; DestDir: "{app}\Docs"; Flags: ignoreversion
Source: "ADMIN_QUICK_REFERENCE.md"; DestDir: "{app}\Docs"; Flags: ignoreversion
Source: "DEPLOYMENT_CHECKLIST.md"; DestDir: "{app}\Docs"; Flags: ignoreversion
Source: "ABOUT_FEATURE.md"; DestDir: "{app}\Docs"; Flags: ignoreversion
Source: "IMAGE_PATH_FIX.md"; DestDir: "{app}\Docs"; Flags: ignoreversion
Source: "PUBLISHING_GUIDE.md"; DestDir: "{app}\Docs"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Documentation"; Filename: "{app}\Docs"
Name: "{group}\Admin Quick Reference"; Filename: "{app}\Docs\ADMIN_QUICK_REFERENCE.md"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Registry]
; Save installation path
Root: HKLM; Subkey: "Software\{#MyAppPublisher}\{#MyAppName}"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"; Flags: uninsdeletekey
Root: HKLM; Subkey: "Software\{#MyAppPublisher}\{#MyAppName}"; ValueType: string; ValueName: "Version"; ValueData: "{#MyAppVersion}"; Flags: uninsdeletekey

[Code]
// Check for .NET Framework 4.8
function IsDotNet48Installed: Boolean;
var
  Release: Cardinal;
begin
  // Check if .NET 4.8 or higher is installed
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
end;

function InitializeSetup: Boolean;
begin
  Result := True;
  
  // Check for .NET Framework 4.8
  if not IsDotNet48Installed then
  begin
    if MsgBox('.NET Framework 4.8 or higher is required to run this application.' + #13#10#13#10 +
              'Would you like to download .NET Framework 4.8 now?', 
              mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet-framework/net48', '', '', SW_SHOW, ewNoWait, Result);
    end;
    Result := False;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Create data directory
    CreateDir(ExpandConstant('{userappdata}\ROC_Trainer'));
  end;
end;

[UninstallDelete]
Type: filesandordirs; Name: "{userappdata}\ROC_Trainer"

[Messages]
WelcomeLabel2=This will install [name/ver] on your computer.%n%nThis is a military vehicle identification training system. Administrator privileges are required for installation.
