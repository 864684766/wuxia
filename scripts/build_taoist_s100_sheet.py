#!/usr/bin/env python3
"""整理道士 S100 精灵表：透明底、缩至 NPC 尺寸、四帧等宽等高横排脚底对齐。"""

from __future__ import annotations

from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SOURCE_CANDIDATES = (
    ROOT / "assets/taoist-s100-raw.png",
    ROOT / "assets/taoist-s100-sheet.png",
)
OUTPUT = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/taoist-s100.png"

FRAME_COUNT = 4
GAP_PX = 8
TARGET_MAX_FRAME_HEIGHT = 48
TRANSPARENT = (0, 0, 0, 0)
FOOT_ROW_MIN_FG_PIXELS = 8
HOLE_FILL_PASSES = 12
HOLE_FILL_MIN_NEIGHBORS = 3


def resolve_source() -> Path:
    for path in SOURCE_CANDIDATES:
        if path.is_file():
            return path
    raise SystemExit(f"缺少源图，请放置其一: {', '.join(str(p) for p in SOURCE_CANDIDATES)}")


def is_character_pixel(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    return not (r > 245 and g > 245 and b > 245)


def row_fg_count(crop: Image.Image, y: int) -> int:
    px = crop.load()
    w = crop.width
    return sum(1 for x in range(w) if is_character_pixel(*px[x, y]))


def find_foot_row(crop: Image.Image) -> int:
    for y in range(crop.height - 1, -1, -1):
        if row_fg_count(crop, y) >= FOOT_ROW_MIN_FG_PIXELS:
            return y
    return crop.height - 1


def trim_crop_to_foot(crop: Image.Image, foot_row: int) -> Image.Image:
    if foot_row >= crop.height - 1:
        return crop
    return crop.crop((0, 0, crop.width, foot_row + 1))


def coalesce_beard_speckles(crop: Image.Image) -> Image.Image:
    """将每行白发跨度内的暖色杂点并入纯白，修复胡须中心像透底的斑驳。"""
    img = crop.copy()
    px = img.load()
    w, h = img.size
    head_limit = max(1, h * 2 // 3)
    for y in range(head_limit):
        white_cols = [
            x
            for x in range(w)
            if px[x, y][3] >= 200 and min(px[x, y][:3]) >= 230
        ]
        if len(white_cols) < 2:
            continue
        left, right = min(white_cols), max(white_cols)
        for x in range(left, right + 1):
            r, g, b, a = px[x, y]
            if a < 128:
                continue
            if g > r + 18 and g > b + 12:
                continue
            if max(r, g, b) < 80:
                continue
            if r >= 220 and g >= 100 and min(r, g, b) < 248:
                px[x, y] = (255, 255, 255, 255)
    return img


def fill_interior_holes(crop: Image.Image) -> Image.Image:
    """填补角色内部的透明小孔（与运行时 ForegroundHoleFiller 一致）。"""
    img = crop.copy()
    px = img.load()
    w, h = img.size
    for _ in range(HOLE_FILL_PASSES):
        copy = img.copy()
        cpx = copy.load()
        changed = False
        for y in range(1, h - 1):
            for x in range(1, w - 1):
                if px[x, y][3] != 0:
                    continue
                neighbors = [
                    cpx[x + 1, y],
                    cpx[x - 1, y],
                    cpx[x, y + 1],
                    cpx[x, y - 1],
                ]
                opaque = [n for n in neighbors if n[3] > 0]
                if len(opaque) < HOLE_FILL_MIN_NEIGHBORS:
                    continue
                r = sum(n[0] for n in opaque) // len(opaque)
                g = sum(n[1] for n in opaque) // len(opaque)
                b = sum(n[2] for n in opaque) // len(opaque)
                px[x, y] = (r, g, b, 255)
                changed = True
        if not changed:
            break
    return img


def find_frame_x_groups(img: Image.Image) -> list[tuple[int, int]]:
    w, h = img.size
    px = img.load()
    col = [any(is_character_pixel(*px[x, y]) for y in range(h)) for x in range(w)]
    groups: list[tuple[int, int]] = []
    in_group = False
    start = 0
    for x, has_fg in enumerate(col):
        if has_fg and not in_group:
            start = x
            in_group = True
        elif not has_fg and in_group:
            groups.append((start, x))
            in_group = False
    if in_group:
        groups.append((start, w))
    merged: list[tuple[int, int]] = []
    for g in groups:
        if merged and g[0] - merged[-1][1] < 30:
            merged[-1] = (merged[-1][0], g[1])
        else:
            merged.append(g)
    if len(merged) < FRAME_COUNT:
        raise SystemExit(f"仅检测到 {len(merged)} 帧，需要 {FRAME_COUNT} 帧")
    merged.sort(key=lambda g: g[0])
    return merged[:FRAME_COUNT]


def extract_slot_frames(img: Image.Image) -> list[dict]:
    x_groups = find_frame_x_groups(img)
    frames: list[dict] = []
    px = img.load()
    for i, (x0, x1) in enumerate(x_groups):
        xs, ys = [], []
        for y in range(img.height):
            for x in range(x0, x1):
                if is_character_pixel(*px[x, y]):
                    xs.append(x)
                    ys.append(y)
        if not xs:
            raise SystemExit(f"帧 {i} 无像素")
        rx, ry = min(xs), min(ys)
        crop = img.crop((rx, ry, max(xs) + 1, max(ys) + 1))
        foot_row = find_foot_row(crop)
        crop = trim_crop_to_foot(crop, foot_row)
        crop = fill_interior_holes(crop)
        crop = coalesce_beard_speckles(crop)
        foot_local_y = crop.height - 1
        foot_pixels = [
            xx
            for xx in range(crop.width)
            if is_character_pixel(*crop.getpixel((xx, foot_local_y)))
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


def scale_frames_to_target(frames: list[dict]) -> None:
    max_h = max(f["crop"].height for f in frames)
    if max_h <= TARGET_MAX_FRAME_HEIGHT:
        return
    scale = TARGET_MAX_FRAME_HEIGHT / max_h
    for f in frames:
        crop = f["crop"]
        nw = max(1, int(round(crop.width * scale)))
        nh = max(1, int(round(crop.height * scale)))
        f["crop"] = crop.resize((nw, nh), Image.Resampling.NEAREST)
        f["foot_local_x"] = max(0, min(nw - 1, int(round(f["foot_local_x"] * scale))))
        f["foot_local_y"] = nh - 1


def place_in_uniform_cell(crop: Image.Image, foot_x: int, foot_y: int, cell_w: int, cell_h: int) -> tuple[Image.Image, int, int]:
    """将裁剪图放入等宽等高单元格，脚底贴底、水平居中。"""
    cell = Image.new("RGBA", (cell_w, cell_h), TRANSPARENT)
    pad_x = (cell_w - crop.width) // 2
    paste_y = cell_h - crop.height
    cell.paste(crop, (pad_x, paste_y), crop)
    foot_cell_x = pad_x + foot_x
    foot_cell_y = cell_h - 1
    return cell, foot_cell_x, foot_cell_y


def pack_sheet(frames: list[dict]) -> tuple[Image.Image, list[tuple], list[tuple], int, int]:
    cell_w = max(f["crop"].width for f in frames)
    cell_h = max(f["crop"].height for f in frames)
    total_w = cell_w * FRAME_COUNT + GAP_PX * (FRAME_COUNT - 1)
    sheet = Image.new("RGBA", (total_w, cell_h), TRANSPARENT)
    rects: list[tuple[int, int, int, int]] = []
    feet: list[tuple[int, int]] = []
    x_slot = 0
    for f in frames:
        cell, foot_x, foot_y = place_in_uniform_cell(
            f["crop"],
            f["foot_local_x"],
            f["foot_local_y"],
            cell_w,
            cell_h,
        )
        sheet.paste(cell, (x_slot, 0), cell)
        rects.append((x_slot, 0, cell_w, cell_h))
        feet.append((x_slot + foot_x, foot_y))
        x_slot += cell_w + GAP_PX
    return sheet, rects, feet, cell_w, cell_h


def main() -> None:
    source = resolve_source()
    raw = Image.open(source).convert("RGBA")
    frames = extract_slot_frames(raw)
    scale_frames_to_target(frames)
    for f in frames:
        f["crop"] = fill_interior_holes(f["crop"])
        f["crop"] = coalesce_beard_speckles(f["crop"])
    sheet, rects, feet, cell_w, cell_h = pack_sheet(frames)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(OUTPUT)
    print(f"Source: {source}")
    print(f"Wrote {OUTPUT} ({sheet.size[0]}x{sheet.size[1]})")
    print(f"Uniform cell: {cell_w}x{cell_h}")
    print("// C# TextureRects + DrawOrigins")
    for i, r in enumerate(rects):
        fx, fy = feet[i]
        ox, oy = fx - r[0], fy - r[1]
        print(f"  frame{i} rect={r} origin=({ox},{oy})")


if __name__ == "__main__":
    main()
