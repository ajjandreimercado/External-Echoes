# Boss redraw (48x48): Ruined Warden and Abyssal Sovereign at full size (~40px tall instead of ~30), same pixel density,
# feet/hem on the same bottom rows (pivot unchanged), same 14-frame layout and tags:
#   1-2 Idle, 3-6 Move, 7-9 Attack, 10-12 Death, 13-14 Damage.
# Each boss is built from separately shaded and outlined parts, posed per frame, so every frame stays on-model.
# Usage: python boss_redraw.py <out_dir>      (writes <boss>_f01.png .. f14.png and a <boss>_sheet.png contact strip)
import math, os, random, sys
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..', '..', 'Dungeon', 'tools'))
from PIL import Image, ImageDraw
from eepal import Cv, RGB, STONE, BLUE, RED, GOLD, INK, VIOLET, BONE, WOOD
from eemats import cyl_light

W = H = 48
# ---------------------------------------------------------------- shape + shading helpers
def m_poly(pts):
    im = Image.new('1', (W, H), 0); ImageDraw.Draw(im).polygon(pts, fill=1)
    return {(x, y) for y in range(H) for x in range(W) if im.getpixel((x, y))}
def m_ell(cx, cy, rx, ry):
    return {(x, y) for y in range(H) for x in range(W) if ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1}
def m_rect(x0, y0, x1, y1): return {(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)}

def paint(c, mask, ramp, lo, hi, light=(0.3, 0.22)):
    """Three-band shading lit from the top-left of the shape's bounding box."""
    if not mask: return
    xs = [x for x, _ in mask]; ys = [y for _, y in mask]
    x0, x1, y0, y1 = min(xs), max(xs), min(ys), max(ys)
    lx, ly = x0 + (x1 - x0) * light[0], y0 + (y1 - y0) * light[1]
    far = max(math.hypot(x - lx, y - ly) for x, y in mask) or 1
    mid = (lo + hi) / 2
    for (x, y) in mask:
        t = math.hypot(x - lx, y - ly) / far
        i = hi if t < 0.42 else (round(mid) if t < 0.8 else lo)
        c.px(x, y, ramp[i])
def cyl(c, mask, ramp, base):
    """Vertical-cylinder shading (columns, limbs, blades)."""
    xs = [x for x, _ in mask]; x0, x1 = min(xs), max(xs)
    for (x, y) in mask:
        t = (x - x0 + 0.5) / max(1, x1 - x0 + 1)
        c.px(x, y, ramp[max(0, min(len(ramp) - 1, base + cyl_light(t)))])
def part(): return Cv(W, H)
def done(c): c.outline(1); return c
def compose(parts):
    out = Cv(W, H)
    for (p, dx, dy) in parts:
        for y in range(H):
            for x in range(W):
                v = p.a[y][x]
                if v is not None: out.px(x + dx, y + dy, v)
    return out
def flip_v(p):
    o = Cv(W, H)
    for y in range(H):
        for x in range(W): o.a[y][x] = p.a[H - 1 - y][x]
    return o
def rot90(p, cx, cy):
    """Rotate a part 90 degrees clockwise about (cx, cy) - a point-down sword becomes point-left; used mirrored."""
    o = Cv(W, H)
    for y in range(H):
        for x in range(W):
            v = p.a[y][x]
            if v is None: continue
            nx, ny = cx - (y - cy), cy + (x - cx)
            o.px(nx, ny, v)
    return o
def mirror_x(p, axis):
    o = Cv(W, H)
    for y in range(H):
        for x in range(W):
            if p.a[y][x] is not None: o.px(2 * axis - x, y, p.a[y][x])
    return o
def arc(c, cx, cy, r, a0, a1, col, step=2):
    for a in range(a0, a1 + 1, step):
        t = math.radians(a); x, y = round(cx + r * math.cos(t)), round(cy + r * math.sin(t))
        if 0 <= x < W and 0 <= y < H and c.a[y][x] is None: c.a[y][x] = col
