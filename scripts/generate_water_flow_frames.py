#!/usr/bin/env python3
"""由碰撞图蓝区 + 底图水色生成流水帧：流纹、岸边泡沫、半透明叠化。"""

from __future__ import annotations

from collections import deque
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
BASE_MAP = ROOT / "src/WyjhlPixel.Game/Content/Tiles/NewcomerVillage/VillageBase Map.png"
COLLISION_MAP = (
    ROOT / "src/WyjhlPixel.Game/Content/Tiles/NewcomerVillage/VillageBaseMap_Collision.png"
)
OUTPUT_DIR = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/Water"

FRAME_COUNT = 8
COLLISION_OFFSET_Y = 5.0
RIVER_X_RATIO = 0.68
SHORE_INF = 999


def is_water_marker(r: int, g: int, b: int) -> bool:
    return b >= 150 and r <= 120 and g <= 150


def is_water_base_color(r: int, g: int, b: int) -> bool:
    """底图呈蓝/青的水色，过滤碰撞掩码误包含的草地。"""
    return b >= 70 and b > r + 12 and b >= g - 25


def map_collision_uv(
    x: int, y: int, base_w: int, base_h: int, col_w: int, col_h: int
) -> tuple[int, int]:
    px = int(x / base_w * col_w)
    py = int((y + COLLISION_OFFSET_Y) / base_h * col_h)
    return max(0, min(col_w - 1, px)), max(0, min(col_h - 1, py))


def build_water_mask(
    base_w: int, base_h: int, base: Image.Image, collision: Image.Image
) -> list[list[bool]]:
    col_w, col_h = collision.size
    col_px = collision.load()
    base_px = base.load()
    mask = [[False] * base_w for _ in range(base_h)]
    for y in range(base_h):
        for x in range(base_w):
            px, py = map_collision_uv(x, y, base_w, base_h, col_w, col_h)
            r, g, b = col_px[px, py]
            if not is_water_marker(r, g, b):
                continue
            br, bg, bb = base_px[x, y]
            mask[y][x] = is_water_base_color(br, bg, bb)
    return mask


def build_shore_distance(mask: list[list[bool]], w: int, h: int) -> list[list[int]]:
    """水域像素到岸边的像素距离（岸=0）。"""
    dist = [[SHORE_INF] * w for _ in range(h)]
    q: deque[tuple[int, int]] = deque()
    for y in range(h):
        for x in range(w):
            if not mask[y][x]:
                continue
            on_edge = False
            for dx, dy in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                nx, ny = x + dx, y + dy
                if nx < 0 or ny < 0 or nx >= w or ny >= h or not mask[ny][nx]:
                    on_edge = True
                    break
            if on_edge:
                dist[y][x] = 0
                q.append((x, y))
    while q:
        x, y = q.popleft()
        d = dist[y][x]
        for dx, dy in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < w and 0 <= ny < h and mask[ny][nx] and dist[ny][nx] > d + 1:
                dist[ny][nx] = d + 1
                q.append((nx, ny))
    return dist


