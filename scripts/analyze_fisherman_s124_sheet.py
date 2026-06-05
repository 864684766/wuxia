#!/usr/bin/env python3
"""从 Content 中用户调整后的钓翁精灵表解析帧矩形与脚底锚点。"""

from __future__ import annotations

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SHEET = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/fisherman-s124.png"
FOOT_ROW_MIN_FG_PIXELS = 80
WHITE_MIN = 248


def is_foreground(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    return not (r > WHITE_MIN and g > WHITE_MIN and b > WHITE_MIN)


def detect_frame_columns(img: Image.Image) -> list[tuple[int, int]]:
    """按列投影检测四帧区域（帧间白条间隙）。"""
    w, h = img.size
    px = img.load()
    proj = []
    for x in range(w):
        cnt = sum(
            1
            for y in range(h)
            if is_foreground(*px[x, y])
        )
        proj.append(cnt)
    gaps: list[tuple[int, int]] = []
    in_gap = False
    start = 0
    for x, cnt in enumerate(proj):
        gap = cnt < 5
        if gap and not in_gap:
            start = x
            in_gap = True
        elif not gap and in_gap:
            if x - start >= 10:
                gaps.append((start, x - 1))
            in_gap = False
    if in_gap and w - start >= 10:
        gaps.append((start, w - 1))
    bounds: list[tuple[int, int]] = []
    last = 0
    for g0, g1 in gaps:
        if g1 - g0 >= 10 and last < g0:
            bounds.append((last, g0))
        last = g1 + 1
    if last < w:
        bounds.append((last, w))
    if len(bounds) != 4:
        raise SystemExit(f"期望 4 帧，检测到 {len(bounds)} 段: {bounds}")
    return bounds


def analyze_frame(img: Image.Image, x0: int, x1: int) -> dict:
    px = img.load()
    h = img.height
    xs, ys = [], []
    for y in range(h):
        for x in range(x0, x1):
            if is_foreground(*px[x, y]):
                xs.append(x)
                ys.append(y)
    if not xs:
        raise SystemExit(f"区域 [{x0},{x1}) 无人物像素")
    rx, ry = min(xs), min(ys)
    rx2, ry2 = max(xs) + 1, max(ys) + 1

    def row_cnt(y: int) -> int:
        return sum(1 for x in range(rx, rx2) if is_foreground(*px[x, y]))

    foot_y = ry2 - 1
    for y in range(ry2 - 1, ry - 1, -1):
        if row_cnt(y) >= FOOT_ROW_MIN_FG_PIXELS:
            foot_y = y
            break
    foot_xs = [x for x in range(rx, rx2) if is_foreground(*px[x, foot_y])]
    foot_cx = (min(foot_xs) + max(foot_xs)) // 2 if foot_xs else (rx + rx2) // 2
    return {
        "rect": (rx, ry, rx2 - rx, ry2 - ry),
        "origin": (foot_cx - rx, foot_y - ry),
        "height": ry2 - ry,
    }


def main() -> None:
    if not SHEET.is_file():
        raise SystemExit(f"缺少精灵表: {SHEET}")
    img = Image.open(SHEET).convert("RGBA")
    slots = detect_frame_columns(img)
    frames = [analyze_frame(img, x0, x1) for x0, x1 in slots]
    max_h = max(f["height"] for f in frames)
    print(f"Sheet: {SHEET} ({img.size[0]}x{img.size[1]})")
    print(f"UniformScaleSourceHeightPixels = {max_h}")
    print("// C# TextureRects + DrawOrigins")
    for i, f in enumerate(frames):
        r = f["rect"]
        ox, oy = f["origin"]
        print(f"  frame{i} rect={r} origin=({ox},{oy})")


if __name__ == "__main__":
    main()
