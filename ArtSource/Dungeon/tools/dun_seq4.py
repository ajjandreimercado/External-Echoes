# Sequence 4: ambient animations, particle sprites and the ancient portal (scratch generator; .aseprite is the source of truth)
import json, os, sys
from dun_props import *

def shear_rows(src, start_y, amount, ramp_rows=8):
    """Cloth/chain sway: rows below start_y shift sideways, more toward the bottom (whole-pixel steps)."""
    out = Cv(src.w, src.h)
    for y in range(src.h):
        k = 0 if y < start_y else round(amount * min(1.0, (y - start_y + 1) / ramp_rows))
        for x in range(src.w):
            v = src.get(x - k, y)
            if v is not None: out.px(x, y, v)
    return out

# ---------------------------------------------------------------- ambient (4 frames)
def crystal_frames(kind):
    base, glow = crystal(kind)
    lightc, ridge = (9, 10) if kind == 'violet' else (56, 57)
    frames = []
    for f in range(4):
        a = Cv(base.w, base.h); a.stamp(base, 0, 0)
        g = Cv(glow.w, glow.h); g.stamp(glow, 0, 0)
        cells = [(x, y) for y in range(g.h) for x in range(g.w) if g.get(x, y) == lightc]
        if f in (1, 3):     # brighten a travelling band of facet pixels
            band = [(x, y) for (x, y) in cells if (y + f * 3) % 7 < 2]
            for (x, y) in band: g.px(x, y, ridge)
        if f == 2:
            for (x, y) in cells[::3]: g.px(x, y, ridge)
        tips = [(x, y) for (x, y) in ((x, y) for y in range(g.h) for x in range(g.w) if g.get(x, y) == ridge) if g.get(x, y-1) is None and a.get(x, y-1) in (None, 2, 11)]
        if f in (1, 2) and tips:   # a spark leaves a tip
            tx, ty = tips[(f * 5) % len(tips)]
            if ty - 2 - f >= 0: g.px(tx, ty - 2 - f, ridge)
        frames.append((a, g))
    return frames

def banner_frames(torn):
    art, _ = banner(torn)
    return [(shear_rows(art, 12, s), Cv(art.w, art.h)) for s in (0, 1, 0, -1)]

def hanging_chain():
    c = Cv(9, 44)
    for k in range(13):
        y = k * 3
        if k % 2 == 0: c.vline(3, y + 1, y + 2, 32); c.vline(5, y + 1, y + 2, 30); c.px(4, y, 37); c.px(4, y + 3, 30)
        else: c.vline(4, y, y + 3, 31); c.px(4, y, 32)
    c.ellipse(2, 38, 5, 5, 31); c.ellipse(3, 39, 3, 3, None); c.px(3, 38, 37)   # hook ring
    c.outline(1)
    return [(shear_rows(c, 4, s, 30), Cv(c.w, c.h)) for s in (0, 1, 0, -1)]

def hanging_cage():
    c = Cv(26, 50)
    for k in range(5):   # chain from the ceiling
        y = k * 3
        if k % 2 == 0: c.vline(12, y + 1, y + 2, 32); c.vline(14, y + 1, y + 2, 30); c.px(13, y, 37)
        else: c.vline(13, y, y + 3, 31)
    cg, _ = cage(True)
    c.stamp(cg, 0, 14)
    c.outline(1)
    return [(shear_rows(c, 14, s, 30), Cv(c.w, c.h)) for s in (0, 1, 0, -1)]