def pair(c, x, y, a, b):
    for (xx, col) in ((x, a), (x + 1, b)):
        if 0 <= xx < W and 0 <= y < H and c.a[y][xx] is None: c.a[y][xx] = col

def dissolve(src, stage, seed):
    """Death: the body breaks into violet motes that drift upward (stage 1 partial, 2 mostly gone, 3 only motes)."""
    rnd = random.Random(seed); o = Cv(W, H)
    pts = [(x, y, src.a[y][x]) for y in range(H) for x in range(W) if src.a[y][x] is not None]
    keep_p, mote_p, rise = {1: (0.62, 0.22, (1, 3)), 2: (0.22, 0.30, (3, 7)), 3: (0.0, 0.10, (8, 15))}[stage]
    for (x, y, v) in pts:
        r = rnd.random()
        if r < keep_p: o.px(x, y, v)
        elif r < keep_p + mote_p:
            o.px(x + rnd.randint(-2, 2), y - rnd.randint(*rise), rnd.choice((8, 9, 9, 10, 7)))
    return o

# ================================================================ RUINED WARDEN
def warden_parts():
    P = {}
    c = part(); paint(c, m_poly([(9, 17), (31, 17), (37, 38), (34, 41), (31, 38), (28, 42), (24, 39), (20, 42), (16, 39), (12, 42), (8, 39), (5, 38)]), RED, 0, 1); P['cape'] = done(c)
    for side, x0 in (('legL', 13), ('legR', 22)):
        c = part(); cyl(c, m_rect(x0, 33, x0 + 5, 41), BLUE, 1)
        paint(c, m_ell(x0 + 2.5, 36.5, 2.5, 2), BLUE, 1, 3)                       # knee cop
        paint(c, m_poly([(x0 - 2, 41), (x0 + 6, 41), (x0 + 7, 44), (x0 - 2, 44)]), BLUE, 0, 2)   # sabaton
        P[side] = done(c)
    c = part(); tab = m_poly([(14, 28), (26, 28), (27, 40), (24, 38), (21, 41), (18, 38), (15, 40), (13, 39)])
    paint(c, tab, RED, 0, 2)
    for (x, y) in tab:
        if (x - 1, y) not in tab or (x + 1, y) not in tab: c.px(x, y, GOLD[1])
    for (x, y) in ((19, 31), (20, 30), (21, 31), (19, 32), (20, 32), (21, 32), (20, 33), (18, 30), (22, 30)): c.px(x, y, GOLD[2])   # crowned sigil
    P['tabard'] = done(c)
    c = part(); paint(c, m_ell(20, 22, 8.5, 8) | m_rect(12, 22, 28, 29), BLUE, 0, 3)
    for y in range(17, 28): c.px(20, y, BLUE[3]); c.px(21, y, BLUE[1])          # breastplate ridge
    for x in range(12, 29): c.px(x, 28, WOOD[1]); c.px(x, 29, WOOD[0])          # belt
    for (x, y) in ((19, 28), (20, 28), (21, 28), (19, 29), (21, 29)): c.px(x, y, GOLD[2])
    P['torso'] = done(c)
    c = part(); cyl(c, m_rect(6, 22, 10, 32), BLUE, 1); paint(c, m_ell(8, 34, 3.2, 3), BLUE, 0, 2); P['armL'] = done(c)
    for side, cx in (('pauldronL', 10), ('pauldronR', 30)):
        c = part(); paint(c, m_ell(cx, 18, 6.5, 5), BLUE, 1, 3); paint(c, m_ell(cx + (1 if cx > 20 else -1), 22, 5, 2.6), BLUE, 0, 2)
        for x in range(cx - 5, cx + 6):
            if c.a[24][x] is not None or c.a[23][x] is not None: c.px(x, 23, GOLD[1])
        P[side] = done(c)
    c = part(); paint(c, m_ell(20, 10, 5.5, 5.5) | m_rect(15, 10, 25, 16), BLUE, 0, 3)
    for y in range(5, 17): c.px(20, y, BLUE[3])                                  # crest ridge
    for x in range(16, 25): c.px(x, 11, 1)                                       # visor slit
    for (x, col) in ((17, 9), (18, 10), (22, 10), (23, 9)): c.px(x, 11, col)     # eyes burning in the slit
    for (x, y) in ((17, 14), (19, 14), (21, 14), (23, 14)): c.px(x, y, BLUE[0])  # breaths
    horn = m_poly([(15, 9), (11, 4), (10, 1), (12, 2), (14, 5), (17, 8)]) | m_poly([(25, 9), (29, 4), (30, 1), (28, 2), (26, 5), (23, 8)])
    paint(c, horn, BONE, 0, 2)
    P['helm'] = done(c)
    c = part(); cyl(c, m_rect(35, 22, 36, 29), WOOD, 1); paint(c, m_ell(35.5, 20.5, 2, 2), GOLD, 1, 3)
    paint(c, m_rect(31, 30, 40, 31), GOLD, 0, 2)
    blade = m_rect(34, 32, 37, 42) | m_poly([(34, 42), (38, 42), (36, 45)])
    cyl(c, blade, STONE, 6)
    for y in range(33, 42): c.px(35, y, STONE[4])                                # fuller
    P['sword'] = done(c)
    c = part(); paint(c, m_poly([(27, 21), (32, 21), (37, 28), (34, 31), (29, 25)]), BLUE, 0, 3); paint(c, m_ell(35.5, 29.5, 3, 3), BLUE, 0, 2); P['armR'] = done(c)
    # attack variants: arm raised with the sword point-up overhead; arm and sword swung level for the cleave
    c = part(); paint(c, m_poly([(27, 21), (32, 21), (35, 19), (33, 17), (29, 19)]), BLUE, 0, 3); paint(c, m_ell(34.5, 19.5, 3, 3), BLUE, 0, 2); P['armUp'] = done(c)
    P['swordUp'] = flip_v_shift(P['sword'], -1, 0)                # flip already lifts it: grip at the raised fist, blade past the helm
    c = part(); paint(c, m_poly([(27, 21), (32, 21), (40, 28), (37, 31), (30, 25)]), BLUE, 0, 3); paint(c, m_ell(39.5, 30, 3, 3), BLUE, 0, 2); P['armOut'] = done(c)
    P['swordOut'] = shifted(P['sword'], 4, 0)                    # blade driven down in front after the cleave
    return P

