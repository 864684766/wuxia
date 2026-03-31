@echo off
setlocal
cd /d "%~dp0"
dotnet publish src\WyjhlPixel.Game\WyjhlPixel.Game.csproj -c Release -r win-x64 --self-contained false -o publish
if errorlevel 1 exit /b 1
echo.
echo 输出目录: %~dp0publish\WyjhlPixel.Game.exe
endlocal