# ---------------------------------------------------------------- particles + floor glow (static)
def particle_sprites():
    P = {}
    P['Mote_Dust'] = grid_sprite(['X'], {'X': 54})
    P['Mote_Soft'] = grid_sprite(['.X.', 'XWX', '.X.'], {'X': 53, 'W': 54})
    P['Spark_Violet'] = grid_sprite(['.X.', 'XWX', '.X.'], {'X': 8, 'W': 10})
    P['Spark_Cyan'] = grid_sprite(['.X.', 'XWX', '.X.'], {'X': 56, 'W': 57})
    P['Ember'] = grid_sprite(['W', 'X'], {'W': 19, 'X': 52})
    P['Ember_Big'] = grid_sprite(['.W.', 'WWX', '.X.'], {'W': 20, 'X': 52})
    P['Rune_Frag0'] = grid_sprite(['XXX', 'X.X', 'XWX'], {'X': 8, 'W': 9})
    P['Rune_Frag1'] = grid_sprite(['X.X', 'XWX', '.X.'], {'X': 8, 'W': 9})
    P['Rune_Frag2'] = grid_sprite(['.X.', 'XWX', 'X.X'], {'X': 8, 'W': 9})
    for nm, (w, h, seed) in (('Fog_Puff0', (40, 18, 3)), ('Fog_Puff1', (28, 12, 8))):
        m = blob(w, h, seed, 0.3); c = Cv(w, h)
        for (x, y) in m:
            edge = any((x + dx, y + dy) not in m for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            c.px(x, y, 53 if edge else 54)
        P[nm] = c
    g = Cv(64, 24)
    for y in range(24):
        for x in range(64):
            d = math.hypot((x - 31.5) / 31, (y - 11.5) / 11)
            if d < 1:
                col = 10 if d < 0.25 else 9 if d < 0.5 else 8 if d < 0.75 else 7
                if d > 0.75 and not dith(x, y, (1 - d) / 0.25): continue
                g.px(x, y, col)
    P['Portal_FloorGlow'] = g
    return P

# ---------------------------------------------------------------- ancient portal (64x80)
PW, PH = 64, 80
OPEN_S, OPEN_H = 30, 50   # opening runs from the arch apex down to the top step (y 62)          # inner opening (pointed arch)
OPEN_X, OPEN_Y = 17, 12

def portal_frame():
    c = Cv(PW, PH); rnd = random.Random(11)
    # stepped dais
    for i, (y, inset, h) in enumerate(((70, 0, 10), (66, 4, 4), (62, 8, 4))):
        box3q(c, inset, y, PW - 2 * inset, 2, h - 2, STONE, 6 - i % 2, 3)
    for x in range(6, 58, 9): c.rect(x, 74, 3, 3, STONE[2]); c.px(x + 1, 75, 6)      # carved rune sockets on the riser
    # pillars
    for px_ in (3, 47):
        p = make_pillar(10, 52, seed=px_)
        c.stamp(sub(p, 0, 0, 16, 54), px_ - 1, 8)
    # pointed arch ring
    o, ho = arch_mask(58, 40, 47)
    i_, hi = arch_mask(OPEN_S, OPEN_H, 25)
    inner = {(x + OPEN_X, y + OPEN_Y) for x, y in i_}
    for (x, y) in o:
        X, Y = x + 3, y
        if (X, Y) in inner or Y > 34: continue
        ang = math.atan2(ho - y, x + 0.5 - 29); seg = int(ang / math.pi * 13)
        c.px(X, Y, STONE[5] if seg % 2 else STONE[4])
        if abs(x + 0.5 - 29) < 3 and y < 12: c.px(X, Y, STONE[6])                 # keystone
    for (x, y) in o:
        X, Y = x + 3, y
        if (X, Y) in inner or Y > 34: continue
        if (x, y - 1) not in o: c.px(X, Y, STONE[7])
        if (X, Y + 1) in inner: c.px(X, Y, STONE[2])
    eye = ['.XXX.', 'X.W.X', '.XXX.']                                             # carved eye on the keystone
    for j, r in enumerate(eye):
        for i, ch in enumerate(r):
            if ch != '.': c.px(30 + i, 3 + j, STONE[2] if ch == 'X' else 7)
    c.ellipse(OPEN_X - 3, 8, 5, 5, 6); c.ellipse(OPEN_X + OPEN_S - 2, 8, 5, 5, 6)  # embedded crystals in the spandrels
    for x in range(12, 52, 3):  # gilded band at the arch foot, stopping at the opening
        if (x, 34) not in inner: c.px(x, 34, 50 if x % 2 else 51)
    moss(c, 6, 66, 6, 3, 2, dens=1.6); moss(c, 56, 70, 6, 3, 5, dens=1.6)
    crack(c, 50, 40, 9, rnd)
    c.outline(1)
    return c, inner

RUNE_SPOTS = [(9, 58), (9, 48), (9, 38), (9, 28), (54, 58), (54, 48), (54, 38), (54, 28), (15, 16), (48, 16), (24, 7), (39, 7)]

def rune_px(c, x, y, col):
    for (dx, dy) in ((0, 0), (1, 0), (0, 1), (1, 1)) if col else ():
        pass
    c.px(x, y, col); c.px(x + 1, y, col); c.px(x, y + 1, col)

def portal_energy(f, state, inner):
    """state: dormant/activate/active/deactivate; f = frame index within the state."""
    e, g = Cv(PW, PH), Cv(PW, PH)
    cx, cy = OPEN_X + OPEN_S / 2 - 0.5, OPEN_Y + 27
    if state == 'dormant': strength, radius, spin = 0.25, 9, f * 6
    elif state == 'activate': strength, radius, spin = 0.25 + 0.75 * (f + 1) / 6, 9 + 18 * (f + 1) / 6, f * 18
    elif state == 'active': strength, radius, spin = 1.0, 27, f * 15
    else: strength, radius, spin = 1.0 - 0.8 * (f + 1) / 5, 27 - 18 * (f + 1) / 5, f * 12
    for (x, y) in inner:
        d = math.hypot(x - cx, (y - cy) * 0.75)
        a = (math.degrees(math.atan2(y - cy, x - cx)) + d * 13 - spin) % 72
        col = 1 if d > radius else 2
        if d <= radius:
            if a < 26: col = 6 if strength < 0.5 else 7
            if a < 12 and strength > 0.45: col = 8
            if d < radius * 0.35 and strength > 0.3: col = 9 if strength > 0.6 else 7
            if d < radius * 0.15 and strength > 0.6: col = 10
        e.px(x, y, col)
        if col in (8, 9, 10): g.px(x, y, col)
    lit = {'dormant': 0, 'activate': int(len(RUNE_SPOTS) * (f + 1) / 6), 'active': len(RUNE_SPOTS),
           'deactivate': int(len(RUNE_SPOTS) * (1 - (f + 1) / 5))}[state]
    order = sorted(range(len(RUNE_SPOTS)), key=lambda i: -RUNE_SPOTS[i][1])   # light from the base upward
    for k, i in enumerate(order):
        x, y = RUNE_SPOTS[i]
        on = k < lit
        rune_px(e, x, y, 8 if on else 6)
        if on: rune_px(g, x, y, 10 if (state == 'active' and (i + f) % 3 == 0) else 9)
    for (sx, sy) in ((OPEN_X - 1, 10), (OPEN_X + OPEN_S, 10)):                  # spandrel crystals
        if strength > 0.5: g.px(sx, sy, 10); g.px(sx + 1, sy, 9)
    if state in ('active', 'activate') and strength > 0.6:                      # motes drifting inside the arch
        for k in range(4):
            ang = math.radians(k * 90 + f * 30); x = int(cx + 9 * math.cos(ang)); y = int(cy + 14 * math.sin(ang))
            if (x, y) in inner: g.px(x, y, 10)
    return e, g

PORTAL_STATES = [('Portal_Dormant', 'dormant', 4, 180), ('Portal_Activate', 'activate', 6, 70),
                 ('Portal_Active', 'active', 6, 90), ('Portal_Deactivate', 'deactivate', 5, 80)]

def build_seq4(out):
    os.makedirs(out, exist_ok=True)
    man = []
    # ambient: 4 frames side by side per frame-sheet
    items = [('Anim_CrystalViolet', crystal_frames('violet'), dict(layer='Default', collider=[16, 6], shadow='Shadow_M', light=dict(color='#9a5fd6', intensity=1.0, radius=3.5, y=10))),
             ('Anim_CrystalCyan', crystal_frames('cyan'), dict(layer='Default', collider=[10, 5], shadow='Shadow_S', light=dict(color='#52c7e0', intensity=1.0, radius=3.0, y=10))),
             ('Anim_BannerCrimson', banner_frames(False), dict(layer='WallsBack', order=5)),
             ('Anim_BannerTorn', banner_frames(True), dict(layer='WallsBack', order=5)),
             ('Anim_ChainHanging', hanging_chain(), dict(layer='WallsBack', order=6)),
             ('Anim_CageHanging', hanging_cage(), dict(layer='WallsBack', order=6))]
    x = 0; ents = []
    for nm, frs, meta in items:
        w, h = frs[0][0].w, frs[0][0].h
        wall = meta['layer'] == 'WallsBack'
        piv = [w / 2, h / 2] if wall else [w / 2, min(8, h / 2)]
        if nm in ('Anim_ChainHanging', 'Anim_CageHanging'): piv = [w / 2, h - 1]     # hangs from its top
        emis = any(v is not None for (a, g) in frs for row in g.a for v in row)
        e = dict(name=nm, x=x, y=0, w=w, h=h, kind='anim', frames=4, frameMs=[140, 120, 160, 120] if wall else [160, 120, 180, 120],
                 pivot=piv, emissive=emis, **meta)
        ents.append(e); x += w + 2
    FW = x
    for f in range(4):
        a, g = Cv(FW, 50), Cv(FW, 50)
        for e, (nm, frs, meta) in zip(ents, items):
            a.stamp(frs[f][0], e['x'], 0); g.stamp(frs[f][1], e['x'], 0)
        a.save(os.path.join(out, f'Dungeon_Ambient_f{f}.png')); g.save(os.path.join(out, f'Dungeon_Ambient_glow_f{f}.png'))
    man.append(dict(name='Dungeon_Ambient', w=FW, h=50, layers=['art', 'emissive'], frames=4, entries=ents))
    # particles
    Sp = Sheet('Dungeon_Particles', 128, 64)
    for nm, cv in particle_sprites().items():
        Sp.add(nm, cv, None, layer='FX', pivot=[cv.w / 2, cv.h / 2])
    man.append(Sp.save(out))
    # portal: 21 frames, layers frame / energy / glow
    frame, inner = portal_frame()
    k = 0; ents = []
    for nm, st, n, ms in PORTAL_STATES:
        ents.append(dict(name=nm, x=k * PW, y=0, w=PW, h=PH, kind='anim', frames=n, frameMs=[ms] * n, pivot=[PW / 2, 8],
                         emissive=True, layer='Default', collider=[0, 0], start=k))
        for f in range(n):
            e, g = portal_energy(f, st, inner)
            Cv.save(frame, os.path.join(out, f'Portal_frame_f{k}.png'))
            e.save(os.path.join(out, f'Portal_energy_f{k}.png')); g.save(os.path.join(out, f'Portal_glow_f{k}.png'))
            k += 1
    man.append(dict(name='Portal_Ancient', w=PW, h=PH, layers=['art', 'emissive'], frames=k, frameWidth=PW, entries=ents))
    json.dump(man, open(os.path.join(out, 'seq4_manifest.json'), 'w'), indent=0)
    # preview strip
    from PIL import Image
    pv = Image.new('RGBA', (PW * k, PH), (26, 26, 34, 255))
    for i in range(k):
        for part in ('frame', 'energy', 'glow'):
            im = Image.open(os.path.join(out, f'Portal_{part}_f{i}.png')).convert('RGBA'); pv.alpha_composite(im, (i * PW, 0))
    pv.save(os.path.join(out, '_portal_preview.png'))
    pa = Image.new('RGBA', (FW, 50 * 4), (26, 26, 34, 255))
    for f in range(4):
        for part in ('Dungeon_Ambient_f', 'Dungeon_Ambient_glow_f'):
            pa.alpha_composite(Image.open(os.path.join(out, f'{part}{f}.png')).convert('RGBA'), (0, 50 * f))
    pa.save(os.path.join(out, '_ambient_preview.png'))
    return man

if __name__ == '__main__':
    m = build_seq4(sys.argv[1]); print([(s['name'], len(s['entries'])) for s in m])
