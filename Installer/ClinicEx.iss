; Instalador de ClinicEx 2024 (Inno Setup 6)
; Incluye: programa (.NET 8 self-contained), MySQL 8.0 (servicio propio en el puerto 3308),
; creación de usuario de la aplicación y archivo de configuración.
; NO ejecuta ClinicEx_base.sql salvo que se marque la tarea opcional (ese script borra la base).
; Los datos se restauran después con Restaurar_Respaldo.bat.
;
; Se compila desde la raíz del repo con (ver .github/workflows/build-installer.yml):
;   ISCC.exe /DMyAppVersion=1.0.0 Installer\ClinicEx.iss
; Requiere antes: .\publish\ (dotnet publish), .\Installer\build\mysql\ y .\Installer\build\vc_redist.x64.exe

#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppName "ClinicEx 2024"
#define MyAppExe "ClinicEx_2024.exe"
#define SvcName "ClinicExMySQL"
#define DbPort "3308"

[Setup]
AppId={{6C1E2C0B-4B7E-4D55-9F57-C11A1C1E2024}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Andrawi&Heidi
DefaultDirName={autopf}\ClinicEx
DefaultGroupName=ClinicEx
OutputDir=Output
OutputBaseFilename=ClinicEx_Setup_{#MyAppVersion}
SetupIconFile=..\ClinicEx_2024\Imagenes\Logo1.ico
UninstallDisplayIcon={app}\{#MyAppExe}
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
DisableProgramGroupPage=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear icono en el escritorio"
Name: "crearbase"; Description: "Crear las tablas vacías (SOLO instalación nueva sin respaldo; si vas a restaurar un respaldo, déjalo sin marcar)"; Flags: unchecked

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
Source: "build\mysql\*"; DestDir: "{app}\mysql"; Flags: recursesubdirs createallsubdirs ignoreversion
Source: "..\Database\ClinicEx_base.sql"; DestDir: "{app}\Database"; Flags: ignoreversion
Source: "Restaurar_Respaldo.bat"; DestDir: "{app}"; Flags: ignoreversion
Source: "build\vc_redist.x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall

[Icons]
Name: "{autoprograms}\ClinicEx"; Filename: "{app}\{#MyAppExe}"
Name: "{autodesktop}\ClinicEx"; Filename: "{app}\{#MyAppExe}"; Tasks: desktopicon
Name: "{autoprograms}\ClinicEx - Restaurar respaldo"; Filename: "{app}\Restaurar_Respaldo.bat"

[Dirs]
Name: "{commonappdata}\ClinicEx"
Name: "{commonappdata}\ClinicEx\mysql-data"

[UninstallRun]
; Se detiene y se quita el servicio. Los DATOS (mysql-data) NO se borran a propósito.
Filename: "{sys}\net.exe"; Parameters: "stop {#SvcName}"; Flags: runhidden; RunOnceId: "StopSvc"
Filename: "{app}\mysql\bin\mysqld.exe"; Parameters: "--remove {#SvcName}"; Flags: runhidden; RunOnceId: "RemoveSvc"

[Code]
var
  CredPage: TInputQueryWizardPage;

function DataDir(): String;
begin
  Result := ExpandConstant('{commonappdata}\ClinicEx\mysql-data');
end;

function IsFirstInstall(): Boolean;
begin
  // Si ya existe la base de sistema, es una actualización: no se reinicializa nada.
  Result := not DirExists(DataDir() + '\mysql');
end;

function PortInUse(): Boolean;
var
  RC: Integer;
begin
  Result := Exec(ExpandConstant('{cmd}'),
    '/C netstat -an | find ":{#DbPort} " | find "LISTENING"', '',
    SW_HIDE, ewWaitUntilTerminated, RC) and (RC = 0);
end;

function ServiceExists(): Boolean;
var
  RC: Integer;
begin
  Result := Exec(ExpandConstant('{sys}\sc.exe'), 'query {#SvcName}', '',
    SW_HIDE, ewWaitUntilTerminated, RC) and (RC = 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  // Si el servicio propio ya existe es una actualización y el puerto lo usa nuestro MySQL.
  if (not ServiceExists()) and PortInUse() then
  begin
    MsgBox('El puerto {#DbPort} ya está en uso por otro programa (otro MySQL u otro servicio).' + #13#10 +
           'Cierra o desinstala ese programa antes de instalar ClinicEx.', mbError, MB_OK);
    Result := False;
  end;
end;

procedure InitializeWizard();
begin
  CredPage := CreateInputQueryPage(wpSelectTasks,
    'Base de datos',
    'Credenciales de MySQL',
    'Define el usuario que usará el programa y las contraseñas. Mínimo 8 caracteres; no uses los símbolos '' " \');
  CredPage.Add('Usuario de la aplicación:', False);
  CredPage.Add('Contraseña de ese usuario:', True);
  CredPage.Add('Contraseña del administrador (root):', True);
  CredPage.Add('Repite la contraseña de root:', True);
  CredPage.Values[0] := 'clinicex_app';
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = CredPage.ID) and (not IsFirstInstall());
end;

function BadChars(const S: String): Boolean;
begin
  Result := (Pos('''', S) > 0) or (Pos('"', S) > 0) or (Pos('\', S) > 0);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = CredPage.ID then
  begin
    if (Trim(CredPage.Values[0]) = '') or BadChars(CredPage.Values[0]) or (Pos(' ', CredPage.Values[0]) > 0) then
    begin
      MsgBox('Escribe un nombre de usuario sin espacios ni comillas.', mbError, MB_OK);
      Result := False;
    end
    else if (Length(CredPage.Values[1]) < 8) or (Length(CredPage.Values[2]) < 8) then
    begin
      MsgBox('Las contraseñas deben tener al menos 8 caracteres.', mbError, MB_OK);
      Result := False;
    end
    else if BadChars(CredPage.Values[1]) or BadChars(CredPage.Values[2]) then
    begin
      MsgBox('Las contraseñas no pueden contener '' " ni \.', mbError, MB_OK);
      Result := False;
    end
    else if CredPage.Values[2] <> CredPage.Values[3] then
    begin
      MsgBox('Las contraseñas de root no coinciden.', mbError, MB_OK);
      Result := False;
    end;
  end;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  RC: Integer;
begin
  Result := '';
  // En una actualización, se detiene el servicio para poder reemplazar archivos.
  if ServiceExists() then
    Exec(ExpandConstant('{sys}\net.exe'), 'stop {#SvcName}', '', SW_HIDE, ewWaitUntilTerminated, RC);
end;

procedure Fail(const Msg: String);
begin
  MsgBox(Msg + #13#10 + 'Revisa el registro: ' + ExpandConstant('{log}'), mbError, MB_OK);
  RaiseException(Msg);
end;

function Run(const Exe, Params, Dir: String): Integer;
var
  RC: Integer;
begin
  if not Exec(Exe, Params, Dir, SW_HIDE, ewWaitUntilTerminated, RC) then
    RC := -1;
  Log(Format('Run: %s %s -> %d', [Exe, Params, RC]));
  Result := RC;
end;

procedure EscribirMyIni();
var
  Ini, Base, Data: String;
begin
  Base := ExpandConstant('{app}\mysql');
  Data := DataDir();
  StringChangeEx(Base, '\', '/', True);
  StringChangeEx(Data, '\', '/', True);
  Ini :=
    '[mysqld]' + #13#10 +
    'basedir=' + Base + #13#10 +
    'datadir=' + Data + #13#10 +
    'port={#DbPort}' + #13#10 +
    'bind-address=127.0.0.1' + #13#10 +
    'mysqlx=OFF' + #13#10 +
    'character-set-server=utf8mb4' + #13#10 +
    'max_allowed_packet=256M' + #13#10 +
    '[client]' + #13#10 +
    'port={#DbPort}' + #13#10;
  SaveStringToFile(ExpandConstant('{app}\mysql\my.ini'), Ini, False);
end;

procedure ConfigurarMySQL();
var
  Mysqld, MyIni, Cli, Sql, SqlFile, Json: String;
  AppUser, AppPass, RootPass: String;
  I: Integer;
begin
  Mysqld := ExpandConstant('{app}\mysql\bin\mysqld.exe');
  MyIni := ExpandConstant('{app}\mysql\my.ini');
  Cli := ExpandConstant('{app}\mysql\bin\mysql.exe');

  WizardForm.StatusLabel.Caption := 'Instalando componentes de Visual C++...';
  Run(ExpandConstant('{tmp}\vc_redist.x64.exe'), '/install /quiet /norestart', ExpandConstant('{tmp}'));

  if IsFirstInstall() then
  begin
    AppUser := Trim(CredPage.Values[0]);
    AppPass := CredPage.Values[1];
    RootPass := CredPage.Values[2];

    EscribirMyIni();

    WizardForm.StatusLabel.Caption := 'Inicializando MySQL (puede tardar un minuto)...';
    if Run(Mysqld, '--defaults-file="' + MyIni + '" --initialize-insecure --console', ExpandConstant('{app}\mysql\bin')) <> 0 then
      Fail('No se pudo inicializar MySQL.');

    WizardForm.StatusLabel.Caption := 'Instalando el servicio de MySQL...';
    if Run(Mysqld, '--install {#SvcName} --defaults-file="' + MyIni + '"', ExpandConstant('{app}\mysql\bin')) <> 0 then
      Fail('No se pudo instalar el servicio de MySQL.');
    if Run(ExpandConstant('{sys}\net.exe'), 'start {#SvcName}', '') <> 0 then
      Fail('No se pudo iniciar el servicio de MySQL.');

    // Espera a que MySQL acepte conexiones
    for I := 1 to 20 do
    begin
      if Run(Cli, '--protocol=TCP -h 127.0.0.1 -P {#DbPort} -u root --skip-password -e "SELECT 1"', '') = 0 then
        Break;
      Sleep(1500);
    end;

    WizardForm.StatusLabel.Caption := 'Creando usuario y base de datos...';
    Sql :=
      'ALTER USER ''root''@''localhost'' IDENTIFIED BY ''' + RootPass + ''';' + #13#10 +
      'CREATE DATABASE IF NOT EXISTS ClinicEx_2024 CHARACTER SET utf8mb4;' + #13#10 +
      'CREATE USER IF NOT EXISTS ''' + AppUser + '''@''localhost'' IDENTIFIED BY ''' + AppPass + ''';' + #13#10 +
      'GRANT ALL PRIVILEGES ON ClinicEx_2024.* TO ''' + AppUser + '''@''localhost'';' + #13#10 +
      'FLUSH PRIVILEGES;' + #13#10;
    SqlFile := ExpandConstant('{tmp}\init_clinicex.sql');
    SaveStringToFile(SqlFile, Sql, False);
    try
      if Run(ExpandConstant('{cmd}'),
        '/C ""' + Cli + '" --protocol=TCP -h 127.0.0.1 -P {#DbPort} -u root --skip-password < "' + SqlFile + '""', '') <> 0 then
        Fail('No se pudieron crear el usuario y la base de datos.');
    finally
      DeleteFile(SqlFile);  // contiene contraseñas
    end;

    Json := '{' + #13#10 +
      '  "Server": "localhost",' + #13#10 +
      '  "Port": {#DbPort},' + #13#10 +
      '  "User": "' + AppUser + '",' + #13#10 +
      '  "Password": "' + AppPass + '",' + #13#10 +
      '  "Database": "ClinicEx_2024"' + #13#10 + '}' + #13#10;
    SaveStringToFile(ExpandConstant('{commonappdata}\ClinicEx\conexion.json'), Json, False);

    if WizardIsTaskSelected('crearbase') then
    begin
      WizardForm.StatusLabel.Caption := 'Creando tablas vacías...';
      if Run(ExpandConstant('{cmd}'),
        '/C ""' + Cli + '" --protocol=TCP -h 127.0.0.1 -P {#DbPort} -u root -p"' + RootPass + '" < "' +
        ExpandConstant('{app}\Database\ClinicEx_base.sql') + '""', '') <> 0 then
        Fail('No se pudieron crear las tablas.');
    end;
  end
  else
  begin
    // Ya hay datos (actualización o reinstalación tras desinstalar). Si el servicio
    // ya no existe (la desinstalación lo quita), se vuelve a registrar sobre los
    // mismos datos; usuarios, contraseñas y pacientes no se tocan.
    if not ServiceExists() then
    begin
      WizardForm.StatusLabel.Caption := 'Registrando el servicio de MySQL...';
      EscribirMyIni();
      if Run(Mysqld, '--install {#SvcName} --defaults-file="' + MyIni + '"', ExpandConstant('{app}\mysql\bin')) <> 0 then
        Fail('No se pudo registrar el servicio de MySQL.');
    end;
    if Run(ExpandConstant('{sys}\net.exe'), 'start {#SvcName}', '') <> 0 then
      Log('Aviso: net start devolvió un código distinto de 0 (puede que ya estuviera en ejecución).');
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    ConfigurarMySQL();
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    MsgBox('Se conservaron tus datos de pacientes en:' + #13#10 + DataDir() + #13#10 +
           'y la configuración en ' + ExpandConstant('{commonappdata}\ClinicEx') + '.' + #13#10 +
           'Bórralos manualmente solo si estás seguro.', mbInformation, MB_OK);
end;
