#!/usr/bin/env python3
"""将农夫精灵表脚下橘黄高光改为自然灰阴影。"""

from __future__ import annotations

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
FARMER = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/farmer.png"

# 三帧大致 X 范围（与精灵表布局一致）
FRAME_X_RANGES = ((51, 84), (93, 128), (141, 175))
FOOT_SHADOW_MIN_Y = 93

# 自然脚底阴影（RGBA）
SHADOW_CORE = (42, 46, 56)
SHADOW_EDGE = (62, 66, 76)


def is_orange_foot_shadow(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    if r > 248 and g > 248 and b > 248:
        return False
    if max(r, g, b) < 100:
        return False
    return r > 200 and g > 140 and b < 135 and (r - b) > 70 and (g - b) > 40


def in_foot_band(x: int, y: int) -> bool:
    if y < FOOT_SHADOW_MIN_Y:
        return False
    return any(x0 <= x < x1 for x0, x1 in FRAME_X_RANGES)


def shadow_color(r: int, g: int, b: int, a: int) -> tuple[int, int, int, int]:
    lum = (r + g + b) / (3 * 255)
    t = max(0.0, min(1.0, lum))
    nr = int(SHADOW_CORE[0] + (SHADOW_EDGE[0] - SHADOW_CORE[0]) * t)
    ng = int(SHADOW_CORE[1] + (SHADOW_EDGE[1] - SHADOW_CORE[1]) * t)
    nb = int(SHADOW_CORE[2] + (SHADOW_EDGE[2] - SHADOW_CORE[2]) * t)
    na = min(220, max(140, int(a * 0.9)))
    return nr, ng, nb, na


def main() -> None:
    im = Image.open(FARMER).convert("RGBA")
    px = im.load()
    w, h = im.size
    changed = 0
    for y in range(h):
        for x in range(w):
            if not in_foot_band(x, y):
                continue
            r, g, b, a = px[x, y]
            if not is_orange_foot_shadow(r, g, b, a):
                continue
            px[x, y] = shadow_color(r, g, b, a)
            changed += 1
    im.save(FARMER)
    print(f"Wrote {FARMER} ({w}x{h}), recolored {changed} shadow pixels")


if __name__ == "__main__":
    main()
