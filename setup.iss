#ifndef TargetArch
  #define TargetArch "x64"
#endif

#define AppName "Unfreezer"
#define AppVersion "1.0.0"
#define AppPublisher "Unfreezer Developer"
#define AppExeName "Unfreezer.exe"

[Setup]
AppId={{8F3B4A91-2C7E-4D19-9A65-3E1B7C8D4F02}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion} ({#TargetArch})
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
LicenseFile=LICENSE.txt
OutputBaseFilename=Unfreezer-Setup-{#AppVersion}-{#TargetArch}
SetupIconFile=app.ico
UninstallDisplayIcon={app}\{#AppExeName}
WizardImageFile=wizard_large.png
WizardSmallImageFile=wizard_small.png
WizardStyle=modern dynamic
Compression=lzma2/normal
SolidCompression=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ChangesEnvironment=yes

#if TargetArch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif

[Languages]
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Messages]
japanese.BeveledLabel=Unfreezer Setup

[Tasks]
Name: "addpath"; Description: "ユーザー環境変数 PATH に Unfreezer を追加する（コマンドラインから実行可能にする）"; GroupDescription: "初期設定ウィザード:"
Name: "sendto"; Description: "右クリックメニューの「送る」に Unfreezer を登録する"; GroupDescription: "初期設定ウィザード:"
Name: "shellnew"; Description: "エクスプローラーの「新規作成」メニューにアーカイブ作成を登録する"; GroupDescription: "初期設定ウィザード:"
Name: "desktopicon"; Description: "デスクトップにショートカットを作成する"; GroupDescription: "追加アイコン:"; Flags: unchecked

[Files]
Source: "build\Unfreezer.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Config.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Helper.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.UI.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Password.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Wizard.Step1.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Wizard.Step2.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Wizard.Step3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Wizard.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Shell.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Freeze.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Unfreeze.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.Settings.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\Unfreezer.chm"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "build\help\*"; DestDir: "{app}\help"; Flags: ignoreversion recursesubdirs createallsubdirs skipifsourcedoesntexist
Source: "engines\{#TargetArch}\7z.exe"; DestDir: "{app}\engines\{#TargetArch}"; Flags: ignoreversion
Source: "engines\{#TargetArch}\7z.dll"; DestDir: "{app}\engines\{#TargetArch}"; Flags: ignoreversion
Source: "LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "README.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\{#AppName} 新規アーカイブ作成"; Filename: "{app}\{#AppExeName}"; Parameters: "--new"
Name: "{group}\{#AppName} ヘルプ"; Filename: "{app}\Unfreezer.chm"; Check: FileExists(ExpandConstant('{app}\Unfreezer.chm'))
Name: "{group}\{#AppName} をアンインストール"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Windows\SendTo\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: sendto

[Registry]
Root: HKCU; Subkey: "Software\Unfreezer"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Unfreezer"; ValueType: string; ValueName: "Arch"; ValueData: "{#TargetArch}"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\.zip\ShellNew"; ValueType: string; ValueName: "Command"; ValueData: """{app}\{#AppExeName}"" --new"; Tasks: shellnew; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\.7z\ShellNew"; ValueType: string; ValueName: "Command"; ValueData: """{app}\{#AppExeName}"" --new"; Tasks: shellnew; Flags: uninsdeletekey

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{#AppName} の設定画面を開く"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\Unfreezer.ini"
Type: files; Name: "{userappdata}\Microsoft\Windows\SendTo\{#AppName}.lnk"
Type: filesandordirs; Name: "{app}\engines"
Type: filesandordirs; Name: "{app}\help"
Type: dirifempty; Name: "{app}"

[Code]
procedure InitializeWizard();
begin
  WizardForm.Font.Name := 'Meiryo UI';
  WizardForm.Font.Size := 10;
  WizardForm.Font.Style := [fsBold];
end;

procedure AddToUserPath(const DirPath: string);
var
  CurrentPath: string;
begin
  if not RegQueryStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', CurrentPath) then
    CurrentPath := '';
  if Pos(';' + Lowercase(DirPath) + ';', ';' + Lowercase(CurrentPath) + ';') = 0 then
  begin
    if (CurrentPath <> '') and (CurrentPath[Length(CurrentPath)] <> ';') then
      CurrentPath := CurrentPath + ';';
    CurrentPath := CurrentPath + DirPath;
    RegWriteExpandStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', CurrentPath);
  end;
end;

procedure RemoveFromUserPath(const DirPath: string);
var
  CurrentPath: string;
  P: Integer;
begin
  if RegQueryStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', CurrentPath) then
  begin
    P := Pos(';' + Lowercase(DirPath) + ';', ';' + Lowercase(CurrentPath) + ';');
    if P > 0 then
    begin
      StringChangeEx(CurrentPath, DirPath + ';', '', True);
      StringChangeEx(CurrentPath, ';' + DirPath, '', True);
      StringChangeEx(CurrentPath, DirPath, '', True);
      RegWriteExpandStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', CurrentPath);
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    if WizardIsTaskSelected('addpath') then
      AddToUserPath(ExpandConstant('{app}'));
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
  begin
    RemoveFromUserPath(ExpandConstant('{app}'));
  end;
end;
