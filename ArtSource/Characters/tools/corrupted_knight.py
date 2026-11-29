# Corrupted Knight (32x32, 14 frames): cursed dark-armored foot knight for M10.9.
# Layout: 1-2 Idle, 3-6 Move, 7-9 Attack (wind-up, cleave, recover), 10-12 Death, 13-14 Hurt.
# Feet outline sits on y=29 (2px above canvas bottom) so pivot matches all 32x32 enemies.
# Usage: python corrupted_knight.py <out_dir>
import math, os, random, sys
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..', '..', 'Dungeon', 'tools'))
from PIL import Image, ImageDraw
from eepal import Cv, RGB, STONE, BLUE, RED, GOLD, INK, VIOLET, BONE, WOOD
from eemats import cyl_light

W = H = 32


def m_poly(pts):
    im = Image.new('1', (W, H), 0)
    ImageDraw.Draw(im).polygon(pts, fill=1)
    return {(x, y) for y in range(H) for x in range(W) if im.getpixel((x, y))}


def m_ell(cx, cy, rx, ry):
    return {
        (x, y)
        for y in range(H)
        for x in range(W)
        if ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1
    }


def m_rect(x0, y0, x1, y1):
    return {(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)}


def paint(c, mask, ramp, lo, hi, light=(0.3, 0.22)):
    if not mask:
        return
    xs = [x for x, _ in mask]
    ys = [y for _, y in mask]
    x0, x1, y0, y1 = min(xs), max(xs), min(ys), max(ys)
    lx, ly = x0 + (x1 - x0) * light[0], y0 + (y1 - y0) * light[1]
    far = max(math.hypot(x - lx, y - ly) for x, y in mask) or 1
    mid = (lo + hi) / 2
    for (x, y) in mask:
        t = math.hypot(x - lx, y - ly) / far
        i = hi if t < 0.42 else (round(mid) if t < 0.8 else lo)
        c.px(x, y, ramp[i])


def cyl(c, mask, ramp, base):
    if not mask:
        return
    xs = [x for x, _ in mask]
    x0, x1 = min(xs), max(xs)
    for (x, y) in mask:
        t = (x - x0 + 0.5) / max(1, x1 - x0 + 1)
        c.px(x, y, ramp[max(0, min(len(ramp) - 1, base + cyl_light(t)))])


def part():
    return Cv(W, H)


def done(c):
    c.outline(1)
    return c


def compose(parts):
    out = Cv(W, H)
    for (p, dx, dy) in parts:
        for y in range(H):
            for x in range(W):
                v = p.a[y][x]
                if v is not None:
                    out.px(x + dx, y + dy, v)
    return out


def arc(c, cx, cy, r, a0, a1, col, step=3):
    for a in range(a0, a1 + 1, step):
        t = math.radians(a)
        x, y = round(cx + r * math.cos(t)), round(cy + r * math.sin(t))
        if 0 <= x < W and 0 <= y < H and c.a[y][x] is None:
            c.a[y][x] = col


def dissolve(src, stage, seed):
    rnd = random.Random(seed)
    o = Cv(W, H)
    pts = [(x, y, src.a[y][x]) for y in range(H) for x in range(W) if src.a[y][x] is not None]
    keep_p, mote_p, rise = {
        1: (0.62, 0.22, (1, 3)),
        2: (0.22, 0.30, (3, 6)),
        3: (0.0, 0.12, (6, 11)),
    }[stage]
    for (x, y, v) in pts:
        r = rnd.random()
        if r < keep_p:
            o.px(x, y, v)
        elif r < keep_p + mote_p:
            o.px(x + rnd.randint(-2, 2), y - rnd.randint(*rise), rnd.choice((8, 9, 9, 10, 7)))
    return o


