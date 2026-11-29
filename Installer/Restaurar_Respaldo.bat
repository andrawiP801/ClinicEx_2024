@echo off
chcp 65001 >nul
setlocal
REM Restaura un respaldo (.sql) en la base ClinicEx_2024.
REM Uso: arrastra el archivo .sql sobre este .bat, o ejecuta:  Restaurar_Respaldo.bat "C:\ruta\respaldo.sql"
if "%~1"=="" (
  echo Arrastra el archivo de respaldo .sql sobre este archivo, o indica la ruta como parametro.
  pause
  exit /b 1
)
if not exist "%~1" (
  echo No se encontro el archivo: %~1
  pause
  exit /b 1
)
set /p RPASS=Contrasena de root de MySQL: 
echo Restaurando... (puede tardar si hay imagenes)
"%~dp0mysql\bin\mysql.exe" --protocol=TCP -h 127.0.0.1 -P 3308 -u root -p"%RPASS%" --default-character-set=utf8mb4 ClinicEx_2024 < "%~1"
if errorlevel 1 (
  echo.
  echo Ocurrio un error al restaurar el respaldo.
  pause
  exit /b 1
)
echo.
echo Respaldo restaurado correctamente.
pause
