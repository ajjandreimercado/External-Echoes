# Floor, wall and decal tilesets for the Castle Ruins dungeon (Sequence 3)
from dun_common import *

# ------------------------------------------------------------------ floors
def meta_layout(seed, mn=8, mx=17):
    return bsp(32, 32, random.Random(seed), mn, mx)

def paint_meta(seed, bases=(3, 4), mn=8, mx=17, chisel=False):
    # quiet floor: soft charcoal mortar, few dark stones, rare pits (the floor is the combat read zone)
    c = Cv(32, 32, STONE[1]); rnd = random.Random(seed*7+1)
    rects = meta_layout(seed, mn, mx)
    for (x, y, w, h) in rects:
        b = rnd.choice(bases)
        if rnd.random() < 0.05: b = max(2, b-1)
        stone_block(c, x, y, w-1, h-1, b, STONE, rnd, STONE[1], pits=rnd.random() < 0.5)
        if chisel and w >= 11 and h >= 9:   # tooled border on big slabs
            for xx in range(x+2, x+w-3): c.px(xx, y+2, STONE[b-1]) if (xx+y) % 5 else None
            for yy in range(y+2, y+h-3): c.px(x+2, yy, STONE[b-1]) if (yy+x) % 5 else None
    return c, rects

def inner_cells(rects, rnd, n):
    big = [r for r in rects if r[2] >= 8 and r[3] >= 7]
    rnd.shuffle(big); return big[:n]

