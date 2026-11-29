# Shared helpers for rebuilding enemy Attack/Hurt frames from an idle frame grid (one char per pixel, '.' empty).
# Legs/feet rows stay fixed so pivots and colliders never move. Used by the per-enemy scripts below.
import json, math, os

def to_grid(rows): return [list(r) for r in rows]
def copy(g): return [r[:] for r in g]
def put(g, x, y, c, only_empty=False):
    h, w = len(g), len(g[0])
    if 0 <= x < w and 0 <= y < h and (not only_empty or g[y][x] == '.'): g[y][x] = c
def move_rows(g, y0, y1, dx, dy):
    """Move rows y0..y1 by (dx, dy); vacated cells clear; the moved block is drawn over what is below it."""
    w = len(g[0]); block = [g[y][:] for y in range(y0, y1 + 1)]
    for y in range(y0, y1 + 1): g[y] = ['.'] * w
    for i, row in enumerate(block):
        ty = y0 + i + dy
        if not 0 <= ty < len(g): continue
        for x, c in enumerate(row):
            tx = x + dx
            if c != '.' and 0 <= tx < w: g[ty][tx] = c
def recolor(g, mapping, y0=0, y1=None):
    for y in range(y0, (y1 if y1 is not None else len(g) - 1) + 1):
        g[y] = [mapping.get(c, c) for c in g[y]]
def line(g, x0, y0, x1, y1, c, only_empty=True):
    n = max(abs(x1 - x0), abs(y1 - y0), 1)
    for i in range(n + 1):
        put(g, round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n), c, only_empty)
def arc(g, cx, cy, r, a0, a1, c, step=3):
    for a in range(a0, a1 + 1, step):
        t = math.radians(a); put(g, round(cx + r * math.cos(t)), round(cy + r * math.sin(t)), c, only_empty=True)
def save(out, prefix, frames, legend):
    os.makedirs(out, exist_ok=True)
    for name, g in frames.items():
        assert len({len(r) for r in g}) == 1
        open(os.path.join(out, f'{prefix}_{name}.txt'), 'w').write('\n'.join(''.join(r) for r in g))
    json.dump(legend, open(os.path.join(out, f'{prefix}_legend.json'), 'w'))
