#!/usr/bin/env python3
"""整理乞丐 3×3 精灵表：椭圆软阴影、拉大行间距、输出裁剪配置。"""

from __future__ import annotations

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
CONTENT = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage"
INPUT_CANDIDATES = (
    CONTENT / "qgrwz.jpg",
    CONTENT / "qgrwz.png",
)
OUTPUT = CONTENT / "qgrwz.png"

sys.path.insert(0, str(ROOT / "scripts"))
from npc_elliptical_foot_shadow import apply_shadow_to_grid  # noqa: E402

GRID_COLS = 3
GRID_ROWS = 3
TOP_PAD = 8
INTER_ROW_GAP = 18


def resolve_input() -> Path:
    for path in INPUT_CANDIDATES:
        if path.is_file():
            return path
    raise SystemExit(f"缺少源图: {INPUT_CANDIDATES}")


def main() -> None:
    src_path = resolve_input()
    src = Image.open(src_path).convert("RGBA")
    sheet, meta = apply_shadow_to_grid(
        src,
        GRID_COLS,
        GRID_ROWS,
        TOP_PAD,
        INTER_ROW_GAP,
    )
    sheet.save(OUTPUT)

    ref_h = max(m["trim"][3] for row in meta for m in row)
    body_h = max(m["foot"][1] - m["trim"][1] for row in meta for m in row)
    report = {
        "texture_width": sheet.width,
        "texture_height": sheet.height,
        "reference_trim_height": ref_h,
        "uniform_body_height": body_h,
        "frames": meta,
    }
    report_path = ROOT / "scripts/qgrwz_sprite_layout.json"
    report_path.write_text(json.dumps(report, indent=2), encoding="utf-8")

    print(f"Source: {src_path.name} {src.size}")
    print(f"Wrote {OUTPUT.name}: {sheet.width}x{sheet.height}")
    print(f"reference_trim_height={ref_h}, body_height={body_h}")
    for ri, row in enumerate(meta):
        for ci, m in enumerate(row):
            t, o, f = m["trim"], m["origin"], m["foot"]
            print(
                f"  [{ri},{ci}] trim=({t[0]},{t[1]},{t[2]},{t[3]}) "
                f"origin=({o[0]},{o[1]}) foot=({f[0]},{f[1]})"
            )


if __name__ == "__main__":
    main()
