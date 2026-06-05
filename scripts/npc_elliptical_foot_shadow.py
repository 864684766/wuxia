#!/usr/bin/env python3
"""NPC 脚底椭圆软阴影（贴脚、渐隐，对齐 farmer.png）。

唯一标准入口：paint_ground_foot_shadow / paint_elliptical_shadow（阴影在脚底行下方，不覆盖身体）。
批量处理请用 rescale_npc_sprites_to_farmer.py。
"""

from __future__ import annotations

import math
from typing import Sequence

from PIL import Image

SHADOW_CORE = (48, 52, 62)
SHADOW_MID = (55, 59, 69)
SHADOW_EDGE = (62, 66, 76)
SHADOW_ALPHA_CORE = 220
SHADOW_ALPHA_EDGE = 160


def is_orange_shadow(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    if r > 248 and g > 248 and b > 248:
        return False
    return r > 195 and g > 125 and b < 145 and (r - b) > 55 and (g - b) > 25


def is_near_white_halo(r: int, g: int, b: int, a: int) -> bool:
    if a < 128:
        return False
    min_rgb = min(r, g, b)
    spread = max(r, g, b) - min_rgb
    return min_rgb >= 248 and spread <= 12


def is_foreground(r: int, g: int, b: int, a: int) -> bool:
    if a < 20:
        return False
    return not (r >= 248 and g >= 248 and b >= 248)


def is_painted_shadow(r: int, g: int, b: int, a: int) -> bool:
    if a < 100 or a > 250:
        return False
    return max(r, g, b) <= 80 and min(r, g, b) >= 40


def is_body_pixel(r: int, g: int, b: int, a: int) -> bool:
    if not is_foreground(r, g, b, a):
        return False
    if (
        is_orange_shadow(r, g, b, a)
        or is_near_white_halo(r, g, b, a)
        or is_painted_shadow(r, g, b, a)
    ):
        return False
    return True


def row_body_count(px, x0: int, x1: int, y: int) -> int:
    return sum(1 for x in range(x0, x1) if is_body_pixel(*px[x, y]))


def find_foot_row(px, x0: int, x1: int, height: int, min_fg: int = 10) -> int:
    for y in range(height - 1, -1, -1):
        if row_body_count(px, x0, x1, y) >= min_fg:
            return y
    return height - 1


def foot_center_x(px, x0: int, x1: int, foot_y: int) -> int:
    xs = [x for x in range(x0, x1) if is_body_pixel(*px[x, foot_y])]
    if not xs:
        return (x0 + x1) // 2
    return (min(xs) + max(xs)) // 2


def foot_span(px, x0: int, x1: int, foot_y: int) -> int:
    xs = [x for x in range(x0, x1) if is_body_pixel(*px[x, foot_y])]
    if not xs:
        return (x1 - x0) // 2
    return max(xs) - min(xs) + 1


def _erase_shadow_pixel(px, x: int, y: int) -> None:
    px[x, y] = (255, 255, 255, 0)


def clear_shadow_band(px, x0: int, x1: int, foot_y: int, height: int) -> None:
    """清除脚底以下旧阴影（不碰脚底行以上的身体）。"""
    for y in range(foot_y + 1, height):
        for x in range(x0, x1):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            if (
                is_orange_shadow(r, g, b, a)
                or is_near_white_halo(r, g, b, a)
                or is_painted_shadow(r, g, b, a)
            ):
                _erase_shadow_pixel(px, x, y)
            elif is_foreground(r, g, b, a) and min(r, g, b) >= 235:
                _erase_shadow_pixel(px, x, y)


def clear_misplaced_shadow_on_body(px, x0: int, x1: int, foot_y: int) -> None:
    """移除误画在脚底行及以上区域的程序化阴影（保留身体像素）。"""
    y_start = max(0, foot_y - 6)
    for y in range(y_start, foot_y + 1):
        for x in range(x0, x1):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            if is_painted_shadow(r, g, b, a) or is_orange_shadow(r, g, b, a):
                _erase_shadow_pixel(px, x, y)


def _shadow_rgba_for_dist(dist: float) -> tuple[int, int, int, int]:
    """椭圆径向渐隐：中心 (55,59,69,220)，边缘略淡。"""
    if dist >= 1.0:
        return (255, 255, 255, 0)
    t = max(0.0, 1.0 - dist)
    if t < 0.02:
        return (255, 255, 255, 0)
    alpha = int(SHADOW_ALPHA_EDGE + (SHADOW_ALPHA_CORE - SHADOW_ALPHA_EDGE) * (t**0.55))
    if t > 0.55:
        cr, cg, cb = SHADOW_MID
    elif t > 0.28:
        cr, cg, cb = SHADOW_CORE
    else:
        cr, cg, cb = SHADOW_EDGE
    return (cr, cg, cb, alpha)


def paint_ground_foot_shadow(
    px,
    width: int,
    height: int,
    foot_x: int,
    foot_y: int,
    foot_span_px: int,
    extra_rows: int = 4,
) -> None:
    """脚底落地阴影：画在脚底行**下方**（地面），贴脚无空隙，椭圆渐隐，不覆盖身体。

    脚底锚点行 foot_y 仅保留身体；阴影从 foot_y+1 起向下展开。
    """
    rx = max(6.0, foot_span_px * 0.97)
    ry = 2.0
    cy = foot_y + 2.0
    y_min = foot_y + 1
    y_max = min(height - 1, foot_y + extra_rows)
    for y in range(y_min, y_max + 1):
        dy = (y - cy) / ry
        if abs(dy) > 1.0:
            continue
        half_w = rx * math.sqrt(max(0.0, 1.0 - dy * dy))
        x_start = max(0, int(math.floor(foot_x - half_w)))
        x_end = min(width - 1, int(math.ceil(foot_x + half_w)))
        for x in range(x_start, x_end + 1):
            pr, pg, pb, pa = px[x, y]
            if pa < 8:
                continue
            if is_body_pixel(pr, pg, pb, pa):
                continue
            dx = (x - foot_x) / rx if rx > 0 else 0.0
            dist = math.sqrt(dx * dx + dy * dy)
            px[x, y] = _shadow_rgba_for_dist(dist)


def paint_farmer_attached_shadow(
    px,
    width: int,
    height: int,
    foot_x: int,
    foot_y: int,
    foot_span_px: int,
) -> None:
    """兼容别名：落地阴影。"""
    paint_ground_foot_shadow(px, width, height, foot_x, foot_y, foot_span_px)


def paint_elliptical_shadow(
    px,
    width: int,
    height: int,
    foot_x: int,
    foot_y: int,
    foot_span_px: int,
    extra_rows: int = 0,
) -> None:
    """兼容旧调用；extra_rows 已弃用，阴影始终贴在脚底。"""
    paint_ground_foot_shadow(px, width, height, foot_x, foot_y, foot_span_px, extra_rows)


def export_fisherman_style_rgba(im: Image.Image) -> Image.Image:
    """导出为钓翁式 PNG：白底 + 阴影/本体像素直接写入（不预乘白底）。"""
    src = im.convert("RGBA")
    out = Image.new("RGBA", src.size, (255, 255, 255, 255))
    spx = src.load()
    dpx = out.load()
    w, h = src.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = spx[x, y]
            if a < 8:
                continue
            if (r, g, b) == (255, 255, 255) and a == 255:
                continue
            dpx[x, y] = (r, g, b, a)
    return out


def export_rgba_preserve_author_transparency(im: Image.Image) -> Image.Image:
    """导出 PNG：保留 Alpha=0 的作者透明缝（腿缝/杖缝），不铺白底。"""
    return im.convert("RGBA")


def blit_onto_white(sheet: Image.Image, crop: Image.Image, dest_x: int, dest_y: int) -> None:
    """将帧图块写入白底精灵表（保留阴影 Alpha）。"""
    spx = crop.load()
    dpx = sheet.load()
    for y in range(crop.height):
        for x in range(crop.width):
            r, g, b, a = spx[x, y]
            if a < 8:
                continue
            if (r, g, b) == (255, 255, 255) and a == 255:
                continue
            dpx[dest_x + x, dest_y + y] = (r, g, b, a)


def blit_preserve_alpha(sheet: Image.Image, crop: Image.Image, dest_x: int, dest_y: int) -> None:
    """将帧图块写入透明底精灵表（保留作者 Alpha=0 区域）。"""
    sheet.paste(crop, (dest_x, dest_y), crop)


def _trim_slot_after_shadow(
    px,
    x0: int,
    x1: int,
    y_min: int,
    y_max: int,
    foot_y: int,
) -> tuple[int, int, int, int]:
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


def apply_shadow_to_horizontal_strip(
    im: Image.Image,
    frame_count: int,
    min_fg: int = 10,
) -> list[dict]:
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    slot_w = w // frame_count
    meta: list[dict] = []
    for i in range(frame_count):
        x0 = i * slot_w
        x1 = w if i == frame_count - 1 else x0 + slot_w
        foot_y = find_foot_row(px, x0, x1, h, min_fg)
        foot_x = foot_center_x(px, x0, x1, foot_y)
        span = foot_span(px, x0, x1, foot_y)
        clear_misplaced_shadow_on_body(px, x0, x1, foot_y)
        clear_shadow_band(px, x0, x1, foot_y, h)
        paint_elliptical_shadow(px, w, h, foot_x, foot_y, span)
        tx, ty, tw, th = _trim_slot_after_shadow(px, x0, x1, 0, h, foot_y)
        meta.append(
            {
                "trim": [tx, ty, tw, th],
                "foot": [foot_x, foot_y],
                "origin": [foot_x - tx, foot_y - ty],
            }
        )
    return meta


def apply_shadow_to_grid(
    im: Image.Image,
    cols: int,
    rows: int,
    top_pad: int,
    inter_row_gap: int,
    min_fg: int = 10,
) -> tuple[Image.Image, list[list[dict]]]:
    """从 3×3 源图提取、加阴影并重新排版（拉大行距）。"""
    src = im.convert("RGBA")
    sw, sh = src.size
    cell_w, cell_h = sw // cols, sh // rows
    frames: list[list[dict]] = []
    for row in range(rows):
        row_frames: list[dict] = []
        for col in range(cols):
            x0, y0 = col * cell_w, row * cell_h
            x1 = sw if col == cols - 1 else x0 + cell_w
            y1 = sh if row == rows - 1 else y0 + cell_h
            cell = src.crop((x0, y0, x1, y1))
            cpx = cell.load()
            cw, ch = cell.size
            lx0, lx1 = 0, cw
            foot_y = find_foot_row(cpx, lx0, lx1, ch, min_fg)
            foot_x = foot_center_x(cpx, lx0, lx1, foot_y)
            span = foot_span(cpx, lx0, lx1, foot_y)
            shadow_extra = 4
            clear_misplaced_shadow_on_body(cpx, lx0, lx1, foot_y)
            clear_shadow_band(cpx, lx0, lx1, foot_y, ch)
            paint_elliptical_shadow(cpx, cw, ch, foot_x, foot_y, span, shadow_extra)
            crop_h = min(ch, foot_y + shadow_extra + 1)
            crop = cell.crop((0, 0, cw, crop_h))
            row_frames.append(
                {
                    "crop": crop,
                    "foot_local_x": foot_x,
                    "foot_local_y": foot_y,
                }
            )
        frames.append(row_frames)

    col_ws = [cell_w] * (cols - 1) + [sw - cell_w * (cols - 1)]
    max_h = max(f["crop"].height for row in frames for f in row) + 8
    pack_cell_h = max_h + top_pad + inter_row_gap
    sheet_h = pack_cell_h * rows - inter_row_gap
    sheet = Image.new("RGBA", (sw, sheet_h), (255, 255, 255, 255))
    placed: list[list[dict]] = []
    for row_i, row in enumerate(frames):
        placed_row: list[dict] = []
        x_acc = 0
        for col_i, frame in enumerate(row):
            cw = col_ws[col_i]
            crop = frame["crop"]
            dest_x = x_acc + max(0, (cw - crop.width) // 2)
            dest_y = row_i * pack_cell_h + top_pad
            sheet.paste(crop, (dest_x, dest_y), crop)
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

    meta = _trim_meta_from_placed(sheet, placed)
    return sheet, meta


def _trim_meta_from_placed(
    sheet: Image.Image,
    placed: Sequence[Sequence[dict]],
) -> list[list[dict]]:
    px = sheet.load()
    out: list[list[dict]] = []
    for row in placed:
        out_row: list[dict] = []
        for frame in row:
            foot_y = int(frame["foot_y"])
            y0 = frame["dest_y"]
            x0 = frame["dest_x"]
            x1 = x0 + frame["width"]
            y1 = y0 + frame["height"]
            tx, ty, tw, th = _trim_slot_after_shadow(px, x0, x1, y0, y1, foot_y)
            out_row.append(
                {
                    "trim": [tx, ty, tw, th],
                    "foot": [int(frame["foot_x"]), foot_y],
                    "origin": [int(frame["foot_x"] - tx), foot_y - ty],
                }
            )
        out.append(out_row)
    return out
