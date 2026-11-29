# Region 03 — The Weeping Forest (exterior). Violet-crowned weeping willows, cursed glow flora, a bog crossed by a
# plank bridge, standing stones, a weeping shrine, hollow trees and fallen giants. Palette (master subset): moss floor
# 45-47 under violet litter, ink-dark wood 58-60/1, foliage slate-violet 2-5/6-8, curse glow 9-10, lantern warm 18-20/52,
# bog midnight 11-13 (no teal). Reuses Kingdom trees (recoloured), dead tree, rocks, bushes, logs, mushrooms, wisps.
import json, os, sys
from kingdom import *          # tree, bush, rock, log, glow_mushrooms, wisp_frames, nine_slice, inner_corners, INNER, wrap_px

LEAF = [2, 3, 4, 5, 7, 8]       # dark -> lit violet foliage
EMIS_V = EMIS | {9}
GREEN_TO_VIOLET = {45: 2, 46: 3, 47: 5, 48: 8}

def recolor(cv, mapping):
    cv.remap(lambda x, y, c: mapping.get(c))
    return cv

# ------------------------------------------------------------------ ground (32x32 metatiles)
def floor_meta(seed, lush=False):
    c = Cv(32, 32, 45); rnd = random.Random(seed)
    for _ in range(6):                                                  # shadowed violet litter
        m = blob(rnd.randint(6, 11), rnd.randint(3, 6), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 2 if (a + b) % 5 else 3)
    for _ in range(2):                                                  # moss cushions, top-lit
        m = blob(rnd.randint(5, 9), rnd.randint(3, 5), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 46)
        wrap_px(c, ox + 2, oy, 47); wrap_px(c, ox + 3, oy, 47)
    for _ in range(8 if lush else 4):                                   # fallen leaves: 2px, violet and rust
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); col = rnd.choice((6, 6, 4, 59))
        wrap_px(c, x, y, col); wrap_px(c, x + 1, y, col if col != 6 else 7)
    for _ in range(3 if lush else 1):
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for (dx, dy, col) in ((0, 0, 46), (-1, -1, 47), (1, -1, 47), (0, -2, 48)): wrap_px(c, x + dx, y + dy, col)
    return c

def path_meta(seed):
    c = Cv(32, 32, 58); rnd = random.Random(seed)
    for _ in range(6):
        m = blob(rnd.randint(5, 9), rnd.randint(3, 5), rnd.randint(0, 999), 0.3); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 59)
    for _ in range(2):                                                  # a root crossing the path
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for i in range(rnd.randint(6, 10)): wrap_px(c, x + i, y + (i // 3) % 2, 1); wrap_px(c, x + i, y + (i // 3) % 2 - 1, 60)
    for _ in range(5):
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, x, y, 4); wrap_px(c, x + 1, y, 3); wrap_px(c, x, y + 1, 1)
    for _ in range(4):
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, x, y, 6); wrap_px(c, x + 1, y, 7)
    return c

def bog_meta(seed):
    c = Cv(32, 32, 11); rnd = random.Random(seed)
    for _ in range(6):                                                  # ripple dashes
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for i in range(rnd.randint(2, 3)): wrap_px(c, x + i, y, 12)
    for _ in range(2):                                                  # moon glint
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, x, y, 13); wrap_px(c, x + 1, y, 54)
    for _ in range(1):                                                  # lily pad
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for (dx, dy) in ((0, 0), (1, 0), (2, 0), (0, 1), (1, 1), (2, 1), (1, -1)): wrap_px(c, x + dx, y + dy, 46)
        wrap_px(c, x, y - 1 + 1, 47); wrap_px(c, x + 3, y + 1, 45)
    return c