def flip_v_shift(p, dx, dy):
    f = flip_v(p); o = Cv(W, H)
    for y in range(H):
        for x in range(W):
            if f.a[y][x] is not None: o.px(x + dx, y + dy, f.a[y][x])
    return o
def shifted(p, dx, dy):
    o = Cv(W, H)
    for y in range(H):
        for x in range(W):
            if p.a[y][x] is not None: o.px(x + dx, y + dy, p.a[y][x])
    return o
def level_sword(p):
    """Point-down sword rotated to point forward (right), grip at the outstretched hand."""
    r = rot90(p, 35, 30)                       # point now faces left
    m = mirror_x(r, 35)                        # point faces right
    o = Cv(W, H)
    for y in range(H):
        for x in range(W):
            if m.a[y][x] is not None: o.px(x + 5, y - 4, m.a[y][x])
    return o

UPPER = ('tabard', 'torso', 'armL', 'pauldronL', 'pauldronR', 'helm')
def warden_frame(P, f):
    legs = {'legL': (0, 0), 'legR': (0, 0)}; up = (0, 0); arm, sword, sw = 'armR', 'sword', (0, 0); fx = []
    if f == 2: up = (0, 1); sw = (0, 1)
    elif f in (3, 4, 5, 6):
        k = f - 3
        legs = {'legL': ((1, 0), (0, -1), (-1, 0), (0, -1))[k], 'legR': ((-1, 0), (0, -1), (1, 0), (0, -1))[k]}
        up = (0, (0, 1, 0, 1)[k]); sw = (0, -2 + (0, 1, 0, 1)[k])                # sword carried off the ground
    elif f == 7: up = (-1, 0); arm, sword, sw = 'armUp', 'swordUp', (-1, 0)
    elif f == 8: up = (1, 0); arm, sword, sw = 'armOut', 'swordOut', (1, 0); fx = ['cleave']
    elif f == 9: up = (1, 0); sw = (2, 0); fx = ['fade']
    elif f in (13, 14): k = 2 if f == 13 else 1; up = (-k, 0); sw = (-k, 0)
    parts = [(P['cape'], up[0], up[1])] + [(P[n], *legs[n]) for n in ('legL', 'legR')]
    parts += [(P[n], up[0] + (-(1 if f == 13 else 0) if n == 'helm' else 0), up[1]) for n in UPPER]
    parts += [(P[sword], *sw), (P[arm], up[0], up[1])]
    img = compose(parts)
    if 'cleave' in fx:
        for r, col in ((19, 8), (18, 9), (17, 29)): arc(img, 28, 30, r, -110, 25, col)
        for (x, y) in ((40, 44), (43, 43), (37, 45)): pair(img, x, y, 29, 19)
    if 'fade' in fx:
        for (x, y) in ((43, 26), (44, 33)): pair(img, x, y, 9, 8)
    if f == 13:
        img.remap(lambda x, y, c: 29 if c in (9, 10) and y < 14 else None)          # visor flares red
        for (x, y) in ((4, 20), (3, 25)): pair(img, x, y, BLUE[3], BLUE[2])       # armour chips
    return img

