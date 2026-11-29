# Region 04 — The Sunken Cathedral (interior). The style guide's Sunken Sanctum palette: teal stone 39-44, midnight 11-13,
# moss 45-48, spectral cyan 55-57, pale blue 14-15; crystals light the place; standing water and channels.
# Flooded nave with clustered pillars and rotten pews, water channels in the aisles, lancet and rose windows, a sunken
# altar, a baptismal font, a fallen bell. Reuses the dungeon autotiler/wall tops, cyan crystals, candelabra, wisp, rubble.
import json, os, sys
from kingdom import *          # nine_slice, inner_corners, INNER, wrap_px, dun_props helpers

TEAL9 = [1, 39, 40, 41, 42, 43, 44, 14, 15]          # 9-step ramp so the dungeon pillar/arch/ashlar helpers work in teal
EMIS_S = EMIS | {56}                                  # cyan glow (57 already emissive)

# ------------------------------------------------------------------ floors (32x32 metatiles)
def flag_meta(seed, variant='plain'):
    c = Cv(32, 32, 39); rnd = random.Random(seed)
    courses = [(0, 16, [16, 16]), (16, 16, [12, 20])]
    for ci, (cy, ch, widths) in enumerate(courses):
        x = rnd.randint(0, 31)
        for w in widths:
            b = rnd.choice((3, 3, 4))
            for yy in range(ch - 1):
                for xx in range(w - 1):
                    col = TEAL9[b]
                    if yy == 0 or xx == 0: col = TEAL9[b + 1]
                    if yy == ch - 2 or xx == w - 2: col = TEAL9[b - 1]
                    wrap_px(c, x + xx, cy + yy, col)
            if variant == 'cracked' and w >= 16: crack(c, (x + w // 2) % 32, cy + 2, 10, rnd, ramp=TEAL9)
            x += w
    if variant == 'mossy':
        for (x, y) in [(x, y) for y in range(32) for x in range(32) if c.get(x, y) == 39]:
            if rnd.random() < 0.6: c.px(x, y, 46 if rnd.random() < 0.7 else 47)
        moss(c, rnd.randint(6, 26), rnd.randint(6, 26), 5, 3, seed, dens=1.6)
    if variant == 'wet':                                                 # a skin of standing water on the stone
        m = blob(18, 10, seed, 0.25); ox, oy = rnd.randint(4, 12), rnd.randint(6, 16)
        for (a, b) in m:
            edge = any((a + dx, b + dy) not in m for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            c.px(ox + a, oy + b, 39 if edge else 12)
        c.hline(ox + 4, ox + 7, oy + 3, 13); c.px(ox + 5, oy + 2, 57)
    return c

def mosaic_block():
    """64x64 (4x4 tiles): a teal-and-gold rose mosaic for the crossing, centred on the encounter clearing."""
    c = Cv(64, 64, 40)
    for y in range(64):
        for x in range(64):
            dx, dy = x - 31.5, y - 31.5; r = math.hypot(dx, dy); a = math.atan2(dy, dx)
            if r > 31: continue
            if r > 29: col = 50
            elif r > 27: col = 41
            elif r > 14: col = 43 if int((a + math.pi) / (math.pi / 8)) % 2 else 42
            elif r > 12: col = 51
            elif r > 5: col = 56 if int((a + math.pi) / (math.pi / 4)) % 2 else 55
            else: col = 57 if r < 2 else 50
            c.px(x, y, col)
    for (x, y) in [(x, y) for y in range(64) for x in range(64) if c.get(x, y) in (42, 43) and (x * 7 + y * 3) % 13 == 0]: c.px(x, y, 40)   # lost tesserae
    return c

def water_meta(seed):
    """Style guide water: dark body, short ripple dashes, a glint; darker toward the centre."""
    c = Cv(32, 32, 40); rnd = random.Random(seed)
    m = blob(22, 16, seed, 0.3)                                          # deeper, darker centre
    for (a, b) in m: wrap_px(c, 5 + a, 8 + b, 39)
    for _ in range(10):                                                  # ripple dashes (lit on top, dark under)
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for i in range(rnd.randint(2, 4)): wrap_px(c, x + i, y, 42 if i else 43); wrap_px(c, x + i, y + 1, 39)
    for _ in range(2):
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for i in range(4): wrap_px(c, x + i, y, 11)                     # reflected band
    for _ in range(3):                                                   # glints
        x, y = rnd.randint(0, 31), rnd.randint(0, 31); wrap_px(c, x, y, 57); wrap_px(c, x + 1, y, 44)
    return c

def sanctum_decals():
    D = {}
    c = Cv(16, 16); moss(c, 8, 9, 6, 4, 1601, dens=1.8); D['Sanctum_Moss'] = c
    c = Cv(16, 16); rnd = random.Random(1610)                             # barnacles
    for _ in range(6):
        x, y = rnd.randint(2, 13), rnd.randint(2, 13); c.px(x, y, 44); c.px(x + 1, y, 42); c.px(x, y + 1, 41)
    D['Sanctum_Barnacles'] = c
    a, g = Cv(16, 16), Cv(16, 16); rnd = random.Random(1620)              # stained-glass shards (catch the light)
    for col in (28, 13, 19, 8, 56):
        x, y = rnd.randint(2, 12), rnd.randint(2, 12); a.px(x, y, col); a.px(x + 1, y + 1, col)
        if col == 56: g.px(x, y, 56)
    D['Sanctum_Glass'] = (a, g)
    c = Cv(16, 16)                                                       # kelp washed over the floor
    for (x0, y0) in ((2, 12), (8, 14)):
        for i in range(9): c.px(x0 + i, y0 - (i % 3 == 0), 46 if i % 2 else 47)
    D['Sanctum_Kelp'] = c
    c = Cv(16, 16)                                                       # puddle
    m = blob(10, 5, 1630, 0.25)
    for (a2, b) in m: c.px(3 + a2, 6 + b, 12)
    c.hline(5, 7, 7, 13); c.px(6, 6, 57)
    D['Sanctum_Puddle'] = c
    return D

# ------------------------------------------------------------------ wall faces (16x48: U, M, L) and pieces
def waterline(c, x0, w, seed):
    """Lower half stained by the flood: darker stone, algae in the joints, drip streaks."""
    rnd = random.Random(seed)
    for y in range(28, 44):
        for x in range(x0, x0 + w):
            v = c.get(x, y)
            if v in TEAL9 and v not in (1,): c.px(x, y, TEAL9[max(1, TEAL9.index(v) - 1)])
            if v == 39 and rnd.random() < 0.5: c.px(x, y, 45 if y > 34 else 46)
    for x in range(x0, x0 + w): c.px(x, 28, 47 if (x + seed) % 3 else 46)   # tide mark
    for _ in range(2):
        x = rnd.randint(x0 + 1, x0 + w - 2)
        for y in range(29, 29 + rnd.randint(4, 9)): c.px(x, y, 39)

def face_base(seed, w=16):
    c = Cv(w, 48)
    ashlar(c, 0, 4, w, 40, seed, ramp=TEAL9, bases=(4, 5), ao_rows=1)
    for x in range(w):
        c.px(x, 0, 44); c.px(x, 1, 43); c.px(x, 2, 41 if x % 4 else 42); c.px(x, 3, 1)
        c.px(x, 44, 43); c.px(x, 45, 41); c.px(x, 46, 40); c.px(x, 47, 1)
    waterline(c, 0, w, seed)
    return c

def sanctum_face(seed, kind='plain'):
    c = face_base(seed); e = None
    if kind == 'pilaster':                                               # gothic rib column
        for y in range(4, 44):
            for x in range(4, 12):
                t = (x - 4 + 0.5) / 8; c.px(x, y, TEAL9[max(1, min(8, 5 + cyl_light(t)))])
            if y % 12 == 4: c.hline(4, 11, y, 41)
        c.vline(3, 4, 43, 1); c.vline(12, 4, 43, 1); waterline(c, 3, 10, seed)
    elif kind == 'edgeL':
        for y in range(4, 44): c.px(0, y, 1); c.px(1, y, 44); c.px(2, y, 43)
    elif kind == 'edgeR':
        for y in range(4, 44): c.px(15, y, 1); c.px(14, y, 39); c.px(13, y, 40)
    elif kind == 'cracked': crack(c, 7, 6, 24, random.Random(seed), ramp=TEAL9)
    return c, e

def lancet_window():
    """32x48: twin lancets of stained glass, glowing (glass in the unlit layer)."""
    c = face_base(1701, 32); e = Cv(32, 48)
    panes = [(55, 56), (8, 9), (19, 20), (13, 14)]
    for k, ox in enumerate((3, 17)):
        inner = arch_frame(c, ox, 5, 8, 26, 2, ramp=TEAL9, seed=3 + k)
        y0 = min(y for _, y in inner)
        for (x, y) in inner:
            if (y - y0) % 7 == 6: c.px(x, y, 1); continue
            base, hi = panes[((y - y0) // 7 + k) % 4]
            col = hi if (x + y) % 5 == 0 else base
            c.px(x, y, col); e.px(x, y, col)
    c.hline(2, 29, 34, 44); c.hline(2, 29, 35, 40)
    return c, e

def rose_window():
    """48x48: rose window with tracery in the apse wall."""
    c = face_base(1711, 48); e = Cv(48, 48)
    cols = [56, 9, 20, 14, 56, 28, 20, 9]
    for y in range(4, 40):
        for x in range(4, 44):
            dx, dy = x - 23.5, y - 21.5; r = math.hypot(dx, dy); a = math.atan2(dy, dx)
            if r > 18: continue
            if r > 16: col = 44 if dx + dy < 0 else 41
            elif abs((a / (math.pi / 4)) % 1 - 0.5) > 0.44 or 6.5 < r < 8: col = 1   # tracery
            elif r < 3: col = 57
            else: col = cols[int((a + math.pi) / (math.pi / 4)) % 8] if r > 8 else (55 if (x + y) % 2 else 56)
            c.px(x, y, col)
            if col not in (1, 44, 41): e.px(x, y, col)
    return c, e

def organ_pipes():
    """32x48: the cathedral organ, verdigris-gold pipes rising from a wooden case."""
    c = face_base(1721, 32)
    for k, x in enumerate(range(3, 29, 3)):
        top = 6 + abs(k - 4) * 3
        for y in range(top, 34):
            c.px(x, y, 50); c.px(x + 1, y, 51 if y > top + 1 else 19)
            if (y + k) % 9 == 0: c.px(x, y, 47); c.px(x + 1, y, 48)          # verdigris
        c.px(x, top, 1); c.px(x + 1, top, 1); c.hline(x, x + 1, 30, 1)
    c.rect(2, 34, 28, 9, 59); c.hline(2, 29, 34, 60); c.hline(2, 29, 42, 58)
    for x in range(5, 28, 6): c.rect(x, 36, 3, 4, 58)
    return c, None

# ------------------------------------------------------------------ props
def cathedral_pillar(broken=False):
    p = make_pillar(10, 60, broken=broken, seed=7, ramp=TEAL9)
    for y in range(40, p.h - 6):                                         # flood stain and algae
        for x in range(p.w):
            v = p.get(x, y)
            if v in TEAL9 and v != 1: p.px(x, y, TEAL9[max(1, TEAL9.index(v) - 1)])
    for x in range(p.w):                                                 # tide mark with algae
        if p.get(x, 40) not in (None, 1): p.px(x, 40, 47 if x % 3 else 46)
        if p.get(x, 41) not in (None, 1) and x % 2: p.px(x, 41, 46)
    return p, split_emissive(p, EMIS_S)

def pew(broken=False):
    c = Cv(40, 22)
    box3q(c, 1, 9, 38, 3, 6, WOOD, 2, 1)                                 # seat
    c.rect(1, 2, 38, 7, WOOD[1]); c.hline(1, 38, 2, WOOD[2]); c.hline(1, 38, 8, WOOD[0])   # backrest
    for x in (2, 37): c.rect(x - 1, 2, 3, 18, WOOD[2]); c.vline(x - 1, 2, 19, WOOD[3])
    moss(c, 12, 15, 10, 2, 3, dens=1.8)
    if broken:
        for x in range(22, 39):                                         # snapped backrest
            for y in range(2, 9): c.a[y][x] = None
        c.line(22, 9, 30, 6, WOOD[0]); c.line(30, 6, 36, 9, WOOD[2])
    c.outline(1)
    return finish(c, outline=False)

def sunken_altar():
    c = Cv(44, 32)
    box3q(c, 1, 12, 42, 9, 10, TEAL9, 5, 3)
    c.hline(2, 41, 21, 50); c.hline(2, 41, 22, 49)
    for x in (8, 22, 36):
        op = arch_mask(6, 7, 5)[0]
        for (a, b) in op: c.px(x - 3 + a, 23 + b, 39)
    c.rect(18, 5, 8, 8, 50); c.hline(18, 25, 5, 51); c.rect(20, 7, 4, 4, 55); c.px(21, 8, 57); c.px(22, 8, 56); c.px(21, 9, 56)   # reliquary of light
    c.vline(21, 0, 4, 51); c.hline(19, 23, 2, 51)
    for (x, h) in ((5, 10), (40, 8)):                                    # kelp grown over the altar
        for i in range(h): c.px(x + (i // 3) % 2, 21 - i, 46 if i % 2 else 47)
    moss(c, 30, 13, 6, 2, 9, dens=1.6)
    c.outline(1)
    return c, split_emissive(c, EMIS_S)

def font():
    c = Cv(26, 26)
    c.rect(9, 14, 8, 10, 42); c.vline(9, 14, 23, 43); c.vline(16, 14, 23, 40)
    c.ellipse(1, 4, 24, 12, 43); c.ellipse(3, 5, 20, 8, 41); c.ellipse(5, 6, 16, 5, 56); c.hline(8, 12, 7, 57)
    c.rect(6, 23, 14, 3, 41); c.hline(6, 19, 23, 43)
    moss(c, 13, 20, 4, 2, 5, dens=1.6)
    c.outline(1)
    return c, split_emissive(c, EMIS_S)

def saint_statue():
    c = Cv(22, 48)
    box3q(c, 1, 38, 20, 3, 7, TEAL9, 5, 3)
    st = statue_hooded()
    c.stamp(recolor_teal(st), 3, 7)
    for ang in range(0, 360, 12):                                        # gilded halo ring
        a = math.radians(ang); c.px(11 + round(6 * math.cos(a)), 6 + round(3.2 * math.sin(a)), 51 if ang < 180 else 50)
    moss(c, 8, 40, 6, 3, 8, dens=1.5)
    c.outline(1)
    return finish(c, outline=False)

def recolor_teal(cv):
    m = {35: 42, 36: 43, 30: 40}
    cv.remap(lambda x, y, c: m.get(c))
    return cv

def bell_fallen():
    """The cathedral bell, fallen through the floor and sunk upright: bronze with verdigris and a crack."""
    c = Cv(30, 28)
    for y in range(2, 25):
        t = (y - 2) / 22
        half = 4 + round(9 * t ** 1.6) + (1 if y > 21 else 0)              # dome narrows to the crown, flares to the lip
        for x in range(15 - half, 15 + half):
            u = (x - (15 - half) + 0.5) / (2 * half)
            col = 51 if 0.18 < u < 0.34 else (50 if u < 0.7 else 49)
            if y > 21: col = 51 if u < 0.5 else 50                         # lip band
            c.px(x, y, col)
    c.rect(12, 0, 6, 3, 49); c.hline(12, 17, 0, 50)                       # crown loop
    for (x, y) in ((10, 9), (19, 12), (13, 16), (22, 18), (8, 19)):       # verdigris runs
        for k in range(3): c.px(x, y + k, 47 if k else 48)
    c.line(17, 6, 15, 13, 1); c.line(15, 13, 18, 19, 1)                   # crack
    for x in range(1, 29): c.px(x, 25, 41); c.px(x, 26, 40)               # broken floor it sank into
    c.rect(3, 23, 4, 3, 42); c.rect(23, 23, 5, 3, 43)
    c.outline(1)
    return finish(c)

def chandelier_fallen():
    c = Cv(38, 16)
    c.ellipse(1, 3, 36, 11, 30)
    for y in range(16):
        for x in range(38):
            if c.get(x, y) == 30 and math.hypot((x - 18.5) / 16, (y - 8.5) / 4.5) < 0.82: c.a[y][x] = None
    for x in (4, 12, 24, 33): c.rect(x, 4 if x in (12, 24) else 7, 2, 3, 25)
    c.line(30, 10, 36, 14, 30)
    c.outline(1)
    return finish(c)

def lectern():
    c = Cv(16, 26)
    c.rect(6, 10, 4, 14, WOOD[1]); c.vline(6, 10, 23, WOOD[2]); c.rect(3, 23, 10, 3, WOOD[1])
    c.poly([(1, 10), (15, 6), (15, 10), (1, 13)], WOOD[2]); c.poly([(3, 9), (13, 6), (13, 8), (3, 11)], 25)   # open book
    c.outline(1)
    return finish(c)

def kelp():
    c = Cv(14, 30)
    for (x0, h) in ((3, 26), (7, 22), (10, 28)):
        for i in range(h):
            x = x0 + round(math.sin(i / 3.5))
            c.px(x, 29 - i, 46 if (i // 2) % 2 else 47)
            if i % 4 == 0: c.px(x + 1, 29 - i, 48)
    c.outline(1)
    return finish(c, outline=False)

def barnacle_rock():
    c = Cv(20, 14); m = blob(18, 12, 1801, 0.25)
    for (x, y) in m: c.px(x + 1, y + 1, 43 if y < 4 and x < 12 else (40 if x > 11 or y > 8 else 42))
    for (x, y) in ((4, 4), (8, 3), (12, 6), (6, 8)): c.px(x, y, 44); c.px(x + 1, y, 15)
    moss(c, 10, 11, 5, 2, 3, dens=1.5)
    c.outline(1)
    return finish(c)

def particle_extra():
    return {'Bubble': grid_sprite(['W'], {'W': 57}), 'Mote_Teal': grid_sprite(['W'], {'W': 44})}

# ------------------------------------------------------------------ build
def build(out):
    os.makedirs(out, exist_ok=True); man = []
    G = Sheet('Sanctum_Ground', 256, 320, layers=('art', 'emissive'), grid=True)
    for k in range(3): G.add_tiles(f'Sanctum_Flag{k}', flag_meta(1900 + k), tileCollider='none', group='flag')
    for nm, v in (('FlagMossy', 'mossy'), ('FlagCracked', 'cracked'), ('FlagWet', 'wet')):
        G.add_tiles(f'Sanctum_{nm}0', flag_meta(1910 + len(v), v), tileCollider='none', group='flag_var')
    G.add_tiles('Sanctum_Water0', water_meta(1930), tileCollider='grid', group='water')
    G.add_tiles('Sanctum_Water1', water_meta(1931), tileCollider='grid', group='water')
    G.newrow()
    names = lambda p: [[f'{p}_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    ns = nine_slice(water_meta(1930), flag_meta(1900))
    G.add_tiles('Sanctum_WaterToFlag', ns, names=names('Sanctum_WaterToFlag'), tileCollider='none', group='transition')
    G.add_tiles('Sanctum_WaterToFlag_I', inner_corners(ns, flag_meta(1900)), names=[[f'Sanctum_WaterToFlag_I{c}' for c in INNER]], tileCollider='none', group='inner_corner')
    mb = mosaic_block(); G.add_tiles('Sanctum_Mosaic', mb, split_emissive(mb, {57}), tileCollider='none', group='mosaic')
    G.newrow()
    for nm, cv in sanctum_decals().items():
        if isinstance(cv, tuple): G.add_tiles(nm, cv[0], cv[1], tileCollider='none', group='decal')
        else: G.add_tiles(nm, cv, tileCollider='none', group='decal')
    G.newrow()
    rows3 = lambda p: [[f'{p}_U'], [f'{p}_M'], [f'{p}_L']]
    for nm, kind, sd in (('Sanctum_Face_Plain0', 'plain', 1), ('Sanctum_Face_Plain1', 'plain', 2), ('Sanctum_Face_Plain2', 'cracked', 3), ('Sanctum_Face_Plain3', 'plain', 4),
                         ('Sanctum_Face_EdgeL', 'edgeL', 5), ('Sanctum_Face_EdgeR', 'edgeR', 6), ('Sanctum_Pilaster', 'pilaster', 7)):
        a, _ = sanctum_face(1940 + sd, kind); G.add_tiles(nm, a, names=rows3(nm), tileCollider='grid', group='face')
    wide = lambda p, n: [[f'{p}_{r}{i}' for i in range(n)] for r in 'UML']
    for nm, fn, n in (('Sanctum_Lancet', lancet_window, 2), ('Sanctum_Organ', organ_pipes, 2), ('Sanctum_Rose', rose_window, 3)):
        a, e = fn(); G.add_tiles(nm, a, e, names=wide(nm, n), tileCollider='grid', group='face_piece')
    man.append(G.save(out))

    S = Sheet('Sanctum_Props', 320, 256, layers=('art', 'emissive'))
    def add(nm, art_emis, **meta):
        art, emis = art_emis
        S.add(nm, art, emis, layer=meta.pop('layer', 'Default'), pivot=meta.pop('pivot', [art.w / 2, 8]), **meta)
    add('Cathedral_Pillar', cathedral_pillar(), collider=[12, 7], shadow='Shadow_M')
    add('Cathedral_Pillar_Broken', cathedral_pillar(True), collider=[12, 7], shadow='Shadow_M')
    add('Pew', pew(), collider=[38, 8], shadow='Shadow_L'); add('Pew_Broken', pew(True), collider=[38, 8], shadow='Shadow_L')
    add('Sunken_Altar', sunken_altar(), collider=[40, 12], shadow='Shadow_XL', light=dict(color='#52c7e0', intensity=0.8, radius=3.2, y=22))
    add('Font', font(), collider=[18, 8], shadow='Shadow_M', light=dict(color='#52c7e0', intensity=0.65, radius=2.4, y=14))
    add('Saint_Statue', saint_statue(), collider=[16, 7], shadow='Shadow_M')
    add('Bell_Fallen', bell_fallen(), collider=[28, 10], shadow='Shadow_L')
    add('Chandelier_Fallen', chandelier_fallen(), collider=[30, 6], shadow='')
    add('Lectern', lectern(), collider=[10, 5], shadow='Shadow_S')
    add('Kelp', kelp(), shadow='')
    add('Barnacle_Rock', barnacle_rock(), collider=[16, 6], shadow='Shadow_S')
    man.append(S.save(out))

    P = Sheet('Sanctum_Particles', 16, 16)
    for nm, cv in particle_extra().items(): P.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(P.save(out))
    json.dump(man, open(os.path.join(out, 'sanctum_manifest.json'), 'w'), indent=0)
    return man

if __name__ == '__main__':
    m = build(sys.argv[1]); print([(s['name'], s['h'], len(s['entries'])) for s in m])