def stack_layer(
    acc: tuple[int, int, int, int],
    rgb: tuple[int, int, int],
    alpha: int,
) -> tuple[int, int, int, int]:
    """自下而上叠加半透明层（非预乘）。"""
    ar, ag, ab, aa = acc
    if alpha <= 0:
        return acc
    nr, ng, nb = rgb
    oa = alpha
    if aa == 0:
        return nr, ng, nb, oa
    out_a = oa + (aa * (255 - oa) + 127) // 255
    if out_a == 0:
        return 0, 0, 0, 0
    ar = (nr * oa + ar * aa * (255 - oa) // 255) // out_a
    ag = (ng * oa + ag * aa * (255 - oa) // 255) // out_a
    ab = (nb * oa + ab * aa * (255 - oa) // 255) // out_a
    return ar, ag, ab, min(255, out_a)


def river_flow_strength(y: int, frame: int) -> int:
    """纵向流动亮带（0=无，越高越强）。"""
    phase = (y + frame * 7) % 16
    if phase < 3:
        return 85
    if phase < 5:
        return 45
    return 0


def pond_ripple_strength(x: int, y: int, frame: int) -> int:
    ring = ((x + y) // 2 + frame * 4) % 14
    if ring < 2:
        return 55
    if ring < 4:
        return 28
    return 0


def shore_foam_strength(x: int, y: int, frame: int, shore: int) -> int:
    if shore > 3:
        return 0
    wave = (x * 3 - y + frame * 6) % 12
    if shore == 0:
        return 220 if wave < 5 else 160
    if shore == 1:
        return 150 if wave < 4 else 90
    return 70 if wave < 3 else 0


def compose_body_overlay(
    br: int, bg: int, bb: int,
    x: int, y: int, frame: int,
    shore: int, is_river: bool,
) -> tuple[int, int, int, int]:
    acc = (0, 0, 0, 0)
    if shore >= 5:
        depth = min(shore, 14) // 3
        acc = stack_layer(acc, (max(0, br - depth), bg, min(255, bb + 6)), 38)

    if is_river:
        strength = river_flow_strength(y, frame)
        if strength:
            acc = stack_layer(
                acc,
                (min(255, br + 10), min(255, bg + 22), min(255, bb + 28)),
                strength,
            )
    else:
        strength = pond_ripple_strength(x, y, frame)
        if strength:
            acc = stack_layer(
                acc,
                (min(255, br + 8), min(255, bg + 18), min(255, bb + 20)),
                strength,
            )

    if shore <= 2:
        foam = shore_foam_strength(x, y, frame, shore)
        if foam:
            acc = stack_layer(acc, (175, 228, 248), foam)

    return acc


def compose_highlight_overlay(
    x: int, y: int, frame: int, shore: int, is_river: bool,
) -> tuple[int, int, int, int]:
    """高亮层：流纹细线 + 岸边泡沫（加法混合用）。"""
    acc = (0, 0, 0, 0)
    if is_river:
        streak = (y + frame * 5) % 10
        if streak == 0:
            acc = stack_layer(acc, (210, 245, 255), 120)
        elif streak == 1 and shore >= 3:
            acc = stack_layer(acc, (140, 200, 235), 45)
    else:
        crest = ((x - y) // 2 + frame * 3) % 16
        if crest == 0:
            acc = stack_layer(acc, (195, 238, 255), 90)

    if shore <= 1:
        lip = (x + y + frame * 4) % 8
        if lip < 2:
            acc = stack_layer(acc, (235, 250, 255), 200 if shore == 0 else 130)

    return acc


def render_frames(
    base: Image.Image,
    mask: list[list[bool]],
    shore_dist: list[list[int]],
) -> None:
    w, h = base.size
    base_px = base.load()
    river_x = int(w * RIVER_X_RATIO)
    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

    for frame in range(FRAME_COUNT):
        body = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        highlight = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        body_px = body.load()
        hi_px = highlight.load()
        for y in range(h):
            for x in range(w):
                if not mask[y][x]:
                    continue
                br, bg, bb = base_px[x, y][:3]
                shore = shore_dist[y][x]
                is_river = x >= river_x
                body_px[x, y] = compose_body_overlay(
                    br, bg, bb, x, y, frame, shore, is_river)
                hi_px[x, y] = compose_highlight_overlay(
                    x, y, frame, shore, is_river)

        body.save(OUTPUT_DIR / f"water_frame_{frame}.png")
        highlight.save(OUTPUT_DIR / f"water_highlight_frame_{frame}.png")
        print(f"Wrote frame {frame} body + highlight")


def main() -> None:
    if not BASE_MAP.is_file():
        raise SystemExit(f"缺少底图: {BASE_MAP}")
    if not COLLISION_MAP.is_file():
        raise SystemExit(f"缺少碰撞图: {COLLISION_MAP}")

    base = Image.open(BASE_MAP).convert("RGB")
    collision = Image.open(COLLISION_MAP).convert("RGB")
    mask = build_water_mask(base.width, base.height, base, collision)
    water_pixels = sum(1 for row in mask for v in row if v)
    print(f"水域像素: {water_pixels}")
    shore_dist = build_shore_distance(mask, base.width, base.height)
    render_frames(base, mask, shore_dist)


if __name__ == "__main__":
    main()
