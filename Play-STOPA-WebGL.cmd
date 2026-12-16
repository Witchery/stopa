@echo off
setlocal
cd /d "%~dp0"
python "Unity\Tools\Serve-STOPA-WebGL.py" --port 0
if errorlevel 1 pause
