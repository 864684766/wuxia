#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet build src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release
echo ""
echo "输出: src/WyjhlPixel.Game/bin/Release/net8.0/WyjhlPixel.Game"
