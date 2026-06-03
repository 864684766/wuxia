@echo off
setlocal
cd /d "%~dp0"
dotnet run --project src\WyjhlPixel.Game\WyjhlPixel.Game.csproj -c Release --no-launch-profile
if errorlevel 1 exit /b 1
endlocal
