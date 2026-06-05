#!/usr/bin/env python3
"""农妇横排精灵表：缩放至农夫尺度 + 脚底椭圆阴影 + 输出裁剪配置。

1. 将三帧横排 PNG（230×153 白底）放在 assets/woman-farmer-source.png
2. python scripts/unify_woman_farmer_face.py  # 统一三帧脸部 + 生成游戏用 PNG
或仅缩放阴影：python scripts/prepare_woman_farmer_sprite.py
"""

from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "scripts"))
from rescale_npc_sprites_to_farmer import process_woman_farmer  # noqa: E402


def main() -> None:
    process_woman_farmer()


if __name__ == "__main__":
    main()
