# Region 05 — The Shattered Throne (interior, boss arena). Style guide Abyssal Throne palette: ink 1-3 with marble 37-38
# for contrast, violet 6-10 magic, blood 29 eyes; light magic violet / deep indigo (Global Light #43325e). Crimson carpet
# and banners from the purple/red throne reference. Polished obsidian floor torn by glowing rifts, an abyss breaking
# through the east hall, marble columns, the shattered throne on its dais under a wall torn open onto the void.
# Reuses dungeon wall tops, banners, armour, gargoyles, violet crystals, candelabra; crypt soul braziers and soul motes.
import json, os, sys
from sanctum import *          # TEAL9 pattern, kingdom helpers (nine_slice, inner_corners, INNER, wrap_px)

VOID9 = [1, 2, 3, 4, 5, 53, 37, 38, 10]          # ink -> indigo -> lavender -> marble -> violet-white: 9-step ramp
EMIS_T = EMIS | {9, 29}                           # violet cores and blood eyes glow

# ------------------------------------------------------------------ floors (32x32 metatiles)
def obsidian_meta(seed, variant='plain'):
    """Polished obsidian slabs framed by marble inlay lines; a faint violet sheen."""
    c = Cv(32, 32, 2); rnd = random.Random(seed)
    for y in range(32):
        for x in range(32):
            if x % 16 == 0 or y % 16 == 0: c.px(x, y, 4)                                         # dark indigo joints
            elif x % 16 == 1 or y % 16 == 1: c.px(x, y, 1)
            else:
                c.px(x, y, 3 if (x % 16) + (y % 16) < 9 else 2)                                  # lit upper-left of each slab
    for (dx, dy) in ((0, -1), (-1, 0), (0, 0), (1, 0), (0, 1)): wrap_px(c, dx, dy, 5 if (dx, dy) != (0, 0) else 36)   # one dim marble stud per metatile
    for k in range(4):                                                   # sheen streaks, diagonal reflections
        ox, oy = (k % 2) * 16 + 4 + rnd.randint(0, 3), (k // 2) * 16 + 4 + rnd.randint(0, 3)
        for i in range(4): c.px(ox + i, oy + 3 - i, 4)
    if variant == 'cracked': crack(c, rnd.randint(8, 24), 3, 14, rnd, ramp=VOID9)
    if variant == 'rift':                                                # a glowing tear through the slabs
        x = rnd.randint(4, 8)
        for y in range(32):
            x += rnd.choice((0, 0, 1, -1)) if 0 < y < 31 else 0
            x = max(2, min(29, x))
            c.px(x, y, 9); c.px(x + 1, y, 7); c.px(x - 1, y, 6)
            if y % 5 == 0: c.px(x, y, 10)
    return c

def marble_meta(seed):
    c = Cv(32, 32)
    for y in range(32):
        for x in range(32):
            dark = ((x // 8) + (y // 8)) % 2
            c.px(x, y, 2 if dark else 36)
            if x % 8 == 7 or y % 8 == 7: c.px(x, y, 1 if dark else 31)
    rnd = random.Random(seed)
    for _ in range(3):                                                   # marble veins
        x, y = rnd.randint(0, 31), rnd.randint(0, 31)
        for i in range(rnd.randint(5, 9)):
            if c.get(x % 32, y % 32) == 36: c.px(x % 32, y % 32, 37)
            x += 1; y += rnd.choice((0, 1))
    return c

def abyss_meta(seed):
    """The void beneath the castle: near-black with violet mist and pinprick stars."""
    c = Cv(32, 32, 1); rnd = random.Random(seed)
    for _ in range(3):
        m = blob(rnd.randint(9, 14), rnd.randint(5, 8), rnd.randint(0, 999), 0.35); ox, oy = rnd.randint(0, 31), rnd.randint(0, 31)
        for (a, b) in m: wrap_px(c, ox + a, oy + b, 2)
        for (a, b) in list(m)[::9]: wrap_px(c, ox + a, oy + b, 6)       # violet glints in the mist
    for _ in range(6):
        wrap_px(c, rnd.randint(0, 31), rnd.randint(0, 31), rnd.choice((8, 53, 9)))
    return c

def carpet_tiles():
    """Crimson runner with gold trim, 3 tiles wide, repeating vertically: L, C, R."""
    out = {}
    for name, x_edges in (('L', 'l'), ('C', ''), ('R', 'r')):
        c = Cv(16, 16, 27)
        for y in range(16):
            for x in range(16):
                if y % 4 == 3: c.px(x, y, 26)                            # woven rows
                if y % 4 == 0 and (x + y) % 8 == 0: c.px(x, y, 28)
        if name == 'C':
            for (x, y) in ((7, 3), (8, 2), (9, 3), (8, 4), (8, 11), (7, 12), (9, 12), (8, 13)): c.px(x, y, 51)   # gold motif
        if name == 'L': c.vline(0, 0, 15, 1); c.vline(1, 0, 15, 50); c.vline(2, 0, 15, 51); c.vline(3, 0, 15, 26)
        if name == 'R': c.vline(15, 0, 15, 1); c.vline(14, 0, 15, 49); c.vline(13, 0, 15, 50); c.vline(12, 0, 15, 26)
        if name in ('L', 'R'):                                           # frayed, burnt holes
            for (x, y) in ((6, 5), (10, 12)) if name == 'L' else ((5, 9),): c.px(x, y, 2); c.px(x + 1, y, 1)
        out[name] = c
    return out

def throne_decals():
    D = {}
    c = Cv(16, 16); m = blob(10, 6, 2101, 0.35)
    for (a, b) in m: c.px(3 + a, 5 + b, 26)
    for (a, b) in list(m)[::4]: c.px(3 + a, 5 + b, 27)
    D['Throne_Blood'] = c
    c = Cv(16, 16); rnd = random.Random(2110)                             # marble fragments
    for _ in range(5):
        x, y = rnd.randint(1, 12), rnd.randint(2, 13); c.rect(x, y, 3, 2, 37); c.px(x, y, 38); c.px(x + 2, y + 1, 36)
    D['Throne_Shards'] = c
    a, g = Cv(16, 16), Cv(16, 16)                                         # glowing crack spreading over the floor
    x = 1
    for y in range(3, 14):
        x += 1 if y % 3 else 0
        a.px(x + y // 2, y, 9 if y % 4 else 10); g.px(x + y // 2, y, 9 if y % 4 else 10); a.px(x + y // 2 + 1, y, 7)
    D['Throne_RiftCrack'] = (a, g)
    a, g = Cv(16, 16), Cv(16, 16)                                         # blood-red eyes watching from the dark
    for (x, y) in ((3, 6), (11, 10)):
        for dx in (0, 3): a.px(x + dx, y, 29); g.px(x + dx, y, 29); a.px(x + dx, y + 1, 1)
    D['Throne_Eyes'] = (a, g)
    c = Cv(16, 16); rnd = random.Random(2120)
    for _ in range(14): c.px(rnd.randint(1, 14), rnd.randint(1, 14), rnd.choice((4, 5, 36)))
    D['Throne_Ash'] = c
    return D

# ------------------------------------------------------------------ wall faces and pieces
def throne_face_base(seed, w=16):
    c = Cv(w, 48)
    ashlar(c, 0, 4, w, 40, seed, ramp=VOID9, bases=(2, 3), ao_rows=1)
    for x in range(w):                                                   # marble cornice and plinth
        c.px(x, 0, 38); c.px(x, 1, 37); c.px(x, 2, 36 if x % 4 else 53); c.px(x, 3, 1)
        c.px(x, 44, 37); c.px(x, 45, 36); c.px(x, 46, 3); c.px(x, 47, 1)
    return c

def throne_face(seed, kind='plain'):
    c = throne_face_base(seed)
    if kind == 'pilaster':
        for y in range(4, 44):
            for x in range(4, 12):
                t = (x - 4 + 0.5) / 8; c.px(x, y, STONE[max(1, min(8, 6 + cyl_light(t)))])
            if y % 10 == 4: c.hline(4, 11, y, 36)
        c.vline(3, 4, 43, 1); c.vline(12, 4, 43, 1)
    elif kind == 'edgeL':
        for y in range(4, 44): c.px(0, y, 1); c.px(1, y, 37); c.px(2, y, 5)
    elif kind == 'edgeR':
        for y in range(4, 44): c.px(15, y, 1); c.px(14, y, 1); c.px(13, y, 2)
    elif kind == 'cracked': crack(c, 7, 6, 26, random.Random(seed), ramp=VOID9)
    return c, None

def throne_window():
    """32x48: tall arched window of violet glass (glass glows, unlit)."""
    c = throne_face_base(2201, 32); e = Cv(32, 48)
    inner = arch_frame(c, 7, 4, 14, 32, 2, ramp=STONE, seed=4)
    y0 = min(y for _, y in inner); midx = 7 + 2 + 7
    for (x, y) in inner:
        if x == midx or (y - y0) % 8 == 7: c.px(x, y, 1); continue
        col = [7, 8, 6, 9][((y - y0) // 8 + (x > midx)) % 4]
        if (x + y) % 6 == 0: col = 9
        c.px(x, y, col); e.px(x, y, col)
    c.hline(5, 26, 38, 38); c.hline(5, 26, 39, 36)
    return c, e

def wall_rift():
    """48x48: the wall behind the throne torn open onto the abyss: jagged edge, violet glow, stars, watching eyes."""
    c = throne_face_base(2211, 48); e = Cv(48, 48); rnd = random.Random(2212)
    hole = set()
    for y in range(4, 46):
        t = (y - 4) / 42
        half = round(16 * math.sin(math.pi * min(1, t * 1.15)) ** 0.7) + rnd.randint(-2, 2)
        for x in range(24 - half, 24 + half): hole.add((x, y))
    for (x, y) in hole:
        d = math.hypot((x - 24) / 16, (y - 26) / 20)
        col = 9 if d < 0.25 else (7 if d < 0.5 else (6 if d < 0.75 else 2))
        if col == 2 and rnd.random() < 0.05: col = 53
        c.px(x, y, col)
        if col in (9, 7): e.px(x, y, col)
    for (x, y) in hole:                                                  # broken stone lip: lit top-left, dark bottom-right
        if (x - 1, y) not in hole or (x, y - 1) not in hole: c.px(x, y, 38 if x < 24 else 36)
        elif (x + 1, y) not in hole: c.px(x, y, 1)
    for (x, y) in ((17, 34), (20, 34), (28, 38), (31, 38)): c.px(x, y, 29); e.px(x, y, 29)   # eyes in the void
    c.px(24, 24, 10); e.px(24, 24, 10)
    return c, e

# ------------------------------------------------------------------ props
def shattered_throne():
    """64x64: the throne on a three-step dais, split down the middle, violet light bleeding from the break."""
    c = Cv(64, 64); e = Cv(64, 64)
    for k, (y, inset) in enumerate(((52, 0), (46, 5), (40, 10))):        # dais steps
        box3q(c, 1 + inset, y, 62 - 2 * inset, 3, 9 - k * 0, VOID9, 5, 3)
        c.hline(1 + inset, 62 - inset, y, 38)
    for y in range(40, 64):                                              # carpet running up the steps
        for x in range(26, 38): c.px(x, y, 27 if (x + y) % 6 else 26)
        c.px(26, y, 51); c.px(37, y, 51)
    c.rect(18, 8, 28, 32, 3); c.rect(20, 10, 24, 28, 2)                  # high back
    c.poly([(18, 8), (24, 0), (32, 4), (40, 0), (46, 8)], 4)              # crown-spiked crest
    for x in (24, 32, 40): c.px(x, 1 if x != 32 else 4, 51)
    c.rect(14, 26, 8, 16, 4); c.rect(42, 26, 8, 16, 4)                   # arms
    c.hline(14, 21, 26, 37); c.hline(42, 49, 26, 37)
    c.rect(20, 30, 24, 8, 4); c.hline(20, 43, 30, 5)                     # seat
    c.rect(24, 14, 16, 14, 27); c.rect(25, 15, 14, 12, 28)               # crimson cushion back
    for y in range(0, 40):                                               # the split
        x = 32 + (1 if (y // 5) % 2 else -1)
        c.px(x, y, 9); c.px(x + 1, y, 7); e.px(x, y, 9)
        if y % 7 == 0: c.px(x, y, 10); e.px(x, y, 10)
    for (x, y) in ((10, 56), (52, 50), (16, 44)): c.rect(x, y, 4, 2, 37); c.px(x, y, 38)   # fallen marble chips
    c.rect(50, 38, 6, 3, 50); c.px(50, 37, 51); c.px(53, 37, 51); c.px(55, 37, 51)          # the crown on the steps
    c.outline(1)
    for y in range(64):
        for x in range(64):
            if e.get(x, y) is not None: c.px(x, y, e.get(x, y))
    return c, split_emissive(c, EMIS_T)

def marble_column(broken=False):
    p = make_pillar(10, 60, broken=broken, seed=11, ramp=STONE)
    return p, split_emissive(p, EMIS_T)

def marble_bust():
    c = Cv(18, 26)
    box3q(c, 2, 16, 14, 3, 7, STONE, 5, 3)
    head = grid_sprite(['..LLLL..', '.LSSSSD.', 'LSS..SSD', 'LSSSSSSD', '.LSSSSD.', '..LSSD..', '.LSSSSD.', 'LSSSSSSD'], {'L': 38, 'S': 37, 'D': 36})
    c.stamp(head, 5, 6)
    for (x, y) in ((6, 6), (7, 6), (12, 9)): c.a[y][x] = None                   # broken brow and nose
    crack(c, 10, 8, 6, random.Random(3))
    c.outline(1)
    return finish(c)

def crown_fallen():
    c = Cv(16, 10)
    c.rect(2, 4, 12, 4, 50); c.hline(2, 13, 4, 51); c.hline(2, 13, 7, 49)
    for x in (2, 7, 12): c.vline(x, 1, 4, 50); c.px(x, 1, 51)
    c.px(7, 5, 29); c.px(4, 6, 9); c.px(11, 6, 9)
    c.outline(1)
    return finish(c, emis_ids=EMIS_T)

def shard_frames():
    """Marble chunk floating over the void, bobbing, violet light underneath (4 frames, 20x28)."""
    out = []
    base = Cv(14, 12)
    base.poly([(1, 4), (6, 0), (13, 3), (12, 9), (5, 11), (0, 8)], 37); base.poly([(6, 0), (13, 3), (8, 5), (2, 4)], 38)
    base.poly([(8, 5), (13, 3), (12, 9), (7, 9)], 36); base.outline(1)
    for f in range(4):
        c = Cv(20, 28)
        dy = (0, -1, -2, -1)[f]
        c.stamp(base, 3, 6 + dy)
        for k, (x, y) in enumerate(((8, 20), (10, 22), (12, 20))):        # violet glow beneath
            if (k + f) % 2 == 0: c.px(x, y + dy // 2, 9)
            else: c.px(x, y + dy // 2, 7)
        c.px(10, 24, 6)
        out.append(c)
    return out

def particle_extra():
    return {'Void_Spark': grid_sprite(['W'], {'W': 10}), 'Ember_Red': grid_sprite(['W'], {'W': 29})}

# ------------------------------------------------------------------ build
def build(out):
    os.makedirs(out, exist_ok=True); man = []
    G = Sheet('Throne_Ground', 256, 320, layers=('art', 'emissive'), grid=True)
    for k in range(2): G.add_tiles(f'Throne_Obsidian{k}', obsidian_meta(2300 + k), tileCollider='none', group='obsidian')
    G.add_tiles('Throne_ObsidianCracked0', obsidian_meta(2310, 'cracked'), tileCollider='none', group='obsidian_var')
    rift = obsidian_meta(2311, 'rift'); G.add_tiles('Throne_ObsidianRift0', rift, split_emissive(rift, {9, 10}), tileCollider='none', group='obsidian_var')
    G.add_tiles('Throne_Marble0', marble_meta(2320), tileCollider='none', group='marble')
    for k in range(2): G.add_tiles(f'Throne_Abyss{k}', abyss_meta(2330 + k), tileCollider='grid', group='abyss')
    G.newrow()
    names = lambda p: [[f'{p}_{a}' for a in r] for r in (('TL', 'T', 'TR'), ('L', 'C', 'R'), ('BL', 'B', 'BR'))]
    ns = nine_slice(abyss_meta(2330), obsidian_meta(2300))
    G.add_tiles('Throne_AbyssToFloor', ns, names=names('Throne_AbyssToFloor'), tileCollider='none', group='transition')
    G.add_tiles('Throne_AbyssToFloor_I', inner_corners(ns, obsidian_meta(2300)), names=[[f'Throne_AbyssToFloor_I{c}' for c in INNER]], tileCollider='none', group='inner_corner')
    for k, cv in carpet_tiles().items(): G.add_tiles(f'Throne_Carpet_{k}', cv, tileCollider='none', group='carpet')
    G.newrow()
    for nm, cv in throne_decals().items():
        if isinstance(cv, tuple): G.add_tiles(nm, cv[0], cv[1], tileCollider='none', group='decal')
        else: G.add_tiles(nm, cv, tileCollider='none', group='decal')
    G.newrow()
    rows3 = lambda p: [[f'{p}_U'], [f'{p}_M'], [f'{p}_L']]
    for nm, kind, sd in (('Throne_Face_Plain0', 'plain', 1), ('Throne_Face_Plain1', 'plain', 2), ('Throne_Face_Plain2', 'cracked', 3), ('Throne_Face_Plain3', 'plain', 4),
                         ('Throne_Face_EdgeL', 'edgeL', 5), ('Throne_Face_EdgeR', 'edgeR', 6), ('Throne_Pilaster', 'pilaster', 7)):
        a, _ = throne_face(2240 + sd, kind); G.add_tiles(nm, a, names=rows3(nm), tileCollider='grid', group='face')
    wide = lambda p, n: [[f'{p}_{r}{i}' for i in range(n)] for r in 'UML']
    for nm, fn, n in (('Throne_Window', throne_window, 2), ('Throne_WallRift', wall_rift, 3)):
        a, e = fn(); G.add_tiles(nm, a, e, names=wide(nm, n), tileCollider='grid', group='face_piece')
    man.append(G.save(out))

    S = Sheet('Throne_Props', 256, 160, layers=('art', 'emissive'))
    def add(nm, art_emis, **meta):
        art, emis = art_emis
        S.add(nm, art, emis, layer=meta.pop('layer', 'Default'), pivot=meta.pop('pivot', [art.w / 2, 8]), **meta)
    add('Shattered_Throne', shattered_throne(), collider=[60, 18], shadow='Shadow_XL', light=dict(color='#9a5fd6', intensity=0.8, radius=3.6, y=30))
    add('Marble_Column', marble_column(), collider=[12, 7], shadow='Shadow_M')
    add('Marble_Column_Broken', marble_column(True), collider=[12, 7], shadow='Shadow_M')
    add('Marble_Bust', marble_bust(), collider=[12, 6], shadow='Shadow_S')
    add('Crown_Fallen', crown_fallen(), layer='GroundDecor', pivot=[8, 5])
    man.append(S.save(out))

    P = Sheet('Throne_Particles', 16, 16)
    for nm, cv in particle_extra().items(): P.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(P.save(out))

    frames = shard_frames()
    art, glow = Cv(80, 28), Cv(80, 28)
    for f, fr in enumerate(frames):
        e = split_emissive(fr, {9}); art.stamp(fr, f * 20, 0); glow.stamp(e, f * 20, 0)
    art.save(os.path.join(out, 'Throne_Animated_art.png')); glow.save(os.path.join(out, 'Throne_Animated_emissive.png'))
    man.append(dict(name='Throne_Animated', w=80, h=28, layers=['art', 'emissive'], frames=4, frameWidth=20, entries=[
        dict(name='Anim_FloatingShard', x=0, y=0, w=20, h=28, kind='anim', frames=4, frameMs=[260, 220, 260, 220], pivot=[10, 4], layer='Default', emissive=True,
             light=dict(color='#9a5fd6', intensity=0.55, radius=1.8, y=6))]))
    json.dump(man, open(os.path.join(out, 'throne_manifest.json'), 'w'), indent=0)
    return man

if __name__ == '__main__':
    m = build(sys.argv[1]); print([(s['name'], s['h'], len(s['entries'])) for s in m])
