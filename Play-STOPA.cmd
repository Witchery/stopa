@echo off
setlocal
set "STOPA_VERSION=v0.6.0"
set "STOPA_SHA256=725C8DBF597E969D13DC3DC16C33F799F228E048EF6776AEE46E780873DB659A"
set "STOPA_URL=https://github.com/Witchery/stopa/releases/download/%STOPA_VERSION%/STOPA-Windows.zip"
set "STOPA_ROOT=%LOCALAPPDATA%\STOPA"
set "STOPA_INSTALL=%STOPA_ROOT%\%STOPA_VERSION%"

if exist "%STOPA_INSTALL%\STOPA.exe" goto play

set "STOPA_STAGE=%STOPA_ROOT%\download-%RANDOM%-%RANDOM%"
mkdir "%STOPA_STAGE%" || goto failed
set "STOPA_ZIP=%STOPA_STAGE%\STOPA-Windows.zip"

echo Stahujem hru STOPA %STOPA_VERSION%...
curl.exe --fail --location --retry 2 --output "%STOPA_ZIP%" "%STOPA_URL%" || goto cleanup
powershell.exe -NoProfile -NonInteractive -Command ^
  "$stream = [System.IO.File]::OpenRead($env:STOPA_ZIP); $sha = [System.Security.Cryptography.SHA256]::Create(); try { $hash = [System.BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', ''); if ($hash -ne $env:STOPA_SHA256) { exit 1 } } finally { $sha.Dispose(); $stream.Dispose() }" || goto cleanup
tar.exe -xf "%STOPA_ZIP%" -C "%STOPA_STAGE%" || goto cleanup
del "%STOPA_ZIP%"
if not exist "%STOPA_STAGE%\STOPA.exe" goto cleanup
if not exist "%STOPA_STAGE%\STOPA_Data\globalgamemanagers" goto cleanup
powershell.exe -NoProfile -NonInteractive -Command "try { [System.IO.Directory]::Move($env:STOPA_STAGE, $env:STOPA_INSTALL) } catch { exit 1 }" || goto cleanup

:play
start "" /D "%STOPA_INSTALL%" "%STOPA_INSTALL%\STOPA.exe"
exit /b %ERRORLEVEL%

:cleanup
rmdir /S /Q "%STOPA_STAGE%"
if exist "%STOPA_INSTALL%\STOPA.exe" goto play

:failed
echo Hru sa nepodarilo nainstalovat. Skus to znova alebo stiahni ZIP priamo:
echo %STOPA_URL%
pause
exit /b 1