def build_parts():
    P = {}

    # Tattered dark-violet plume trailing behind the helm
    c = part()
    plume = m_poly([(11, 5), (7, 4), (4, 6), (5, 8), (8, 7), (10, 9), (12, 7)])
    paint(c, plume, VIOLET, 0, 3)
    P['plume'] = done(c)

    c = part()
    plume_hi = m_poly([(11, 5), (7, 3), (4, 4), (5, 6), (8, 6), (11, 7)])
    paint(c, plume_hi, VIOLET, 1, 3)
    P['plumeUp'] = done(c)

    # Armored legs (boots end at y=28 so outline sits on y=29)
    for name, x0 in (('legL', 11), ('legR', 16)):
        c = part()
        cyl(c, m_rect(x0, 22, x0 + 2, 26), BLUE, 1)
        paint(c, m_rect(x0, 27, x0 + 3, 28), BLUE, 0, 2)  # sabaton facing right
        c.px(x0 + 1, 24, BLUE[3])  # knee highlight
        P[name] = done(c)

    # Surcoat / tattered violet skirt
    c = part()
    skirt = m_poly([(11, 19), (19, 19), (20, 24), (17, 23), (15, 25), (13, 23), (10, 24)])
    paint(c, skirt, VIOLET, 0, 2)
    P['skirt'] = done(c)

    # Dark steel cuirass with cursed violet chest crack + antique-gold belt buckle
    c = part()
    torso = m_rect(11, 13, 19, 20)
    paint(c, torso, BLUE, 0, 3)
    for y in range(14, 19):
        c.px(11, y, 53)  # cool-lavender rim on top-left for readability
    # Cursed violet vein on breastplate
    c.px(15, 15, 8)
    c.px(16, 16, 9)
    c.px(15, 17, 8)
    # Belt + gold buckle
    for x in range(11, 20):
        c.px(x, 19, WOOD[0])
    c.px(15, 19, 51)
    c.px(16, 19, 50)
    P['torso'] = done(c)

    # Back-side heater shield (dark iron, antique-gold rim, violet rune)
    c = part()
    sh = m_poly([(6, 14), (11, 14), (11, 21), (8, 24), (6, 21)])
    paint(c, sh, STONE, 0, 3)
    for (x, y) in sh:
        if x == 6 or y == 14:
            c.px(x, y, 50)  # gold rim
    c.px(8, 17, 8)
    c.px(9, 18, 9)
    c.px(8, 19, 8)
    P['shield'] = done(c)

    # Pauldron (right shoulder)
    c = part()
    paint(c, m_ell(18, 14, 3.0, 2.5), BLUE, 1, 3)
    c.px(17, 12, 53)  # cool-lavender rim highlight
    c.px(18, 16, 50)  # gold trim
    P['pauldron'] = done(c)

    # Greathelm with pointed visor & glowing eyes
    c = part()
    helm = m_ell(15, 8.5, 4.3, 4.2) | m_rect(12, 8, 19, 12)
    paint(c, helm, BLUE, 0, 3)
    for y in range(6, 10):
        c.px(11, y, 53)  # top-left lavender rim
    # Visor slit + glowing crimson/violet eyes
    for x in range(14, 20):
        c.px(x, 9, 1)
    c.px(16, 9, 29)  # blood light eye
    c.px(18, 9, 29)
    c.px(17, 9, 9)   # violet core glow
    # Helm crest ridge
    for x in range(13, 18):
        c.px(x, 5, BLUE[3])
    P['helm'] = done(c)

    # Corrupted broadsword (guard stance: angled down-right from hand at (21, 19))
    c = part()
    # Gauntlet + forearm
    paint(c, m_rect(18, 16, 21, 19), BLUE, 0, 2)
    # Gold crossguard
    for (x, y) in ((20, 20), (21, 19), (22, 18), (23, 17)):
        c.px(x, y, 50)
    c.px(21, 19, 51)
    # Blade extending down-right
    blade = m_poly([(22, 19), (24, 19), (26, 26), (25, 27), (23, 25)])
    paint(c, blade, BLUE, 1, 4)
    c.px(24, 22, 9)  # cursed violet edge glint
    c.px(25, 24, 8)
    P['armSword'] = done(c)

    # Attack Wind-up: sword raised overhead
    c = part()
    paint(c, m_rect(18, 12, 21, 16), BLUE, 0, 2)
    for x in range(18, 23):
        c.px(x, 11, 50)
    c.px(20, 11, 51)
    blade_up = m_rect(19, 3, 21, 10)
    cyl(c, blade_up, BLUE, 2)
    c.px(20, 2, 15)  # tip
    c.px(21, 5, 9)
    c.px(21, 7, 8)
    P['armSwordUp'] = done(c)

    # Attack Strike: sword lunged horizontally forward
    c = part()
    paint(c, m_rect(18, 15, 22, 18), BLUE, 0, 2)
    for y in range(14, 19):
        c.px(22, y, 50)
    c.px(22, 16, 51)
    blade_fwd = m_rect(23, 15, 29, 17)
    paint(c, blade_fwd, BLUE, 1, 4)
    c.px(30, 16, 15)
    c.px(26, 15, 9)
    c.px(28, 15, 10)
    P['armSwordStrike'] = done(c)

    # Attack Recover: low follow-through
    c = part()
    paint(c, m_rect(18, 17, 21, 20), BLUE, 0, 2)
    for (x, y) in ((20, 21), (21, 20), (22, 19)):
        c.px(x, y, 50)
    blade_lo = m_poly([(22, 20), (24, 20), (28, 26), (27, 27), (23, 24)])
    paint(c, blade_lo, BLUE, 1, 3)
    c.px(25, 23, 8)
    P['armSwordRec'] = done(c)

    return P


