# Region 02 — The Hollow Crypt (interior). Hewn-rock walls with loculi and ossuary pieces, grave-slab and catacomb-earth
# floors, burial props, skull candles and violet soul braziers. Style guide: very low ambient, warm candle pools, heavy
# gothic silhouette, ossuary niches, cobwebs, broken sarcophagi; no teal (reserved for the Sunken Sanctum).
# Reuses the dungeon wall-top autotiles (WT_*), AO decals, coffins, sarcophagi, skeletons, webs, roots, candles, statues.
import json, os, sys
from kingdom import *          # nine_slice, inner_corners, INNER, wrap_px, dun_seq4 -> dun_props -> dun_tiles

EMIS_C = EMIS | {9}            # violet soul-flame cores glow too
FACE_ROWS = [(4, 8, True), (12, 9, False), (21, 9, True), (30, 8, False), (38, 6, True)]   # (y, h, full-width course)

# ------------------------------------------------------------------ floors (32x32 metatiles)
def slab_meta(seed, variant='plain'):
    """Long grave slabs laid in two staggered courses, dark joints; some carry a cross and a worn inscription."""
    c = Cv(32, 32, STONE[0]); rnd = random.Random(seed)
    courses = [(0, 16, [32]), (16, 16, [20, 12])]
    for ci, (cy, ch, widths) in enumerate(courses):
        x = rnd.randint(0, 31)
        for k, w in enumerate(widths):
            b = rnd.choice((1, 2, 2))
            skip = variant == 'broken' and ci == 1 and k == 0
            for yy in range(ch - 1):
                for xx in range(w - 1):
                    col = STONE[b]
                    if yy == 0 or xx == 0: col = STONE[b + 1]
                    if yy == ch - 2 or xx == w - 2: col = STONE[b - 1] if b > 1 else 33
                    if skip and 1 < xx < w - 3 and 1 < yy < ch - 3: col = 2 if yy > 3 else 1
                    wrap_px(c, x + xx, cy + yy, col)
            if skip:                                                    # bones glimpsed in the opened grave
                for (dx, dy, col) in ((4, 6, 25), (5, 6, 61), (6, 7, 61), (7, 7, 62), (9, 9, 25), (10, 9, 25), (11, 10, 61), (13, 6, 25), (14, 7, 61)): wrap_px(c, x + dx, cy + dy, col)
            elif w >= 20 and (variant == 'engraved' or rnd.random() < 0.3):
                gx, gy = x + 3, cy + 3
                for yy in range(9): wrap_px(c, gx + 2, gy + yy, STONE[b - 1] if b > 1 else 33)   # cross, cut into the stone
                for xx in range(5): wrap_px(c, gx + xx, gy + 2, STONE[b - 1] if b > 1 else 33)
                for yy in range(9): wrap_px(c, gx + 3, gy + yy, STONE[b + 1])
                for ln in range(3):                                     # worn inscription
                    L = rnd.randint(w // 3, w - 12)
                    for xx in range(L):
                        if (xx * 5 + ln * 3) % 7: wrap_px(c, x + 10 + xx, cy + 4 + ln * 3, STONE[b - 1] if b > 1 else 33)
            if variant == 'cracked' and w >= 20: crack(c, (x + w // 2) % 32, cy + 2, 11, rnd)
            x += w
    return c

def earth_meta(seed, bones=False):
    c = Cv(32, 32, STONE[1]); rnd = random.Random(seed)
    for _ in range(6):
        m = blob(rnd.randint(6, 10), rnd.randint(3, 5), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 58)
    for _ in range(4):
        m = blob(rnd.randint(4, 7), rnd.randint(2, 4), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 33)
    for _ in range(9):                                                  # pebbles, lit top-left
        px_, py_ = rnd.randint(0, 31), rnd.randint(0, 31)
        wrap_px(c, px_, py_, 30); wrap_px(c, px_ + 1, py_, 35); wrap_px(c, px_, py_ - 1, 31); wrap_px(c, px_ + 1, py_ + 1, 33)
    for _ in range(4 if bones else 1):                                  # bone fragments
        px_, py_ = rnd.randint(0, 31), rnd.randint(0, 31); L = rnd.randint(2, 4)
        for i in range(L): wrap_px(c, px_ + i, py_, 61 if i else 25)
        wrap_px(c, px_ + L, py_, 62); wrap_px(c, px_, py_ + 1, 33)
    return c

# ------------------------------------------------------------------ hewn-rock wall faces (16x48: rows U, M, L)
def rock_strip(c, seed, x0=0, w=16):
    """Hewn bedrock. Course lines meet the column edges at fixed heights (any two columns join) but wave in between;
    each block is chiselled into a lit upper-left facet and a shadowed lower-right one."""
    rnd = random.Random(seed)
    bounds = [4, 13, 22, 31, 38, 44]
    amp = [0] + [rnd.choice((-2, -1, 1, 2)) for _ in bounds[1:-1]] + [0]
    def yb(i, x): return bounds[i] + round(amp[i] * math.sin(math.pi * x / (w - 1)))
    for i in range(len(bounds) - 1):
        split = None if i % 2 == 0 else 7 + rnd.choice((-1, 0, 1))
        blocks = [(0, w - 1)] if split is None else [(0, split - 1), (split, w - 1)]
        for (sx, ex) in blocks:
            b = rnd.choice((2, 2, 3)) if split is None else 2
            for x in range(sx, ex + 1):
                top, bot = yb(i, x), yb(i + 1, x) - 1
                for y in range(top, bot + 1):
                    u = (x - sx) / max(1, ex - sx); v = (y - top) / max(1, bot - top)
                    col = STONE[b + 1] if u + v < 0.7 else (STONE[b - 1] if u + v > 1.55 else STONE[b])
                    if y == top: col = STONE[b + 1]
                    if y == bot: col = STONE[0]
                    if x == ex and split is not None and sx == 0: col = STONE[0]   # vertical joint of a split course
                    c.px(x0 + x, y, col)
            if rnd.random() < 0.6:                                      # chisel scar
                tx, ty = rnd.randint(sx + 2, max(sx + 2, ex - 4)), yb(i, sx + 2) + 3
                c.line(x0 + tx, ty, x0 + tx + 2, ty + 2, STONE[b - 1])
    for y in range(4, 13):                                              # soot under the overhang
        for x in range(x0, x0 + w):
            v = c.get(x, y)
            if v not in (None, STONE[0]) and (y < 8 or (x + y) % 2): c.px(x, y, shade(v, -1))
    for x in range(x0, x0 + w):                                         # overhang lip and debris foot
        c.px(x, 0, STONE[3] if (x + seed) % 5 else STONE[2]); c.px(x, 1, STONE[1]); c.px(x, 2, 33); c.px(x, 3, 1)
        c.px(x, 44, 33); c.px(x, 45, 58 if (x + seed) % 3 else STONE[2]); c.px(x, 46, STONE[1]); c.px(x, 47, 1)
        if (x * 5 + seed) % 7 == 0: c.px(x, 44, 61); c.px(x, 45, 62)

def crypt_face(seed, kind='plain'):
    c = Cv(16, 48); rock_strip(c, seed); rnd = random.Random(seed + 3)
    if kind == 'cracked': crack(c, rnd.randint(4, 10), 6, 26, rnd)
    elif kind == 'roots':
        for (x, L) in ((2, 14), (6, 22), (9, 11), (13, 18)):
            y = 4
            for i in range(L):
                c.px(x, y, 59 if i % 3 else 60); c.px(x + 1, y, 58)
                y += 1; x += (1 if (i + seed) % 7 == 0 else -1 if (i + seed) % 9 == 0 else 0)
    elif kind == 'edgeL':
        for y in range(4, 44): c.px(0, y, 1); c.px(1, y, STONE[4]); c.px(2, y, STONE[3])
    elif kind == 'edgeR':
        for y in range(4, 44): c.px(15, y, 1); c.px(14, y, 33); c.px(13, y, STONE[1])
    return c, None

def loculi():
    """32x48: two burial shelves cut into the rock, a shrouded body above, bones below."""
    c = Cv(32, 48); rock_strip(c, 71, 0, 16); rock_strip(c, 72, 16, 16)
    for (y0, h) in ((7, 12), (24, 11)):
        c.rect(2, y0, 28, h, 1); c.rect(3, y0 + 1, 26, 2, 2)
        c.hline(2, 29, y0 - 1, STONE[1]); c.hline(1, 30, y0 + h, STONE[5]); c.hline(1, 30, y0 + h + 1, STONE[2])   # lit shelf lip
        c.vline(1, y0, y0 + h - 1, STONE[1]); c.vline(30, y0, y0 + h - 1, STONE[4])
    body = ['....oooooooooooooooooo..', '..ooLLLLLLLLLLLLLLLLLLo.', '.oLLLlLLLlLLLlLLLlLLLLlo', 'oLLLLlLLLlLLLlLLLlLLLLLo', 'oMMMMlMMMlMMMlMMMlMMMMMo',
            '.oMMMlMMMlMMMlMMMlMMMMo.', '..oooooooooooooooooooo..']
    c.stamp(grid_sprite(body, {'o': 1, 'L': 25, 'l': 62, 'M': 61}), 4, 11)
    c.stamp(skull_small(), 5, 28)
    for (x, y) in ((13, 32), (20, 31)):
        c.hline(x, x + 6, y, 25); c.hline(x, x + 6, y + 1, 61); c.px(x - 1, y, 25); c.px(x + 7, y + 1, 61)
    c.rect(24, 30, 4, 4, 59); c.hline(24, 27, 30, 60)                  # rotted box of grave goods
    return c, None

def ossuary():
    """32x48: a wall built from skulls and femurs, the region's signature."""
    c = Cv(32, 48); rock_strip(c, 81, 0, 16); rock_strip(c, 82, 16, 16)
    c.rect(2, 5, 28, 39, 1)
    sk = skull_small()
    y, row = 6, 0
    while y < 42:
        if row % 2 == 0:                                                # skull course
            for k, x in enumerate(range(3 if row % 4 == 0 else 6, 28, 6)):
                s = sk if y < 30 else sub(sk, 0, 0, 7, 6)
                c.stamp(s, x - 1, y)
                if y > 26: c.remap(lambda xx, yy, cc: 61 if cc == 25 else (62 if cc == 61 else None), x - 1, y, x + 5, y + 5)   # fades away from the light
            y += 6
        else:                                                           # femur band
            for x in range(2, 30):
                c.px(x, y, 25 if y < 26 else 61); c.px(x, y + 1, 61 if y < 26 else 62)
            for x in range(2, 30, 5): c.px(x, y - 1 if y > 6 else y, 25); c.px(x, y + 2, 62)   # knuckle ends
            y += 3
        row += 1
    for x in range(1, 31): c.px(x, 4, STONE[4]); c.px(x, 5, STONE[2])  # lintel
    c.vline(1, 5, 43, STONE[3]); c.vline(30, 5, 43, STONE[1])
    return c, None

def alcove_skull():
    c = Cv(16, 48); rock_strip(c, 91); e = Cv(16, 48)
    op = arch_mask(10, 18, 8)[0]
    for (a, b) in op: c.px(3 + a, 14 + b, 2 if b > 5 else 1)
    for (a, b) in op:
        if (a - 1, b) not in op: c.px(2 + a, 14 + b, STONE[1])
        if (a + 1, b) not in op: c.px(4 + a, 14 + b, STONE[4])
    c.hline(2, 13, 32, STONE[5]); c.hline(2, 13, 33, STONE[2])
    c.stamp(skull_small(), 4, 26)
    for y in range(28, 32): c.px(11, y, 25); c.px(12, y, 61)
    for (yy, col) in ((27, 52), (26, 19), (25, 20)): e.px(11, yy, col); c.px(11, yy, col)
    for y in range(17, 32):                                             # warm wash inside the niche
        for x in range(4, 13):
            if c.get(x, y) == 2 and dith(x, y, 0.3 if y > 24 else 0.12): c.px(x, y, 21)
    return c, e

def crypt_gate():
    """48x48: pointed arch with an iron portcullis, darkness and faint violet light behind (sealed inner crypt)."""
    c = Cv(48, 48); e = Cv(48, 48)
    for k in range(3): rock_strip(c, 101 + k, k * 16, 16)
    inner = arch_frame(c, 10, 6, 24, 38, 3, seed=5)
    for (x, y) in inner:
        d = (y - 6) / 38
        c.px(x, y, 1 if d < 0.55 else (2 if d < 0.8 else 3))
    for (x, y) in inner:                                                # violet glow pooling at the threshold
        if y > 36 and dith(x, y, 0.35): c.px(x, y, 6)
        if y > 40 and dith(x, y, 0.25): c.px(x, y, 7)
    for (x, y) in ((20, 41), (27, 40), (24, 42)): c.px(x, y, 9); e.px(x, y, 9)
    for x in range(14, 42, 4):                                          # portcullis
        for y in range(6, 44):
            if (x, y) in inner: c.px(x, y, 30); c.px(x + 1, y, 31 if y % 9 else 32)
    for y in (16, 30):
        for x in range(10, 40):
            if (x, y) in inner: c.px(x, y, 30); c.px(x, y - 1, 32)
    for x in range(10, 40):
        if (x, 43) in inner:
            for k in range(4): c.px(x, 43 - k * 0, 31 if x % 4 < 2 else 30)
    return c, e

# ------------------------------------------------------------------ decals (transparent 16x16)
def crypt_decals():
    D = {}
    for k in range(2):
        c = Cv(16, 16); rnd = random.Random(700 + k)
        for _ in range(3):
            x, y, L = rnd.randint(1, 8), rnd.randint(2, 13), rnd.randint(4, 6)
            c.hline(x, x + L, y, 25); c.hline(x + 1, x + L - 1, y + 1, 61); c.px(x - 1, y, 25); c.px(x + L + 1, y + 1, 61)
        if k == 0: c.stamp(skull_small(), 8, 8)
        D[f'Crypt_Bones{k}'] = c
    c = Cv(16, 16)                                                       # melted wax puddles
    for (x, y, w) in ((3, 10, 5), (10, 5, 4), (9, 12, 3)):
        c.hline(x, x + w, y, 61); c.hline(x + 1, x + w - 1, y - 1, 25); c.px(x + w // 2, y - 1, 33)
    D['Crypt_Wax'] = c
    c = Cv(16, 16); rnd = random.Random(720)                             # dried blood
    m = blob(9, 5, 721, 0.35)
    for (a, b) in m: c.px(3 + a, 6 + b, 26)
    for (a, b) in list(m)[::3]: c.px(3 + a, 6 + b, 27)
    c.line(11, 8, 14, 11, 26)
    D['Crypt_Blood'] = c
    c = Cv(16, 16); rnd = random.Random(730)                             # rubble from the ceiling
    for _ in range(5):
        x, y = rnd.randint(1, 12), rnd.randint(2, 12); w = rnd.randint(2, 3)
        c.rect(x, y, w, 2, 30); c.hline(x, x + w - 1, y, 35); c.px(x + w, y + 1, 33)
    D['Crypt_Rubble'] = c
    a, g = Cv(16, 16), Cv(16, 16)                                        # violet sigil scratched into the floor (glows)
    for t in range(0, 360, 20):
        x = 8 + round(5 * math.cos(math.radians(t))); y = 8 + round(4 * math.sin(math.radians(t)))
        a.px(x, y, 7)
    for (x, y) in ((8, 4), (8, 12), (4, 8), (12, 8), (8, 8)): a.px(x, y, 9); g.px(x, y, 9)
    D['Crypt_Sigil'] = (a, g)
    return D

# ------------------------------------------------------------------ props
def bone_pillar():
    c = Cv(16, 52)
    box3q(c, 1, 42, 14, 3, 6, STONE, 4, 2)
    c.rect(2, 8, 12, 34, 1)
    y = 9
    while y < 41:
        for k, x in enumerate((2, 8)):
            c.stamp(skull_small(), x - 1, y)
        c.hline(2, 13, y + 6, 61); c.hline(2, 13, y + 7, 62)
        y += 8
    c.remap(lambda x, y, cc: 61 if (x > 9 and cc == 25) else (62 if (x > 9 and cc == 61) else None))   # round: right side in shadow
    box3q(c, 0, 2, 16, 3, 4, STONE, 5, 3)
    return finish(c)

def bone_heap():
    c = Cv(32, 20)
    m = blob(30, 12, 811, 0.2)
    for (a, b) in m: c.px(1 + a, 7 + b, 62 if b > 6 else 61)
    rnd = random.Random(812)
    for _ in range(9):
        x, y, L = rnd.randint(2, 22), rnd.randint(7, 15), rnd.randint(4, 7)
        c.hline(x, x + L, y, 25); c.hline(x + 1, x + L - 1, y + 1, 61); c.px(x - 1, y, 25); c.px(x + L + 1, y, 61)
    for (x, y) in ((3, 9), (10, 5), (17, 8), (23, 6), (13, 11), (7, 13)): c.stamp(skull_small(), x, y)
    return finish(c)

def bier_shrouded():
    c = Cv(36, 26)
    box3q(c, 1, 10, 34, 7, 8, STONE, 4, 2)
    for x in (6, 17, 28): c.rect(x - 2, 19, 4, 4, STONE[1]); c.hline(x - 2, x + 1, 22, STONE[4])
    body = ['...oooooooooooooooooooooo....', '..oLLLLLLLLLLLLLLLLLLLLLLoo..', '.oLLlLLLLlLLLLlLLLLlLLLLLLLo.', 'oLLLLlLLLLlLLLLlLLLLlLLLLLLLo',
            'oMMMMMlMMMMlMMMMlMMMMlMMMMMMo', '.oMMMMlMMMMlMMMMlMMMMlMMMMMo.', '..oooooooooooooooooooooooooo..']
    c.stamp(grid_sprite(body, {'o': 1, 'L': 25, 'l': 62, 'M': 61}), 3, 4)
    for (x, y) in ((4, 15), (30, 15)): c.px(x, y, 33)
    return finish(c)

def effigy_tomb():
    c = Cv(40, 30)
    box3q(c, 1, 9, 38, 11, 9, STONE, 5, 3)
    for x in range(4, 37, 8):                                           # carved arcade on the front
        op = arch_mask(5, 6, 4)[0]
        for (a, b) in op: c.px(x + a, 22 + b, STONE[1])
    c.hline(2, 37, 20, 50); c.hline(2, 37, 21, 49)                      # gilt band
    knight = ['......oooo..........................', '.....oSSSSo.ooooooooooooooooooooo.....', '....oSLLLSoSSSSSSSSSSSSSSSSSSSSSSoo...',
              '....oSLLLSSSLLLLLLLLGGLLLLLLLLLLLLLSo..', '....oSLLLSoSSSSSSSSSGGSSSSSSSSSSSSSSSo.', '.....oSSSo.oSSSSSSSDDGGDDDDDDDDDDDDDDo.',
              '......ooo...ooooooooooooooooooooooooo..']
    c.stamp(grid_sprite(knight, {'o': 1, 'S': STONE[4], 'L': STONE[6], 'D': STONE[2], 'G': 51}), 0, 9)
    crack(c, 30, 10, 7, random.Random(9))
    return finish(c)

def coffin_stack():
    c = Cv(26, 34)
    for k, (y, x) in enumerate(((24, 1), (14, 2), (4, 1))):
        box3q(c, x, y, 23, 4, 6, WOOD, 2, 1)
        c.hline(x + 2, x + 20, y + 1, WOOD[3] if k != 1 else WOOD[2])
        c.rect(x + 10, y + 5, 3, 3, 50); c.px(x + 11, y + 6, 51)        # brass plate
    c.px(20, 13, 1); c.px(21, 12, 1); c.line(16, 4, 22, 9, 59)          # top coffin split open
    return finish(c)

def reliquary():
    c = Cv(18, 32)
    box3q(c, 1, 20, 16, 4, 7, STONE, 5, 3)
    box3q(c, 3, 9, 12, 3, 8, [49, 49, 50, 51, 19], 3, 1)
    c.rect(6, 13, 6, 4, 2)
    for (x, y, col) in ((8, 14, 8), (9, 14, 9), (8, 15, 9), (9, 15, 10), (7, 15, 7), (10, 14, 7)): c.px(x, y, col)
    c.vline(8, 2, 8, 51); c.vline(9, 2, 8, 50); c.hline(6, 11, 4, 51)  # cross finial
    return finish(c, emis_ids=EMIS_C)

def angel_statue():
    """Kneeling angel, head bowed, wings raised behind it (drawn at 1px, read as a clear silhouette)."""
    rows = ['W...............W...', 'WW..............WW..', 'LWW.....oo.....WWD..', 'LWW....oSSo....WWD..', 'LLWW..oSLSSo..WWDD..', '.LWW..oSSSSo..WWD...',
            '.LLWW..oSSo..WWDD...', '..LWWWoSSSSoWWWD....', '..LLWWSLSSSSWWDD....', '...LLWSLSSSSWDD.....', '....LoSLSSSSSo......', '.....oSLSSSSSo......',
            '.....oSLLSSSSSo.....', '....oSLLSSSSSSo.....', '....oSLSSSSSSSDo....', '...oSLLSSSSSSSDo....', '...oSLSSSSSSSSDDo...', '..oSLLSSSSSSSSSDo...',
            '..oSLSSSSSSSSSSDo...', '.oSLLSSSSSSSSSSDDo..', '.oSLSSSSSSSSSSSSDo..', 'oooooooooooooooooo..']
    st = grid_sprite(rows, {'o': 1, 'S': STONE[3], 'L': STONE[5], 'D': STONE[2], 'W': STONE[6]})
    c = Cv(24, 46)
    box3q(c, 1, 36, 22, 3, 7, STONE, 5, 3)
    c.stamp(st, 2, 14)
    for y in range(18, 21): c.px(11, y, 30)                             # tear streak
    crack(c, 14, 26, 7, random.Random(4)); moss(c, 6, 38, 4, 2, 6, dens=1.2)
    return finish(c)

def grave_cross():
    c = Cv(10, 16)
    c.ellipse(0, 12, 10, 4, 58); c.hline(1, 8, 12, 59)
    c.rect(4, 0, 2, 13, 30); c.vline(4, 0, 12, 32); c.rect(1, 3, 8, 2, 30); c.hline(1, 8, 3, 32)
    return finish(c)

def shroud_remains():
    rows = ['..ooooooooooooooooooooo...', '.oLLLLlLLLLlLLLLlLLLLLLoo.', 'oLLLLLlLLLLlLLLLlLLLLLLLLo', 'oMMMMMlMMMMlMMMMlMMMMMMMMo', '.ooooooooooooooooooooooo..']
    c = Cv(28, 8); c.stamp(grid_sprite(rows, {'o': 1, 'L': 61, 'l': 62, 'M': 62}), 1, 1)
    return finish(c, outline=False)

# ------------------------------------------------------------------ animated (4 frames)
def soul_brazier_frames():
    out = []
    for f in range(4):
        c = Cv(20, 30)
        for (x0, x1) in ((4, 2), (15, 17)): c.line(x0, 17, x1, 29, 30)  # tripod legs
        c.line(10, 19, 10, 29, 30); c.vline(11, 19, 28, 31)
        c.ellipse(2, 13, 16, 7, 30); c.ellipse(3, 13, 14, 4, 1); c.hline(3, 16, 16, 31); c.hline(4, 15, 19, 33)
        lean = (0, 1, 0, -1)[f]; hgt = (11, 12, 10, 12)[f]             # teardrop flame that leans and breathes
        for k in range(hgt):
            y = 15 - k; half = max(0, round(4.5 * math.sin(math.pi * (k + 1) / (hgt + 1)) * (1 - k / (hgt * 1.6))))
            cx = 10 + round(lean * k / hgt * 2)
            for dx in range(-half, half + 1):
                d = abs(dx) / max(1, half)
                col = 6 if d > 0.75 else (7 if d > 0.45 else (8 if k > hgt * 0.55 else 9))
                if half <= 1 and k > hgt * 0.6: col = 8
                c.px(cx + dx, y, col)
            if k < hgt * 0.45 and half >= 2: c.px(cx, y, 10)            # white-hot core
        for (x, y) in (((5 + f) % 7 + 6, 2 + f % 2), ((9 + 2 * f) % 7 + 6, 5 - f % 2)): c.px(x, y, 8)   # loose sparks
        c.outline(1)
        out.append(c)
    return out

def skull_candle_frames():
    out = []
    for f in range(4):
        c = Cv(18, 18)
        for (x, y) in ((0, 11), (6, 12), (11, 11), (4, 7), (9, 7)): c.stamp(skull_small(), x, y)
        for (x, h) in ((3, 6), (8, 9), (13, 5)):
            yb = 9 if x == 8 else 11
            for y in range(yb - h + 1, yb + 1): c.px(x, y, 25); c.px(x + 1, y, 61)
            c.px(x, yb + 1, 25); c.px(x + 1, yb + 2, 25)               # wax runs
            top = yb - h
            sway = (0, 1, 0, -1)[(f + x) % 4]
            c.px(x, top, 52); c.px(x + (sway > 0), top - 1, 19); c.px(x + sway, top - 2, 20)
            if f % 2 == 0: c.px(x + 1, top, 18)
        e = split_emissive(c, EMIS); c.outline(1); c.stamp(e, 0, 0)
        out.append(c)
    return out

def particle_extra():
    return {'Soul_Mote': grid_sprite(['W'], {'W': 9}), 'Ash': grid_sprite(['W'], {'W': 36})}

# ------------------------------------------------------------------ build
def build(out):
    os.makedirs(out, exist_ok=True); man = []
    G = Sheet('Crypt_Ground', 256, 320, layers=('art', 'emissive'), grid=True)
    for k in range(3): G.add_tiles(f'Crypt_Slab{k}', slab_meta(900 + k), tileCollider='none', group='slab')
    for nm, v, n in (('SlabEngraved', 'engraved', 2), ('SlabCracked', 'cracked', 1), ('SlabBroken', 'broken', 1)):
        for k in range(n): G.add_tiles(f'Crypt_{nm}{k}', slab_meta(920 + k * 5 + len(v), v), tileCollider='none', group='slab_var')
    G.add_tiles('Crypt_Earth0', earth_meta(950), tileCollider='none', group='earth')
    G.add_tiles('Crypt_Earth1', earth_meta(951), tileCollider='none', group='earth')
    G.add_tiles('Crypt_EarthBones0', earth_meta(952, bones=True), tileCollider='none', group='earth')
    G.newrow()
    names = lambda p: [[f'{p}_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    ns = nine_slice(slab_meta(900), earth_meta(950))
    G.add_tiles('Crypt_SlabToEarth', ns, names=names('Crypt_SlabToEarth'), tileCollider='none', group='transition')
    G.add_tiles('Crypt_SlabToEarth_I', inner_corners(ns, earth_meta(950)), names=[[f'Crypt_SlabToEarth_I{c}' for c in INNER]], tileCollider='none', group='inner_corner')
    G.newrow()
    for nm, cv in crypt_decals().items():
        if isinstance(cv, tuple): G.add_tiles(nm, cv[0], cv[1], tileCollider='none', group='decal')
        else: G.add_tiles(nm, cv, tileCollider='none', group='decal')
    G.newrow()
    rows3 = lambda p: [[f'{p}_U'], [f'{p}_M'], [f'{p}_L']]
    faces = [('Crypt_Face_Plain0', 'plain', 1), ('Crypt_Face_Plain1', 'plain', 2), ('Crypt_Face_Plain2', 'cracked', 3), ('Crypt_Face_Plain3', 'roots', 4),
             ('Crypt_Face_EdgeL', 'edgeL', 5), ('Crypt_Face_EdgeR', 'edgeR', 6)]
    for nm, kind, sd in faces:
        a, _ = crypt_face(940 + sd, kind); G.add_tiles(nm, a, names=rows3(nm), tileCollider='grid', group='face')
    a, e = alcove_skull(); G.add_tiles('Crypt_Alcove', a, e, names=rows3('Crypt_Alcove'), tileCollider='grid', group='face')
    wide = lambda p, n: [[f'{p}_{r}{i}' for i in range(n)] for r in 'UML']
    for nm, fn, n in (('Crypt_Loculi', loculi, 2), ('Crypt_Ossuary', ossuary, 2), ('Crypt_Gate', crypt_gate, 3)):
        a, e = fn(); G.add_tiles(nm, a, e, names=wide(nm, n), tileCollider='grid', group='face_piece')
    man.append(G.save(out))

    S = Sheet('Crypt_Props', 256, 256, layers=('art', 'emissive'))
    def add(nm, art_emis, **meta):
        art, emis = art_emis
        S.add(nm, art, emis, layer=meta.pop('layer', 'Default'), pivot=meta.pop('pivot', [art.w / 2, 8]), **meta)
    add('Bone_Pillar', bone_pillar(), collider=[12, 7], shadow='Shadow_M')
    add('Bone_Heap', bone_heap(), collider=[26, 8], shadow='Shadow_L')
    add('Bier_Shrouded', bier_shrouded(), collider=[32, 10], shadow='Shadow_L')
    add('Effigy_Tomb', effigy_tomb(), collider=[36, 12], shadow='Shadow_XL')
    add('Reliquary', reliquary(), collider=[14, 6], shadow='Shadow_M', light=dict(color='#9a5fd6', intensity=0.6, radius=2.2, y=15))
    add('Angel_Statue', angel_statue(), collider=[16, 7], shadow='Shadow_M')
    add('Grave_Cross', grave_cross(), collider=[4, 4], shadow='Shadow_S')
    sr = shroud_remains(); add('Shroud_Remains', sr, layer='GroundDecor', pivot=[sr[0].w / 2, sr[0].h / 2])
    man.append(S.save(out))

    P = Sheet('Crypt_Particles', 16, 16)
    for nm, cv in particle_extra().items(): P.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(P.save(out))

    FW, FH = 40, 30                                                     # one frame block holds both anims
    braz, cand = soul_brazier_frames(), skull_candle_frames()
    art, glow = Cv(FW * 4, FH), Cv(FW * 4, FH)
    for f in range(4):
        for (cv, x0, y0) in ((braz[f], 0, 0), (cand[f], 22, FH - 18)):
            e = split_emissive(cv, EMIS_C)
            art.stamp(cv, f * FW + x0, y0); glow.stamp(e, f * FW + x0, y0)
    art.save(os.path.join(out, 'Crypt_Animated_art.png')); glow.save(os.path.join(out, 'Crypt_Animated_emissive.png'))
    man.append(dict(name='Crypt_Animated', w=FW * 4, h=FH, layers=['art', 'emissive'], frames=4, frameWidth=FW, entries=[
        dict(name='Anim_SoulBrazier', x=0, y=0, w=20, h=30, kind='anim', frames=4, frameMs=[140, 110, 150, 120], pivot=[10, 8], layer='Default',
             emissive=True, collider=[12, 6], shadow='Shadow_M', light=dict(color='#9a5fd6', intensity=1.0, radius=4.2, y=20)),
        dict(name='Anim_SkullCandles', x=22, y=FH - 18, w=18, h=18, kind='anim', frames=4, frameMs=[160, 130, 170, 120], pivot=[9, 6], layer='Default',
             emissive=True, collider=[14, 5], shadow='Shadow_S', light=dict(color='#d88a2c', intensity=0.85, radius=3.3, y=12))]))
    json.dump(man, open(os.path.join(out, 'crypt_manifest.json'), 'w'), indent=0)
    return man

if __name__ == '__main__':
    m = build(sys.argv[1]); print([(s['name'], s['h'], len(s['entries'])) for s in m])