def var_cracked(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+100)
    for k in range(rnd.randint(2, 3)):
        x, y = rnd.randint(4, 20), rnd.randint(3, 16)
        pts = crack(c, x, y, rnd.randint(9, 14), rnd)
        if k == 0:
            bx, by = pts[len(pts)//2]; crack(c, bx, by, 5, rnd)
    return c

def var_broken(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+200)
    for (x, y, w, h) in inner_cells(rects, rnd, 2):
        hole = blob(w-2, h-2, seed+x, 0.3)
        for (a, b) in hole:
            px_, py_ = x+1+a, y+1+b
            if 1 <= px_ <= 30 and 1 <= py_ <= 30:
                up = (a, b-1) in hole
                c.px(px_, py_, 1 if up else 33)      # deep pit, dark rim on the far (top) edge
        for (a, b) in hole:   # broken lit lip on the near (bottom) edge
            if (a, b+1) not in hole and 1 <= y+2+b <= 30: c.px(x+1+a, y+2+b, STONE[5])
        for _ in range(2):  # loose fragments inside the pit
            a, b = rnd.choice(sorted(hole)); c.px(x+1+a, y+1+b, STONE[3]); c.px(x+2+a, y+1+b, STONE[4]) if (a+1, b) in hole else None
    return c

def var_moss(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+300)
    for _ in range(3):
        moss(c, rnd.randint(6, 26), rnd.randint(6, 26), rnd.randint(6, 10), rnd.randint(4, 7), rnd.randint(0, 999), dens=1.7)
    return c

def var_damaged(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+400)
    for (x, y, w, h) in inner_cells(rects, rnd, 3):
        for k in range(rnd.randint(3, 5)):   # gouges: short dark strokes with lit lower lip
            gx, gy = x+rnd.randint(2, max(2, w-5)), y+rnd.randint(2, max(2, h-4))
            c.px(gx, gy, STONE[1]); c.px(gx+1, gy, STONE[1]); c.px(gx+1, gy+1, STONE[4])
        for (cx, cy) in ((x, y), (x+w-2, y+h-2)):   # chipped corners
            c.px(cx, cy, STONE[0]); c.px(cx+(1 if cx == x else -1), cy, STONE[0])
    for (x, y, w, h) in inner_cells(rects, rnd, 1):  # one sunken slab
        c.remap(lambda xx, yy, cc: shade(cc, -1) if cc in STONE and cc != STONE[0] else None, x, y, x+w-1, y+h-1)
    return c

def var_darkened(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+500)
    cx, cy, r = rnd.randint(11, 21), rnd.randint(11, 21), rnd.randint(9, 12)
    def f(x, y, cc):
        d = math.hypot(x-cx, (y-cy)*1.2)/r
        if d < 0.6 or (d < 1 and dith(x, y, (1-d)/0.4)): return shade(cc, -2 if d < 0.35 else -1)
    c.remap(f, 1, 1, 31, 31)
    for _ in range(4):  # charcoal flecks as 2px clusters
        x, y = cx+rnd.randint(-5, 5), cy+rnd.randint(-4, 4); c.px(x, y, 1); c.px(x+1, y, 1)
    return c

WET = {33: 39, 34: 40, 30: 41, 35: 41, 31: 42, 36: 43, 32: 43, 37: 44, 38: 44}
def var_water(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+600)
    cx, cy = rnd.randint(10, 22), rnd.randint(11, 21)
    def wet(x, y, cc):
        d = math.hypot((x-cx)/12, (y-cy)/8)
        if d < 1 and (d < 0.7 or dith(x, y, (1-d)/0.3)): return WET.get(cc)
    c.remap(wet, 1, 1, 31, 31)
    pud = blob(14, 7, seed, 0.2)
    for (a, b) in pud:
        x, y = cx-7+a, cy-3+b
        edge = any((a+dx, b+dy) not in pud for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
        c.px(x, y, 39 if edge else 11)
    c.hline(cx-4, cx-1, cy-1, 13); c.hline(cx+1, cx+3, cy+1, 12); c.px(cx-3, cy-2, 57)
    moss(c, cx+6, cy+3, 5, 3, seed, dens=1.6)
    return c

def var_rubble(seed):
    c, rects = paint_meta(seed); rnd = random.Random(seed+700)
    for _ in range(rnd.randint(5, 7)):
        w, h = rnd.randint(3, 6), rnd.randint(2, 4)
        x, y = rnd.randint(2, 30-w), rnd.randint(2, 30-h)
        c.rect(x, y, w, h, STONE[4])
        c.hline(x, x+w-1, y, STONE[6]); c.vline(x+w-1, y+1, y+h-1, STONE[2])
        c.hline(x, x+w-1, y+h, STONE[0])   # contact shadow below each chunk
    for _ in range(6):
        x, y = rnd.randint(2, 29), rnd.randint(2, 29); c.px(x, y, STONE[5]); c.px(x, y+1, STONE[1])
    return c

def deco_slab(seed, glyph=None, worn=False):
    c = Cv(16, 16, STONE[0]); rnd = random.Random(seed)
    stone_block(c, 0, 0, 15, 15, 5, STONE, rnd, STONE[0], pits=False)
    for i in range(3, 12):   # carved groove: dark line with lit lower/right lip
        c.px(i, 3, STONE[2]); c.px(i, 12, STONE[6]); c.px(3, i, STONE[2]); c.px(12, i, STONE[6])
    c.px(3, 12, STONE[4]); c.px(12, 3, STONE[4])
    if worn:
        c.px(0, 0, STONE[0]); c.px(1, 0, STONE[0]); c.px(14, 14, STONE[0]); c.px(13, 14, STONE[2])
        crack(c, 9, 5, 5, rnd, lip=True)
    G = {'eye': ['..XXX..', '.X...X.', 'X..X..X', '.X...X.', '..XXX..'],
         'moon': ['..XX...', '.X.....', 'X......', '.X.....', '..XX...'],
         'trident': ['X.X.X', 'X.X.X', 'XXXXX', '..X..', '..X..'],
         'crown': ['X.X.X', 'XXXXX', 'X...X', 'XXXXX', '.....']}
    if glyph:
        g = G[glyph]; ox, oy = 8 - len(g[0])//2, 6
        for j, r in enumerate(g):
            for i, ch in enumerate(r):
                if ch == 'X':
                    c.px(ox+i, oy+j, STONE[2])
                    if c.get(ox+i+1, oy+j+1) not in (STONE[2],): c.px(ox+i+1, oy+j+1, STONE[6]) if (i+1 >= len(r) or r[i+1] != 'X') else None
    return c

def border_frame():
    """48x48 carved border, cut 3x3. Edge tiles repeat with a 16px period."""
    c = Cv(48, 48, STONE[0])
    for j in range(3):
        for i in range(3):
            stone_block(c, i*16, j*16, 15, 15, 5 if (i, j) == (1, 1) else 4, STONE, random.Random(i+j*3), STONE[0], pits=False)
    band = 5
    for y in range(48):
        for x in range(48):
            d = min(x, y, 47-x, 47-y)
            if d < band:
                cc = [STONE[1], STONE[6], STONE[5], STONE[6], STONE[2]][d]
                if d in (1, 3) and (x + y) % 8 == 0: cc = STONE[3]   # carved knot rhythm, period divides 16
                c.px(x, y, cc)
    for (x, y) in ((2, 2), (45, 2), (2, 45), (45, 45)): c.rect(x-1, y-1, 3, 3, 51); c.px(x-1, y-1, 19)  # gilded corner studs
    return c

def ritual_floor():
    c = Cv(64, 64, STONE[0])
    for j in range(4):
        for i in range(4):
            stone_block(c, i*16, j*16, 15, 15, 3, STONE, random.Random(90+i+j*4), STONE[0], pits=False)
    cx = cy = 31.5
    for y in range(64):
        for x in range(64):
            d = max(abs(x-cx), abs(y-cy))
            if abs(d-29) < 0.6 or abs(d-20) < 0.6 or abs(d-11) < 0.6: c.px(x, y, STONE[1])      # carved squares
            elif abs(d-28) < 0.6 or abs(d-19) < 0.6 or abs(d-10) < 0.6: c.px(x, y, STONE[5])     # lit lip inside each groove
            if abs(abs(x-cx) - abs(y-cy)) < 0.6 and 11 < d < 29: c.px(x, y, STONE[1])            # diagonals to the corners
            if d < 10: c.px(x, y, STONE[4] if (x+y) % 2 else STONE[4])
    for x in range(26, 38): c.px(x, 26, STONE[6]); c.px(x, 37, STONE[2])
    for y in range(26, 38): c.px(26, y, STONE[6]); c.px(37, y, STONE[2])
    star = ['....X....', '...XXX...', 'XXXX.XXXX', '.XX...XX.', '..X...X..', '.XX...XX.', 'XXXX.XXXX', '...XXX...', '....X....']
    for j, r in enumerate(star):
        for i, ch in enumerate(r):
            if ch == 'X': c.px(28+i, 28+j, 49); c.px(28+i, 29+j, 50) if j < 8 and star[j+1][i] != 'X' else None
    return c

def magic_circle():
    art, glow = Cv(64, 64, STONE[0]), Cv(64, 64)
    for j in range(4):
        for i in range(4):
            stone_block(art, i*16, j*16, 15, 15, 2, STONE, random.Random(70+i+j*4), STONE[0], pits=False)
    cx = cy = 31.5; rnd = random.Random(5)
    for y in range(64):
        for x in range(64):
            r = math.hypot(x-cx, y-cy)
            if r < 26.5:
                art.px(x, y, 3 if r < 25.5 else 2)                    # obsidian disc
            if 26.5 <= r < 29.5: art.px(x, y, [49, 50, 51][int(r-26.5)])   # antique-gold ring
            if abs(r-20) < 0.7 or abs(r-12) < 0.7: art.px(x, y, 6); glow.px(x, y, 8)
            if r < 25.5 and abs(r-20) >= 0.7 and abs(r-12) >= 0.7 and 12.7 < r < 19.3:
                a = math.degrees(math.atan2(y-cy, x-cx)) % 45
                if a < 2.6 or a > 44.2: art.px(x, y, 6); glow.px(x, y, 7)          # spokes, thick enough to stay 4-connected
    runes = ['XXX', '.X.', 'XXX'], ['XXX', 'X..', 'XXX'], ['X..', 'XXX', '..X'], ['.X.', 'XXX', '.X.']
    for k in range(8):   # runes between the rings
        a = math.radians(k*45 + 22.5); rx, ry = int(cx + 16*math.cos(a)) - 1, int(cy + 16*math.sin(a)) - 1
        for j, row in enumerate(runes[k % 4]):
            for i, ch in enumerate(row):
                if ch == 'X': art.px(rx+i, ry+j, 7); glow.px(rx+i, ry+j, 9)
    for y in range(64):
        for x in range(64):
            if math.hypot(x-cx, y-cy) < 5: art.px(x, y, 6); glow.px(x, y, 9 if math.hypot(x-cx, y-cy) > 2.2 else 10)
    lone = [(x, y) for y in range(64) for x in range(64) if glow.get(x, y) is not None and
            all(glow.get(x+dx, y+dy) is None for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    for (x, y) in lone: glow.px(x, y, None)   # a lone glowing pixel reads as noise; it stays lit-stone in the art layer
    return art, glow

def edge_profile(x, phase):
    return 3 + round(1.4*math.sin(2*math.pi*x/16 + phase) + 0.8*math.sin(4*math.pi*x/16 + phase*2))

def earth_tile(c, ox, oy, w, h):
    """Packed earth: dark base, a few 3-5px clumps (lit top), pebbles. Pattern repeats every 16px so it tiles."""
    clumps = [(2, 3, 4), (9, 1, 3), (12, 8, 4), (4, 10, 5), (10, 13, 3)]
    for y in range(h):
        for x in range(w): c.px(ox+x, oy+y, 58)
    for oxx in range(0, w, 16):
        for oyy in range(0, h, 16):
            for (cx, cy, L) in clumps:
                for i in range(L):
                    c.px(ox+oxx+(cx+i) % 16, oy+oyy+cy, 59)
                    if 0 < i < L-1: c.px(ox+oxx+(cx+i) % 16, oy+oyy+(cy+1) % 16, 59)
                c.px(ox+oxx+(cx+1) % 16, oy+oyy+cy, 60)
            for (px_, py_) in ((6, 6), (14, 4), (1, 14), (8, 11)):
                c.px(ox+oxx+px_, oy+oyy+py_, 31); c.px(ox+oxx+px_+1, oy+oyy+py_, 30); c.px(ox+oxx+px_, oy+oyy+py_+1, 33)

def transition_set(inverse=False):
    """48x48: stone ring around an earth centre (or earth ring around a stone island). Cut 3x3."""
    c = Cv(48, 48)
    earth_tile(c, 0, 0, 48, 48)
    for j in range(3):
        for i in range(3):
            stone_here = (i, j) != (1, 1) if not inverse else (i, j) == (1, 1)
            if inverse: stone_here = True
            if not stone_here: continue
            sub_ = Cv(16, 16, STONE[0]); stone_block(sub_, 0, 0, 15, 15, 3 if (i+j) % 2 else 2, STONE, random.Random(i*3+j+40), STONE[0], pits=False)
            for y in range(16):
                for x in range(16):
                    gx, gy = i*16+x, j*16+y
                    # distance into the earth region
                    if not inverse:
                        dx = max(16-gx, gx-31, 0) if True else 0
                        inside = 16 <= gx < 32 and 16 <= gy < 32
                        # stone keeps cells outside the centre, with a broken edge reaching inward
                        ex = (gx < 16 and gx >= 16-edge_profile(gy, 0.0)) or (gx >= 32 and gx < 32+edge_profile(gy, 1.0))
                        ey = (gy < 16 and gy >= 16-edge_profile(gx, 2.0)) or (gy >= 32 and gy < 32+edge_profile(gx, 3.0))
                        is_stone = not inside and not ((ex and 16 <= gy < 32) or (ey and 16 <= gx < 32))
                    else:
                        inside = 16 <= gx < 32 and 16 <= gy < 32
                        grow = (16-edge_profile(gy, 0.5) <= gx < 32+edge_profile(gy, 1.5)) and (16-edge_profile(gx, 2.5) <= gy < 32+edge_profile(gx, 3.5))
                        is_stone = inside or (grow and (16 <= gx < 32 or 16 <= gy < 32))
                    if is_stone: c.px(gx, gy, sub_.a[y][x])
    # broken lip where stone meets earth: lit stone edge, dark earth shadow
    snap = [row[:] for row in c.a]
    for y in range(48):
        for x in range(48):
            if snap[y][x] in STONE and snap[y][x] is not None:
                if y+1 < 48 and snap[y+1][x] in (58, 59, 60): c.px(x, y+1, 58)
                if y-1 >= 0 and snap[y-1][x] in (58, 59, 60): c.px(x, y, STONE[5])
    return c

# ------------------------------------------------------------------ walls
FACE_BASES = (2, 3)

def ashlar_strip(c, seed, bases=FACE_BASES, y0=4, rows=5):
    rnd = random.Random(seed)
    c.rect(0, y0, 16, rows*8, STONE[1])
    for r in range(rows):
        y = y0 + r*8
        if r % 2 == 0:
            b = rnd.choice(bases) - (1 if r == rows-1 else 0)
            spans = [(0, 14, True, True)]
        else:
            b = 3 - (1 if r == rows-1 else 0)
            spans = [(0, 6, False, True), (8, 15, True, False)]
        for (x0, x1, lft, rgt) in spans:
            c.rect(x0, y, x1-x0+1, 7, STONE[b])
            c.hline(x0, x1, y, STONE[b+1]); c.hline(x0, x1, y+6, STONE[b-1])
            if lft: c.vline(x0, y, y+6, STONE[b+1])
            if rgt: c.vline(x1, y+1, y+6, STONE[b-1])
            if r % 2 == 0 and rnd.random() < 0.3:   # chipped top edge, away from strip edges
                cx_ = rnd.randint(3, 10); c.px(cx_, y, STONE[1]); c.px(cx_+1, y, STONE[1]); c.px(cx_+1, y+1, STONE[b+1])
            if r % 2 == 0 and rnd.random() < 0.15: c.hline(x0+1, x1-1, y, STONE[b])   # sunk block

def cornice(c):
    for x in range(16):
        c.px(x, 0, STONE[7]); c.px(x, 1, STONE[5]); c.px(x, 2, STONE[3] if x % 4 == 0 else STONE[4]); c.px(x, 3, STONE[0])

def plinth_rows(c):
    for x in range(16):
        c.px(x, 44, STONE[6]); c.px(x, 45, STONE[4]); c.px(x, 46, STONE[2]); c.px(x, 47, STONE[1])
        if x % 16 == 5: c.px(x, 45, STONE[1]); c.px(x, 46, STONE[1])

def face_strip(seed, kind='plain'):
    c = Cv(16, 48); emis = Cv(16, 48)
    ashlar_strip(c, seed); cornice(c); plinth_rows(c)
    rnd = random.Random(seed+9)
    if kind == 'cracked':
        crack(c, rnd.randint(3, 6), 8, 22, rnd); crack(c, 9, 26, 9, rnd)
    elif kind == 'mossy':
        for x in range(16):   # moss hanging from under the cornice
            L = [0, 2, 4, 1, 5, 3, 0, 2, 6, 3, 1, 4, 2, 0, 3, 5][(x+seed) % 16]
            for y in range(4, 4+L): c.px(x, y, 46 if y < 3+L else 45)
            if L: c.px(x, 4, 47)
        moss(c, 6, 44, 8, 4, seed, dens=2.0); moss(c, 13, 40, 4, 3, seed+1, dens=1.6)
    elif kind == 'collapsed':
        hole = blob(12, 20, seed, 0.35)
        for (a, b) in hole:
            x, y = 2+a, 14+b
            c.px(x, y, 1 if (a, b-1) in hole else 33)
        for (a, b) in hole:
            if (a, b+1) not in hole: c.px(2+a, 15+b, STONE[5])
            if (a-1, b) not in hole: c.px(1+a, 14+b, STONE[6])
        for k in range(5):  # fallen blocks over the plinth
            x = rnd.randint(0, 11); c.rect(x, 40+rnd.randint(0, 3), 4, 3, STONE[4]); c.hline(x, x+3, 40, STONE[6])
    elif kind == 'pilaster':
        for y in range(4, 44):
            for x in range(4, 12):
                t = (x-4+0.5)/8; c.px(x, y, STONE[max(1, min(8, 4+cyl_light(t)))])
            if (y-4) % 10 == 9:
                for x in range(4, 12): c.px(x, y, STONE[2])
        for x in range(3, 13): c.px(x, 4, STONE[7]); c.px(x, 5, STONE[5]); c.px(x, 6, STONE[2]); c.px(x, 42, STONE[6]); c.px(x, 43, STONE[3])
        c.vline(3, 7, 41, STONE[1]); c.vline(12, 7, 41, STONE[1]); c.vline(13, 7, 41, STONE[2])
    elif kind == 'window':
        op = arch_mask(8, 26, 7)[0]
        for (a, b) in op:
            c.px(4+a, 10+b, 1)
        for (a, b) in op:  # stone frame
            for dx, dy in ((1, 0), (-1, 0), (0, -1)):
                if (a+dx, b+dy) not in op and c.get(4+a+dx, 10+b+dy) != 1: c.px(4+a+dx, 10+b+dy, STONE[6] if dx >= 0 else STONE[3])
        panes = [(28, 29), (13, 14), (19, 20), (8, 9)]
        for (a, b) in op:
            x, y = 4+a, 10+b
            if a in (0, 7) or b == 0: continue
            if a == 4 or b % 7 == 6: c.px(x, y, 1); continue
            base, hi = panes[((b//7) + (a > 4)*2) % 4]
            col = hi if ((x+y) % 5 == 0 or b % 7 == 0) else base
            c.px(x, y, col); emis.px(x, y, col)
        c.hline(3, 12, 36, STONE[7]); c.hline(3, 12, 37, STONE[2])
    elif kind == 'alcove':
        op = arch_mask(10, 20, 8)[0]
        for (a, b) in op: c.px(3+a, 14+b, 2 if b > 4 else 1)
        for (a, b) in op:
            if (a-1, b) not in op: c.px(2+a, 14+b, STONE[2])
            if (a+1, b) not in op: c.px(4+a, 14+b, STONE[6])
        c.hline(2, 13, 34, STONE[7]); c.hline(2, 13, 35, STONE[2])
        for (x, h) in ((5, 5), (9, 3)):
            for y in range(34-h, 34): c.px(x, y, 25); c.px(x+1, y, 61)
            for (yy, col) in ((33-h, 52), (32-h, 19), (31-h, 20)): emis.px(x, yy, col)
            emis.px(x+1, 33-h, 18)
        for y in range(18, 34):   # warm wash on the alcove back
            for x in range(4, 12):
                if c.get(x, y) == 2 and dith(x, y, 0.35 if y > 26 else 0.15): c.px(x, y, 21)
    elif kind == 'relief':
        c.rect(2, 12, 12, 20, STONE[2]); c.hline(2, 13, 12, STONE[1]); c.vline(2, 12, 31, STONE[1])
        c.hline(2, 13, 31, STONE[6]); c.vline(13, 12, 31, STONE[6])
        sk = ['..XXXX..', '.XXXXXX.', 'XX.XX.XX', 'XX.XX.XX', '.XXXXXX.', '..X.X.X.', '..XXXXX.']
        for j, r in enumerate(sk):
            for i, ch in enumerate(r):
                if ch == 'X': c.px(4+i, 16+j, STONE[5] if j < 3 else STONE[4])
        for k in range(4): c.px(4+k*2, 26, 50); c.px(5+k*2, 27, 49)
    elif kind == 'edgeL':
        for y in range(4, 44):
            c.px(0, y, STONE[1]); c.px(1, y, STONE[6]); c.px(2, y, STONE[5]); c.px(3, y, STONE[4])
            if (y-4) % 8 == 7: c.hline(1, 4 if (y//8) % 2 else 2, y, STONE[1])
    elif kind == 'edgeR':
        for y in range(4, 44):
            c.px(15, y, STONE[1]); c.px(14, y, STONE[1]); c.px(13, y, STONE[2]); c.px(12, y, STONE[3])
            if (y-4) % 8 == 7: c.hline(11 if (y//8) % 2 else 13, 14, y, STONE[0])
    return c, emis

def piece_32(kind, seed=1):
    """32x48 wall pieces (two face columns)."""
    a, _ = face_strip(seed); b, _ = face_strip(seed+1)
    c = Cv(32, 48); c.stamp(a, 0, 0); c.stamp(b, 16, 0); emis = Cv(32, 48)
    if kind == 'ossuary':
        for row in range(3):
            y = 8 + row*11
            c.rect(3, y, 26, 8, 2); c.hline(3, 28, y, 1); c.hline(3, 28, y+8, STONE[7]); c.hline(3, 28, y+9, STONE[2])
            c.vline(2, y, y+8, STONE[2]); c.vline(29, y, y+8, STONE[6])
            for k in range(3):
                x = 4 + k*8 + (row % 2)*2
                c.stamp(skull_small(), x, y+1)
    elif kind == 'niche':
        op = arch_mask(16, 36, 13)[0]
        for (x, y) in op: c.px(8+x, 6+y, 2 if y > 6 else 1)
        for (x, y) in op:
            if (x-1, y) not in op: c.px(7+x, 6+y, STONE[2])
            if (x+1, y) not in op: c.px(9+x, 6+y, STONE[6])
        st = statue_hooded(); c.stamp(st, 8, 8)
        c.hline(6, 25, 42, STONE[7]); c.hline(6, 25, 43, STONE[3])
    return c, emis

def door_piece(kind):
    """48x48 doorway pieces for the back wall."""
    c = Cv(48, 48); emis = Cv(48, 48)
    for i in range(3):
        s, _ = face_strip(31+i); c.stamp(s, i*16, 0)
    op = arch_frame(c, 6, 6, 28, 38, 4, seed=7)
    xs = sorted({x for x, _ in op}); ys = sorted({y for _, y in op}); x0, x1, y0, y1 = xs[0], xs[-1], ys[0], ys[-1]
    for (x, y) in op: c.px(x, y, 1)
    if kind == 'open':
        for k in range(7):
            yb = y1 - k*4; inset = k*2
            for x in range(x0+inset, x1-inset+1):
                if (x, yb) in op:
                    c.px(x, yb, INK[max(0, 4-k)] if k < 5 else 1)
                    for d in (1, 2, 3):
                        if (x, yb-d) in op and k < 4: c.px(x, yb-d, INK[max(0, 3-k)] if d == 1 else INK[max(0, 2-k)])
    elif kind == 'wood':
        for (x, y) in op:
            k = (x-x0) % 4
            c.px(x, y, 60 if k == 0 else (58 if k == 3 else 59))
        for sy in (y0+12, y0+28):
            for x in xs:
                if (x, sy) in op: c.px(x, sy, 31); c.px(x, sy+1, 34)
                if (x, sy) in op and (x-x0) % 5 == 2: c.px(x, sy, 37)
        cx = (x0+x1)//2
        c.vline(cx, y0+3, y1, 58)
        c.ellipse(cx+3, y0+20, 4, 4, 51); c.ellipse(cx+4, y0+21, 2, 2, 58)
    elif kind in ('gate', 'gate_open'):
        drop = 0 if kind == 'gate' else 28
        for x in range(x0+1, x1, 5):
            for y in range(y0, y1-drop+1):
                if (x, y) in op: c.px(x, y, 32); c.px(x+1, y, 30) if (x+1, y) in op else None
            if (x, y1-drop) in op: c.px(x, y1-drop, 37)
        for cy in ((y0+14, y0+30) if kind == 'gate' else (y1-drop-2,)):
            for x in xs:
                if (x, cy) in op: c.px(x, cy, 37); c.px(x, cy+1, 31)
                if (x, cy+2) in op: c.px(x, cy+2, 34)
    for x in range(2, 46): c.px(x, 46, STONE[7]); c.px(x, 47, STONE[3])   # threshold step
    return c, emis

def skull_small():
    return grid_sprite(['.ooooo.', 'oWWWWwo', 'oWkWkso', 'oWWsWso', '.oWsso.', '..ooo..'], {'o': 1, 'W': 25, 'w': 61, 'k': 2, 's': 62})

def statue_hooded():
    rows = ['....oooooo......', '...oSSSSSSo.....', '..oSLLLLSSDo....', '..oSL1111SDo....', '..oSL1111DDo....', '..oSLL11SSDo....',
            '...oSSSSSDo.....', '..oSLLSSSSDo....', '.oSLLSSSSSDDo...', '.oSLLSSSSSSDo...', '.oSLSSSSSSSDo...', 'oSLLSSSSSSSDDo..',
            'oSLSSSSSSSSSDo..', 'oSLSSSSSSSSSDo..', 'oSLSSSSSSSSSDo..', 'oSLSSSSSSSSSDDo.', 'oSLSSSSSSSSSSDo.', 'oSLLSSSSSSSSSDo.',
            'oSLSSSSSSSSSSDo.', 'oSLSSSSSSSSSSDo.', 'oSLSSSSSSSSSSDo.', 'oSLSSSSSSSSSSDDo', 'oSLLSSSSSSSSSSDo', 'oSLSSSSSSSSSSSDo',
            'oSLSSSSSSSSSSSDo', 'oSLSSSSSSSSSSSDo', 'oSLSSSSSSSSSSSDo', 'ooooooooooooooooo'[:16], 'oLLLLLLLLLLLLLSo', 'oSSSSSSSSSSSSSDo',
            'oDDDDDDDDDDDDDDo', 'oooooooooooooooo']
    return grid_sprite(rows, {'o': 1, 'S': 35, 'L': 36, 'D': 30, '1': 1})

def walltop(edges, corners):
    """edges/corners: sets of 'N','E','S','W' / 'NE','SE','SW','NW' that are open (floor/face side)."""
    c = Cv(16, 16, 1)
    lipcol = {'S': STONE[2], 'E': STONE[2], 'N': STONE[6], 'W': STONE[6], 'SE': STONE[2], 'NW': STONE[6], 'NE': STONE[3], 'SW': STONE[3]}
    prof = [None, STONE[5], STONE[6], STONE[5], STONE[3]]
    for y in range(16):
        for x in range(16):
            best = (99, None)
            dist = {'N': y, 'S': 15-y, 'W': x, 'E': 15-x}
            for e in edges: best = min(best, (dist[e], e))
            for k in corners:
                dv = dist[k[0]]; dh = dist[k[1]]
                best = min(best, (max(dv, dh), k))
            d, src = best
            if d < 5:
                col = lipcol[src] if d == 0 else prof[d]
                if d in (1, 2, 3) and src in ('N', 'S') and (x % 8 == 3): col = STONE[3]   # coping joints
                if d in (1, 2, 3) and src in ('E', 'W') and (y % 8 == 3): col = STONE[3]
                c.px(x, y, col)
    return c

def walltop_set():
    out = {}
    E = ['N', 'E', 'S', 'W']
    for m in range(16):
        edges = {E[i] for i in range(4) if m >> i & 1}
        allowed = [k for k in ('NE', 'SE', 'SW', 'NW') if k[0] not in edges and k[1] not in edges]
        for cm in range(1 << len(allowed)):
            corners = {allowed[i] for i in range(len(allowed)) if cm >> i & 1}
            name = 'WT_' + (''.join(e for e in E if e in edges) or 'X') + ('_' + '_'.join(sorted(corners)) if corners else '')
            out[name] = walltop(edges, corners)
    return out

# ------------------------------------------------------------------ ground decals (transparent tiles, no outline)
def decal_tiles():
    D = {}
    for k in range(3):
        c = Cv(16, 16); m = blob(12, 9, 30+k, 0.3)
        for (a, b) in m:
            up, dn = (a, b-1) in m, (a, b+1) in m
            c.px(2+a, 3+b, 47 if not up else (45 if not dn else 46))
        for (a, b) in list(m)[:3]: c.px(2+a, 2+b, 48)
        D[f'Decal_Moss{k}'] = c
    for k in range(3):
        c = Cv(16, 16); rnd = random.Random(50+k)
        x, y = rnd.randint(1, 5), rnd.randint(1, 4)
        for i in range(14):
            c.px(x, y, 33)
            if rnd.random() < 0.5: x += 1
            else: y += 1
            if x > 14 or y > 14: break
        D[f'Decal_Crack{k}'] = c
    for k in range(3):
        c = Cv(16, 16); rnd = random.Random(60+k)
        for _ in range(4):
            w, h = rnd.randint(2, 4), rnd.randint(2, 3); x, y = rnd.randint(1, 15-w), rnd.randint(1, 14-h)
            c.rect(x, y, w, h, STONE[4]); c.hline(x, x+w-1, y, STONE[6]); c.hline(x, x+w-1, y+h, STONE[0])
        D[f'Decal_Rubble{k}'] = c
    for k in range(2):
        c = Cv(16, 16); m = blob(13, 8, 70+k, 0.2)
        for (a, b) in m:
            edge = any((a+dx, b+dy) not in m for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            c.px(1+a, 4+b, 39 if edge else 11)
        c.hline(4, 7, 7, 13); c.px(5, 6, 57)
        D[f'Decal_Puddle{k}'] = c
    for k in range(2):
        c = Cv(16, 16); m = blob(11, 7, 80+k, 0.35)
        for (a, b) in m: c.px(2+a, 4+b, 27 if any((a+dx, b+dy) not in m for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))) else 26)
        c.px(5, 6, 28); c.px(6, 6, 28); c.px(13, 3, 27); c.px(14, 3, 27); c.px(1, 12, 26); c.px(2, 12, 26)
        D[f'Decal_Blood{k}'] = c
    for k in range(2):
        c = Cv(16, 16)
        for (x, y, w, h) in ((2, 3, 6, 5), (8, 8, 6, 4), (5, 9, 4, 5))[:2+k]:
            c.rect(x, y, w, h, 25); c.hline(x, x+w-1, y+h-1, 61); c.vline(x+w-1, y, y+h-1, 61)
            for yy in range(y+1, y+h-1, 2): c.hline(x+1, x+w-3, yy, 62)
        D[f'Decal_Papers{k}'] = c
    for k in range(2):
        c = Cv(16, 16)
        for (x, y) in ((3, 9), (9, 5), (11, 11))[:2+k]:
            c.hline(x, x+3, y, 25); c.px(x-1, y, 61); c.px(x+4, y, 61); c.px(x-1, y+1, 62); c.px(x+4, y+1, 62)
        D[f'Decal_Bones{k}'] = c
    c = Cv(16, 16); m_ = blob(11, 9, 99, 0.3)
    for (a, b) in m_: c.px(3+a, 4+b, 33)
    for (x, y) in ((1, 3), (13, 12), (2, 13), (14, 5)): c.px(x, y, 33); c.px(x+1, y, 33)
    D['Decal_Soot'] = c
    # wall-foot ambient occlusion strips
    for side in ('N', 'W', 'E'):
        c = Cv(16, 16)
        for y in range(16):
            for x in range(16):
                d = {'N': y, 'W': x, 'E': 15-x}[side]
                along = x if side == 'N' else y
                if d == 0 or (d == 1 and along % 4 in (0, 1)): c.px(x, y, 33)
        D[f'Decal_AO_{side}'] = c
    return D

def rune_decals():
    out = []
    shapes = [['..X..', '.XXX.', 'XX.XX', '.XXX.', '..X..'], ['XXXXX', '..X..', '.XXX.', '..X..', 'XXXXX'],
              ['XX.XX', '.XXX.', '..X..', '.XXX.', 'XX.XX'], ['.XXX.', 'XX.XX', 'X...X', 'XX.XX', '.XXX.']]
    for k, sh in enumerate(shapes):
        a, g = Cv(16, 16), Cv(16, 16)
        for j, r in enumerate(sh):
            for i, ch in enumerate(r):
                if ch == 'X': a.px(5+i, 5+j, 6); g.px(5+i, 5+j, 9 if (i+j) % 2 else 8)
        out.append((f'Decal_Rune{k}', a, g))
    return out

def build_tilesets(out_dir):
    man = []
    # ---- floor
    F = Sheet('Dungeon_Floor', 256, 512, layers=('art', 'emissive'), grid=True)
    for k in range(4): F.add_tiles(f'Floor_Std{k}', paint_meta(11+k*17)[0], tileCollider='none', group='floor_std')
    for k in range(2): F.add_tiles(f'Floor_Detail{k}', paint_meta(90+k, mn=10, mx=22, chisel=True)[0], tileCollider='none', group='floor_std')
    for nm, fn in (('Cracked', var_cracked), ('Broken', var_broken), ('Moss', var_moss), ('Damaged', var_damaged),
                   ('Dark', var_darkened), ('Wet', var_water), ('Rubble', var_rubble)):
        for k in range(2): F.add_tiles(f'Floor_{nm}{k}', fn(11+k*17), tileCollider='none', group=f'floor_{nm.lower()}')
    F.newrow()
    for k, (g, w) in enumerate(((None, False), (None, True), ('eye', False), ('moon', False), ('trident', True), ('crown', False))):
        F.add_tiles(f'Floor_Deco{k}' if g is None else f'Floor_Engraved_{g}', deco_slab(k, g, w), tileCollider='none')
    F.newrow()
    names = [[f'Floor_Border_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    F.add_tiles('Floor_Border', border_frame(), names=names, tileCollider='none')
    tnames = [[f'Floor_ToEarth_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    F.add_tiles('Floor_ToEarth', transition_set(False), names=tnames, tileCollider='none')
    inames = [[f'Floor_EarthIsle_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    F.add_tiles('Floor_EarthIsle', transition_set(True), names=inames, tileCollider='none')
    F.add_tiles('Floor_Earth', (lambda c: (earth_tile(c, 0, 0, 16, 16), c)[1])(Cv(16, 16)), tileCollider='none')
    F.newrow()
    F.add_tiles('Floor_Ritual', ritual_floor(), tileCollider='none')
    a, g = magic_circle(); F.add_tiles('Floor_MagicCircle', a, g, tileCollider='none')
    man.append(F.save(out_dir))
    # ---- walls
    W = Sheet('Dungeon_Walls', 256, 512, layers=('art', 'emissive'), grid=True)
    def strip_names(n): return [[f'{n}_U'], [f'{n}_M'], [f'{n}_L']]
    for k in range(4):
        a, e = face_strip(200+k); W.add_tiles(f'Face_Plain{k}', a, e, names=strip_names(f'Face_Plain{k}'), tileCollider='grid', group='face_plain')
    for kind, n in (('cracked', 2), ('mossy', 2), ('collapsed', 1), ('pilaster', 1), ('window', 1), ('alcove', 1), ('relief', 1), ('edgeL', 1), ('edgeR', 1)):
        for k in range(n):
            a, e = face_strip(300+k*7+len(kind), kind)
            nm = f'Face_{kind.capitalize()}{k}' if n > 1 else f'Face_{kind[0].upper()+kind[1:]}'
            W.add_tiles(nm, a, e, names=strip_names(nm), tileCollider='grid', group=f'face_{kind}')
    W.newrow()
    for kind in ('ossuary', 'niche'):
        a, e = piece_32(kind); nm = f'Face_{kind.capitalize()}'
        W.add_tiles(nm, a, e, names=[[f'{nm}_{r}{i}' for i in range(2)] for r in 'UML'], tileCollider='grid', group='face_piece32')
    for kind in ('open', 'wood', 'gate', 'gate_open'):
        a, e = door_piece(kind); nm = 'Door_' + ''.join(p.capitalize() for p in kind.split('_'))
        W.add_tiles(nm, a, e, names=[[f'{nm}_{r}{i}' for i in range(3)] for r in 'UML'], tileCollider='grid', group='door')
    W.newrow()
    for nm, cv in walltop_set().items():
        W.add_tiles(nm, cv, tileCollider='grid', group='walltop')
    man.append(W.save(out_dir))
    # ---- decals
    Dc = Sheet('Dungeon_Decals', 256, 128, layers=('art', 'emissive'), grid=True)
    for nm, cv in decal_tiles().items(): Dc.add_tiles(nm, cv, tileCollider='none', group='decal')
    for nm, a, g in rune_decals(): Dc.add_tiles(nm, a, g, tileCollider='none', group='decal_rune')
    man.append(Dc.save(out_dir))
    return man
