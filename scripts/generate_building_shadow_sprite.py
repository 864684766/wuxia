#!/usr/bin/env python3
"""贴地阴影：顶行浓、向下渐隐、略偏右下。"""

from __future__ import annotations

from pathlib import Path

WIDTH = 64
HEIGHT = 28
CENTER_X_RATIO = 0.46
CENTER_Y_RATIO = 0.12
RADIUS_X_RATIO = 0.52
RADIUS_Y_RATIO = 0.95
FALLOFF_POWER = 1.65
OUTPUT = (
    Path(__file__).resolve().parents[1]
    / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/buildingShadow.png"
)


def alpha_at(x: int, y: int) -> int:
    """单像素 Alpha。"""
    cx = WIDTH * CENTER_X_RATIO
    cy = HEIGHT * CENTER_Y_RATIO
    rx = WIDTH * RADIUS_X_RATIO
    ry = HEIGHT * RADIUS_Y_RATIO
    nx = (x + 0.5 - cx) / rx
    ny = (y + 0.5 - cy) / ry
    dist_sq = nx * nx + ny * ny
    if dist_sq >= 1.0:
        return 0
    t = 1.0 - dist_sq
    return int((t ** FALLOFF_POWER) * 255)


def main() -> None:
    """写入 PNG。"""
    try:
        from PIL import Image
    except ImportError:
        raise SystemExit("需要 Pillow: pip install pillow")

    img = Image.new("RGBA", (WIDTH, HEIGHT), (0, 0, 0, 0))
    px = img.load()
    for y in range(HEIGHT):
        for x in range(WIDTH):
            a = alpha_at(x, y)
            if a > 0:
                px[x, y] = (0, 0, 0, a)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    img.save(OUTPUT)
    print(f"Wrote {OUTPUT}")


if __name__ == "__main__":
    main()
