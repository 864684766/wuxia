#!/usr/bin/env python3
"""将道士 S100 白底 PNG 转为透明底（保留白发，剔除 sheet 留白）。"""

from __future__ import annotations

from collections import deque
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
INPUT = ROOT / "src/WyjhlPixel.Game/Content/Sprites/NewcomerVillage/taoist-s100.png"
OUTPUT = INPUT

BG_MIN = 218
MAX_SAT = 35
MAX_WHITE_DIST = 10
SCANLINE_MARGIN = 1
HOLE_FILL_PASSES = 12
HOLE_FILL_MIN_NEIGHBORS = 3


def is_bg_white(r: int, g: int, b: int, a: int) -> bool:
    if a < 8:
        return True
    spread = max(r, g, b) - min(r, g, b)
    return spread <= MAX_SAT and min(r, g, b) >= BG_MIN


def is_colored_seed(r: int, g: int, b: int, a: int) -> bool:
    if a < 8:
        return False
    return not is_bg_white(r, g, b, a)


def build_foreground(px: list[tuple], w: int, h: int) -> list[bool]:
    fg = [False] * len(px)
    q: deque[int] = deque()
    for i, c in enumerate(px):
        if is_colored_seed(*c):
            fg[i] = True
            q.append(i)
    while q:
        i = q.popleft()
        x, y = i % w, i // w
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < w and 0 <= ny < h:
                ni = ny * w + nx
                if not fg[ni] and px[ni][3] >= 8:
                    fg[ni] = True
                    q.append(ni)
    return fg


def build_distance(px: list[tuple], w: int, h: int, fg: list[bool]) -> list[int]:
    unset = 10**9
    dist = [unset] * len(px)
    q: deque[int] = deque()
    for i, c in enumerate(px):
        if fg[i] and is_colored_seed(*c):
            dist[i] = 0
            q.append(i)
    while q:
        i = q.popleft()
        x, y = i % w, i // w
        nd = dist[i] + 1
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < w and 0 <= ny < h:
                ni = ny * w + nx
                if fg[ni] and dist[ni] > nd:
                    dist[ni] = nd
                    q.append(ni)
    return dist


def build_keep(px: list[tuple], fg: list[bool], dist: list[int]) -> list[bool]:
    keep = [False] * len(px)
    for i, c in enumerate(px):
        if not fg[i]:
            continue
        if is_bg_white(*c) and dist[i] > MAX_WHITE_DIST:
            continue
        keep[i] = True
    return keep


def scanline_trim(px: list[tuple], keep: list[bool], w: int, h: int) -> None:
    comp = [-1] * len(px)
    cid = 0
    for si in range(len(px)):
        if not keep[si] or comp[si] >= 0:
            continue
        q: deque[int] = deque([si])
        comp[si] = cid
        pixels: list[int] = []
        while q:
            i = q.popleft()
            pixels.append(i)
            x, y = i % w, i // w
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < w and 0 <= ny < h:
                    ni = ny * w + nx
                    if keep[ni] and comp[ni] < 0:
                        comp[ni] = cid
                        q.append(ni)
        rows: dict[int, list[int]] = {}
        for i in pixels:
            rows.setdefault(i // w, []).append(i)
        for idxs in rows.values():
            cols = [i % w for i in idxs if not is_bg_white(*px[i])]
            if not cols:
                for i in idxs:
                    if is_bg_white(*px[i]):
                        keep[i] = False
                continue
            left, right = min(cols) - SCANLINE_MARGIN, max(cols) + SCANLINE_MARGIN
            for i in idxs:
                if not is_bg_white(*px[i]):
                    continue
                x = i % w
                if x < left or x > right:
                    keep[i] = False
        cid += 1


def fill_holes(px: list[tuple], keep: list[bool], w: int, h: int) -> None:
    for _ in range(HOLE_FILL_PASSES):
        copy = [(*px[i][:3], 255 if keep[i] else 0) for i in range(len(px))]
        changed = False
        for y in range(1, h - 1):
            for x in range(1, w - 1):
                i = y * w + x
                if copy[i][3] != 0:
                    continue
                ns = [
                    copy[(y + dy) * w + x + dx]
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))
                ]
                op = [n for n in ns if n[3] > 0]
                if len(op) < HOLE_FILL_MIN_NEIGHBORS:
                    continue
                r = sum(n[0] for n in op) // len(op)
                g = sum(n[1] for n in op) // len(op)
                b = sum(n[2] for n in op) // len(op)
                px[i] = (r, g, b, 255)
                keep[i] = True
                changed = True
        if not changed:
            break


def process_image(path: Path) -> Image.Image:
    im = Image.open(path).convert("RGBA")
    w, h = im.size
    px = [im.getpixel((x, y)) for y in range(h) for x in range(w)]
    fg = build_foreground(px, w, h)
    dist = build_distance(px, w, h, fg)
    keep = build_keep(px, fg, dist)
    scanline_trim(px, keep, w, h)
    fill_holes(px, keep, w, h)
    out = Image.new("RGBA", (w, h))
    opx = out.load()
    for y in range(h):
        for x in range(w):
            i = y * w + x
            if keep[i]:
                r, g, b, _ = px[i]
                opx[x, y] = (r, g, b, 255)
            else:
                opx[x, y] = (0, 0, 0, 0)
    return out


def main() -> None:
    if not INPUT.is_file():
        raise SystemExit(f"缺少输入: {INPUT}")
    out = process_image(INPUT)
    out.save(OUTPUT)
    trans = sum(1 for y in range(out.height) for x in range(out.width) if out.getpixel((x, y))[3] < 8)
    print(f"Wrote {OUTPUT} ({out.size[0]}x{out.size[1]}), transparent={trans}/{out.size[0]*out.size[1]}")


if __name__ == "__main__":
    main()
