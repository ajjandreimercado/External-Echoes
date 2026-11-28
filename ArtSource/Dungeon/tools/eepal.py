# Eternal Echoes palette v2 + drawing kit (scratch; the .aseprite files are the source of truth)
import math, random, struct, zlib
from PIL import Image, ImageDraw

HEX = [None,
 # 1-32: approved master palette (2026-11-28) - indices frozen
 '120c1c','1f1630','2e2246','43325e','5c4a7d',          # 1-5  ink / deep indigo
 '4a2a7a','6e3fae','9a5fd6','c48ef0','ecd2ff',          # 6-10 dark violet -> lavender
 '1d2a44','2f4466','4b6a8f','7798b8','b4cde0',          # 11-15 midnight blue -> pale blue
 '5a2e1a','9a5223','d88a2c','f2c14e','fff0a8',          # 16-20 torch / warm
 '6b3f3a','a8675a','e0a585','f4d3b5',                   # 21-24 skin / leather
 'e8e4d8',                                              # 25 bone light
 '3e0f1e','7a1a2a','b82e36','e45a4a',                   # 26-29 crimson
 '3a3d4a','5d6170','8d90a0',                            # 30-32 stone grey
 # 33+: Sequence 2 additions
 '191920','26262f','4a4d5c','767a89','b3b5bf','d9d8d6', # 33-38 charcoal / stone / marble
 '0f1a1d','182a2d','243d3e','355552','4d716b','739a8f', # 39-44 sanctum teal stone
 '1d2a1f','2e4229','4a6232','74893f',                   # 45-48 moss
 '4f3b1e','8a6a34','c2a05a',                            # 49-51 antique gold
 'ea7424',                                              # 52 torch orange
 '8f88bd','cdc6ec',                                     # 53-54 cool lavender
 '23799a','52c7e0','c4f3fb',                            # 55-57 spectral cyan
 '2a1b17','45291e','6b432c',                            # 58-60 old wood
 'a69e88','6f6858',                                     # 61-62 bone shadow
]
def _rgb(h): return tuple(int(h[i:i+2], 16) for i in (0, 2, 4))
RGB = [None] + [_rgb(h) for h in HEX[1:]]
LUM = [0] + [0.299*r + 0.587*g + 0.114*b for r, g, b in RGB[1:]]

STONE = [33, 34, 30, 35, 31, 36, 32, 37, 38]
TEAL = [39, 40, 41, 42, 43, 44]
MOSS = [45, 46, 47, 48]
GOLD = [49, 50, 51, 19, 20]
WOOD = [58, 59, 60, 17]
INK = [1, 2, 3, 4, 5]
VIOLET = [2, 6, 7, 8, 9, 10]
BLUE = [11, 12, 13, 14, 15]
STEEL = [11, 12, 13, 14, 15, 25]
IRON = [33, 34, 30, 31, 32, 37]
RED = [26, 27, 28, 29]
SKIN = [21, 22, 23, 24]
BONE = [62, 61, 25]
CYAN = [11, 55, 56, 57]
LAV = [3, 5, 53, 54, 10]
FIRE = [16, 52, 18, 19, 20]
# light-remap ramps (ordered by luminance): what a lit surface turns into under each light
WARMLIT = [33, 59, 21, 22, 23, 24]
VIOLIT = [2, 3, 4, 5, 8, 9, 10]
BLUELIT = [11, 12, 13, 14, 15]
MOONLIT = [3, 4, 5, 53, 54]
CYANLIT = [11, 55, 56, 57]

RAMP_OF = {}
for r in (STONE, TEAL, MOSS, WOOD, GOLD, INK, BLUE, RED, SKIN, BONE, VIOLET, CYAN):
    for p, i in enumerate(r):
        RAMP_OF.setdefault(i, (r, p))

def shade(c, k):
    if c in RAMP_OF:
        r, p = RAMP_OF[c]
        return r[max(0, min(len(r)-1, p+k))]
    return c

B4 = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]
def dith(x, y, t): return B4[y % 4][x % 4] < t*16

def nearest(lum, ramp): return min(ramp, key=lambda i: abs(LUM[i]-lum))

