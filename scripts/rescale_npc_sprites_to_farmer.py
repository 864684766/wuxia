#!/usr/bin/env python3
"""将 NPC 精灵表缩放到与农夫/主角一致（身体 45px），加脚底阴影。

乞丐 qgrwz.png：支持原图 Alpha=0 透明缝（腿缝/杖缝），导出与游戏内均保留。
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
CONTENT = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage"
ASSETS = ROOT / "assets"

sys.path.insert(0, str(ROOT / "scripts"))
from npc_elliptical_foot_shadow import (  # noqa: E402
    SHADOW_MID,
    blit_onto_white,
    clear_misplaced_shadow_on_body,
    clear_shadow_band,
    blit_preserve_alpha,
    export_fisherman_style_rgba,
    export_rgba_preserve_author_transparency,
    find_foot_row,
    foot_center_x,
    foot_span,
    is_body_pixel,
    is_foreground,
    is_painted_shadow,
    paint_elliptical_shadow,
)

TARGET_BODY_PX = 45
SHEET_WIDTH = 230
TOP_PAD = 6
INTER_ROW_GAP = 14
SHADOW_EXTRA = 4
FOOT_MIN_FG = 8


def _trim_slot(px, x0: int, x1: int, y_min: int, y_max: int, foot_y: int) -> tuple[int, int, int, int]:
    xs, ys = [], []
    for y in range(y_min, y_max):
        for x in range(x0, x1):
            r, g, b, a = px[x, y]
            if a < 18:
                continue
            if (r, g, b) == (255, 255, 255) and a == 255:
                continue
            if y <= foot_y and is_body_pixel(r, g, b, a):
                xs.append(x)
                ys.append(y)
            elif y > foot_y and is_painted_shadow(r, g, b, a):
                xs.append(x)
                ys.append(y)
    if not xs:
        return x0, y_min, x1 - x0, y_max - y_min
    return min(xs), min(ys), max(xs) - min(xs) + 1, max(ys) - min(ys) + 1


def extract_cell_bbox(im: Image.Image, x0: int, y0: int, x1: int, y1: int) -> Image.Image:
    px = im.load()
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if is_foreground(*px[x, y]):
                xs.append(x - x0)
                ys.append(y - y0)
    if not xs:
        raise SystemExit(f"空单元 ({x0},{y0})-({x1},{y1})")
    return im.crop((x0 + min(xs), y0 + min(ys), x0 + max(xs) + 1, y0 + max(ys) + 1))


def extract_horizontal_frames_by_gaps(im: Image.Image, frame_count: int = 3) -> list[Image.Image]:
    px = im.load()
    w, h = im.size
    xs = sorted(x for y in range(h) for x in range(w) if is_foreground(*px[x, y]))
    min_gap = max(12, min(50, w // 20))
    groups: list[list[int]] = []
    cur = [xs[0]]
    for x in xs[1:]:
        if x - cur[-1] > min_gap:
            groups.append(cur)
            cur = [x]
        else:
            cur.append(x)
    groups.append(cur)
    if len(groups) != frame_count:
        raise SystemExit(f"横排帧数不符: 期望 {frame_count}, 得到 {len(groups)}")
    frames: list[Image.Image] = []
    for g in groups:
        x0, x1 = g[0], g[-1] + 1
        frames.append(extract_cell_bbox(im, x0, 0, x1, h))
    return frames


def row_has_body(px, x0: int, x1: int, y: int) -> bool:
    return any(is_body_pixel(*px[x, y]) for x in range(x0, x1))


def _apply_fisherman_shadow(
    cell: Image.Image,
    foot_y: int,
    foot_x: int,
    span: int,
    *,
    preserve_author_alpha: bool = False,
) -> Image.Image:
    w = cell.width
    out_h = foot_y + 1 + SHADOW_EXTRA
    out = Image.new("RGBA", (w, out_h), (0, 0, 0, 0))
    body = cell.crop((0, 0, w, foot_y + 1))
    out.paste(body, (0, 0), body)
    opx = out.load()
    clear_misplaced_shadow_on_body(opx, 0, w, foot_y)
    clear_shadow_band(opx, 0, w, foot_y, out_h)
    paint_elliptical_shadow(opx, w, out_h, foot_x, foot_y, span, extra_rows=SHADOW_EXTRA)
    if preserve_author_alpha:
        return export_rgba_preserve_author_transparency(out)
    return export_fisherman_style_rgba(out)


def prepare_scaled_frame(cell: Image.Image, target_body: int = TARGET_BODY_PX) -> dict:
    px = cell.load()
    w, h = cell.size
    foot_y = find_foot_row(px, 0, w, h, FOOT_MIN_FG)
    top_y = next((y for y in range(h) if row_has_body(px, 0, w, y)), 0)
    body_h = foot_y - top_y + 1
    if body_h <= 0:
        body_h = h
    scale = target_body / body_h
    body = cell.crop((0, top_y, w, foot_y + 1))
    new_w = max(1, int(round(body.width * scale)))
    new_h = max(1, int(round(body.height * scale)))
    scaled = body.resize((new_w, new_h), Image.NEAREST)
    spx = scaled.load()
    sw, sh = scaled.size
    foot_y2 = sh - 1
    foot_x2 = foot_center_x(spx, 0, sw, foot_y2)
    span2 = foot_span(spx, 0, sw, foot_y2)
    crop = _apply_fisherman_shadow(
        scaled, foot_y2, foot_x2, span2, preserve_author_alpha=True
    )
    return {
        "crop": crop,
        "foot_local_x": foot_x2,
        "foot_local_y": foot_y2,
    }


def _cell_body_height(cell: Image.Image) -> int:
    px = cell.load()
    w, h = cell.size
    foot_y = find_foot_row(px, 0, w, h, FOOT_MIN_FG)
    top_y = next((y for y in range(h) if row_has_body(px, 0, w, y)), 0)
    return max(1, foot_y - top_y + 1)


def prepare_shadow_refresh(cell: Image.Image) -> dict:
    px = cell.load()
    w, h = cell.size
    foot_y = find_foot_row(px, 0, w, h, FOOT_MIN_FG)
    foot_x = foot_center_x(px, 0, w, foot_y)
    span = foot_span(px, 0, w, foot_y)
    body = cell.crop((0, 0, w, foot_y + 1))
    crop = _apply_fisherman_shadow(
        body, foot_y, foot_x, span, preserve_author_alpha=True
    )
    return {
        "crop": crop,
        "foot_local_x": foot_x,
        "foot_local_y": foot_y,
    }


def pack_grid(
    frames: list[list[dict]],
    sheet_width: int = SHEET_WIDTH,
    *,
    preserve_author_alpha: bool = False,
) -> tuple[Image.Image, list[list[dict]]]:
    cols = max(len(r) for r in frames)
    col_ws = [sheet_width // cols] * (cols - 1) + [sheet_width - (sheet_width // cols) * (cols - 1)]
    max_h = max(f["crop"].height for row in frames for f in row)
    cell_h = max_h + TOP_PAD + INTER_ROW_GAP
    sheet_h = cell_h * len(frames) - INTER_ROW_GAP
    sheet_bg = (0, 0, 0, 0) if preserve_author_alpha else (255, 255, 255, 255)
    sheet = Image.new("RGBA", (sheet_width, sheet_h), sheet_bg)
    placed: list[list[dict]] = []
    for row_i, row in enumerate(frames):
        placed_row: list[dict] = []
        x_acc = 0
        for col_i, frame in enumerate(row):
            cw = col_ws[col_i]
            crop = frame["crop"]
            dest_x = x_acc + max(0, (cw - crop.width) // 2)
            dest_y = row_i * cell_h + TOP_PAD
            if preserve_author_alpha:
                blit_preserve_alpha(sheet, crop, dest_x, dest_y)
            else:
                blit_onto_white(sheet, crop, dest_x, dest_y)
            placed_row.append(
                {
                    "dest_x": dest_x,
                    "dest_y": dest_y,
                    "width": crop.width,
                    "height": crop.height,
                    "foot_x": dest_x + frame["foot_local_x"],
                    "foot_y": dest_y + frame["foot_local_y"],
                }
            )
            x_acc += cw
        placed.append(placed_row)

    px = sheet.load()
    meta: list[list[dict]] = []
    for row in placed:
        out_row: list[dict] = []
        for frame in row:
            foot_y = int(frame["foot_y"])
            y0 = frame["dest_y"]
            x0 = frame["dest_x"]
            x1 = x0 + frame["width"]
            y1 = y0 + frame["height"]
            tx, ty, tw, th = _trim_slot(px, x0, x1, y0, y1, foot_y)
            out_row.append(
                {
                    "trim": [tx, ty, tw, th],
                    "foot": [int(frame["foot_x"]), foot_y],
                    "origin": [int(frame["foot_x"] - tx), foot_y - ty],
                }
            )
        meta.append(out_row)
    return sheet, meta


def pack_horizontal(
    frames: list[dict],
    sheet_width: int = SHEET_WIDTH,
    *,
    preserve_author_alpha: bool = False,
) -> tuple[Image.Image, list[dict]]:
    n = len(frames)
    col_ws = [sheet_width // n] * (n - 1) + [sheet_width - (sheet_width // n) * (n - 1)]
    max_h = max(f["crop"].height for f in frames)
    sheet_h = max_h + TOP_PAD * 2
    sheet_bg = (0, 0, 0, 0) if preserve_author_alpha else (255, 255, 255, 255)
    sheet = Image.new("RGBA", (sheet_width, sheet_h), sheet_bg)
    placed: list[dict] = []
    x_acc = 0
    for i, frame in enumerate(frames):
        cw = col_ws[i]
        crop = frame["crop"]
        dest_x = x_acc + max(0, (cw - crop.width) // 2)
        dest_y = TOP_PAD
        if preserve_author_alpha:
            blit_preserve_alpha(sheet, crop, dest_x, dest_y)
        else:
            blit_onto_white(sheet, crop, dest_x, dest_y)
        placed.append(
            {
                "dest_x": dest_x,
                "dest_y": dest_y,
                "width": crop.width,
                "height": crop.height,
                "foot_x": dest_x + frame["foot_local_x"],
                "foot_y": dest_y + frame["foot_local_y"],
            }
        )
        x_acc += cw

    px = sheet.load()
    meta: list[dict] = []
    for frame in placed:
        foot_y = int(frame["foot_y"])
        y0 = frame["dest_y"]
        x0 = frame["dest_x"]
        x1 = x0 + frame["width"]
        y1 = y0 + frame["height"]
        tx, ty, tw, th = _trim_slot(px, x0, x1, y0, y1, foot_y)
        meta.append(
            {
                "trim": [tx, ty, tw, th],
                "foot": [int(frame["foot_x"]), foot_y],
                "origin": [int(frame["foot_x"] - tx), foot_y - ty],
            }
        )
    return sheet, meta


def resolve_qgrwz_source() -> tuple[Path, bool]:
    """返回 (路径, 是否大图需缩放)。优先 Content 下已编辑的 qgrwz.png。"""
    content_png = CONTENT / "qgrwz.png"
    if content_png.is_file():
        w, _ = Image.open(content_png).size
        return content_png, w > 400

    candidates: list[Path] = []
    if ASSETS.is_dir():
        candidates.extend(
            p
            for p in sorted(ASSETS.glob("*qgrwz*.png"))
            if p.is_file() and "orig_from_git" not in p.name
        )
    best: Path | None = None
    best_w = 0
    for path in candidates:
        w = Image.open(path).size[0]
        if w > best_w:
            best_w = w
            best = path
    if best is None:
        raise SystemExit(f"缺少 qgrwz 源图: 请放置 {content_png}")
    return best, best_w > 400


def process_qgrwz() -> dict:
    src_path, need_rescale = resolve_qgrwz_source()
    src = Image.open(src_path).convert("RGBA")
    sw, sh = src.size
    cols = rows = 3
    cw, ch = sw // cols, sh // rows
    def prepare(cell: Image.Image) -> dict:
        if need_rescale or abs(_cell_body_height(cell) - TARGET_BODY_PX) > 1:
            return prepare_scaled_frame(cell)
        return prepare_shadow_refresh(cell)
    frames: list[list[dict]] = []
    for row in range(rows):
        row_frames: list[dict] = []
        for col in range(cols):
            x0, y0 = col * cw, row * ch
            x1 = sw if col == cols - 1 else x0 + cw
            y1 = sh if row == rows - 1 else y0 + ch
            cell = extract_cell_bbox(src, x0, y0, x1, y1)
            row_frames.append(prepare(cell))
        frames.append(row_frames)
    sheet, meta = pack_grid(frames, preserve_author_alpha=True)
    out = CONTENT / "qgrwz.png"
    sheet.save(out)
    ref_h = max(m["trim"][3] for row in meta for m in row)
    body_h = max(m["foot"][1] - m["trim"][1] for row in meta for m in row)
    report = {
        "texture_width": sheet.width,
        "texture_height": sheet.height,
        "reference_trim_height": ref_h,
        "uniform_body_height": body_h,
        "frames": meta,
    }
    (ROOT / "scripts/qgrwz_sprite_layout.json").write_text(
        json.dumps(report, indent=2), encoding="utf-8"
    )
    mode = "rescale" if need_rescale else "shadow-refresh"
    print(f"qgrwz ({mode}): {src_path.name} {src.size} -> {sheet.size}, body_h={body_h}")
    for ri, row in enumerate(meta):
        for ci, m in enumerate(row):
            print(f"  [{ri},{ci}] trim={m['trim']} origin={m['origin']} foot={m['foot']}")
    return report


def save_jpg(im: Image.Image, path: Path) -> None:
    """JPG 无 Alpha：阴影存为实色灰（与钓翁观感一致）。"""
    rgba = im.convert("RGBA")
    out = Image.new("RGB", rgba.size, (255, 255, 255))
    spx = rgba.load()
    dpx = out.load()
    w, h = rgba.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = spx[x, y]
            if a < 8:
                continue
            if is_painted_shadow(r, g, b, a) and a < 245:
                dpx[x, y] = (55, 59, 69)
            elif is_body_pixel(r, g, b, a):
                dpx[x, y] = (r, g, b)
    out.save(path, quality=95)


def resolve_woman_farmer_source() -> tuple[Path, bool]:
    """返回 (源图路径, 按横排间隙切帧)。仅用 woman-farmer.png，不用 jpg。"""
    source_backup = ASSETS / "woman-farmer-source.png"
    content_png = CONTENT / "woman-farmer.png"
    candidates: list[Path] = []
    if source_backup.is_file():
        candidates.append(source_backup)
    if content_png.is_file():
        w, h = Image.open(content_png).size
        if h > 70:
            candidates.append(content_png)
    if not candidates:
        raise SystemExit(
            f"缺少农妇源图: 请放置 {content_png}（230×153 三帧横排 PNG）"
            f"或 {source_backup}"
        )
    return candidates[0], True


def process_woman_farmer() -> dict:
    src_path, use_gaps = resolve_woman_farmer_source()
    src = Image.open(src_path).convert("RGBA")
    w, src_h = src.size

    def prepare(cell: Image.Image) -> dict:
        return prepare_scaled_frame(cell)

    if use_gaps:
        cells = extract_horizontal_frames_by_gaps(src, 3)
        frame_list = [prepare(c) for c in cells]
    else:
        slot_w = w // 3
        frame_list = []
        for i in range(3):
            x0 = i * slot_w
            x1 = w if i == 2 else x0 + slot_w
            frame_list.append(prepare(extract_cell_bbox(src, x0, 0, x1, src_h)))
    sheet, meta = pack_horizontal(frame_list, preserve_author_alpha=True)
    out = CONTENT / "woman-farmer.png"
    sheet.save(out)
    report = {
        "texture_width": sheet.width,
        "texture_height": sheet.height,
        "frames": meta,
    }
    (ROOT / "scripts/woman_farmer_sprite_layout.json").write_text(
        json.dumps(report, indent=2), encoding="utf-8"
    )
    print(f"woman-farmer ({src_path.name}): {src.size} -> {out.name} {sheet.size}")
    for i, m in enumerate(meta):
        print(f"  frame{i}: trim={m['trim']} origin={m['origin']} foot={m['foot']}")
    return report


def main() -> None:
    process_qgrwz()
    process_woman_farmer()


if __name__ == "__main__":
    main()
