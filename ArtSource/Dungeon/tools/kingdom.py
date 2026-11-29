# Region 01 — The Forgotten Kingdom (exterior). Ground, castle exterior, buildings, props, nature, FX.
# Reuses the approved dungeon modules (paving, barrels, crates, banners, statues, candles, rubble, gate pieces).
import json, os, sys
from dun_seq4 import *

SLATE = [1, 2, 3, 4, 5]          # purple slate roofs
PLASTER = [62, 61, 25]           # aged plaster / limewash
GRASS = [45, 46, 47, 48]
EARTH = [58, 59, 60, 16]

def wrap_px(c, x, y, col, w=32, h=32): c.px(x % w, y % h, col)

# ------------------------------------------------------------------ ground (32x32 metatiles, seamless by wrap)
def cobble_meta(seed, variant='plain'):
    c = Cv(32, 32, 58); rnd = random.Random(seed)
    rows = [(0, 8), (8, 8), (16, 8), (24, 8)]                           # 7px cobbles + 1px joints; 4 courses tile on 32
    for ri, (ry, rh) in enumerate(rows):
        x = rnd.randint(0, 4) + (3 if ri % 2 else 0)
        while x < 32 + 2:
            w = rnd.choice((8, 9, 10, 11)); b = rnd.choice((3, 4, 4, 4, 5))
            if variant == 'broken' and rnd.random() < 0.18: x += w; continue
            for yy in range(rh - 1):
                for xx in range(w - 1):
                    corner = (xx in (0, w - 2)) and (yy in (0, rh - 2))
                    if corner: continue                                   # rounded cobble
                    col = STONE[b]
                    if yy == 0 or (xx == 0 and yy < rh - 2): col = STONE[b + 1]
                    if yy == rh - 2 or xx == w - 2: col = STONE[b - 1]
                    if yy == 1 and xx == 1: col = STONE[min(8, b + 2)]          # one worn highlight per cobble
                    wrap_px(c, x + xx, ry + yy, col)
            x += w
    if variant == 'grass':
        for (x, y) in [(x, y) for y in range(32) for x in range(32) if c.get(x, y) in (58, 59)]:
            if rnd.random() < 0.5: c.px(x, y, 46 if rnd.random() < 0.7 else 47)
        for _ in range(5):
            tx, ty = rnd.randint(2, 29), rnd.randint(3, 29)
            for (dx, dy, col) in ((0, 0, 46), (-1, -1, 47), (1, -1, 47), (0, -2, 48)): wrap_px(c, tx + dx, ty + dy, col)
    if variant == 'puddle':
        cx, cy = rnd.randint(10, 22), rnd.randint(10, 22)
        m = blob(14, 8, seed, 0.2)
        for (a, b) in m:
            edge = any((a + dx, b + dy) not in m for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            c.px(cx - 7 + a, cy - 4 + b, 39 if edge else 11)
        c.hline(cx - 4, cx - 1, cy - 1, 13); c.px(cx - 3, cy - 2, 54)   # moon glint
    return c

def grass_meta(seed, dense=False):
    c = Cv(32, 32, 46); rnd = random.Random(seed)
    for _ in range(5):                                                  # dark hollows
        m = blob(rnd.randint(6, 10), rnd.randint(4, 6), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 45)
    for _ in range(14 if dense else 9):                                 # blade tufts: V of 47, tip 48
        tx, ty = rnd.randint(0, 31), rnd.randint(0, 31)
        for (dx, dy, col) in ((0, 0, 47), (-1, -1, 47), (1, -1, 47), (-1, -2, 48), (1, -2, 48), (0, 1, 45)): wrap_px(c, tx + dx, ty + dy, col)
    for _ in range(3):
        px_, py_ = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, px_, py_, 31); wrap_px(c, px_ + 1, py_, 30); wrap_px(c, px_, py_ - 1, 36)
    return c

def dirt_meta(seed):
    c = Cv(32, 32, 59); rnd = random.Random(seed)
    for _ in range(6):
        m = blob(rnd.randint(5, 9), rnd.randint(3, 5), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 58)
    for _ in range(7):
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); L = rnd.randint(2, 4)
        for i in range(L): wrap_px(c, x + i, y, 60)
    for _ in range(5):
        px_, py_ = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, px_, py_, 31); wrap_px(c, px_ + 1, py_, 30); wrap_px(c, px_, py_ + 1, 58)
    return c

def nine_slice(inner, outer, inverse=False, phase=0.0):
    """48x48: inner pattern in the centre cell, outer around it, jagged 16-periodic boundary. Cut 3x3."""
    out = Cv(48, 48)
    for y in range(48):
        for x in range(48):
            o = outer.get(x % 32, y % 32); i_ = inner.get(x % 32, y % 32)
            ex = (16 - edge_profile(y, phase) <= x < 32 + edge_profile(y, phase + 1))
            ey = (16 - edge_profile(x, phase + 2) <= y < 32 + edge_profile(x, phase + 3))
            inside = ex and ey and (16 <= x < 32 or 16 <= y < 32 or (16 <= x < 32 and 16 <= y < 32))
            inside = inside or (16 <= x < 32 and 16 <= y < 32)
            if inverse: inside = not inside and not (x < 4 or x > 43 or y < 4 or y > 43) and False or (not (16 <= x < 32 and 16 <= y < 32) and not (ex and ey))
            out.px(x, y, i_ if inside else o)
    # lip: lit edge on the inner side, dark contact on the outer
    snap = [row[:] for row in out.a]
    for y in range(1, 47):
        for x in range(48):
            here, below = snap[y][x], snap[y + 1][x]
            if here in GRASS and below not in GRASS: out.px(x, y, 45)
    return out

