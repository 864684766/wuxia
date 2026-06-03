#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet run --project src/WyjhlPixel.Game/WyjhlPixel.Game.csproj -c Release --no-launch-profile