# ================================================================ ABYSSAL SOVEREIGN
def sovereign_parts():
    P = {}
    rnd = random.Random(7)
    def robe(phase):
        hem = [(36 - i * 4, 44 - (2 if (i + phase) % 2 else 0)) for i in range(9)]
        pts = [(13, 19), (27, 19), (33, 30), (37, 41)] + hem + [(4, 41), (8, 30)]
        c = part(); mask = m_poly(pts); paint(c, mask, INK, 1, 3)
        for fx_ in (12, 17, 23, 28):                                              # deep folds
            for y in range(26, 44):
                x = fx_ + (y - 26) // 6 * (1 if fx_ > 20 else -1)
                if (x, y) in mask: c.px(x, y, INK[0] if y % 7 else INK[1])
        for (x, y) in mask:                                                       # violet sheen on the lit side
            if x < 14 and y < 34 and (x + y) % 5 == 0: c.px(x, y, VIOLET[1])
        return done(c)
    P['robe0'], P['robe1'] = robe(0), robe(1)
    c = part(); paint(c, m_ell(20, 21, 11.5, 4), VIOLET, 1, 3)                      # mantle
    for x in range(10, 31): c.px(x, 24, GOLD[1]) if c.a[24][x] is not None else None
    paint(c, m_ell(20, 23.5, 2, 1.5), GOLD, 1, 4); P['mantle'] = done(c)
    c = part(); paint(c, m_ell(20, 12, 8, 9), INK, 1, 3); paint(c, m_ell(20, 14.5, 5, 5.5), [1, 1, 2], 0, 1)   # hood + void
    paint(c, m_ell(20, 14.5, 3.6, 3.8), BONE, 0, 2)                               # skull
    for (x, y, col) in ((18, 14, 1), (22, 14, 1), (18, 13, 29), (22, 13, 29), (19, 18, 1), (21, 18, 1)): c.px(x, y, col)
    for x in (18, 20, 22): c.px(x, 17, BONE[2])                                   # teeth
    P['head'] = done(c)
    c = part()
    crown = m_poly([(13, 7), (13, 3), (15, 5), (17, 1), (19, 4), (20, 0), (21, 4), (23, 1), (25, 5), (27, 3), (27, 7)])
    paint(c, crown, GOLD, 1, 4); c.px(20, 5, 28); c.px(16, 6, 28); c.px(24, 6, 28); P['crown'] = done(c)
    c = part(); paint(c, m_ell(20, 30, 3.5, 3.5), VIOLET, 2, 5); c.px(20, 30, 10); c.px(19, 29, 10); P['orb'] = done(c)
    c = part(); paint(c, m_ell(8, 31, 2.5, 2.5), BONE, 0, 2); c.px(7, 33, BONE[1]); c.px(9, 33, BONE[1]); P['handL'] = done(c)
    c = part()
    cyl(c, m_rect(33, 6, 34, 44), WOOD, 1)
    outer = [(35, 4), (31, 2), (26, 1), (21, 2), (16, 4), (12, 7), (9, 11)]
    inner = [(12, 9), (16, 7), (21, 6), (26, 5), (31, 6), (35, 8)]
    blade = m_poly(outer + inner)
    paint(c, blade, STONE, 4, 7)
    for (x, y) in blade:
        if (x, y + 1) not in blade: c.px(x, y, STONE[8])                          # honed cutting edge
    for x in range(31, 36): c.px(x, 6, GOLD[1])                                   # collar binding blade to staff
    P['scythe'] = done(c)
    c = part(); paint(c, m_ell(33.5, 24, 2.5, 2.5), BONE, 0, 2); P['handR'] = done(c)
    P['scytheSwing'] = mirror_x(P['scythe'], 30)
    return P

