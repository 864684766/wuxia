@echo off
setlocal
cd /d "%~dp0"
dotnet build src\WyjhlPixel.Game\WyjhlPixel.Game.csproj -c Release
if errorlevel 1 exit /b 1
echo.
echo 输出: src\WyjhlPixel.Game\bin\Release\net8.0\WyjhlPixel.Game.exe
endlocal
