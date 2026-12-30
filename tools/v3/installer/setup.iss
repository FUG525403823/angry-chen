#define Title "陈sir Vs 羊问界"

[Setup]
AppId={{196ED0C8-E9BF-4DC4-ADEC-5A67304375B2}
AppName={#Title}
AppVersion={#Edition}-{#Commit}
AppVerName={#Title}
AppPublisher={#Title}
VersionInfoVersion={#Edition}.0
VersionInfoDescription={#Title} · 安装程序
VersionInfoProductName={#Title}
VersionInfoProductVersion={#Edition}.0
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
DefaultDirName={code:GameFolder}
Uninstallable=not Staging
CreateUninstallRegKey=CanRegister
DefaultGroupName={#Title}
DisableProgramGroupPage=yes
DisableWelcomePage=no
DisableReadyPage=yes
DisableDirPage=auto
UninstallDisplayName={#Title}
UninstallDisplayIcon={app}\游戏文件\chen.ico
UninstallFilesDir={app}\游戏文件\维护
SetupIconFile={#Staging}\游戏文件\chen.ico
WizardStyle=modern
WizardImageFile={#Staging}\wizard.bmp
WizardSmallImageFile={#Staging}\small.bmp
WizardImageStretch=yes
Compression=lzma2/max
SolidCompression=yes
SetupLogging=no
CloseApplications=no
RestartApplications=no
ChangesEnvironment=no
OutputDir={#Staging}
OutputBaseFilename={#Title}-安装包

[Languages]
Name: "zhcn"; MessagesFile: "zh-cn.isl"

[Messages]
WelcomeLabel1=[name]
WelcomeLabel2=单人开战  /  2–4 人合作  /  2–8 人对战%n%n一起打羊选「联机组队」，红蓝切磋选「多人对战」。输入四位房码加入好友。%n%n初始音量为 1％，可在设置中调节。
SelectDirDesc=把游戏装在哪里？
SelectDirLabel3=游戏和联机图解会一起安装到下方的文件夹。
InstallingLabel=正在安装游戏，请稍候。
FinishedHeadingLabel=安装完成
FinishedLabel=双击桌面或安装文件夹里的「[name]」即可启动游戏。%n%n和好友选择同一模式，一人建房，其他人用四位房码加入。对战时红蓝人数相等，所有人准备后开战。
FinishedLabelNoIcons=打开安装文件夹里的「游戏文件」，双击「[name].exe」即可启动游戏。

[Files]
Source: "{#Staging}\游戏文件\*"; DestDir: "{app}\游戏文件"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#Staging}\游戏说明\*"; DestDir: "{app}\游戏说明"; Flags: ignoreversion

[Icons]
Name: "{app}\{#Title}"; Filename: "{app}\游戏文件\{#Title}.exe"; WorkingDir: "{app}\游戏文件"; IconFilename: "{app}\游戏文件\chen.ico"; Check: not Staging
Name: "{app}\游戏说明\卸载游戏"; Filename: "{uninstallexe}"; Check: not Staging
Name: "{group}\{#Title}"; Filename: "{app}\游戏文件\{#Title}.exe"; WorkingDir: "{app}\游戏文件"; IconFilename: "{app}\游戏文件\chen.ico"; Check: CanRegister
Name: "{group}\联机图解"; Filename: "{app}\游戏说明\联机图解.png"; Check: CanRegister
Name: "{group}\操作说明"; Filename: "{app}\游戏说明\操作与联机说明.txt"; Check: CanRegister
Name: "{userdesktop}\{#Title}"; Filename: "{app}\游戏文件\{#Title}.exe"; WorkingDir: "{app}\游戏文件"; IconFilename: "{app}\游戏文件\chen.ico"; Check: CanRegister

[Run]
Filename: "{app}\游戏文件\{#Title}.exe"; WorkingDir: "{app}\游戏文件"; Description: "启动游戏"; Flags: postinstall nowait skipifsilent unchecked
Filename: "{app}\游戏说明\联机图解.png"; Description: "查看联机图解"; Flags: shellexec postinstall nowait skipifsilent unchecked

[Code]
function RegOpenKeyEx(Key: LongWord; Subkey: String; Options, Access: LongWord; var Opened: LongWord): Longint;
  external 'RegOpenKeyExW@advapi32.dll stdcall';
function RegCloseKey(Key: LongWord): Longint;
  external 'RegCloseKey@advapi32.dll stdcall';

function Staging: Boolean;
begin
  Result := ExpandConstant('{param:ACSTAGE|0}') = '1';
end;

function CanRegister: Boolean;
var
  Opened: LongWord;
  Status: Longint;
begin
  Result := False;
  if Staging or (ExpandConstant('{param:ACLOCAL|0}') = '1') then Exit;
  { Probe the existing parent without creating a registry key. }
  Status := RegOpenKeyEx(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall', 0, 4, Opened);
  if Status = 2 then
    Status := RegOpenKeyEx(HKCU, 'Software\Microsoft\Windows\CurrentVersion', 0, 4, Opened);
  if Status = 0 then begin
    RegCloseKey(Opened);
    Result := True;
  end;
end;

function GameFolder(Param: String): String;
begin
  if CanRegister then
    Result := ExpandConstant('{localappdata}\Programs\{#Title}')
  else
    Result := ExpandConstant('{src}\{#Title}');
end;

procedure InitializeWizard;
begin
  Log('安装界面 ' + ActiveLanguage + ' / ' + SetupMessage(msgButtonNext) + ' / ' +
      SetupMessage(msgButtonInstall) + ' / ' + SetupMessage(msgButtonFinish) + ' / ' +
      SetupMessage(msgSetupFileCorrupt));
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CanRegister then Exit;
  if CurPageID = wpSelectDir then
    WizardForm.SelectDirLabel.Caption := '游戏将安装到所选文件夹，快捷方式也会保存在这里。';
  if CurPageID = wpFinished then
    WizardForm.FinishedLabel.Caption := '打开安装文件夹，双击「{#Title}」开始游戏。联机图解和卸载入口都在「游戏说明」里。';
end;

function InitializeUninstall: Boolean;
begin
  Log('卸载界面 ' + ActiveLanguage + ' / ' + SetupMessage(msgConfirmUninstall) + ' / ' +
      SetupMessage(msgUninstalledAll));
  Result := True;
end;
