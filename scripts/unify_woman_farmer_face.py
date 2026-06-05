#!/usr/bin/env python3
"""统一农妇三帧脸部像素（以中间帧为参考），白底重排，不丢帧。"""

from __future__ import annotations

import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "assets/woman-farmer-source.png"
OUTPUT_SOURCE = SOURCE
OUTPUT_CONTENT = (
    ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/woman-farmer.png"
)
SHEET_SIZE = (230, 153)
FRAME_COUNT = 3
REFERENCE_INDEX = 1
HEAD_ROWS = 19
WHITE = (255, 255, 255, 255)

sys.path.insert(0, str(ROOT / "scripts"))
from rescale_npc_sprites_to_farmer import (  # noqa: E402
    extract_horizontal_frames_by_gaps,
    is_foreground,
    process_woman_farmer,
)


def _frame_center_x(frame: Image.Image, y_sample: int = 8) -> int:
    px = frame.load()
    xs = [
        x
        for x in range(frame.width)
        if is_foreground(*px[x, y_sample])
    ]
    if not xs:
        return frame.width // 2
    return (min(xs) + max(xs)) // 2


def _extract_frames_with_layout(im: Image.Image) -> list[dict]:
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
    if len(groups) != FRAME_COUNT:
        raise SystemExit(f"横排帧数不符: 期望 {FRAME_COUNT}, 得到 {len(groups)}")

    frames: list[dict] = []
    for g in groups:
        x0, x1 = g[0], g[-1] + 1
        cell = im.crop((x0, 0, x1, h))
        cpx = cell.load()
        fg_xs, fg_ys = [], []
        for y in range(cell.height):
            for x in range(cell.width):
                if is_foreground(*cpx[x, y]):
                    fg_xs.append(x)
                    fg_ys.append(y)
        if not fg_xs:
            raise SystemExit(f"空帧列 x={x0}-{x1}")
        crop = cell.crop(
            (
                min(fg_xs),
                min(fg_ys),
                max(fg_xs) + 1,
                max(fg_ys) + 1,
            )
        )
        frames.append(
            {
                "crop": crop,
                "dest_x": x0 + min(fg_xs),
                "dest_y": min(fg_ys),
            }
        )
    return frames


def _unify_head(frame: Image.Image, reference: Image.Image) -> Image.Image:
    out = frame.copy()
    opx = out.load()
    rpx = reference.load()
    dx = _frame_center_x(frame) - _frame_center_x(reference)
    for y in range(min(HEAD_ROWS, out.height, reference.height)):
        for x in range(out.width):
            opx[x, y] = WHITE
        for x in range(reference.width):
            r, g, b, a = rpx[x, y]
            if not is_foreground(r, g, b, a):
                continue
            tx = x + dx
            if 0 <= tx < out.width:
                opx[tx, y] = (r, g, b, a)
    return out


def _compose_sheet(frames: list[dict]) -> Image.Image:
    sheet = Image.new("RGBA", SHEET_SIZE, WHITE)
    for item in frames:
        crop = item["crop"]
        sheet.paste(crop, (item["dest_x"], item["dest_y"]), crop)
    return sheet.convert("RGB")


def main() -> None:
    if not SOURCE.is_file():
        raise SystemExit(f"缺少源图: {SOURCE}")
    src = Image.open(SOURCE).convert("RGBA")
    if src.size != SHEET_SIZE:
        raise SystemExit(f"源图尺寸应为 {SHEET_SIZE}，当前 {src.size}")

    layout = _extract_frames_with_layout(src)
    crops = [item["crop"] for item in layout]
    reference = crops[REFERENCE_INDEX]
    unified: list[Image.Image] = []
    for i, crop in enumerate(crops):
        if i == REFERENCE_INDEX:
            unified.append(crop.copy())
        else:
            unified.append(_unify_head(crop, reference))

    for i, item in enumerate(layout):
        item["crop"] = unified[i]

    sheet = _compose_sheet(layout)
    sheet.save(OUTPUT_SOURCE)
    print(f"Wrote unified source: {OUTPUT_SOURCE} ({sheet.size})")

    process_woman_farmer()
    print(f"Processed game asset: {OUTPUT_CONTENT}")


if __name__ == "__main__":
    main()
