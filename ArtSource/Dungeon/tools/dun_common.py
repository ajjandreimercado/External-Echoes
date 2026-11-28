# Sheet packing + manifest for the Sequence 3 dungeon assets (scratch generator; .aseprite files are the source of truth)
import json, os
from eemats import *

T = 16

class Sheet:
    """A packed sheet with named rects and one canvas per Aseprite layer."""
    def __init__(s, name, w, h, layers=('art',), grid=False, pad=2):
        s.name, s.w, s.h, s.grid, s.pad = name, w, h, grid, pad
        s.layers = {l: Cv(w, h) for l in layers}
        s.entries = []; s.x = 0; s.y = 0; s.row_h = 0
    def _place(s, w, h):
        if s.grid:
            w = -(-w // T) * T; h = -(-h // T) * T; pad = 0
        else: pad = s.pad
        if s.x + w > s.w: s.x = 0; s.y += s.row_h + pad; s.row_h = 0
        x, y = s.x, s.y
        s.x += w + pad; s.row_h = max(s.row_h, h)
        assert y + h <= s.h, f'{s.name} overflow at {y}+{h}'
        return x, y
    def newrow(s):
        if s.x: s.x = 0; s.y += s.row_h + (0 if s.grid else s.pad); s.row_h = 0
    def add(s, name, art, emis=None, **meta):
        """art/emis: Cv of identical size. meta: kind, pivot(px from bottom-left), collider, shadow, light, layer..."""
        x, y = s._place(art.w, art.h)
        s.layers['art'].stamp(art, x, y)
        if emis is not None: s.layers['emissive'].stamp(emis, x, y)
        e = dict(name=name, x=x, y=y, w=art.w, h=art.h, **meta)
        e.setdefault('kind', 'sprite')
        if e['kind'] == 'sprite':
            e.setdefault('pivot', [art.w/2, min(8, art.h/2)])
        e['emissive'] = emis is not None and any(v is not None for row in emis.a for v in row)
        s.entries.append(e); return e
    def add_tiles(s, prefix, art, emis=None, names=None, **meta):
        """Slice a canvas that is a multiple of 16 into tiles laid out contiguously (keeps metatiles intact)."""
        x0, y0 = s._place(art.w, art.h)
        s.layers['art'].stamp(art, x0, y0)
        if emis is not None: s.layers['emissive'].stamp(emis, x0, y0)
        out = []
        for j in range(art.h // T):
            for i in range(art.w // T):
                nm = names[j][i] if names else f'{prefix}_{j}{i}' if art.w > T or art.h > T else prefix
                em = emis is not None and any(emis.get(i*T+a, j*T+b) is not None for a in range(T) for b in range(T))
                e = dict(name=nm, x=x0+i*T, y=y0+j*T, w=T, h=T, kind='tile', emissive=em, **meta)
                s.entries.append(e); out.append(e)
        return out
    def crop_used(s):
        used = max((e['y']+e['h'] for e in s.entries), default=T)
        s.h = -(-used // T) * T
        for c in s.layers.values():
            c.a = c.a[:s.h]; c.h = s.h
    def save(s, out):
        s.crop_used()
        paths = {}
        for l, c in s.layers.items():
            p = os.path.join(out, f'{s.name}_{l}.png'); c.save(p); paths[l] = p
        comp = Cv(s.w, s.h)
        for c in s.layers.values(): comp.stamp(c, 0, 0)
        comp.save(os.path.join(out, f'{s.name}_preview.png'))
        return dict(name=s.name, w=s.w, h=s.h, layers=list(s.layers), entries=s.entries)

def outlined(fn, w, h, col=1, pad=1):
    """Paint fn(cv) inside a padded canvas, then outline. Returns (cv) of size w x h."""
    c = Cv(w, h); fn(c); c.outline(col); return c

def flip_h(cv):
    o = Cv(cv.w, cv.h)
    for y in range(cv.h):
        for x in range(cv.w): o.a[y][x] = cv.a[y][cv.w-1-x]
    return o

def sub(cv, x, y, w, h):
    o = Cv(w, h)
    for yy in range(h):
        for xx in range(w): o.a[yy][xx] = cv.get(x+xx, y+yy)
    return o

def split_emissive(cv, emissive_ids):
    """Move pixels of emissive colours into their own canvas (they get an unlit child sprite in Unity)."""
    e = Cv(cv.w, cv.h)
    for y in range(cv.h):
        for x in range(cv.w):
            if cv.a[y][x] in emissive_ids: e.a[y][x] = cv.a[y][x]; cv.a[y][x] = None
    return e

def grid_sprite(rows, legend):
    cv = Cv(max(len(r) for r in rows), len(rows))
    for y, r in enumerate(rows):
        for x, ch in enumerate(r):
            if ch in legend: cv.px(x, y, legend[ch])
    return cv
