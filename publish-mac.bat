@echo off
setlocal
cd /d "%~dp0"

set "RID=osx-arm64"
if not "%~1"=="" set "RID=%~1"

if /I "%RID%"=="osx-arm64" goto do_publish
if /I "%RID%"=="osx-x64" goto do_publish
echo.
echo 错误: 不支持的 RID "%RID%", 请使用 osx-arm64 或 osx-x64
echo 示例: publish-mac.bat osx-x64
exit /b 1

:do_publish
set "OUT=publish\%RID%"

dotnet publish src\WyjhlPixel.Game\WyjhlPixel.Game.csproj -c Release -r %RID% --self-contained false -o %OUT%
if errorlevel 1 exit /b 1

echo.
echo 输出目录: %~dp0%OUT%\WyjhlPixel.Game
echo Mac 上运行: chmod +x WyjhlPixel.Game ^&^& ./WyjhlPixel.Game
echo 说明: framework-dependent, 目标 Mac 需安装 .NET 8 运行时
endlocal
