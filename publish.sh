#!/usr/bin/env bash
# 发布 macOS 可执行包（Apple Silicon 默认 osx-arm64；Intel Mac 见下方注释）
set -euo pipefail
cd "$(dirname "$0")"

RID="${1:-osx-arm64}"
OUT="publish/${RID}"

dotnet publish src/WyjhlPixel.Game/WyjhlPixel.Game.csproj \
  -c Release \
  -r "${RID}" \
  --self-contained false \
  -o "${OUT}"

echo ""
echo "输出目录: $(pwd)/${OUT}/WyjhlPixel.Game"
echo "运行: chmod +x ${OUT}/WyjhlPixel.Game && ./${OUT}/WyjhlPixel.Game"
echo "说明: framework-dependent，目标 Mac 需安装 .NET 8 运行时"