INNER = ('NE', 'NW', 'SE', 'SW')
def inner_corners(ns, outer):
    """64x16: the four concave-corner cells (outer material with inner bleeding in from two adjacent sides),
    composed from the nine-slice edge cells so the jagged boundary matches the straight edges exactly."""
    cell = {'S': (16, 0), 'N': (16, 32), 'W': (32, 16), 'E': (0, 16)}   # side the inner material is on -> ring cell
    out = Cv(64, 16)
    for k, sides in enumerate(INNER):
        for y in range(16):
            for x in range(16):
                px = None
                for sd in sides:
                    cx, cy = cell[sd][0] + x, cell[sd][1] + y
                    v = ns.get(cx, cy)
                    if v != outer.get(cx % 32, cy % 32): px = v
                if px is None: px = ns.get(cell[sides[0]][0] + x, cell[sides[0]][1] + y)
                out.px(k * 16 + x, y, px)
    return out

# ------------------------------------------------------------------ castle exterior tiles
def castle_face(seed, kind='plain'):
    c = Cv(16, 48)
    ashlar(c, 0, 0, 16, 48, seed, bases=(3, 4), bw=16, bh=8, ao_rows=1)
    rnd = random.Random(seed)
    if kind == 'slit':
        c.rect(6, 14, 4, 16, 1); c.vline(6, 14, 29, STONE[1]); c.vline(10, 14, 29, STONE[6]); c.hline(5, 10, 13, STONE[7]); c.hline(5, 10, 30, STONE[2])
        c.vline(7, 12, 31, 1); c.vline(8, 12, 31, 2)
    if kind == 'ivy':
        for x in range(16):
            L = [10, 18, 6, 22, 14, 9, 25, 12, 7, 20, 16, 11, 24, 8, 15, 19][(x + seed) % 16]
            for y in range(0, L):
                if (x + y) % 3: c.px(x, y, 46 if y < L - 1 else 47)
            c.px(x, L, 45)
        for (x, y) in ((3, 6), (9, 12), (13, 4)): c.px(x, y, 48)
    for y in range(44, 48):
        for x in range(16): c.px(x, y, [STONE[6], STONE[4], STONE[2], STONE[1]][y - 44])
    moss(c, 8, 45, 6, 3, seed, dens=1.4)
    return c

def battlement():
    """Cap row above castle faces: merlons every 16px (8 on, 8 off) seen from the front-top."""
    c = Cv(16, 16, 1)
    for x in range(16):
        merlon = x < 9
        top = 2 if merlon else 9
        for y in range(top, 16):
            col = STONE[5] if y < top + 3 else STONE[4]
            if y == top: col = STONE[7]
            if x in (0, 8) and merlon: col = STONE[2] if x == 8 else STONE[6]
            c.px(x, y, col)
        c.px(x, 15, STONE[1])
    return c

# ------------------------------------------------------------------ buildings
def slate_roof(c, x0, y0, w, h, seed, hole=None):
    rnd = random.Random(seed)
    for y in range(y0, y0 + h):
        r = (y - y0) // 4
        for x in range(x0, x0 + w):
            k = (x + (2 if r % 2 else 0)) % 5
            col = SLATE[2] if k else SLATE[1]
            if (y - y0) % 4 == 0: col = SLATE[3]
            if (y - y0) % 4 == 3: col = SLATE[1]
            if hole and hole(x, y): continue
            c.px(x, y, col)
        if rnd.random() < 0.25:   # a few slipped slates
            sx = rnd.randint(x0 + 2, x0 + w - 4); c.hline(sx, sx + 2, y, SLATE[4] if (y - y0) % 4 == 0 else SLATE[0])
    c.hline(x0, x0 + w - 1, y0, SLATE[4])                     # ridge catch-light
    c.hline(x0 - 1, x0 + w, y0 + h - 1, SLATE[0]); c.hline(x0 - 1, x0 + w, y0 + h, 1)   # eave + shadow