def bridge_tiles():
    """16x48 opaque column of an east-west plank bridge over bog water: north rail (T), planks (M), south rail (B)."""
    c = Cv(16, 48, 11)
    for y in range(0, 48):                                              # water above and below, darker toward the edges
        for x in range(16):
            if (x * 3 + y) % 11 == 0: c.px(x, y, 1)
    c.hline(3, 6, 2, 12); c.hline(9, 11, 45, 12); c.px(12, 3, 54)
    for y in range(11, 38):                                             # planks
        k = (y - 11) // 4
        c.hline(0, 15, y, 60 if k % 2 == 0 else 59)
        if (y - 11) % 4 == 3: c.hline(0, 15, y, 58)
        if (y - 11) % 4 == 1: c.px((k * 5) % 13 + 1, y, 1); c.px((k * 5 + 8) % 13 + 1, y, 1)
    c.hline(0, 15, 38, 1)                                               # shadow under the south edge
    for (y0, y1) in ((6, 10), (38, 42)):                                # rails with a post per column
        c.rect(0, y0 + 1, 16, 2, 59); c.hline(0, 15, y0 + 1, 60); c.hline(0, 15, y0 + 3, 58)
        c.rect(6, y0 - 3, 3, y1 - y0 + 4, 59); c.vline(6, y0 - 3, y1, 60); c.vline(8, y0 - 3, y1, 58); c.hline(6, 8, y0 - 3, 17)
    return c