class Cv:
    def __init__(s, w, h, bg=None):
        s.w, s.h = w, h
        s.a = [[bg]*w for _ in range(h)]
    def px(s, x, y, i):
        if 0 <= x < s.w and 0 <= y < s.h: s.a[y][x] = i
    def get(s, x, y): return s.a[y][x] if 0 <= x < s.w and 0 <= y < s.h else None
    def rect(s, x, y, w, h, i):
        for yy in range(y, y+h):
            for xx in range(x, x+w): s.px(xx, yy, i)
    def hline(s, x0, x1, y, i):
        for x in range(min(x0, x1), max(x0, x1)+1): s.px(x, y, i)
    def vline(s, x, y0, y1, i):
        for y in range(min(y0, y1), max(y0, y1)+1): s.px(x, y, i)
    def line(s, x0, y0, x1, y1, i):
        dx, dy = abs(x1-x0), -abs(y1-y0); sx = 1 if x0 < x1 else -1; sy = 1 if y0 < y1 else -1; e = dx+dy
        while True:
            s.px(x0, y0, i)
            if x0 == x1 and y0 == y1: break
            e2 = 2*e
            if e2 >= dy: e += dy; x0 += sx
            if e2 <= dx: e += dx; y0 += sy
    def mask(s, fn):
        m = Image.new('1', (s.w, s.h), 0); fn(ImageDraw.Draw(m)); return m
    def poly(s, pts, i):
        m = s.mask(lambda d: d.polygon(pts, fill=1))
        for y in range(s.h):
            for x in range(s.w):
                if m.getpixel((x, y)): s.a[y][x] = i
    def ellipse(s, x, y, w, h, i):
        m = s.mask(lambda d: d.ellipse([x, y, x+w-1, y+h-1], fill=1))
        for yy in range(max(0, y), min(s.h, y+h)):
            for xx in range(max(0, x), min(s.w, x+w)):
                if m.getpixel((xx, yy)): s.a[yy][xx] = i
    def stamp(s, o, ox, oy):
        for y in range(o.h):
            for x in range(o.w):
                v = o.a[y][x]
                if v is not None: s.px(ox+x, oy+y, v)
    def outline(s, i=1, diag=False):
        add = []
        nb = [(1, 0), (-1, 0), (0, 1), (0, -1)] + ([(1, 1), (1, -1), (-1, 1), (-1, -1)] if diag else [])
        for y in range(s.h):
            for x in range(s.w):
                if s.a[y][x] is None and any(s.get(x+dx, y+dy) not in (None,) and s.get(x+dx, y+dy) != -1 for dx, dy in nb):
                    add.append((x, y))
        for x, y in add: s.a[y][x] = i
    def remap(s, fn, x0=0, y0=0, x1=None, y1=None):
        x1 = s.w if x1 is None else x1; y1 = s.h if y1 is None else y1
        for y in range(max(0, y0), min(s.h, y1)):
            for x in range(max(0, x0), min(s.w, x1)):
                c = s.a[y][x]
                if c is not None:
                    n = fn(x, y, c)
                    if n is not None: s.a[y][x] = n
    def save(s, path):
        im = Image.new('RGBA', (s.w, s.h), (0, 0, 0, 0))
        for y in range(s.h):
            for x in range(s.w):
                c = s.a[y][x]
                if c: im.putpixel((x, y), RGB[c] + (255,))
        im.save(path)

# Light tints: what each STONE ramp position becomes under a given light (same value, light's hue).
WARM_T = [33, 58, 59, 21, 17, 22, 18, 23, 24]
VIO_T = [2, 3, 4, 5, 7, 8, 9, 9, 10]
BLUE_T = [39, 11, 12, 12, 13, 13, 14, 15, 15]
MOON_T = [2, 3, 4, 5, 5, 53, 53, 54, 10]
CYAN_T = [39, 11, 11, 12, 55, 55, 56, 56, 57]
WARMLIT, VIOLIT, BLUELIT, MOONLIT, CYANLIT = WARM_T, VIO_T, BLUE_T, MOON_T, CYAN_T

def stone_pos(c):
    if c in STONE: return STONE.index(c)
    if c in RAMP_OF:
        r, p = RAMP_OF[c]; return round(p*8/max(1, len(r)-1))
    return None

def light_pool(cv, cx, cy, rin, rout, tint, gain=1.0, ey=0.65, keep=(1,), edge=0.3, soft=False):
    """Banded light: outer band = hue only, mid = +1 value, core = +2. Only the outer edge is dithered."""
    def f(x, y, c):
        if c in keep: return None
        p = stone_pos(c)
        if p is None: return None
        t = 1 - math.hypot(x-cx, (y-cy)/ey)/rout
        if t <= 0: return None
        if t < edge and not dith(x, y, t/edge): return None
        if soft:   # outer band brightens without tint; only the core takes the light's hue
            if t < 0.5: return STONE[min(8, p+1)] if c in STONE else shade(c, 1)
            return tint[min(8, p+(0 if t < 0.8 else 1))] if dith(x, y, min(1, (t-0.5)/0.15)) else STONE[min(8, p+1)] if c in STONE else shade(c, 1)
        k = 1 if t < 0.45 else (2 if t < 0.75 else 3)
        if gain > 1.0 and t > 0.88: k = 4
        return tint[min(8, p+k)]
    cv.remap(f, int(cx-rout-1), int(cy-rout*ey-1), int(cx+rout+2), int(cy+rout*ey+2))

def load_aseprite(path):
    """Decode frames of an indexed .aseprite into index grids (read-only)."""
    d = open(path, 'rb').read()
    _, _, frames, w, h, depth = struct.unpack_from('<IHHHHH', d, 0); tidx = d[28]
    pos = 128; raw = []
    for _ in range(frames):
        fsize, _, oldc, _, _, newc = struct.unpack_from('<IHHH2sI', d, pos); cp = pos+16; cels = []
        for _ in range(newc or oldc):
            csz, ct = struct.unpack_from('<IH', d, cp); b = cp+6
            if ct == 0x2005:
                li, x, y, op, typ = struct.unpack_from('<HhhBH', d, b); c = b+16
                if typ == 2:
                    cw, chh = struct.unpack_from('<HH', d, c); cels.append(('img', x, y, cw, chh, zlib.decompress(d[c+4:cp+csz])))
                elif typ == 1: cels.append(('link', struct.unpack_from('<H', d, c)[0]))
            cp += csz
        raw.append(cels); pos += fsize
    out = []
    for cels in raw:
        cv = Cv(w, h)
        for c in cels:
            if c[0] == 'link': c = next(cc for cc in raw[c[1]] if cc[0] == 'img')
            _, x, y, cw, chh, px = c
            for j in range(chh):
                for i in range(cw):
                    v = px[j*cw+i]
                    if v != tidx: cv.px(x+i, y+j, v)
        out.append(cv)
    return out