def frames():
    P = build_parts()

    def base(dy=0, dx=0, ldx=0, ldy=0, rdx=0, rdy=0, sh=(0, 0), arm='armSword', arm_off=(0, 0), plume='plume', pl_off=(0, 0)):
        return compose([
            (P[plume], dx + pl_off[0], dy + pl_off[1]),
            (P['shield'], dx + sh[0], dy + sh[1]),
            (P['legL'], dx + ldx, ldy),
            (P['legR'], dx + rdx, rdy),
            (P['skirt'], dx, dy),
            (P['torso'], dx, dy),
            (P['pauldron'], dx, dy),
            (P['helm'], dx, dy),
            (P[arm], dx + arm_off[0], dy + arm_off[1]),
        ])

    # 1-2 Idle
    f1 = base()
    f2 = base(dy=1, pl_off=(-1, 1), sh=(0, 1))
    # Pulse chest rune slightly on idle frame 2
    f2.px(16, 17, 10)

    # 3-6 Move (4-beat heavy march; feet never drop below y=29)
    f3 = base(dy=0, ldx=-2, ldy=0, rdx=2, rdy=-1, sh=(-1, 0), arm_off=(1, -1), pl_off=(-1, 0))
    f4 = base(dy=1, ldx=-1, ldy=0, rdx=1, rdy=0, sh=(0, 1), arm_off=(0, 0), pl_off=(-2, 1))
    f5 = base(dy=0, ldx=2, ldy=-1, rdx=-2, rdy=0, sh=(1, 0), arm_off=(-1, 0), pl_off=(-1, 0))
    f6 = base(dy=1, ldx=1, ldy=0, rdx=-1, rdy=0, sh=(0, 1), arm_off=(0, 0), pl_off=(-2, 1))

    # 7-9 Attack (wind-up, strike with enemy violet/red slash arc, recover)
    f7 = base(dx=-1, dy=0, ldx=-1, rdx=0, sh=(-1, 1), arm='armSwordUp', arm_off=(0, 0), plume='plumeUp', pl_off=(-1, 0))
    # Eyes flare bright red on wind-up
    f7.px(15, 9, 29)
    f7.px(17, 9, 20)

    f8 = base(dx=1, dy=1, ldx=-1, rdx=2, sh=(-2, 1), arm='armSwordStrike', arm_off=(0, 0), plume='plumeUp', pl_off=(-2, 1))
    # Enemy-faction violet + red cleave arc (outer violet 8/9, inner crimson/blood 28/29)
    arc(f8, 21, 15, 10, -70, 22, 8)
    arc(f8, 21, 15, 9, -65, 18, 9)
    arc(f8, 21, 15, 8, -58, 12, 28)
    arc(f8, 21, 15, 7, -48, 6, 29)

    f9 = base(dx=1, dy=1, ldx=0, rdx=1, sh=(-1, 1), arm='armSwordRec', arm_off=(0, 0), pl_off=(-1, 1))
    # Trailing cursed motes (2px clusters, no single-pixel strays)
    for (x, y, col) in ((26, 9, 9), (27, 9, 8), (28, 12, 28), (29, 12, 29), (27, 15, 9), (28, 15, 8)):
        if f9.a[y][x] is None:
            f9.a[y][x] = col

    # 10-12 Death (violet dissolve)
    f10 = dissolve(f1, 1, 701)
    f11 = dissolve(f1, 2, 702)
    f12 = dissolve(f1, 3, 703)

    # 13-14 Hurt (recoil + crimson eye flare + armor/cursed sparks)
    f13 = base(dx=-2, dy=0, ldx=1, rdx=1, sh=(-1, -1), arm_off=(-1, -1), plume='plumeUp', pl_off=(-1, -1))
    for x in (14, 15, 16):
        f13.px(x, 9, 29)
    # Impact spark clusters
    for (x, y, col) in ((21, 7, 29), (22, 7, 28), (23, 10, 9), (24, 10, 8)):
        if f13.a[y][x] is None:
            f13.a[y][x] = col

    f14 = base(dx=-1, dy=0, ldx=0, rdx=1, sh=(-1, 0), arm_off=(0, 0), pl_off=(-1, 0))
    for (x, y, col) in ((22, 8, 9), (23, 8, 8)):
        if f14.a[y][x] is None:
            f14.a[y][x] = col

    return [f1, f2, f3, f4, f5, f6, f7, f8, f9, f10, f11, f12, f13, f14]


def to_rgba(cv):
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    px = im.load()
    for y in range(H):
        for x in range(W):
            v = cv.a[y][x]
            if v:
                px[x, y] = (*RGB[v], 255)
    return im


def main():
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    fs = frames()
    for i, f in enumerate(fs, 1):
        to_rgba(f).save(os.path.join(out, f'corrupted_knight_f{i:02d}.png'))
    # Contact strip at 4x on dark neutral background for human review
    scale = 4
    bg = (48, 44, 58, 255)
    strip = Image.new('RGBA', (W * len(fs) * scale, H * scale), bg)
    for i, f in enumerate(fs):
        im = to_rgba(f).resize((W * scale, H * scale), Image.NEAREST)
        strip.alpha_composite(im, (i * W * scale, 0))
    strip.save(os.path.join(out, 'corrupted_knight_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + 4x sheet to {out}')


if __name__ == '__main__':
    main()