def sovereign_frame(P, f):
    bob = (0, 0); robe = 'robe0'; sc, sp = 'scythe', (0, 0); fx = []; orb_flare = False
    if f == 2: bob = (0, -1); robe = 'robe1'
    elif f in (3, 4, 5, 6): bob = (0, (-1, -2, -1, 0)[f - 3]); robe = ('robe1', 'robe0')[f % 2]
    elif f == 7: sp = (3, -2); orb_flare = True
    elif f == 8: sc, sp = 'scytheSwing', (6, 5); fx = ['sweep']; bob = (1, 0)
    elif f == 9: sp = (2, 1); fx = ['fade']
    elif f in (13, 14): bob = (-(2 if f == 13 else 1), 0)
    bx, by = bob
    parts = [(P[robe], bx, by), (P['mantle'], bx, by), (P['orb'], bx, by), (P['handL'], bx, by), (P['head'], bx, by),
             (P[sc], bx + sp[0], by + sp[1]), (P['crown'], bx, by), (P['handR'], bx + sp[0], by + sp[1])]   # crown in front of the blade: it is the king's read
    img = compose(parts)
    if orb_flare or f == 13: img.remap(lambda x, y, c: 10 if c in (8, 9) and 26 <= y <= 34 else None)
    if f == 13: img.remap(lambda x, y, c: 10 if c == 29 else None, 0, 10, W, 16)   # eyes blaze
    if 'sweep' in fx:
        for r, col in ((19, 8), (18, 9), (17, 29)): arc(img, 24, 26, r, -80, 70, col)
    if 'fade' in fx:
        for (x, y) in ((43, 30), (42, 37)): pair(img, x, y, 9, 8)
    if f == 13:
        for (x, y) in ((2, 30), (3, 36)): pair(img, x, y, 8, 9)
    return img

# ================================================================ build
def build(out):
    os.makedirs(out, exist_ok=True)
    for name, parts_fn, frame_fn, seed in (('warden', warden_parts, warden_frame, 11), ('sovereign', sovereign_parts, sovereign_frame, 23)):
        P = parts_fn(); idle = frame_fn(P, 1); frames = []
        for f in range(1, 15):
            if f in (10, 11, 12): img = dissolve(idle, f - 9, seed + f)
            else: img = frame_fn(P, f)
            img.save(os.path.join(out, f'{name}_f{f:02d}.png')); frames.append(img)
        sheet = Image.new('RGBA', (W * 14, H), (58, 56, 66, 255))
        for i, fr in enumerate(frames):
            sheet.alpha_composite(Image.open(os.path.join(out, f'{name}_f{i + 1:02d}.png')).convert('RGBA'), (i * W, 0))
        sheet.resize((W * 14 * 3, H * 3), Image.NEAREST).save(os.path.join(out, f'{name}_sheet.png'))
    print('ok')

if __name__ == '__main__':
    build(sys.argv[1])