def timber_facade(c, x0, y0, w, h, seed, ruined=False):
    rnd = random.Random(seed)
    c.rect(x0, y0, w, h, PLASTER[1])
    for y in range(y0, y0 + h):
        for x in range(x0, x0 + w):
            if (x * 3 + y * 5 + seed) % 13 == 0: c.px(x, y, PLASTER[0])   # weathered limewash
    for px_ in range(x0, x0 + w, max(10, w // 4)): c.rect(px_, y0, 2, h, 59); c.vline(px_, y0, y0 + h - 1, 60)
    c.rect(x0, y0 + h - 2, w, 2, 59); c.hline(x0, x0 + w - 1, y0, 60); c.hline(x0, x0 + w - 1, y0 + h // 2, 59)
    for px_ in range(x0, x0 + w - 10, max(10, w // 4)):                 # diagonal braces
        c.line(px_ + 2, y0 + h // 2, px_ + 9, y0 + 1, 59)
    if ruined:
        crack(c, x0 + w // 3, y0 + 2, 9, rnd, ramp=[58, 59, 61, 61, 25, 25, 25, 25, 25])

def window(c, x, y, broken=False):
    c.rect(x, y, 8, 9, 1); c.rect(x + 1, y + 1, 6, 7, 2)
    c.vline(x + 4, y + 1, y + 7, 59); c.hline(x + 1, y + 4, x + 6, 59) if False else c.hline(x + 1, x + 6, y + 4, 59)
    c.hline(x - 1, x + 8, y + 9, STONE[6]); c.hline(x - 1, x + 8, y + 10, STONE[2])   # sill
    c.rect(x - 3, y, 3, 9, 60); c.vline(x - 3, y, y + 8, 17)                          # left shutter
    if not broken: c.rect(x + 8, y, 3, 9, 59); c.vline(x + 10, y, y + 8, 58)
    else: c.line(x + 8, y + 8, x + 11, y + 2, 59); c.line(x + 9, y + 8, x + 12, y + 2, 58)

def door(c, x, y, state='closed'):
    c.rect(x - 1, y - 1, 12, 17, STONE[5]); c.hline(x - 1, x + 10, y - 1, STONE[7])
    if state == 'open':
        c.rect(x, y, 10, 16, 1); c.rect(x, y, 3, 16, 59); c.vline(x + 2, y, y + 15, 58)
    elif state == 'boarded':
        c.rect(x, y, 10, 16, 2)
        for by in (y + 3, y + 9): c.rect(x - 1, by, 12, 2, 60); c.hline(x - 1, x + 10, by, 17); c.px(x, by + 1, 32); c.px(x + 9, by + 1, 32)
    else:
        for k in range(10): c.vline(x + k, y, y + 15, (60, 59, 59, 58)[k % 4] if k % 4 else 60)
        c.px(x + 7, y + 8, 51); c.hline(x, x + 9, y + 4, 31); c.hline(x, x + 9, y + 11, 31)

def house(seed, state='ruined', w=64):
    c = Cv(w, 74); rnd = random.Random(seed)
    roof_h, fac_y, fac_h = 34, 40, 26
    # stone base course
    for x in range(0, w, 8):
        stone_block(c, x, 66, 7, 7, rnd.choice((3, 4)), STONE, rnd, STONE[1], pits=False)
    c.hline(0, w - 1, 73, STONE[1])
    timber_facade(c, 0, fac_y, w, fac_h, seed, ruined=state != 'abandoned')
    hole = None
    if state == 'ruined':
        hx, hy = rnd.randint(w // 4, w // 2), rnd.randint(10, 18)
        hm = blob(22, 16, seed, 0.35)
        hole = lambda x, y: (x - hx, y - hy) in hm
    if state != 'collapsed':
        slate_roof(c, 2, 6, w - 4, roof_h, seed, hole)
        if hole:
            for (a, b) in hm:                                               # rafters seen through the hole
                x, y = hx + a, hy + b
                if 6 <= y < 6 + roof_h - 1 and 2 <= x < w - 2:
                    c.px(x, y, 59 if (x - y) % 7 == 0 or (y % 6 == 0) else 1)
            for (a, b) in hm:
                x, y = hx + a, hy + b
                if (a, b - 1) not in hm and 6 <= y < 6 + roof_h and 2 <= x < w - 2: c.px(x, y - 1, SLATE[4])   # broken slate edge
        # chimney
        cx = w - 16
        c.rect(cx, 0, 8, 12, STONE[4]); c.vline(cx, 0, 11, STONE[6]); c.vline(cx + 7, 0, 11, STONE[2]); c.hline(cx, cx + 7, 0, STONE[7]); c.rect(cx + 2, 1, 4, 2, 1)
    else:
        # roof gone: jagged wall tops, dark interior, fallen beams
        c.rect(2, 18, w - 4, 22, 1)
        for x in range(0, w):
            top = 16 + (3 if (x // 5) % 2 else 0) + rnd.randint(0, 2)
            for y in range(top, 40): c.px(x, y, PLASTER[1] if (x < 3 or x > w - 4) else c.get(x, y))
            c.px(x, top, PLASTER[2])
        c.line(6, 22, w - 10, 38, 59); c.line(7, 22, w - 9, 38, 60); c.line(w - 8, 20, 10, 36, 58)
        for k in range(5): stone_block(c, rnd.randint(4, w - 12), rnd.randint(28, 36), 6, 4, 4, STONE, rnd, STONE[1], pits=False)
    window(c, 8, fac_y + 6, broken=state != 'abandoned'); window(c, w - 18, fac_y + 6, broken=state == 'ruined')
    door(c, w // 2 - 5, fac_y + 10, 'open' if state == 'ruined' else ('boarded' if state == 'abandoned' else 'open'))
    # ivy creeping up from the base
    for x in range(0, w):
        L = int(14 * max(0, math.sin((x + seed) * 0.21)) * (1 if x < w // 3 or x > 2 * w // 3 else 0.4))
        for y in range(73 - L, 73):
            if (x + y) % 2 and c.get(x, y) is not None: c.px(x, y, 46 if y > 73 - L + 1 else 47)
    c.outline(1)
    return c

def shrine():
    c = Cv(34, 44)
    box3q(c, 2, 34, 30, 4, 5, STONE, 5, 3)                          # plinth
    for px_ in (4, 26): c.rect(px_, 14, 4, 20, STONE[5]); c.vline(px_, 14, 33, STONE[6]); c.vline(px_ + 3, 14, 33, STONE[2])
    c.rect(8, 16, 18, 18, 2); c.rect(9, 17, 16, 16, 3)               # dark niche
    st = statue_hooded(); c.stamp(sub(st, 2, 0, 12, 18), 11, 15)
    for (x, h) in ((10, 3), (23, 4)):
        for y in range(34 - h, 34): c.px(x, y, 25)
        c.px(x, 33 - h, 52); c.px(x, 32 - h, 19)
    c.poly([(0, 14), (17, 2), (34, 14)], SLATE[2])                   # small pitched roof
    for y in range(3, 14):
        for x in range(34):
            if c.get(x, y) == SLATE[2] and (y % 3 == 0): c.px(x, y, SLATE[3])
    c.line(0, 14, 17, 2, SLATE[4]); c.hline(0, 33, 14, SLATE[0])
    c.rect(15, 0, 4, 3, 51); c.px(16, 0, 19)                         # gilt finial
    moss(c, 6, 38, 6, 3, 4, dens=1.6)
    return finish(c, emis_ids=EMIS)

def well():
    c = Cv(32, 34)
    c.ellipse(2, 18, 28, 14, STONE[4]); c.ellipse(5, 20, 22, 9, 1); c.ellipse(7, 21, 18, 6, 11)
    for x in range(2, 30):
        for y in range(18, 32):
            if c.get(x, y) == STONE[4] and y > 26: c.px(x, y, STONE[3])
            if c.get(x, y) == STONE[4] and y < 21: c.px(x, y, STONE[6])
    for px_ in (3, 27): c.rect(px_, 2, 2, 22, 59); c.vline(px_, 2, 23, 60)
    c.poly([(0, 6), (16, 0), (32, 6), (32, 8), (0, 8)], 60); c.hline(0, 31, 8, 58)
    c.hline(4, 28, 10, 58); c.vline(16, 10, 20, 61); c.rect(14, 20, 5, 4, 59); c.hline(14, 18, 20, 31)
    return finish(c)

def fountain():
    c = Cv(52, 46)
    c.ellipse(1, 26, 50, 18, STONE[5]); c.ellipse(4, 28, 44, 13, STONE[3]); c.ellipse(6, 29, 40, 10, 11)
    for x in range(52):
        for y in range(26, 44):
            v = c.get(x, y)
            if v == STONE[5] and y > 38: c.px(x, y, STONE[4])
            if v == 11 and (x * 3 + y) % 9 == 0: c.px(x, y, 12)
    c.hline(14, 22, 33, 13); c.px(16, 32, 54)
    c.rect(22, 18, 8, 16, STONE[5]); c.vline(22, 18, 33, STONE[6]); c.vline(29, 18, 33, STONE[2])   # pedestal
    ks = ['...LLLL...', '..LSSSSL..', '..LSSSSD..', '.LLSSSSDD.', 'LLSSSSSSDD', 'LS.SSSS.SD', 'L..SSSS..D', '...SSSS...', '..LSSSSD..', '..LS..SD..', '..LS..SD..', '..LL..DD..']
    king = grid_sprite(ks, {'L': STONE[6], 'S': STONE[4], 'D': STONE[2]})   # headless king (crown fell)
    c.stamp(king, 21, 6)
    c.rect(36, 36, 6, 3, 50); c.px(36, 35, 51); c.px(38, 35, 51); c.px(40, 35, 51)   # crown in the basin
    moss(c, 10, 40, 8, 3, 3, dens=1.6); crack(c, 30, 38, 8, random.Random(2))
    return finish(c)

def king_statue():
    c = Cv(26, 50)
    box3q(c, 1, 38, 24, 4, 7, STONE, 5, 3)
    rows = ['.....LLL......', '....LSSSL.....', '...LSKKSSD....', '...LSSSSSD....', '....LSSSD.....', '..LLSSSSSDD...', '.LSSSSSSSSSD..', 'LSSLSSSSSDSSD.', 'LS.LSSSSSD.SD.', 'LS.LSSSSSD....', 'LG.LSSSSSD....',
            '...LSSSSSD....', '...LSSSSSD....', '...LSSSSSD....', '..LSSSSSSSD...', '..LSSSSSSSD...', '..LSS.SSSSD...', '..LSS..SSSD...', '..LSS...SSD...', '.LLSS...SSDD..', '.LSSS...SSSD..']
    st = grid_sprite(rows, {'L': STONE[6], 'S': STONE[4], 'D': STONE[2], 'K': 50, 'G': 51})
    c.stamp(st, 5, 16)
    c.rect(6, 12, 9, 3, 50); c.px(6, 11, 51); c.px(10, 11, 51); c.px(14, 11, 51)       # crown still on
    crack(c, 12, 22, 9, random.Random(5)); moss(c, 6, 44, 5, 3, 7, dens=1.5)
    return finish(c)

def market_stall():
    c = Cv(34, 32)
    for px_ in (2, 30): c.rect(px_, 6, 2, 24, 59); c.vline(px_, 6, 29, 60)
    c.poly([(0, 2), (34, 2), (32, 10), (2, 10)], 27)
    for x in range(0, 34, 6): c.rect(x, 2, 3, 8, 28)
    for k, x in enumerate(range(3, 32, 6)): c.vline(x, 10, 12 + (k % 3) * 2, 27)       # torn fringe
    c.hline(0, 33, 2, 29); c.rect(4, 20, 26, 4, 60); c.hline(4, 29, 20, 17); c.rect(4, 24, 26, 6, 59)
    for (x, col) in ((7, 47), (12, 28), (17, 46), (22, 19)): c.rect(x, 18, 3, 2, col)
    return finish(c)

def cart():
    c = Cv(34, 26)
    c.poly([(2, 8), (30, 6), (32, 16), (4, 18)], 60)
    for y in range(8, 18, 3): c.line(3, y, 31, y - 2, 59)
    c.line(30, 12, 34, 22, 59)
    c.ellipse(4, 14, 11, 11, 59); c.ellipse(6, 16, 7, 7, None); c.ellipse(8, 18, 3, 3, 58)
    for (x, y) in ((20, 22), (24, 23), (27, 21)): c.rect(x, y, 3, 2, 59)               # wheel that broke off
    c.ellipse(20, 17, 10, 6, 58); c.ellipse(22, 18, 6, 3, None)
    return finish(c)

def fence(kind):
    c = Cv(16, 18)
    posts = (1, 13) if kind != 'post' else (7,)
    for px_ in posts: c.rect(px_, 2, 2, 16, 59); c.vline(px_, 2, 17, 60); c.px(px_, 1, 60)
    if kind == 'h':
        for y in (6, 11): c.rect(0, y, 16, 2, 60); c.hline(0, 15, y, 17)
    if kind == 'broken':
        c.rect(0, 6, 9, 2, 60); c.hline(0, 8, 6, 17); c.line(3, 11, 15, 16, 60); c.line(3, 12, 15, 17, 59)
    return finish(c)

def lamp_post():
    c = Cv(14, 42)
    c.rect(6, 12, 2, 28, 31); c.vline(6, 12, 39, 32); c.rect(4, 38, 6, 3, 30); c.hline(4, 9, 38, 32)
    c.hline(3, 10, 11, 32); c.rect(4, 3, 6, 8, 34); c.hline(4, 9, 3, 31)
    c.rect(5, 5, 4, 5, 18); c.rect(6, 6, 2, 3, 19); c.px(6, 6, 20)
    c.poly([(3, 3), (7, 0), (11, 3)], 31)
    return finish(c, emis_ids=EMIS | {18})

def signpost():
    c = Cv(18, 26)
    c.rect(8, 4, 2, 22, 59); c.vline(8, 4, 25, 60)
    c.poly([(1, 5), (14, 4), (17, 7), (14, 10), (1, 10)], 60); c.hline(2, 13, 5, 17); c.hline(3, 11, 7, 58)
    c.poly([(2, 13), (16, 12), (16, 16), (2, 17)], 59); c.hline(4, 13, 14, 58)
    return finish(c)

def castle_tower():
    c = Cv(52, 96); rnd = random.Random(4)
    cx = 26
    for y in range(24, 92):
        for x in range(4, 48):
            t = (x - 4 + 0.5) / 44
            b = 4 + cyl_light(t)
            if (y // 8) % 2 == 0 and (x + 0) % 16 == 0: b = 1
            if (y // 8) % 2 == 1 and (x + 8) % 16 == 0: b = 1
            if y % 8 == 7: b = max(1, b - 2)
            c.px(x, y, STONE[max(1, min(8, b))])
    for (sx, sy) in ((24, 40), (24, 64)):
        c.rect(sx, sy, 4, 12, 1); c.hline(sx - 1, sx + 4, sy - 1, STONE[7]); c.hline(sx - 1, sx + 4, sy + 12, STONE[2])
    for x in range(2, 50):                                               # crenellated, broken crown
        merlon = (x // 6) % 2 == 0 and not (30 < x < 42)
        top = 14 if merlon else 20
        if 30 < x < 42: top = 22 + rnd.randint(0, 3)
        for y in range(top, 26):
            c.px(x, y, STONE[5] if y > top else STONE[7])
    c.ellipse(2, 88, 48, 8, STONE[2])
    moss(c, 12, 88, 10, 5, 3, dens=1.5); moss(c, 40, 30, 6, 6, 8, dens=1.2)
    for x in range(4, 48):                                               # ivy curtain on the left flank
        L = int(30 * max(0, math.sin(x * 0.4 + 1))) if x < 18 else 0
        for y in range(26, 26 + L):
            if (x + y) % 3: c.px(x, y, 46 if y < 25 + L else 47)
    c.outline(1)
    return finish(c)

# ------------------------------------------------------------------ nature (forest reclamation)
def tree(kind, seed):
    rnd = random.Random(seed)
    if kind == 'dead':
        c = Cv(52, 66)
        c.poly([(22, 65), (30, 65), (29, 30), (24, 30)], 59)
        for (x0, y0, x1, y1) in ((26, 32, 8, 10), (26, 28, 42, 6), (27, 40, 46, 26), (25, 44, 6, 30), (14, 20, 4, 12), (36, 14, 48, 10), (20, 16, 22, 2)):
            c.line(x0, y0, x1, y1, 59); c.line(x0 + 1, y0, x1 + 1, y1, 58)
        for y in range(30, 66): c.px(23 + (y % 3 == 0), y, 60); c.px(29, y, 58)
        c.poly([(16, 65), (22, 60), (22, 65)], 59); c.poly([(30, 60), (36, 65), (30, 65)], 59)   # flared roots
        c.outline(1)
        return finish(c)
    c = Cv(68, 84)
    c.poly([(29, 83), (39, 83), (37, 50), (31, 50)], 59)
    for y in range(50, 84): c.px(31, y, 60); c.px(37, y, 58)
    c.poly([(22, 83), (30, 78), (30, 83)], 59); c.poly([(38, 78), (46, 83), (38, 83)], 59)
    clumps = [(34, 26, 18), (18, 34, 14), (50, 34, 14), (24, 16, 12), (44, 14, 12), (34, 44, 14), (12, 46, 10), (56, 46, 10)]
    if kind == 'twisted': clumps = clumps[:5]
    for (cx, cy, r) in clumps:
        for y in range(cy - r, cy + r):
            for x in range(cx - r, cx + r):
                d = math.hypot(x - cx, (y - cy) * 1.1)
                if d < r:
                    lx, ly = x - (cx - r * 0.35), y - (cy - r * 0.35)          # offset light centre (top-left)
                    dl = math.hypot(lx, ly * 1.1) / r
                    col = GRASS[2] if dl < 0.55 else (GRASS[1] if dl < 1.05 else GRASS[0])
                    c.px(x, y, col)
    for (cx, cy, r) in clumps:                                          # moonlit rim + highlight tufts top-left
        for ang in range(205, 295, 3):
            a = math.radians(ang); x = int(cx + (r - 1) * math.cos(a)); y = int(cy + (r - 1) * math.sin(a))
            if c.get(x, y) in GRASS: c.px(x, y, 53 if kind != 'twisted' else 56)
        c.px(cx - r // 2, cy - r // 2, GRASS[3]); c.px(cx - r // 2 + 1, cy - r // 2, GRASS[3])
    if kind == 'twisted':                                               # spectral fungus on the trunk
        for (x, y) in ((32, 60), (36, 66), (31, 72)): c.rect(x, y, 3, 2, 56); c.px(x + 1, y, 57)
    c.outline(1)
    return finish(c, emis_ids=EMIS | ({56} if kind == 'twisted' else set()))

def bush(seed):
    c = Cv(26, 18); rnd = random.Random(seed)
    for (cx, cy, r) in ((8, 10, 7), (17, 9, 8), (12, 6, 5)):
        for y in range(cy - r, cy + r):
            for x in range(cx - r, cx + r):
                if math.hypot(x - cx, y - cy) < r:
                    c.px(x, y, GRASS[2] if x + y < cx + cy - 3 else (GRASS[1] if x + y < cx + cy + 3 else GRASS[0]))
    for (x, y) in ((6, 5), (14, 3), (20, 6)): c.px(x, y, GRASS[3])
    c.outline(1)
    return finish(c)

def log():
    c = Cv(34, 16)
    c.rect(2, 4, 28, 9, 59); c.hline(2, 29, 4, 60); c.hline(2, 29, 5, 60); c.hline(2, 29, 12, 58)
    for x in range(4, 28, 5): c.vline(x, 6, 11, 58)
    c.ellipse(27, 3, 7, 11, 60); c.ellipse(28, 5, 5, 7, 17); c.ellipse(29, 7, 3, 3, 59)
    moss(c, 12, 5, 8, 3, 5, dens=2.0)
    c.outline(1)
    return finish(c)

def rock(seed, w=18, h=13):
    c = Cv(w, h); m = blob(w - 2, h - 2, seed, 0.25)
    for (x, y) in m:
        col = STONE[5] if y < (h - 2) * 0.4 and x < (w - 2) * 0.7 else (STONE[3] if x > (w - 2) * 0.6 or y > (h - 2) * 0.7 else STONE[4])
        c.px(x + 1, y + 1, col)
    moss(c, w // 2, 2, w // 3, 2, seed, dens=1.6)
    c.outline(1)
    return finish(c)

def glow_mushrooms():
    c = Cv(16, 12)
    for (x, y, h) in ((2, 11, 4), (7, 11, 6), (12, 11, 3)):
        c.vline(x + 1, y - h, y, 61)
        c.ellipse(x - 1, y - h - 2, 5, 3, 55); c.px(x, y - h - 2, 57); c.px(x + 1, y - h - 2, 56)
    return finish(c, emis_ids=EMIS | {55, 56})

def ground_decals():
    D = {}
    for k in range(3):                                                   # tall grass tufts
        c = Cv(16, 16); rnd = random.Random(140 + k)
        for _ in range(4):
            tx, ty = rnd.randint(2, 13), rnd.randint(5, 14)
            for i in range(rnd.randint(3, 5)):
                c.px(tx - 1 + i % 3, ty - i, 47 if i < 3 else 48)
            c.px(tx, ty + 1, 45)
        D[f'Kingdom_Tuft{k}'] = c
    for k in range(2):                                                   # glowing ghost-bell flowers
        a, g = Cv(16, 16), Cv(16, 16); rnd = random.Random(160 + k)
        for _ in range(3):
            x, y = rnd.randint(3, 12), rnd.randint(5, 13)
            a.vline(x, y, y + 2, 46); a.px(x, y - 1, 55); a.px(x + 1, y - 1, 55); g.px(x, y - 1, 57); g.px(x + 1, y - 1, 56)
        D[f'Kingdom_GhostBells{k}'] = (a, g)
    c = Cv(16, 16)                                                       # surface roots
    c.line(0, 10, 7, 7, 59); c.line(7, 7, 15, 9, 59); c.line(5, 8, 3, 14, 58); c.line(10, 8, 12, 14, 58)
    for x in range(0, 16, 3): c.px(x, 10 - x // 3, 60) if c.get(x, 10 - x // 3) else None
    D['Kingdom_Roots'] = c
    c = Cv(16, 16)                                                       # fallen leaves
    for (x, y, col) in ((2, 3, 47), (9, 2, 50), (13, 9, 46), (5, 11, 50), (10, 13, 47), (3, 8, 49)): c.px(x, y, col); c.px(x + 1, y, col)
    D['Kingdom_Leaves'] = c
    return D

def wisp_frames():
    out = []
    for f in range(4):
        c = Cv(16, 16)
        cy = 6 + (0, -1, 0, 1)[f]
        c.ellipse(5, cy, 6, 6, 55); c.ellipse(6, cy + 1, 4, 4, 56); c.px(7, cy + 2, 57); c.px(8, cy + 2, 57)
        for k, (x, y) in enumerate(((7, cy + 6), (8, cy + 8), (7, cy + 10))):
            if (k + f) % 2 == 0: c.px(x, y, 56)
        out.append(c)
    return out

def particle_extra():
    return {'Firefly': grid_sprite(['W'], {'W': 48}), 'Firefly_Cyan': grid_sprite(['W'], {'W': 57}), 'Leaf': grid_sprite(['XX'], {'X': 47})}

# ------------------------------------------------------------------ build
def build(out):
    os.makedirs(out, exist_ok=True); man = []
    G = Sheet('Kingdom_Ground', 256, 256, layers=('art', 'emissive'), grid=True)
    for k in range(3): G.add_tiles(f'Kingdom_Cobble{k}', cobble_meta(300 + k), tileCollider='none', group='cobble')
    for nm, v in (('CobbleGrass', 'grass'), ('CobbleBroken', 'broken'), ('CobblePuddle', 'puddle')):
        for k in range(2 if v != 'puddle' else 1): G.add_tiles(f'Kingdom_{nm}{k}', cobble_meta(320 + k * 7 + len(v), v), tileCollider='none', group='cobble_var')
    for k in range(3): G.add_tiles(f'Kingdom_Grass{k}', grass_meta(400 + k, dense=k == 2), tileCollider='none', group='grass')
    for k in range(2): G.add_tiles(f'Kingdom_Dirt{k}', dirt_meta(500 + k), tileCollider='none', group='dirt')
    G.newrow()
    names = lambda p: [[f'{p}_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    G.add_tiles('Kingdom_CobbleToGrass', nine_slice(cobble_meta(300), grass_meta(400)), names=names('Kingdom_CobbleToGrass'), tileCollider='none')
    G.add_tiles('Kingdom_GrassToCobble', nine_slice(grass_meta(400), cobble_meta(300)), names=names('Kingdom_GrassToCobble'), tileCollider='none')
    G.add_tiles('Kingdom_DirtToGrass', nine_slice(dirt_meta(500), grass_meta(401)), names=names('Kingdom_DirtToGrass'), tileCollider='none')
    G.add_tiles('Kingdom_GrassToDirt', nine_slice(grass_meta(401), dirt_meta(500)), names=names('Kingdom_GrassToDirt'), tileCollider='none')
    G.newrow()
    for nm, inner, outer in (('Kingdom_CobbleToGrass', cobble_meta(300), grass_meta(400)), ('Kingdom_DirtToGrass', dirt_meta(500), grass_meta(401))):
        G.add_tiles(nm + '_I', inner_corners(nine_slice(inner, outer), outer), names=[[f'{nm}_I{c}' for c in INNER]], tileCollider='none', group='inner_corner')
    for nm, cv in ground_decals().items():
        if isinstance(cv, tuple): G.add_tiles(nm, cv[0], cv[1], tileCollider='none', group='decal')
        else: G.add_tiles(nm, cv, tileCollider='none', group='decal')
    # castle exterior tiles
    for k, kind in enumerate(('plain', 'plain', 'slit', 'ivy')):
        nm = f'Castle_Face{k}'
        G.add_tiles(nm, castle_face(600 + k, kind), names=[[f'{nm}_U'], [f'{nm}_M'], [f'{nm}_L']], tileCollider='grid', group='castle_face')
    G.add_tiles('Castle_Battlement', battlement(), tileCollider='grid', group='castle_cap')
    # canopy edge tile: dense dark forest that bounds the map
    cn = Cv(16, 16, 1)
    for (cx, cy, r) in ((4, 4, 5), (12, 6, 5), (6, 13, 5), (14, 14, 4), (0, 10, 4), (16, 0, 4), (0, 0, 3)):
        for y in range(-r, r + 1):
            for x in range(-r, r + 1):
                if x * x + y * y <= r * r:
                    cn.px((cx + x) % 16, (cy + y) % 16, 46 if x + y < -r // 2 else 45)
    G.add_tiles('Kingdom_Canopy', cn, tileCollider='grid', group='canopy')
    man.append(G.save(out))

    S = Sheet('Kingdom_Structures', 320, 384, layers=('art', 'emissive'))
    def add(nm, art_emis, **meta):
        art, emis = art_emis if isinstance(art_emis, tuple) else (art_emis, None)
        S.add(nm, art, emis, layer=meta.pop('layer', 'Default'), **meta)
    for nm, st, sd in (('House_Ruined', 'ruined', 1), ('House_Collapsed', 'collapsed', 2), ('House_Abandoned', 'abandoned', 3)):
        add(nm, (house(sd, st), Cv(64, 74)), collider=[60, 30], shadow='Shadow_XL')
    S.newrow()
    add('Castle_Tower', castle_tower(), collider=[44, 20], shadow='Shadow_XL')
    add('Fountain_Ruined', fountain(), collider=[46, 14], shadow='Shadow_XL')
    add('Shrine_Wayside', shrine(), collider=[30, 10], shadow='Shadow_L', light=dict(color='#d88a2c', intensity=0.7, radius=2.5, y=12))
    add('King_Statue', king_statue(), collider=[22, 8], shadow='Shadow_M')
    add('Well', well(), collider=[26, 10], shadow='Shadow_L')
    add('Market_Stall', market_stall(), collider=[30, 8], shadow='Shadow_L')
    add('Cart_Broken', cart(), collider=[28, 8], shadow='Shadow_L')
    add('Lamp_Post', lamp_post(), collider=[6, 4], shadow='Shadow_S', light=dict(color='#ea7424', intensity=0.9, radius=3.5, y=34))
    add('Signpost', signpost(), collider=[6, 4], shadow='Shadow_S')
    for k in ('h', 'broken', 'post'): add(f'Fence_{k.capitalize()}', fence(k), collider=[14 if k != 'post' else 4, 4], shadow='')
    S.newrow()
    for nm, (kind, sd) in (('Tree_Overgrown', ('oak', 1)), ('Tree_Twisted', ('twisted', 3)), ('Tree_Dead', ('dead', 2))):
        light = dict(color='#52c7e0', intensity=0.5, radius=2.0, y=16) if kind == 'twisted' else None
        meta = dict(collider=[10, 6], shadow='Shadow_L')
        if light: meta['light'] = light
        add(nm, tree(kind, sd), **meta)
    add('Bush0', bush(1), collider=[20, 6], shadow='Shadow_M'); add('Bush1', bush(5), collider=[20, 6], shadow='Shadow_M')
    add('Log_Fallen', log(), collider=[28, 8], shadow='Shadow_L')
    add('Rock0', rock(3), collider=[14, 6], shadow='Shadow_S'); add('Rock1', rock(9, 24, 16), collider=[20, 8], shadow='Shadow_M')
    add('Mushrooms_Glow', glow_mushrooms(), light=dict(color='#52c7e0', intensity=0.45, radius=1.6, y=6))
    man.append(S.save(out))

    P = Sheet('Kingdom_Particles', 32, 16)
    for nm, cv in particle_extra().items(): P.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(P.save(out))

    frames = wisp_frames()
    for f, fr in enumerate(frames): fr.save(os.path.join(out, f'Kingdom_Animated_f{f}.png'))
    man.append(dict(name='Kingdom_Animated', w=16, h=16, layers=['art'], frames=4, entries=[
        dict(name='Anim_Wisp', x=0, y=0, w=16, h=16, kind='anim', frames=4, frameMs=[160, 140, 160, 140], pivot=[8, 8], layer='FX', emissive=False,
             light=dict(color='#52c7e0', intensity=0.8, radius=2.5, y=8))]))
    json.dump(man, open(os.path.join(out, 'kingdom_manifest.json'), 'w'), indent=0)
    return man

if __name__ == '__main__':
    m = build(sys.argv[1]); print([(s['name'], s['h'], len(s['entries'])) for s in m])