def canopy_tile():
    c = Cv(16, 16, 1)
    for (cx, cy, r) in ((4, 4, 5), (12, 6, 5), (6, 13, 5), (14, 14, 4), (0, 10, 4), (16, 0, 4), (0, 0, 3)):
        for y in range(-r, r + 1):
            for x in range(-r, r + 1):
                if x * x + y * y <= r * r:
                    c.px((cx + x) % 16, (cy + y) % 16, 3 if x + y < -r // 2 else 2)
    for (x, y) in ((3, 2), (11, 4), (5, 11)): c.px(x, y, 4)
    return c

def forest_decals():
    D = {}
    c = Cv(16, 16); rnd = random.Random(1300)                          # leaf litter
    for _ in range(7):
        x, y = rnd.randint(1, 13), rnd.randint(1, 14); col = rnd.choice((6, 7, 4, 59)); c.px(x, y, col); c.px(x + 1, y, col)
    D['Forest_Litter'] = c
    c = Cv(16, 16)                                                       # surface roots
    c.line(0, 9, 6, 6, 1); c.line(6, 6, 15, 8, 1); c.line(0, 8, 6, 5, 59); c.line(6, 5, 15, 7, 59); c.line(5, 7, 3, 14, 1); c.line(10, 7, 13, 14, 1)
    D['Forest_Roots'] = c
    for k in range(2):                                                   # ferns
        c = Cv(16, 16); rnd = random.Random(1310 + k)
        for _ in range(2):
            bx, by = rnd.randint(4, 11), rnd.randint(9, 14)
            for i in range(6):
                for s in (-1, 1): c.px(bx + s * (i // 2 + 1), by - i, 46 if i < 4 else 47)
            c.vline(bx, by - 6, by, 45)
        D[f'Forest_Fern{k}'] = c
    for k in range(2):                                                   # weeping-violet flowers (glow)
        a, g = Cv(16, 16), Cv(16, 16); rnd = random.Random(1320 + k)
        for _ in range(4):
            x, y = rnd.randint(2, 13), rnd.randint(4, 14)
            a.vline(x, y, y + 2, 46); a.px(x - 1, y, 7); a.px(x + 1, y, 7); a.px(x, y - 1, 9); g.px(x, y - 1, 9); a.px(x, y + 3, 45)
        D[f'Forest_Flowers{k}'] = (a, g)
    c = Cv(16, 16)                                                       # reeds at the bog's edge
    for (x, h) in ((3, 9), (5, 12), (8, 8), (11, 11), (13, 7)):
        c.vline(x, 15 - h, 15, 46); c.px(x, 15 - h, 47)
        if h > 9: c.rect(x, 15 - h + 1, 1, 3, 59)
    D['Forest_Reeds'] = c
    return D

# ------------------------------------------------------------------ props
def willow(seed, w=76, h=92, young=False):
    """Weeping willow: clumped violet crown (lit top-left) and curtains of leafy strands hanging in bunches."""
    rnd = random.Random(seed); c = Cv(w, h); e = Cv(w, h)
    cx = w // 2; tw = 5 if young else 7
    c.poly([(cx - tw, h - 1), (cx + tw, h - 1), (cx + tw - 3, h * 0.42), (cx - tw + 3, h * 0.42)], 58)   # gnarled trunk
    for y in range(int(h * 0.42), h):
        c.px(cx - tw + 3 + (y % 5 == 0), y, 59); c.px(cx + tw - 3, y, 1)
    c.poly([(cx - tw - 6, h - 1), (cx - tw, h - 7), (cx - tw, h - 1)], 58); c.poly([(cx + tw, h - 7), (cx + tw + 6, h - 1), (cx + tw, h - 1)], 58)
    crx, ccy = w // 2 - 3, int(h * 0.27)
    r0 = int(w * 0.17)
    clumps = [(cx, ccy - r0 // 2, r0 + 2), (cx - crx + r0, ccy + 2, r0), (cx + crx - r0, ccy + 2, r0), (cx - crx // 2, ccy - r0 + 2, r0 - 1),
              (cx + crx // 2, ccy - r0 + 3, r0 - 1), (cx, ccy + r0 // 2, r0)]
    for (ux, uy, r) in clumps:
        for y in range(uy - r, uy + r):
            for x in range(ux - r, ux + r):
                if math.hypot(x - ux, (y - uy) * 1.15) < r:
                    dl = math.hypot(x - (ux - r * 0.35), (y - (uy - r * 0.4)) * 1.15) / r
                    c.px(x, y, LEAF[3] if dl < 0.5 else (LEAF[2] if dl < 1.0 else LEAF[1]))
    for (ux, uy, r) in clumps:                                          # moonlit rim + a lit tuft per clump
        for ang in range(205, 295, 3):
            a = math.radians(ang); x = int(ux + (r - 1) * math.cos(a)); y = int(uy + (r - 1) * math.sin(a) / 1.15)
            if c.get(x, y) in LEAF: c.px(x, y, 53)
        c.px(ux - r // 2, uy - r // 2, LEAF[4]); c.px(ux - r // 2 + 1, uy - r // 2, LEAF[4])
    def bottom(x):                                                      # lowest crown pixel in this column
        for y in range(h - 1, -1, -1):
            if c.get(x, y) in LEAF or c.get(x, y) == 53: return y
        return None
    x = cx - crx + 1
    while x < cx + crx - 1:
        n = rnd.randint(2, 4)                                           # a bunch of strands, then a gap
        base_len = rnd.randint(int(h * 0.22), int(h * 0.5)) if not young else rnd.randint(int(h * 0.18), int(h * 0.36))
        for k in range(n):
            sx = x + k * 2
            if abs(sx - cx) < tw + 1 and rnd.random() < 0.8: continue  # keep the trunk readable
            top = bottom(sx)
            if top is None: continue
            L = min(base_len + rnd.randint(-5, 5), h - 3 - top)
            for i in range(max(0, L)):
                drift = round(math.sin((i + sx) / 7.0))
                col = LEAF[2] if sx < cx else LEAF[1]
                c.px(sx + drift, top + i, col)
                if i % 3 == 1: c.px(sx + drift + (1 if (i // 3) % 2 else -1), top + i, LEAF[1] if sx < cx else LEAF[0])   # leaf nubs
            tip = (sx + round(math.sin((L + sx) / 7.0)), top + L)
            if L > 0:
                c.px(*tip, LEAF[4])
                if rnd.random() < 0.25: c.px(*tip, 9); e.px(*tip, 9)
        x += n * 2 + rnd.randint(1, 3)
    glow = {(x, y): e.get(x, y) for y in range(h) for x in range(w) if e.get(x, y) is not None}
    c.outline(1)
    for (x, y), v in glow.items(): c.px(x, y, v)
    return c, e

def gnarled_tree():
    art, emis = tree('oak', 7)
    return recolor(art, GREEN_TO_VIOLET), emis

def hollow_tree():
    c = Cv(56, 70); e = Cv(56, 70)
    c.poly([(14, 69), (42, 69), (38, 20), (18, 20)], 58)                # huge trunk
    for y in range(20, 70): c.px(18 + (y % 4 == 0), y, 59); c.px(20, y, 59) if y % 7 == 0 else None; c.px(38, y, 1); c.px(37, y, 1) if y % 3 else None
    c.poly([(6, 69), (14, 60), (16, 69)], 58); c.poly([(40, 60), (50, 69), (40, 69)], 58)
    for (x0, y0, x1, y1) in ((20, 22, 6, 6), (36, 22, 52, 4), (28, 20, 30, 0), (22, 24, 12, 14)):   # broken limbs
        c.line(x0, y0, x1, y1, 58); c.line(x0 + 1, y0, x1 + 1, y1, 59)
    op = blob(12, 18, 1401, 0.15)
    for (a, b) in op:
        col = 6 if b < 5 else (7 if b < 11 else 8)
        c.px(22 + a, 40 + b, col)
        if b > 9: e.px(22 + a, 40 + b, 9 if b > 13 else 8)
    for (x, y) in ((26, 54), (29, 55), (31, 53)): c.px(x, y, 10); e.px(x, y, 10)
    moss(c, 26, 66, 10, 3, 3, dens=2.0)
    for (x, y) in ((16, 30), (40, 44), (19, 58)): c.rect(x, y, 3, 2, 7); c.px(x + 1, y, 9); e.px(x + 1, y, 9)   # bracket fungus
    c.outline(1)
    for y in range(70):
        for x in range(56):
            if e.get(x, y) is not None: c.px(x, y, e.get(x, y))
    return c, split_emissive(c, EMIS_V | {8})

def fallen_giant():
    c = Cv(68, 26)
    c.rect(2, 7, 58, 14, 58); c.hline(2, 59, 7, 59); c.hline(2, 59, 8, 59); c.hline(2, 59, 20, 1)
    for x in range(6, 58, 7): c.vline(x, 10, 19, 1)
    c.ellipse(55, 5, 12, 18, 59); c.ellipse(57, 8, 8, 12, 17); c.ellipse(59, 11, 4, 6, 58)
    for x in range(4, 50, 9): c.line(x, 6, x + 3, 2, 58)                # snapped branch stubs
    moss(c, 22, 8, 16, 3, 9, dens=2.2)
    for (x, y) in ((14, 13), (33, 15), (44, 12)): c.rect(x, y, 3, 2, 7); c.px(x + 1, y, 9)
    c.outline(1)
    return finish(c, emis_ids=EMIS_V)

def stump():
    c = Cv(24, 18)
    c.rect(4, 6, 16, 10, 58); c.vline(4, 6, 15, 59); c.vline(19, 6, 15, 1)
    c.ellipse(4, 2, 16, 8, 60); c.ellipse(6, 3, 12, 5, 17); c.ellipse(9, 4, 6, 3, 59)
    c.poly([(0, 17), (5, 12), (6, 17)], 58); c.poly([(18, 12), (24, 17), (18, 17)], 58)
    moss(c, 8, 14, 5, 2, 4, dens=1.6)
    c.outline(1)
    return finish(c)

def thorns(seed):
    c = Cv(30, 18); rnd = random.Random(seed)
    for _ in range(9):
        x0, y0 = rnd.randint(2, 27), rnd.randint(8, 16); x1, y1 = x0 + rnd.randint(-9, 9), rnd.randint(1, 8)
        c.line(x0, y0, x1, y1, 2); c.line(x0 + 1, y0, x1 + 1, y1, 1)
        for t in range(2, 7, 2):
            px_, py_ = x0 + (x1 - x0) * t // 8, y0 + (y1 - y0) * t // 8
            c.px(px_ - 1, py_, 6); c.px(px_ + 2, py_ - 1, 6)
    for (x, y) in ((8, 6), (19, 4)): c.px(x, y, 9)                      # one cursed bloom each
    c.outline(1)
    return finish(c, emis_ids=EMIS_V)

def glowcaps():
    c = Cv(18, 14)
    for (x, y, h) in ((2, 13, 4), (7, 13, 7), (13, 13, 5)):
        c.vline(x + 1, y - h, y, 61)
        c.ellipse(x - 1, y - h - 2, 5, 3, 7); c.px(x, y - h - 2, 10); c.px(x + 1, y - h - 2, 9)
    return finish(c, emis_ids=EMIS_V)

def standing_stone(broken=False, seed=1):
    h = 26 if broken else 40
    c = Cv(18, h); e = Cv(18, h)
    top = 12 if broken else 2
    c.poly([(3, h - 1), (15, h - 1), (14, top + 4), (11, top), (6, top + 1), (4, top + 5)], STONE[4])
    for y in range(top, h):
        for x in range(18):
            v = c.get(x, y)
            if v == STONE[4]:
                if x < 7: c.px(x, y, STONE[5])
                elif x > 11: c.px(x, y, STONE[3])
    if broken: c.hline(4, 14, top + 4, STONE[6]); c.px(9, top + 3, STONE[2])
    runes = [(8, top + 8), (9, top + 9), (8, top + 10), (10, top + 13), (9, top + 14), (8, top + 15), (9, top + 18)]
    for (x, y) in runes[: 4 if broken else 7]: c.px(x, y, 9); e.px(x, y, 9)
    moss(c, 7, h - 4, 5, 3, seed, dens=1.8)
    c.outline(1)
    return finish(c, emis_ids=EMIS_V)

def weeping_shrine():
    c = Cv(30, 46)
    box3q(c, 1, 34, 28, 4, 7, STONE, 5, 3)
    st = statue_hooded()
    c.stamp(st, 7, 2)
    for y in range(9, 16): c.px(12, y, 7); c.px(17, y, 7)               # violet tears
    c.px(12, 16, 9); c.px(17, 16, 9)
    moss(c, 8, 30, 8, 4, 11, dens=2.0); moss(c, 20, 36, 5, 2, 12, dens=1.6)
    for (x, h) in ((4, 4), (25, 3)):
        for y in range(34 - h, 34): c.px(x, y, 25)
        c.px(x, 33 - h, 9)
    c.outline(1)
    return finish(c, emis_ids=EMIS_V)

def lantern_post():
    c = Cv(20, 44)
    c.line(8, 43, 9, 6, 59); c.line(9, 43, 10, 6, 58)                   # crooked pole
    c.line(10, 6, 15, 8, 59); c.vline(15, 8, 11, 30)                    # arm + chain
    c.rect(13, 12, 5, 7, 30); c.rect(14, 13, 3, 5, 18); c.px(15, 14, 19); c.px(15, 15, 20); c.hline(13, 17, 12, 31); c.hline(13, 17, 18, 33)
    c.ellipse(5, 40, 10, 4, 58)
    c.outline(1)
    return finish(c)

def violet_wisp_frames():
    return [recolor(f, {55: 7, 56: 9, 57: 10}) for f in wisp_frames()]

def particle_extra():
    return {'Petal': grid_sprite(['XX'], {'X': 7}), 'Spore': grid_sprite(['W'], {'W': 10})}

# ------------------------------------------------------------------ build
def build(out):
    os.makedirs(out, exist_ok=True); man = []
    G = Sheet('Forest_Ground', 256, 320, layers=('art', 'emissive'), grid=True)
    for k in range(3): G.add_tiles(f'Forest_Floor{k}', floor_meta(1100 + k, lush=k == 2), tileCollider='none', group='floor')
    for k in range(2): G.add_tiles(f'Forest_Path{k}', path_meta(1120 + k), tileCollider='none', group='path')
    G.add_tiles('Forest_Bog0', bog_meta(1130), tileCollider='grid', group='bog')
    G.add_tiles('Forest_Bog1', bog_meta(1131), tileCollider='grid', group='bog')
    G.newrow()
    names = lambda p: [[f'{p}_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    for nm, inner, outer in (('Forest_PathToFloor', path_meta(1120), floor_meta(1100)), ('Forest_BogToFloor', bog_meta(1130), floor_meta(1101))):
        ns = nine_slice(inner, outer)
        G.add_tiles(nm, ns, names=names(nm), tileCollider='none', group='transition')
        G.add_tiles(nm + '_I', inner_corners(ns, outer), names=[[f'{nm}_I{c}' for c in INNER]], tileCollider='none', group='inner_corner')
    G.newrow()
    for nm, cv in forest_decals().items():
        if isinstance(cv, tuple): G.add_tiles(nm, cv[0], cv[1], tileCollider='none', group='decal')
        else: G.add_tiles(nm, cv, tileCollider='none', group='decal')
    br = bridge_tiles()                                                 # rails block (T on WallsBack, B on WallsFront), planks walkable
    G.add_tiles('Forest_Bridge_T', sub(br, 0, 0, 16, 16), tileCollider='grid', group='bridge')
    G.add_tiles('Forest_Bridge_M', sub(br, 0, 16, 16, 16), tileCollider='none', group='bridge')
    G.add_tiles('Forest_Bridge_B', sub(br, 0, 32, 16, 16), tileCollider='grid', group='bridge')
    G.add_tiles('Forest_Canopy', canopy_tile(), tileCollider='grid', group='canopy')
    man.append(G.save(out))

    S = Sheet('Forest_Flora', 320, 320, layers=('art', 'emissive'))
    def add(nm, art_emis, **meta):
        art, emis = art_emis
        S.add(nm, art, emis, layer=meta.pop('layer', 'Default'), **meta)
    w = willow(1201); add('Willow_Weeping', (w[0], w[1]), collider=[14, 6], shadow='Shadow_XL')
    w = willow(1202, 54, 68, young=True); add('Willow_Young', (w[0], w[1]), collider=[10, 6], shadow='Shadow_L')
    add('Tree_Gnarled', gnarled_tree(), collider=[10, 6], shadow='Shadow_L')
    add('Tree_Hollow', hollow_tree(), collider=[26, 10], shadow='Shadow_XL', light=dict(color='#9a5fd6', intensity=0.7, radius=2.6, y=22))
    S.newrow()
    add('Fallen_Giant', fallen_giant(), collider=[58, 10], shadow='Shadow_XL')
    add('Stump', stump(), collider=[16, 6], shadow='Shadow_M')
    add('Thorns0', thorns(1501), collider=[26, 8], shadow='Shadow_M'); add('Thorns1', thorns(1502), collider=[26, 8], shadow='Shadow_M')
    add('Glowcaps', glowcaps(), light=dict(color='#9a5fd6', intensity=0.5, radius=1.8, y=6))
    add('Standing_Stone', standing_stone(seed=1), collider=[12, 6], shadow='Shadow_M', light=dict(color='#9a5fd6', intensity=0.45, radius=2.0, y=20))
    add('Standing_Stone_Broken', standing_stone(True, 2), collider=[12, 6], shadow='Shadow_M')
    add('Weeping_Shrine', weeping_shrine(), collider=[26, 10], shadow='Shadow_L', light=dict(color='#9a5fd6', intensity=0.6, radius=2.4, y=24))
    add('Lantern_Post', lantern_post(), collider=[6, 4], shadow='Shadow_S', light=dict(color='#ea7424', intensity=0.9, radius=3.6, y=29))
    man.append(S.save(out))

    P = Sheet('Forest_Particles', 16, 16)
    for nm, cv in particle_extra().items(): P.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(P.save(out))

    frames = violet_wisp_frames()
    strip = Cv(64, 16)
    for f, fr in enumerate(frames): strip.stamp(fr, f * 16, 0)
    strip.save(os.path.join(out, 'Forest_Animated_art.png'))
    man.append(dict(name='Forest_Animated', w=64, h=16, layers=['art'], frames=4, frameWidth=16, entries=[
        dict(name='Anim_VioletWisp', x=0, y=0, w=16, h=16, kind='anim', frames=4, frameMs=[170, 140, 170, 140], pivot=[8, 8], layer='FX', emissive=False,
             light=dict(color='#9a5fd6', intensity=0.8, radius=2.5, y=8))]))
    json.dump(man, open(os.path.join(out, 'forest_manifest.json'), 'w'), indent=0)
    return man

if __name__ == '__main__':
    m = build(sys.argv[1]); print([(s['name'], s['h'], len(s['entries'])) for s in m])
