#!/usr/bin/env python3
"""整理钓翁精灵表：四帧等距横排、透明间隙、脚底基线对齐、裁掉帧底稀疏留白。"""

from __future__ import annotations

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SOURCE_CANDIDATES = (
    ROOT / "assets/fisherman-s124-raw.png",
    ROOT / "assets/fisherman-s124-sheet.png",
)
OUTPUT = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/fisherman-s124.png"

FRAME_COUNT = 4
GAP_PX = 64
TRANSPARENT = (0, 0, 0, 0)
# 脚底行：自底向上首个“实质”不透明行（排除钓线/阴影等稀疏底边）
FOOT_ROW_MIN_FG_PIXELS = 80


def resolve_source() -> Path:
    for path in SOURCE_CANDIDATES:
        if path.is_file():
            return path
    raise SystemExit(f"缺少源图，请放置其一: {', '.join(str(p) for p in SOURCE_CANDIDATES)}")


def is_opaque_pixel(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    return not (r > 245 and g > 245 and b > 245)


def row_fg_count(crop: Image.Image, y: int) -> int:
    px = crop.load()
    w = crop.width
    return sum(1 for x in range(w) if is_opaque_pixel(*px[x, y]))


def find_foot_row(crop: Image.Image) -> int:
    """自底向上找脚底行，避免把钓线/阴影稀疏像素当作脚底。"""
    for y in range(crop.height - 1, -1, -1):
        if row_fg_count(crop, y) >= FOOT_ROW_MIN_FG_PIXELS:
            return y
    return crop.height - 1


def trim_crop_to_foot(crop: Image.Image, foot_row: int) -> Image.Image:
    if foot_row >= crop.height - 1:
        return crop
    return crop.crop((0, 0, crop.width, foot_row + 1))


def extract_slot_frames(img: Image.Image) -> list[dict]:
    w, h = img.size
    slot_w = w // FRAME_COUNT
    frames: list[dict] = []
    for i in range(FRAME_COUNT):
        x0 = i * slot_w
        x1 = w if i == FRAME_COUNT - 1 else (i + 1) * slot_w
        xs, ys = [], []
        px = img.load()
        for y in range(h):
            for x in range(x0, x1):
                if is_opaque_pixel(*px[x, y]):
                    xs.append(x)
                    ys.append(y)
        if not xs:
            raise SystemExit(f"槽位 {i} 无像素")
        rx, ry = min(xs), min(ys)
        crop = img.crop((rx, ry, max(xs) + 1, max(ys) + 1))
        foot_row = find_foot_row(crop)
        crop = trim_crop_to_foot(crop, foot_row)
        foot_local_y = crop.height - 1
        foot_pixels = [
            xx
            for xx in range(crop.width)
            if is_opaque_pixel(*crop.getpixel((xx, foot_local_y)))
        ]
        foot_local_x = (
            (min(foot_pixels) + max(foot_pixels)) // 2
            if foot_pixels
            else crop.width // 2
        )
        frames.append(
            {
                "crop": crop,
                "foot_local_y": foot_local_y,
                "foot_local_x": foot_local_x,
            }
        )
    return frames


def pack_sheet(frames: list[dict]) -> tuple[Image.Image, list[tuple], list[tuple]]:
    """脚底对齐同一基线，并按不透明区水平居中减少帧间漂移。"""
    max_h = max(f["crop"].height for f in frames)
    baseline = max(f["foot_local_y"] for f in frames)
    max_w = max(f["crop"].width for f in frames)
    total_w = max_w * FRAME_COUNT + GAP_PX * (FRAME_COUNT - 1)
    sheet = Image.new("RGBA", (total_w, max_h), TRANSPARENT)
    rects: list[tuple[int, int, int, int]] = []
    feet: list[tuple[int, int]] = []
    x_slot = 0
    for f in frames:
        crop = f["crop"]
        y = baseline - f["foot_local_y"]
        pad_x = (max_w - crop.width) // 2
        sheet.paste(crop, (x_slot + pad_x, y), crop)
        foot_x = x_slot + pad_x + f["foot_local_x"]
        foot_y = y + f["foot_local_y"]
        rects.append((x_slot + pad_x, y, crop.width, crop.height))
        feet.append((foot_x, foot_y))
        x_slot += max_w + GAP_PX
    return sheet, rects, feet


def main() -> None:
    source = resolve_source()
    raw = Image.open(source).convert("RGBA")
    frames = extract_slot_frames(raw)
    sheet, rects, feet = pack_sheet(frames)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(OUTPUT)
    print(f"Source: {source}")
    print(f"Wrote {OUTPUT} ({sheet.size[0]}x{sheet.size[1]})")
    print("// C# TextureRects + DrawOrigins")
    for i, r in enumerate(rects):
        fx, fy = feet[i]
        ox, oy = fx - r[0], fy - r[1]
        print(f"  frame{i} rect={r} origin=({ox},{oy})")


if __name__ == "__main__":
    main()
