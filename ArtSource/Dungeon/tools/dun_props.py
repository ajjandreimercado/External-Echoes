# Architecture, props, magical objects and animated sprites for the Castle Ruins dungeon (Sequence 3)
from dun_tiles import *

EMIS = {19, 20, 52, 10, 57}   # flame cores, magic cores: split into the unlit layer
CLAY = [59, 16, 17, 22]
OLIVE = [45, 46, 47, 48]

def box3q(c, x, y, w, top_h, front_h, ramp, tb, fb):
    """3/4-view block: lit top face, darker front face, darkest bottom row."""
    c.rect(x, y, w, top_h, ramp[tb]); c.hline(x, x+w-1, y, ramp[min(len(ramp)-1, tb+1)]); c.vline(x, y, y+top_h-1, ramp[min(len(ramp)-1, tb+1)])
    c.rect(x, y+top_h, w, front_h, ramp[fb]); c.hline(x, x+w-1, y+top_h, ramp[max(0, fb-1)] if fb > 0 else ramp[0])
    c.hline(x, x+w-1, y+top_h+front_h-1, ramp[max(0, fb-1)])
    c.vline(x+w-1, y+top_h, y+top_h+front_h-1, ramp[max(0, fb-1)])

def planks_h(c, x, y, w, h, seed, ramp=WOOD):
    rnd = random.Random(seed)
    for r in range(0, h, 3):
        b = rnd.choice([1, 2, 2]); c.rect(x, y+r, w, min(3, h-r), ramp[b])
        c.hline(x, x+w-1, y+r, ramp[b+1] if r else ramp[3])
        if r+2 < h: c.hline(x+rnd.randint(1, 4), x+rnd.randint(w//2, w-2), y+r+2 if r+2 < h else y+r, ramp[b-1])
        jx = x + rnd.randint(5, w-6); c.vline(jx, y+r, min(y+h-1, y+r+2), ramp[0])

def finish(c, outline=True, emis_ids=EMIS):
    if outline:
        # flames should not get a black outline: lift them out, outline, put them back
        e = split_emissive(c, emis_ids); c.outline(1); c.stamp(e, 0, 0)
    e = split_emissive(c, emis_ids)
    return c, e

def flame(c, x, y, big=False):
    if big:
        for (dx, dy, col) in ((0, 0, 52), (1, 0, 52), (-1, 0, 16), (2, 0, 16), (0, -1, 18), (1, -1, 19), (0, -2, 19), (1, -2, 20), (1, -3, 20), (0, -3, 19), (0, -4, 20)):
            c.px(x+dx, y+dy, col)
    else:
        put_flame(c, x, y)

# ------------------------------------------------------------------ furniture
def desk():
    c = Cv(32, 28)
    box3q(c, 1, 2, 30, 10, 12, WOOD, 2, 1); planks_h(c, 1, 3, 30, 9, 3)
    for dx in (3, 17):   # drawers
        c.rect(dx, 15, 12, 6, 59); c.hline(dx, dx+11, 15, 60); c.hline(dx, dx+11, 20, 58); c.vline(dx+11, 15, 20, 58)
        c.rect(dx+5, 17, 2, 2, 51); c.px(dx+5, 17, 19)
    for lx in (1, 28): c.rect(lx, 24, 3, 4, 59); c.vline(lx, 24, 27, 60)
    c.rect(4, 3, 11, 6, 25); c.vline(9, 3, 8, 61); c.vline(15, 4, 8, 62); c.hline(4, 14, 8, 61)   # open book
    for yy in (4, 6): c.hline(5, 8, yy, 62); c.hline(10, 13, yy, 62)
    c.rect(18, 5, 3, 3, 1); c.px(18, 5, 31); c.line(20, 4, 23, 1, 25); c.px(23, 1, 61)          # inkwell + quill
    c.rect(26, 4, 2, 5, 25); c.vline(27, 4, 8, 61); flame(c, 26, 3)                                   # candle
    return finish(c)

def table():
    c = Cv(32, 24)
    box3q(c, 0, 2, 32, 9, 3, WOOD, 2, 1); planks_h(c, 0, 3, 32, 8, 8)
    for lx in (2, 27): c.rect(lx, 14, 3, 10, 59); c.vline(lx, 14, 23, 60)
    for lx in (6, 23): c.rect(lx, 14, 2, 6, 58)
    c.rect(4, 4, 7, 5, 25); c.hline(5, 9, 5, 62); c.hline(5, 8, 7, 62); c.px(10, 8, 61)            # letter
    c.stamp(lathe([2, 2, 1.5, 0.5, 0.5, 1.5], GOLD, lo=1), 17, 0)                                  # goblet
    c.ellipse(24, 5, 6, 4, 22); c.ellipse(25, 5, 4, 2, 23)                                           # bread / bowl
    return finish(c)

def chair_front():
    c = Cv(16, 20)
    c.rect(3, 0, 10, 9, 59); c.hline(3, 12, 0, 17); c.vline(3, 0, 8, 60)
    for sx in (5, 8, 11): c.vline(sx, 2, 8, 58)
    c.rect(2, 9, 12, 5, 60); c.hline(2, 13, 9, 17); c.hline(2, 13, 13, 58)
    for lx in (2, 12): c.rect(lx, 14, 2, 6, 59)
    return finish(c)

def chair_toppled():
    c = Cv(20, 14)
    c.rect(1, 6, 13, 4, 60); c.hline(1, 13, 6, 17); c.hline(1, 13, 9, 58)
    c.rect(13, 0, 4, 12, 59); c.vline(13, 0, 11, 60)
    for lx in (2, 9): c.rect(lx, 10, 2, 4, 59)
    c.line(3, 6, 1, 2, 59); c.line(9, 6, 8, 2, 59)
    return finish(c)

def bookshelf(ruined=False):
    c = Cv(32, 42); rnd = random.Random(12 + ruined)
    c.rect(0, 2, 32, 40, 59); c.rect(3, 6, 26, 33, 58)
    c.rect(0, 0, 32, 4, 60); c.hline(0, 31, 0, 17); c.hline(0, 31, 3, 58)
    c.vline(0, 2, 41, 60); c.vline(31, 2, 41, 58); c.vline(2, 4, 39, 58); c.vline(29, 4, 39, 60)
    cols = [(27, 28), (12, 13), (6, 7), (46, 47), (49, 50), (26, 27), (3, 4)]
    for si, sy in enumerate((6, 15, 24, 33)):
        x = 3
        while x < 28:
            bw = rnd.choice([2, 2, 3]); bh = rnd.randint(5, 7); b, hi = rnd.choice(cols)
            gap = rnd.random() < (0.35 if ruined else 0.08)
            if gap: x += rnd.choice([2, 3]); continue
            if ruined and rnd.random() < 0.15 and x < 25:   # leaning book
                c.line(x, sy+7, x+3, sy+8-bh, b); c.line(x+1, sy+7, x+4, sy+8-bh, hi); x += 4; continue
            c.rect(x, sy+8-bh, bw, bh, b); c.vline(x, sy+8-bh, sy+7, hi); c.px(x+bw-1, sy+9-bh, 51)
            x += bw
        c.hline(2, 29, sy+8, 60); c.hline(2, 29, sy+9 if sy+9 < 42 else sy+8, 58)
    if ruined:
        for k in range(5): c.px(4+k, 7+k, 53); c.px(4, 7+k, 53) if k < 4 else None
    return finish(c)

def cabinet(open_=False):
    c = Cv(16, 34)
    c.rect(0, 0, 16, 4, 60); c.hline(0, 15, 0, 17); c.hline(0, 15, 3, 58)
    c.rect(1, 4, 14, 28, 59); c.rect(0, 32, 16, 2, 58)
    if not open_:
        for dx in (2, 8):
            c.rect(dx, 6, 6, 24, 60); c.hline(dx, dx+5, 6, 17); c.vline(dx+5, 6, 29, 58)
            c.rect(dx+1, 9, 4, 8, 59); c.rect(dx+1, 19, 4, 8, 59)
        c.px(7, 17, 51); c.px(8, 17, 51); c.px(7, 18, 49)
        for hy in (8, 26): c.px(2, hy, 31); c.px(13, hy, 31)
    else:
        c.rect(3, 6, 10, 24, 2)
        for sy in (13, 21, 29): c.hline(3, 12, sy, 60)
        for (x, y, b) in ((4, 9, (12, 13)), (7, 10, (28, 29)), (10, 9, (46, 47)), (5, 17, (15, 57)), (9, 18, (19, 20)), (4, 25, (61, 25))):
            c.rect(x, y, 2, 4, b[0]); c.px(x, y, b[1])
        c.rect(0, 6, 2, 24, 60); c.rect(14, 6, 2, 24, 60)
    return finish(c)

# ------------------------------------------------------------------ dungeon objects
def barrel(broken=False):
    if broken:
        c = Cv(20, 12)
        for k, (x0, y0, x1, y1) in enumerate(((2, 10, 8, 2), (5, 11, 13, 4), (9, 10, 18, 6), (12, 11, 18, 10))):
            c.line(x0, y0, x1, y1, 60 if k % 2 else 59); c.line(x0+1, y0, x1+1, y1, 58)
        c.ellipse(6, 7, 10, 4, 31); c.ellipse(7, 8, 8, 2, None)
        return finish(c)
    prof = [5, 6, 6.5, 7, 7, 7.5, 7.5, 7.5, 7.5, 7.5, 7.5, 7, 7, 6.5, 6, 5.5]
    br = lathe(prof, [58, 59, 60, 17], lo=1, outline=0)
    for y in range(br.h):
        for x in range(br.w):
            v = br.get(x, y)
            if v is not None and x % 3 == 0 and y not in (4, 5, 12, 13): br.px(x, y, shade(v, -1))
    for y, cl in ((4, 32), (5, 30), (12, 32), (13, 30)):
        for x in range(br.w):
            if br.get(x, y) is not None: br.px(x, y, cl if x < br.w*0.7 else 34)
    br.ellipse(3, 0, br.w-6, 4, 60); br.ellipse(5, 1, br.w-10, 2, 59)
    return finish(br)

def crate(kind='closed'):
    if kind == 'broken':
        c = Cv(20, 12)
        for (x, y, L, a) in ((1, 8, 12, 0), (6, 3, 12, 1), (3, 5, 8, 2)):
            if a == 2: c.line(x, y, x+L, y-3, 60); c.line(x, y+1, x+L, y-2, 59)
            else: c.rect(x, y, L, 3, 59); c.hline(x, x+L-1, y, 60); c.hline(x, x+L-1, y+2, 58)
        c.px(5, 9, 31); c.px(14, 4, 31)
        return finish(c)
    def one(c, ox, oy, s=16):
        c.rect(ox, oy, s, s, 60); c.hline(ox, ox+s-1, oy, 17); c.vline(ox, oy, oy+s-1, 17)
        c.hline(ox, ox+s-1, oy+s-1, 58); c.vline(ox+s-1, oy, oy+s-1, 59); c.rect(ox+2, oy+2, s-4, s-4, 59)
        for yy in range(oy+5, oy+s-2, 4): c.hline(ox+2, ox+s-3, yy, 58)
        for k in range(s-4): c.px(ox+2+k, oy+s-3-k, 60); c.px(ox+3+k, oy+s-3-k, 60) if k < s-5 else None
        for (a, b) in ((0, 0), (s-2, 0), (0, s-2), (s-2, s-2)): c.rect(ox+a, oy+b, 2, 2, 31); c.px(ox+a, oy+b, 37)
    if kind == 'stack':
        c = Cv(18, 30); one(c, 1, 13); one(c, 3, 1, 12); return finish(c)
    c = Cv(18, 18); one(c, 1, 1); return finish(c)

def cage(occupied=True):
    c = Cv(26, 36)
    c.ellipse(1, 29, 24, 7, 30); c.ellipse(3, 30, 20, 4, 33)
    if occupied:
        s = skeleton_sitting_art(); c.stamp(s, 5, 15)
    for i, x in enumerate(range(2, 25, 4)):
        top = 6 + abs(12 - x)//3
        c.vline(x, top, 31, 31); c.vline(x+1, top, 31, 34) if x < 24 else None
    for x in range(2, 25): c.px(x, 6 + abs(12-x)//3, 32)
    c.hline(1, 24, 18, 32); c.hline(1, 24, 19, 34)
    c.ellipse(10, 0, 6, 6, 31); c.ellipse(11, 1, 4, 4, None)
    c.vline(13, 5, 8, 31)
    return finish(c)

def chain_wall(n=10):
    c = Cv(7, n*3+6)
    c.ellipse(1, 0, 5, 5, 31); c.ellipse(2, 1, 3, 3, None)
    for k in range(n):
        y = 4 + k*3
        if k % 2 == 0: c.vline(2, y+1, y+2, 32); c.vline(4, y+1, y+2, 30); c.px(3, y, 37); c.px(3, y+3, 30)
        else: c.vline(3, y, y+3, 31); c.px(3, y, 32)
    return finish(c)

def shackles():
    c = Cv(18, 8)
    for (x, y) in ((2, 3), (12, 2)): c.ellipse(x, y, 5, 4, 31); c.ellipse(x+1, y+1, 3, 2, None); c.px(x+1, y, 37)
    for k in range(6): c.px(6+k, 4 + (k % 2), 31 if k % 2 else 32)
    return finish(c)

def weapon_rack():
    c = Cv(32, 30)
    c.rect(1, 26, 30, 3, 59); c.hline(1, 30, 26, 60)
    for x in (2, 28): c.rect(x, 6, 2, 21, 59); c.vline(x, 6, 26, 60)
    c.rect(2, 10, 28, 2, 60); c.hline(2, 29, 11, 58)
    c.vline(9, 1, 25, 15); c.vline(10, 1, 25, 13); c.hline(7, 12, 19, 51); c.rect(9, 20, 2, 4, 59); c.px(9, 0, 25)   # sword
    c.vline(16, 3, 26, 60); c.vline(17, 3, 26, 59); c.poly([(15, 3), (18, 3), (16.5, -1)], 14); c.px(16, 0, 25)        # spear
    c.vline(23, 5, 26, 60); c.vline(24, 5, 26, 59); c.poly([(25, 4), (29, 2), (29, 10), (25, 8)], 13); c.vline(29, 2, 10, 15)  # axe
    return finish(c)

def armor_pile(kind=0):
    c = Cv(20, 14)
    if kind == 0:
        c.ellipse(1, 4, 10, 9, 13); c.ellipse(2, 5, 6, 5, 14); c.hline(3, 9, 9, 1); c.px(3, 6, 25)                    # helm
        c.poly([(10, 6), (18, 6), (19, 12), (9, 12)], 12); c.poly([(11, 7), (14, 7), (13, 11), (10, 11)], 13); c.px(12, 8, 15)  # breastplate
        c.rect(16, 11, 3, 2, 31)
    else:
        c.poly([(1, 2), (11, 2), (11, 8), (6, 13), (1, 8)], 27); c.poly([(2, 3), (6, 3), (6, 11), (2, 8)], 28)
        for (x, y) in ((1, 2), (11, 2), (6, 13)): c.px(x, y, 51)
        c.line(9, 11, 19, 6, 14); c.line(9, 12, 19, 7, 12); c.rect(8, 11, 2, 2, 50)
    return finish(c)

def skeleton_lying():
    rows = ['..........ooo.....oo.....', '.oooo...ooWWWo..ooWWo....', 'oWWWwoooWWWWWWooWWWWo....', 'oWkWkoWWWsWWWsWWWWWWWoooo.',
            'oWWWsoooWsWsWsWoooooWWWWWo', '.oWso...oWWWWWo.....ooooo.', '..oo.....ooooo..oo.......', '..........oWWo..oWWoo....', '..........oWWo...oWWWo...',
            '...........oo.....ooo....']
    return finish(grid_sprite(rows, {'o': 1, 'W': 25, 'w': 61, 's': 62, 'k': 2}))

def skeleton_sitting_art():
    rows = ['....ooooo.......', '...oWWWWwo......', '...oWkWkso......', '...oWWWWso......', '....oWsso.......', '...ooWWWoo......', '..oWsWsWsWo.....',
            '.oWoWsWsWoWo....', '.oWooWWWooWo....', '.oo.oWWWo.oo....', '...ooWWWWoooo...', '..oWWWooWWWWo...', '..oWo....oWWo...', '..oWo.....ooo...', '..ooo...........']
    return grid_sprite(rows, {'o': 1, 'W': 25, 'w': 61, 's': 62, 'k': 2})

def skeleton_sitting(): return finish(skeleton_sitting_art(), outline=False)

def skull_pile():
    c = Cv(18, 14)
    for (x, y) in ((1, 6), (6, 7), (11, 6), (4, 2), (9, 2)):
        c.stamp(skull_small(), x, y)
    return finish(c, outline=False)

def coffin(open_=False):
    c = Cv(18, 34)
    pts = [(4, 0), (13, 0), (17, 9), (13, 33), (4, 33), (0, 9)]
    c.poly(pts, 59); c.poly([(5, 1), (12, 1), (15, 9), (12, 31), (5, 31), (2, 9)], 60 if not open_ else 2)
    if not open_:
        c.poly([(6, 2), (11, 2), (14, 9), (11, 30), (6, 30), (3, 9)], 59)
        c.vline(8, 7, 22, 51); c.vline(9, 7, 22, 50); c.hline(5, 12, 11, 51); c.hline(5, 12, 12, 50)
        c.line(5, 2, 2, 9, 60)
    else:
        s = grid_sprite(['..ooo..', '.oWWWo.', '.oWkWo.', '..oWo..', '.oWWWo.', 'oWsWsWo', '.oWWWo.', '..oWo..', '..oWo..', '.oWoWo.', '.oW.Wo.', '.oW.Wo.', '.oo.oo.'],
                        {'o': 1, 'W': 25, 's': 62, 'k': 2})
        c.stamp(s, 5, 6)
    return finish(c)

def sarcophagus(broken=False):
    c = Cv(34, 24)
    box3q(c, 1, 2, 32, 12, 8, STONE, 5, 3)
    for x in (5, 13, 21, 29):   # carved front panels
        c.rect(x-2, 16, 4, 4, STONE[2]); c.hline(x-2, x+1, 19, STONE[5])
    ef = grid_sprite(['..LLL......................', '.LSSSL.LLLLLLLLLLLLLLLL....', '.LSSSLLSSSSSSSSSSSSSSSSL...', '.LSSSL.LLLLLSSSSSLLLLLLL...', '..LLL......LLLLL..........'],
                     {'L': STONE[6], 'S': STONE[4]})
    c.stamp(ef, 4, 5)
    if broken:
        for y in range(2, 14):
            x = 18 + (y % 3)
            for xx in range(x, x+2): c.px(xx, y, 1)
        c.remap(lambda x, y, cc: shade(cc, -1) if x > 20 and cc in STONE else None, 21, 2, 33, 14)
        c.rect(22, 0, 8, 3, STONE[5]); c.hline(22, 29, 0, STONE[7])
    return finish(c)

def tombstone(kind=0):
    c = Cv(16, 20)
    c.rect(1, 16, 14, 4, STONE[3]); c.hline(1, 14, 16, STONE[5])
    if kind == 0:
        c.ellipse(3, 0, 10, 8, STONE[5]); c.rect(3, 4, 10, 13, STONE[5]); c.vline(3, 2, 16, STONE[6]); c.vline(12, 4, 16, STONE[3])
        for y in (6, 9, 12): c.hline(5, 10, y, STONE[2])
    elif kind == 1:
        c.rect(6, 0, 4, 17, STONE[5]); c.rect(2, 4, 12, 4, STONE[5]); c.vline(6, 0, 16, STONE[6]); c.hline(2, 13, 4, STONE[6])
        c.vline(9, 1, 16, STONE[3]); c.hline(3, 13, 7, STONE[3])
    else:
        c.poly([(3, 7), (8, 5), (12, 8), (12, 17), (3, 17)], STONE[4]); c.vline(3, 7, 16, STONE[6])
        c.rect(10, 15, 5, 3, STONE[4])
    moss(c, 4, 16, 4, 2, kind, dens=1.5)
    return finish(c)

# ------------------------------------------------------------------ decoration
def torch_unlit():
    c = Cv(12, 16)
    c.rect(4, 8, 4, 2, 31); c.rect(5, 10, 2, 6, 30); c.hline(3, 8, 8, 32)
    c.rect(4, 3, 4, 5, 58); c.px(5, 2, 1); c.px(6, 3, 33)
    return finish(c)

def banner(torn=False):
    c = Cv(16, 34)
    c.hline(0, 15, 1, 50); c.hline(0, 15, 2, 49); c.px(0, 1, 51); c.px(15, 1, 51)
    body = [(2, 3), (13, 3), (13, 30), (7.5, 25), (2, 30)]
    c.poly(body, 27); c.poly([(3, 4), (6, 4), (6, 27), (3, 29)], 28)
    for y in range(3, 30): c.px(2, y, 51) if c.get(2, y) else None; c.px(13, y, 50) if c.get(13, y) else None
    crown = ['X.X.X', 'XXXXX', 'XXXXX']
    for j, r in enumerate(crown):
        for i, ch in enumerate(r):
            if ch == 'X': c.px(6+i, 10+j, 51 if j == 0 else 50)
    c.px(8, 15, 51); c.vline(8, 16, 19, 50)
    if torn:
        for (x, y) in ((4, 18), (10, 22), (5, 26), (11, 12)):
            c.ellipse(x, y, 3, 3, None)
        c.remap(lambda x, y, cc: shade(cc, -1) if cc in (27, 28) else None)
    return finish(c)

def statue_sentinel():
    rows = ['......oooo......', '.....oLLSSo.....', '....oLLSSSDo....', '....oLkkkkDo....', '....oLSSSSDo....', '.....oSSSDo.....', '...ooLSSSSDoo...',
            '..oLLLSSSSSDDo..', '.oLLSSSSSSSSDDo.', '.oLSSoLSSoSSSDo.', '.oLSSoLGGoSSSDo.', '.oLSSSoGGoSSSDo.', '..oSSSoGGoSSDo..', '..oLSSSGGSSSDo..',
            '..oLSSSSSSSSDo..', '..oLSSSSSSSSDo..', '..oLSSSSSSSSDo..', '..oLSSSoSSSSDo..', '..oLSSSoSSSSDo..', '..oLSSSoSSSSDo..', '..oLSSoooSSSDo..',
            '..oLSSo.oSSSDo..', '.ooLSSo.oSSSDoo.', '.oLLLSo.oSSSDDo.', 'oooooooooooooooo', 'oLLLLLLLLLLLLLSo', 'oSSSSSSSSSSSSSDo', 'oSSSSSSSSSSSSSDo',
            'oDDDDDDDDDDDDDDo', 'oooooooooooooooo']
    c = grid_sprite(rows, {'o': 1, 'L': STONE[6], 'S': STONE[4], 'D': STONE[2], 'k': 1, 'G': STONE[5]})
    moss(c, 3, 27, 4, 3, 2, dens=1.6)
    return finish(c, outline=False)

def statue_gargoyle():
    rows = ['..oo........oo..', '.oLo........oLo.', '.oLSo.oooo.oSDo.', '..oSSoLLSSoSSo..', '...oSLLSSSSSo...', '...oLkSSkSDo....', '..ooSSSSSSSoo...', '.oLLSLSSSSSDDo..',
            'oLLSSoSSSSoSSDo.', 'oLSSo.oSSo.oSDo.', '.ooo.oLSSDo.oo..', '....oLSSSSDo....', '...ooooooooooo..', '...oLLLLLLLLSo..', '...oSSSSSSSSDo..', '...oSSSSSSSSDo..',
            '...oSSSSSSSSDo..', '...oDDDDDDDDDo..', '...oooooooooooo.']
    return finish(grid_sprite(rows, {'o': 1, 'L': STONE[6], 'S': STONE[4], 'D': STONE[2], 'k': 29}), outline=False)

def statue_mourner():
    c = statue_hooded()
    c2 = Cv(16, 34); c2.stamp(c, 0, 0)
    for (x0, y0, x1, y1) in ((5, 9, 4, 25), (9, 10, 10, 26), (7, 12, 7, 26)):   # robe folds
        c2.line(x0, y0, x1, y1, STONE[2])
    for x in range(5, 10): c2.px(x, 12, STONE[5])                                 # clasped hands
    c2.px(6, 13, STONE[3]); c2.px(8, 13, STONE[3])
    return finish(c2, outline=False)

def skull_sconce():
    c = Cv(12, 16)
    c.stamp(grid_sprite(['..ooooo..', '.oWWWWWo.', 'oWWWWWWwo', 'oWkkWkkso', 'oWkkWkkso', '.oWWsWso.', '..oWsso..', '..ooooo..'], {'o': 1, 'W': 25, 'w': 61, 's': 62, 'k': 2}), 1, 8)
    c.rect(4, 3, 3, 5, 25); c.vline(6, 3, 7, 61); c.px(3, 7, 25)
    flame(c, 5, 2)
    return finish(c)

def crest():
    c = Cv(16, 18)
    c.poly([(0, 0), (15, 0), (15, 9), (8, 17), (7, 17), (0, 9)], 50)
    c.poly([(2, 2), (13, 2), (13, 9), (8, 15), (7, 15), (2, 9)], 27)
    c.poly([(2, 2), (7, 2), (7, 15), (2, 9)], 28)
    c.poly([(5, 5), (10, 5), (10, 9), (7.5, 12), (5, 9)], 51); c.px(7, 7, 19)
    c.hline(0, 15, 0, 51)
    return finish(c)

def plaque():
    c = Cv(18, 12)
    c.rect(0, 0, 18, 12, 50); c.hline(0, 17, 0, 51); c.vline(0, 0, 11, 51); c.hline(0, 17, 11, 49); c.vline(17, 0, 11, 49)
    c.rect(2, 2, 14, 8, 49)
    for y in (4, 7): c.hline(4, 13, y, 51 if y == 4 else 50)
    return finish(c)

def web(kind='L'):
    c = Cv(16, 16)
    if kind == 'hang':
        c.vline(8, 0, 5, 53)
        for ang in range(0, 360, 45):
            a = math.radians(ang); c.line(8, 10, 8+int(5*math.cos(a)), 10+int(5*math.sin(a)), 53)
        for r in (2, 4):
            pts = [(8+round(r*math.cos(math.radians(a))), 10+round(r*math.sin(math.radians(a)))) for a in range(0, 405, 45)]
            for k in range(8): c.line(*pts[k], *pts[k+1], 54 if r == 2 else 53)
        return c, Cv(16, 16)
    w = cobweb_art()
    return (w if kind == 'L' else flip_h(w)), Cv(16, 16)

def cobweb_art():
    c = Cv(16, 16)
    for ang in (0, 22, 45, 68, 90):
        a = math.radians(ang); c.line(0, 0, int(15*math.cos(a)), int(15*math.sin(a)), 53)
    for r in (5, 9, 13):
        pts = [(int(r*math.cos(math.radians(a))), int(r*math.sin(math.radians(a)))) for a in (0, 22, 45, 68, 90)]
        for k in range(4):
            mx_, my_ = (pts[k][0]+pts[k+1][0])//2 + 1, (pts[k][1]+pts[k+1][1])//2 + 1
            col = 54 if r == 5 else 53
            c.line(*pts[k], mx_, my_, col); c.line(mx_, my_, *pts[k+1], col)
    return c

def roots(seed=0):
    c = Cv(16, 26); rnd = random.Random(seed)
    for k in range(4):
        x = 2 + k*4 + rnd.randint(-1, 1); y = 0; L = rnd.randint(12, 24)
        for i in range(L):
            c.px(x, y, 50 if i % 4 else 51); c.px(x+1, y, 49) if i % 3 == 0 else None
            y += 1; x += rnd.choice([0, 0, 1, -1]) if i > 2 else 0
            if i == L//2: c.px(x-1, y, 49); c.px(x-2, y+1, 49)
    for x in range(16):
        if c.get(x, 0) is not None or x % 3 == 0: c.px(x, 0, 46); c.px(x, 1, 47) if x % 2 else None
    return c, Cv(16, 26)

def urn():
    c = lathe([2.5, 2, 2, 3, 4, 4.5, 4.5, 4.5, 4, 3.5, 3, 2.5, 2], OLIVE, lo=1, outline=0)
    for x in range(c.w):
        if c.get(x, 6) is not None: c.px(x, 6, 50 if x % 2 else 49)
    c.ellipse(3, 0, c.w-6, 3, 45)
    return finish(c)

def jar():
    c = lathe([3, 3, 3.5, 5, 6.5, 7, 7, 7, 7, 6.5, 6, 5, 4, 3.5], CLAY, lo=1, outline=0)
    c.ellipse(4, 0, c.w-8, 3, 16); c.px(1, 5, 21); c.px(1, 6, 21); c.px(c.w-2, 5, 16); c.px(c.w-2, 6, 16)
    for x in range(c.w):
        if c.get(x, 9) is not None and x % 3 == 0: c.px(x, 9, 61)
    return finish(c)

def pottery_broken():
    c = Cv(18, 10)
    c.poly([(1, 7), (5, 2), (8, 8)], 47); c.poly([(9, 6), (13, 3), (16, 8)], 22); c.poly([(5, 1), (9, 0), (9, 4)], 46)
    c.px(4, 5, 48); c.px(12, 5, 23)
    for (x, y) in ((11, 9), (14, 9), (3, 9)): c.px(x, y, 58); c.px(x+1, y, 59)
    return finish(c)

def open_book():
    c = Cv(16, 10)
    c.poly([(0, 2), (7, 0), (7, 8), (0, 9)], 25); c.poly([(8, 0), (15, 2), (15, 9), (8, 8)], 61)
    for y in (3, 5): c.hline(2, 5, y, 62); c.hline(10, 13, y+1, 62)
    c.vline(7, 0, 8, 62); c.hline(0, 15, 9, 27)
    return finish(c)

def scroll():
    c = Cv(14, 7)
    c.rect(2, 1, 10, 5, 25); c.hline(3, 10, 3, 62); c.rect(0, 0, 2, 7, 61); c.rect(12, 0, 2, 7, 61); c.px(13, 3, 27)
    return finish(c)

# ------------------------------------------------------------------ magic
def crystal_cluster_art(faces, ridge, w=24, h=26, seed=1):
    c = Cv(w, h)
    spec = [(7, h-3, 6, h-5, 1), (2, h-2, 5, (h-5)*2//3, -2), (14, h-2, 6, (h-5)*3//4, 3), (11, h-1, 4, h//3, 0)]
    for (xb, yb, w_, h_, ln) in spec: prism(c, xb, yb, w_, h_, ln, faces, ridge)
    return c

def crystal(kind):
    if kind == 'violet':
        c = crystal_cluster_art((9, 7, 6), 10); c.outline(2)
        e = Cv(c.w, c.h)
        for y in range(c.h):
            for x in range(c.w):
                if c.a[y][x] in (9, 10): e.a[y][x] = c.a[y][x]; c.a[y][x] = None
        return c, e
    if kind == 'cyan':
        c = Cv(16, 26); prism(c, 4, 24, 7, 22, 1, (56, 55, 11), 57); prism(c, 10, 25, 4, 10, 1, (56, 55, 11), 57); prism(c, 1, 25, 4, 8, -1, (56, 55, 11), 57)
        c.outline(11); e = Cv(16, 26)
        for y in range(26):
            for x in range(16):
                if c.a[y][x] in (56, 57): e.a[y][x] = c.a[y][x]; c.a[y][x] = None
        return c, e
    c = Cv(18, 12)
    for k, (fc, rd) in enumerate((((9, 7, 6), 10), ((56, 55, 11), 57), ((9, 7, 6), 10))):
        prism(c, 1+k*6, 11, 4, 7+k % 2*2, k-1, fc, rd)
    c.outline(2); e = Cv(18, 12)
    for y in range(12):
        for x in range(18):
            if c.a[y][x] in (9, 10, 56, 57): e.a[y][x] = c.a[y][x]; c.a[y][x] = None
    return c, e

def altar():
    c = Cv(34, 30)
    box3q(c, 1, 8, 32, 10, 11, STONE, 5, 3)
    c.rect(4, 9, 26, 8, 27); c.hline(4, 29, 9, 28); c.hline(4, 29, 16, 26)
    for x in range(4, 30, 3): c.px(x, 17, 51)
    for x in (8, 17, 26):   # carved runes on the front
        c.rect(x-1, 21, 3, 4, STONE[2]); c.px(x, 22, 6); c.px(x, 23, 6)
    c.rect(15, 4, 4, 6, 50); c.hline(15, 18, 4, 51)                     # orb stand
    c.ellipse(13, 0, 8, 7, 7); c.ellipse(14, 1, 4, 3, 9); c.px(15, 2, 10)  # violet orb
    for (x, h) in ((6, 5), (27, 4)):
        c.rect(x, 9-h, 2, h, 25); c.vline(x+1, 9-h, 8, 61); flame(c, x, 8-h)
    c, e = finish(c, emis_ids=EMIS | {9})
    return c, e

def seal():
    a, g = Cv(34, 34), Cv(34, 34)
    cx = cy = 16.5
    for y in range(34):
        for x in range(34):
            r = math.hypot(x-cx, y-cy)
            if r < 15.5:
                a.px(x, y, 34 if r < 14.5 else 49)
            if abs(r-11) < 0.7: a.px(x, y, 6); g.px(x, y, 8)
    for k in range(5):   # pentagram
        a1 = math.radians(-90 + k*144); a2 = math.radians(-90 + (k+1)*144)
        p1 = (round(cx + 10*math.cos(a1)), round(cy + 10*math.sin(a1))); p2 = (round(cx + 10*math.cos(a2)), round(cy + 10*math.sin(a2)))
        a.line(*p1, *p2, 7); g.line(*p1, *p2, 9)
    for (x0, y0, x1, y1) in ((1, 4, 32, 29), (1, 29, 32, 4)):   # binding chains across the seal
        for i in range(0, 33, 3):
            x = x0 + (x1-x0)*i//32; y = y0 + (y1-y0)*i//32
            a.px(x, y, 32); a.px(x+1, y, 30); g.px(x, y, None) if False else None
    return a, g

def cursed_idol():
    c = Cv(16, 26)
    c.rect(2, 16, 12, 10, STONE[3]); c.hline(2, 13, 16, STONE[6]); c.hline(2, 13, 25, STONE[1]); c.vline(13, 16, 25, STONE[2])
    c.rect(4, 14, 8, 2, STONE[5])
    c.stamp(grid_sprite(['..ooooo..', '.oWWWWWo.', 'oWWWWWWwo', 'oWkkWkkso', 'oWkkWkkso', '.oWWsWso.', '..oWsso..', '..ooooo..'], {'o': 1, 'W': 25, 'w': 61, 's': 62, 'k': 2}), 3, 6)
    for (x, y) in ((5, 9), (9, 9)): c.px(x, y, 10); c.px(x+1, y, 9)
    for (x, y) in ((6, 16), (6, 17), (10, 16)): c.px(x, y, 8)
    c, e = finish(c, emis_ids=EMIS | {9})
    return c, e

def cursed_tome():
    c = Cv(18, 28)
    c.rect(7, 12, 4, 14, 59); c.vline(7, 12, 25, 60); c.rect(3, 24, 12, 3, 59); c.hline(3, 14, 24, 60)
    c.poly([(1, 8), (8, 5), (8, 13), (1, 14)], 2); c.poly([(9, 5), (16, 8), (16, 14), (9, 13)], 3)
    for (x, y) in ((3, 9), (5, 10), (11, 9), (13, 11)): c.px(x, y, 8)
    for (x, y) in ((6, 2), (10, 0), (13, 3), (4, 4)): c.px(x, y, 10); c.px(x, y+1, 9)
    c, e = finish(c, emis_ids=EMIS | {9})
    return c, e

def cursed_chalice():
    c = lathe([3.5, 4, 3.5, 3, 2, 1, 1, 1, 2, 3], GOLD, lo=1, outline=0)
    c.ellipse(1, 0, c.w-2, 3, 7); c.px(c.w//2, 1, 10)
    c, e = finish(c, emis_ids=EMIS | {9})
    return c, e

# ------------------------------------------------------------------ architecture
def pillar(kind='a'):
    if kind in ('a', 'b'):
        p = make_pillar(8, 46, seed=9 if kind == 'a' else 4)
        if kind == 'b':
            for y in (14, 15, 30, 31):
                for x in range(4, 12):
                    if p.get(x, y) not in (None, 1): p.px(x, y, 51 if y % 2 == 0 else 49)
        return finish(p, outline=False)
    if kind == 'broken_a':
        p = make_pillar(8, 46, broken=True, seed=10); return finish(sub(p, 0, 16, 16, 34) if False else p, outline=False)
    p = make_pillar(8, 46, broken=True, seed=13)
    return finish(p, outline=False)

def column_brazier():
    p = make_pillar(6, 44, seed=21)
    c = Cv(16, 52); c.stamp(p, 1, 6)
    c.ellipse(1, 3, 14, 6, 31); c.ellipse(2, 4, 12, 3, 33)
    for (x, y, col) in ((5, 4, 52), (6, 3, 18), (7, 2, 19), (8, 1, 20), (9, 3, 18), (10, 4, 52), (7, 4, 19), (8, 3, 20), (6, 4, 52), (9, 4, 52), (8, 0, 19)):
        c.px(x, y, col)
    c.outline(1)
    return finish(c, outline=False)

def arch_parts():
    full = Cv(48, 64)
    for x in (0, 32):
        p = make_pillar(8, 46, seed=30+x); full.stamp(p, x, 16)
    op, hap = arch_mask(32, 30, 26)
    for y in range(4, 24):
        for x in range(4, 44):
            outer = abs(x+0.5-24) < arch_hw(hap - (y-4) - 0.5 + 6, 40, 33) if (y-4) < hap+6 else True
    ring = Cv(48, 26)
    o, ho = arch_mask(44, 26, 36)
    i_, hi = arch_mask(26, 26, 22)
    inner = {(x+9, y+9) for x, y in i_}
    for (x, y) in o:
        if (x+2, y) in inner or y > 22: continue
        ang = math.atan2(ho - y, x + 0.5 - 22); seg = int(ang/math.pi*9)
        col = STONE[5] if seg % 2 else STONE[4]
        if abs(x+0.5-22) < 2 and y < ho: col = STONE[6]
        ring.px(x+2, y, col)
    for y in range(26):
        for x in range(48):
            if ring.get(x, y) is not None and (ring.get(x, y-1) is None): ring.px(x, y, STONE[7] if x < 24 else STONE[5])
    ring.outline(1)
    top = sub(ring, 0, 0, 48, 24)
    postL = Cv(16, 48); postL.stamp(make_pillar(8, 46, seed=31), 0, 0)
    postR = Cv(16, 48); postR.stamp(make_pillar(8, 46, seed=33), 0, 0)
    return finish(postL, outline=False), finish(postR, outline=False), finish(top, outline=False)

def rubble_mound():
    c = Cv(48, 26); rnd = random.Random(5)
    chunks = [(2, 14, 12, 9), (10, 8, 14, 11), (22, 10, 13, 10), (32, 15, 12, 8), (16, 3, 12, 9), (6, 18, 10, 7), (26, 18, 12, 7)]
    for (x, y, w, h) in chunks:
        pts = [(x+2, y), (x+w-3, y+1), (x+w-1, y+h//2), (x+w-3, y+h-1), (x+1, y+h-1), (x, y+h//2)]
        c.poly(pts, 31)
        for yy in range(y, y+h):
            for xx in range(x, x+w):
                if c.get(xx, yy) == 31:
                    if yy < y+3: c.px(xx, yy, 36 if xx < x+w-3 else 31)
                    elif xx > x+w*0.65: c.px(xx, yy, 30)
                    if yy == y+3 and xx < x+w-3: c.px(xx, yy, 32)
        for xx in range(x, x+w):
            if c.get(xx, y+h-1) is not None: c.px(xx, y+h-1, 34)
    c.stamp(skull_small(), 30, 12)
    for (x, y) in ((40, 6), (44, 9)): c.rect(x, y, 3, 2, 35); c.px(x, y, 36)
    return finish(c)

def stairs_down():
    c = Cv(32, 32, 1)
    for k in range(6):
        y = k*5; inset = k
        col_t, col_f = [(36, 31), (31, 35), (35, 30), (30, 34), (34, 33), (33, 1)][k]
        c.rect(inset, y, 32-2*inset, 2, col_t); c.rect(inset, y+2, 32-2*inset, 3, col_f)
    c.rect(0, 0, 2, 32, STONE[4]); c.rect(30, 0, 2, 32, STONE[2]); c.hline(0, 31, 0, STONE[7])
    for y in range(32): c.px(2, y, STONE[1]); c.px(29, y, STONE[1])
    return c, Cv(32, 32)

def dais():
    c = Cv(48, 34)
    box3q(c, 0, 0, 48, 22, 4, STONE, 5, 3)
    for j in range(0, 22, 8):
        for i in range(0, 48, 16): c.vline(i + (8 if j % 16 else 0), j, min(21, j+7), STONE[3]); c.hline(0, 47, j, STONE[3]) if j else None
    box3q(c, 8, 26, 32, 2, 3, STONE, 5, 3); box3q(c, 12, 30, 24, 2, 2, STONE, 5, 3)
    for x in (1, 46): c.vline(x, 0, 21, STONE[6] if x == 1 else STONE[2])
    return c, Cv(48, 34)

def portal_arch():
    c = Cv(48, 64)
    for x in (0, 36):
        p = make_pillar(8, 52, seed=40+x); c.stamp(sub(p, 2, 0, 12, 54), x, 10)
    o, ho = arch_mask(48, 34, 40)
    i_, hi = arch_mask(30, 34, 26)
    inner = {(x+9, y+6) for x, y in i_}
    for (x, y) in o:
        if (x, y) in inner or y > 30: continue
        ang = math.atan2(ho - y, x + 0.5 - 24); seg = int(ang/math.pi*11)
        c.px(x, y, STONE[5] if seg % 2 else STONE[4])
        if abs(x + 0.5 - 24) < 2 and y < 8: c.px(x, y, 51)
    for (x, y) in o:
        if (x, y) in inner or y > 30: continue
        if (x, y-1) not in o: c.px(x, y, STONE[7])
    for k in range(5):   # violet runes on the voussoirs
        ang = math.radians(25 + k*32.5); x = int(24 - 19*math.cos(ang)); y = int(ho - 19*math.sin(ang)) + 2
        c.px(x, y, 8); c.px(x, y+1, 7)
    c.outline(1)
    return finish(c, emis_ids=EMIS | {8})

# ------------------------------------------------------------------ animated (4 frames, rendered unlit in Unity)
def anim_frames():
    A = {}
    def torch(f):
        c = Cv(16, 18)
        c.rect(6, 10, 4, 2, 31); c.rect(7, 12, 2, 6, 30); c.hline(5, 10, 10, 32); c.rect(6, 6, 4, 4, 59); c.hline(6, 9, 6, 60)
        sh = [[(7, 5, 52), (8, 5, 52), (7, 4, 18), (8, 4, 19), (8, 3, 19), (7, 3, 18), (8, 2, 20), (7, 1, 19)],
              [(7, 5, 52), (8, 5, 52), (7, 4, 19), (8, 4, 18), (7, 3, 19), (7, 2, 20), (8, 1, 19), (8, 3, 18)],
              [(7, 5, 52), (8, 5, 52), (6, 4, 16), (7, 4, 18), (8, 4, 19), (7, 3, 20), (7, 2, 19), (6, 1, 18)],
              [(7, 5, 52), (8, 5, 52), (7, 4, 18), (8, 4, 19), (9, 4, 16), (8, 3, 20), (8, 2, 19), (8, 0, 18)]][f]
        c.outline(1)
        for (x, y, col) in sh: c.px(x, y, col)
        return c
    def brazier(f):
        c = Cv(16, 24)
        bz = lathe([7, 7, 6.5, 6, 5, 3], IRON, lo=2, outline=0); c.stamp(bz, 0, 10)
        for (x0, x1) in ((3, 1), (8, 8), (12, 14)): c.line(x0, 16, x1, 23, 31)
        c.outline(1)
        fl = [['......2.....', '....2.32....', '...232432...', '..23434432..', '..34454543..', '.2345555432.', '.3455555543.'],
              ['.....2......', '...232.2....', '...234432...', '..23445432..', '..34455443..', '.2345555432.', '.3455555543.'],
              ['.......2....', '....2332....', '..2234432...', '..23454432..', '.234455443..', '.2345555432.', '.3455555543.'],
              ['....2.......', '....232.2...', '...2344322..', '..23445432..', '..34455543..', '.2345555432.', '.3455555543.']][f]
        cmap = {'2': 16, '3': 52, '4': 19, '5': 20}
        for yy, row in enumerate(fl):
            for xx, ch in enumerate(row):
                if ch in cmap: c.px(xx+2, yy+4, cmap[ch])
        return c
    def candles(f):
        c = Cv(16, 16)
        c.hline(1, 14, 15, 61); c.hline(2, 13, 14, 25)
        hs = ((2, 8), (6, 6), (10, 9), (13, 4))
        for (x, h) in hs:
            for y in range(14-h, 14): c.px(x, y, 25); c.px(x+1, y, 61)
        c.outline(1)
        for i, (x, h) in enumerate(hs):
            t = 13-h; wob = [(0, 0), (0, -1), (1, 0), (0, 0)][(f+i) % 4]
            c.px(x, t, 52); c.px(x+wob[0], t-1, 19); c.px(x, t-2+wob[1]+1, 20)
        return c
    def candelabra(f):
        c = Cv(16, 34)
        c.vline(7, 12, 30, 51); c.vline(8, 12, 30, 50); c.hline(2, 13, 12, 51); c.hline(2, 13, 13, 49)
        for ax in (2, 13): c.vline(ax, 9, 11, 50)
        c.rect(4, 30, 8, 1, 51); c.rect(3, 31, 10, 2, 50); c.hline(3, 12, 32, 49)
        for (ax, h) in ((1, 4), (6, 6), (12, 4)):
            c.rect(ax, 8, 3, 1, 51)
            for y in range(8-h, 8): c.px(ax+1 if ax != 6 else ax+1, y, 25); c.px(ax+2 if ax != 6 else ax+2, y, 61) if ax != 12 else None
        c.outline(1)
        for i, (ax, h) in enumerate(((1, 4), (6, 6), (12, 4))):
            t = 7-h; dx = 1 if ax != 12 else 1
            c.px(ax+dx, t, 52); c.px(ax+dx + (1 if (f+i) % 4 == 2 else 0), t-1, 19); c.px(ax+dx, t-2, 20 if (f+i) % 2 else 19)
        return c
    def orb(f):
        c = Cv(16, 16)
        r = [5, 6, 5, 4][f]
        for y in range(16):
            for x in range(16):
                d = math.hypot(x-7.5, y-7.5)
                a = (math.degrees(math.atan2(y-7.5, x-7.5)) + f*45) % 90
                if d < 3: c.px(x, y, 10 if d < 1.6 else 9)
                elif d < r and a < 30: c.px(x, y, 8)
                elif abs(d - r - 1) < 0.6 and a > 60: c.px(x, y, 7)
        return c
    def portal(f):
        c = Cv(32, 46)
        op, hap = arch_mask(30, 44, 25)
        cx, cy = 15, 26
        for (x, y) in op:
            d = math.hypot(x-cx, (y-cy)*0.8)
            a = (math.degrees(math.atan2(y-cy, x-cx)) + d*14 - f*22) % 60
            col = 2 if d > 13 else (6 if a < 30 else 7)
            if d < 9 and a < 20: col = 8
            if d < 4.5: col = 9 if d > 2.2 else 10
            c.px(x+1, y+1, col)
        for k in range(6):
            ang = math.radians(k*60 + f*15); x = int(cx+1 + 11*math.cos(ang)); y = int(cy+1 + 13*math.sin(ang))
            if c.get(x, y) is not None: c.px(x, y, 10)
        return c
    for nm, fn in (('Anim_Torch', torch), ('Anim_Brazier', brazier), ('Anim_Candles', candles), ('Anim_Candelabra', candelabra), ('Anim_EnergyOrb', orb), ('Anim_PortalSwirl', portal)):
        A[nm] = [fn(f) for f in range(4)]
    return A

def shadows():
    out = {}
    for nm, (w, h) in (('Shadow_S', (10, 4)), ('Shadow_M', (14, 5)), ('Shadow_L', (24, 7)), ('Shadow_XL', (36, 9))):
        c = Cv(w, h); c.ellipse(0, 0, w, h, 33); out[nm] = c
    return out

# ------------------------------------------------------------------ build sheets
def P(px_w, px_h, depth=8):
    """Footprint collider in px (width, height measured up from the sprite bottom)."""
    return [px_w, px_h]

def build_props(out_dir):
    man = []
    A = Sheet('Dungeon_Architecture', 256, 256, layers=('art', 'emissive'))
    for k in ('a', 'b'): A.add(f'Pillar_{k.upper()}', *pillar(k), collider=P(12, 7), shadow='Shadow_M', layer='Default')
    A.add('Pillar_BrokenA', *pillar('broken_a'), collider=P(12, 7), shadow='Shadow_M', layer='Default')
    A.add('Pillar_BrokenB', *pillar('broken_b'), collider=P(12, 7), shadow='Shadow_M', layer='Default')
    A.add('Column_Brazier', *column_brazier(), collider=P(10, 6), shadow='Shadow_S', layer='Default', light=dict(color='#ea7424', intensity=0.9, radius=3.0, y=46))
    pl, pr, top = arch_parts()
    A.add('Arch_PostL', *pl, collider=P(12, 7), shadow='Shadow_M', layer='Default')
    A.add('Arch_PostR', *pr, collider=P(12, 7), shadow='Shadow_M', layer='Default')
    A.add('Arch_Top', *top, layer='Foreground', pivot=[24, 0])
    A.add('Rubble_Mound', *rubble_mound(), collider=P(40, 12), shadow='Shadow_XL', layer='Default')
    A.add('Stairs_Down', *stairs_down(), collider=P(30, 30), layer='GroundDecor', pivot=[16, 16])
    A.add('Dais', *dais(), layer='GroundDecor', pivot=[24, 17])
    A.add('Portal_Arch', *portal_arch(), collider=P(46, 8), shadow='Shadow_XL', layer='Default', pivot=[24, 8])
    man.append(A.save(out_dir))

    Pp = Sheet('Dungeon_Props', 320, 320, layers=('art', 'emissive'))
    F = [('Desk', desk(), P(30, 10), 'Shadow_L', dict(color='#d88a2c', intensity=0.7, radius=2.5, y=22)),
         ('Table', table(), P(30, 8), 'Shadow_L', None), ('Chair', chair_front(), P(12, 6), 'Shadow_S', None),
         ('Chair_Toppled', chair_toppled(), P(16, 6), 'Shadow_M', None), ('Bookshelf', bookshelf(), P(30, 8), 'Shadow_L', None),
         ('Bookshelf_Ruined', bookshelf(True), P(30, 8), 'Shadow_L', None), ('Cabinet', cabinet(), P(14, 6), 'Shadow_M', None),
         ('Cabinet_Open', cabinet(True), P(14, 6), 'Shadow_M', None)]
    D = [('Barrel', barrel(), P(12, 6), 'Shadow_M', None), ('Barrel_Broken', barrel(True), None, 'Shadow_M', None),
         ('Crate', crate(), P(14, 7), 'Shadow_M', None), ('Crate_Broken', crate('broken'), None, 'Shadow_M', None),
         ('Crate_Stack', crate('stack'), P(14, 7), 'Shadow_M', None), ('Cage_Skeleton', cage(True), P(22, 7), 'Shadow_L', None),
         ('Cage_Empty', cage(False), P(22, 7), 'Shadow_L', None), ('Weapon_Rack', weapon_rack(), P(28, 5), 'Shadow_L', None),
         ('Armor_Pile', armor_pile(0), None, 'Shadow_M', None), ('Armor_Shield', armor_pile(1), None, 'Shadow_M', None),
         ('Skeleton_Lying', skeleton_lying(), None, None, None), ('Skeleton_Sitting', skeleton_sitting(), None, 'Shadow_S', None),
         ('Skull_Pile', skull_pile(), None, 'Shadow_M', None), ('Coffin', coffin(), P(14, 10), 'Shadow_M', None),
         ('Coffin_Open', coffin(True), P(14, 10), 'Shadow_M', None), ('Sarcophagus', sarcophagus(), P(30, 10), 'Shadow_XL', None),
         ('Sarcophagus_Broken', sarcophagus(True), P(30, 10), 'Shadow_XL', None)]
    D += [(f'Tombstone{k}', tombstone(k), P(12, 5), 'Shadow_S', None) for k in range(3)]
    Dc = [('Torch_Unlit', torch_unlit(), None, None, None), ('Banner_Crimson', banner(), None, None, None), ('Banner_Torn', banner(True), None, None, None),
          ('Statue_Sentinel', statue_sentinel(), P(12, 6), 'Shadow_M', None), ('Statue_Gargoyle', statue_gargoyle(), P(10, 5), 'Shadow_S', None),
          ('Statue_Mourner', statue_mourner(), P(12, 6), 'Shadow_M', None), ('Skull_Sconce', skull_sconce(), None, None, dict(color='#d88a2c', intensity=0.6, radius=2.0, y=12)),
          ('Crest_Shield', crest(), None, None, None), ('Plaque_Gold', plaque(), None, None, None), ('Web_CornerL', web('L'), None, None, None),
          ('Web_CornerR', web('R'), None, None, None), ('Web_Hanging', web('hang'), None, None, None), ('Roots0', roots(1), None, None, None),
          ('Roots1', roots(7), None, None, None), ('Urn', urn(), P(8, 4), 'Shadow_S', None), ('Jar', jar(), P(12, 5), 'Shadow_M', None),
          ('Pottery_Broken', pottery_broken(), None, None, None), ('Book_Open', open_book(), None, None, None), ('Scroll', scroll(), None, None, None)]
    M = [('Crystal_Violet', crystal('violet'), P(16, 6), 'Shadow_M', dict(color='#9a5fd6', intensity=1.0, radius=3.5, y=10)),
         ('Crystal_Cyan', crystal('cyan'), P(10, 5), 'Shadow_S', dict(color='#52c7e0', intensity=1.0, radius=3.0, y=10)),
         ('Crystal_Shards', crystal('shards'), None, None, dict(color='#9a5fd6', intensity=0.6, radius=2.0, y=4)),
         ('Altar', altar(), P(30, 10), 'Shadow_XL', dict(color='#9a5fd6', intensity=0.9, radius=3.5, y=26)),
         ('Cursed_Idol', cursed_idol(), P(12, 6), 'Shadow_S', dict(color='#9a5fd6', intensity=0.6, radius=2.0, y=16)),
         ('Cursed_Tome', cursed_tome(), P(12, 5), 'Shadow_S', dict(color='#9a5fd6', intensity=0.6, radius=2.0, y=20)),
         ('Cursed_Chalice', cursed_chalice(), None, 'Shadow_S', dict(color='#9a5fd6', intensity=0.4, radius=1.5, y=8))]
    wall_mounted = {'Torch_Unlit', 'Banner_Crimson', 'Banner_Torn', 'Skull_Sconce', 'Crest_Shield', 'Plaque_Gold', 'Web_CornerL', 'Web_CornerR', 'Web_Hanging', 'Roots0', 'Roots1'}
    flat = {'Skeleton_Lying', 'Pottery_Broken', 'Book_Open', 'Scroll', 'Barrel_Broken', 'Crate_Broken', 'Armor_Pile', 'Armor_Shield'}
    for cat, items in (('furniture', F), ('dungeon', D), ('decor', Dc), ('magic', M)):
        for (nm, (art, emis), col, shd, light) in items:
            meta = dict(category=cat, layer='WallsBack' if nm in wall_mounted else ('GroundDecor' if nm in flat else 'Default'))
            if nm in wall_mounted: meta['pivot'] = [art.w/2, art.h/2]; meta['order'] = 5
            if col: meta['collider'] = col
            if shd and nm not in wall_mounted: meta['shadow'] = shd
            if light: meta['light'] = light
            Pp.add(nm, art, emis, **meta)
        Pp.newrow()
    sa = Pp
    for nm, cv in shadows().items(): Pp.add(nm, cv, None, category='shadow', layer='Shadows', pivot=[cv.w/2, cv.h/2])
    a, g = seal(); Pp.add('Magic_Seal', a, g, category='magic', layer='GroundDecor', pivot=[17, 17], light=dict(color='#9a5fd6', intensity=0.7, radius=3.0, y=17))
    Pp.add('Shackles', shackles()[0], shackles()[1], category='dungeon', layer='GroundDecor', pivot=[9, 4])
    for n in (8, 14): Pp.add(f'Chain_Wall{n}', *chain_wall(n), category='dungeon', layer='WallsBack', order=5, pivot=[3.5, (n*3+6)/2])
    man.append(Pp.save(out_dir))

    An = Sheet('Dungeon_Animated', 128, 64, layers=('art',))
    frames = anim_frames()
    lights = {'Anim_Torch': dict(color='#ea7424', intensity=1.1, radius=3.8, y=12), 'Anim_Brazier': dict(color='#ea7424', intensity=1.3, radius=5.5, y=12),
              'Anim_Candles': dict(color='#d88a2c', intensity=0.7, radius=2.4, y=8), 'Anim_Candelabra': dict(color='#d88a2c', intensity=0.9, radius=3.5, y=28),
              'Anim_EnergyOrb': dict(color='#9a5fd6', intensity=1.0, radius=3.0, y=8), 'Anim_PortalSwirl': dict(color='#9a5fd6', intensity=1.4, radius=6.0, y=20)}
    layers = {'Anim_Torch': 'WallsBack', 'Anim_Brazier': 'Default', 'Anim_Candles': 'Default', 'Anim_Candelabra': 'Default', 'Anim_EnergyOrb': 'Default', 'Anim_PortalSwirl': 'Default'}
    # 4 frames laid out as 4 horizontal blocks of one 'frame sheet'; Aseprite holds them as 4 real frames
    An.frames = frames
    x = 0; ents = []
    for nm, fr in frames.items():
        w, h = fr[0].w, fr[0].h
        piv = [w/2, 6] if nm == 'Anim_PortalSwirl' else ([w/2, h/2] if layers[nm] == 'WallsBack' else [w/2, min(8, h/2)])
        e = dict(name=nm, x=x, y=0, w=w, h=h, kind='anim', frames=4, frameMs=[120, 110, 130, 115], pivot=piv, layer=layers[nm], light=lights[nm], emissive=False)
        if layers[nm] == 'WallsBack': e['order'] = 6
        if nm in ('Anim_Brazier',): e['collider'] = [12, 6]; e['shadow'] = 'Shadow_M'
        ents.append(e); x += w + 2
    W_ = x
    fsheets = []
    for f in range(4):
        c = Cv(W_, 48)
        for e in ents: c.stamp(frames[e['name']][f], e['x'], 0)
        p = os.path.join(out_dir, f'Dungeon_Animated_f{f}.png'); c.save(p); fsheets.append(p)
    man.append(dict(name='Dungeon_Animated', w=W_, h=48, layers=['art'], frames=4, entries=ents))
    return man
