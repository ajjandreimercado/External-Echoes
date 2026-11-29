# Cursed Archer (32x32, 14 frames): hooded undead/cursed ranger with quiver & recurve bow for M10.9.
# Layout: 1-2 Idle, 3-6 Move, 7-9 Attack (draw, loose with violet/red streak, recover), 10-12 Death, 13-14 Hurt.
# Feet outline sits on y=29 (2px above canvas bottom) so pivot matches all 32x32 enemies.
# Usage: python cursed_archer.py <out_dir>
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

    # Back quiver with violet-fletched arrows (signature silhouette on upper-left back)
    c = part()
    quiv = m_poly([(7, 10), (10, 10), (12, 18), (9, 19)])
    paint(c, quiv, WOOD, 0, 2)
    # Two arrow shafts + bright violet fletchings sticking up-left
    for (x, y, col) in (
        (6, 7, 9), (7, 7, 8), (7, 8, 60), (8, 9, 60),
        (8, 6, 10), (9, 6, 9), (9, 7, 60), (9, 8, 60),
    ):
        c.px(x, y, col)
    P['quiver'] = done(c)

    # Tattered dark-violet ranger cloak tail behind legs
    c = part()
    cloak = m_poly([(9, 14), (13, 14), (12, 24), (8, 25), (6, 22)])
    paint(c, cloak, INK, 1, 3)
    for y in range(15, 22):
        c.px(7, y, 53)  # subtle lavender rim
    P['cloak'] = done(c)

    c = part()
    cloak_w = m_poly([(9, 14), (13, 14), (11, 23), (6, 23), (5, 20)])
    paint(c, cloak_w, INK, 1, 3)
    P['cloakBack'] = done(c)

    # Lean ranger legs & dark leather boots (boots end at y=28 -> outline at y=29)
    for name, x0 in (('legL', 11), ('legR', 15)):
        c = part()
        cyl(c, m_rect(x0, 22, x0 + 1, 26), STONE, 1)
        paint(c, m_rect(x0, 26, x0 + 2, 28), WOOD, 0, 2)
        P[name] = done(c)

    # Ranger tunic (charcoal/indigo leather + diagonal strap + antique-gold clasp)
    c = part()
    tunic = m_poly([(10, 13), (18, 13), (19, 22), (16, 21), (14, 23), (11, 21), (10, 22)])
    paint(c, tunic, INK, 1, 4)
    # Leather cross-strap + belt
    for i in range(6):
        c.px(11 + i, 14 + i, 22)
    for x in range(11, 19):
        c.px(x, 19, 21)
    c.px(15, 19, 51)  # antique gold buckle
    c.px(13, 16, 50)  # strap clasp
    P['torso'] = done(c)

    # Pointed ranger hood with dark shadowed face + glowing crimson eyes
    c = part()
    hood = m_poly([(9, 8), (13, 4), (17, 5), (19, 8), (18, 13), (11, 13), (8, 11)])
    paint(c, hood, INK, 1, 4)
    # Cool-lavender rim along top-left edge of hood
    for (x, y) in ((10, 7), (11, 6), (12, 5), (13, 5)):
        c.px(x, y, 53)
    # Deep shadow cavity inside hood
    for (x, y) in m_rect(14, 8, 18, 11):
        c.px(x, y, 1)
    # Emissive crimson eyes
    c.px(15, 9, 29)
    c.px(17, 9, 29)
    # Tattered violet mantle collar
    for x in range(11, 19):
        c.px(x, 13, 7)
    c.px(13, 13, 8)
    P['hood'] = done(c)

    # Bow at ready (guard stance: held slightly low/forward)
    c = part()
    # Forearm reaching forward
    paint(c, m_rect(17, 15, 21, 17), WOOD, 1, 2)
    # Curved dark-wood recurve bow stave
    bow_pts = [
        (21, 10), (22, 11), (23, 12), (23, 13), (24, 14),
        (24, 15), (24, 16), (24, 17), (23, 18), (23, 19),
        (22, 20), (21, 21),
    ]
    for (x, y) in bow_pts:
        c.px(x, y, 60)
    # Bone tips
    c.px(21, 10, 25)
    c.px(21, 21, 25)
    # Pale bowstring
    for y in range(11, 21):
        c.px(20, y, 37)
    P['bowReady'] = done(c)

    # Bow raised & drawn (Attack frame 7: wind-up)
    c = part()
    # Bow arm extended right, draw arm pulling back
    paint(c, m_rect(17, 13, 23, 15), WOOD, 1, 2)
    bow_pts = [
        (22, 8), (23, 9), (24, 10), (25, 11), (25, 12),
        (25, 13), (25, 14), (25, 15), (25, 16), (24, 17),
        (23, 18), (22, 19),
    ]
    for (x, y) in bow_pts:
        c.px(x, y, 60)
    c.px(22, 8, 25)
    c.px(22, 19, 25)
    # Pulled V-shaped bowstring back to (17, 14)
    for (x, y) in ((21, 9), (20, 10), (19, 11), (18, 12), (17, 13), (17, 14), (18, 15), (19, 16), (20, 17), (21, 18)):
        c.px(x, y, 37)
    # Knocked cursed arrow with bright violet/red glowing tip
    for x in range(18, 27):
        c.px(x, 14, 9)
    c.px(26, 13, 29)
    c.px(27, 14, 20)  # hot core spark at tip
    c.px(26, 15, 29)
    c.px(28, 14, 29)
    P['bowDraw'] = done(c)

    # Bow loosed (Attack frame 8: release)
    c = part()
    paint(c, m_rect(17, 13, 23, 15), WOOD, 1, 2)
    bow_pts = [
        (23, 8), (24, 9), (25, 10), (25, 11), (26, 12),
        (26, 13), (26, 14), (26, 15), (25, 16), (25, 17),
        (24, 18), (23, 19),
    ]
    for (x, y) in bow_pts:
        c.px(x, y, 60)
    c.px(23, 8, 25)
    c.px(23, 19, 25)
    # Straight snapped bowstring
    for y in range(9, 19):
        c.px(22, y, 37)
    P['bowLoose'] = done(c)

    return P


def frames():
    P = build_parts()

    def base(dy=0, dx=0, ldx=0, ldy=0, rdx=0, rdy=0, bow='bowReady', bow_off=(0, 0), cloak='cloak', cl_off=(0, 0)):
        return compose([
            (P[cloak], dx + cl_off[0], dy + cl_off[1]),
            (P['quiver'], dx, dy),
            (P['legL'], dx + ldx, ldy),
            (P['legR'], dx + rdx, rdy),
            (P['torso'], dx, dy),
            (P['hood'], dx, dy),
            (P[bow], dx + bow_off[0], dy + bow_off[1]),
        ])

    # 1-2 Idle
    f1 = base()
    f2 = base(dy=1, bow_off=(0, 0), cl_off=(-1, 0))
    f2.px(17, 10, 20)  # subtle eye glint on idle 2

    # 3-6 Move (4-beat nimble ranger stride)
    f3 = base(dy=0, ldx=-2, ldy=0, rdx=2, rdy=-1, bow_off=(1, -1), cloak='cloakBack')
    f4 = base(dy=1, ldx=-1, ldy=0, rdx=1, rdy=0, bow_off=(0, 0), cloak='cloakBack', cl_off=(-1, 0))
    f5 = base(dy=0, ldx=2, ldy=-1, rdx=-2, rdy=0, bow_off=(-1, 0), cloak='cloak')
    f6 = base(dy=1, ldx=1, ldy=0, rdx=-1, rdy=0, bow_off=(0, 0), cloak='cloakBack')

    # 7-9 Attack (draw, loose with cursed violet/red arrow streak, recover)
    f7 = base(dx=-1, dy=0, ldx=-1, rdx=1, bow='bowDraw', cloak='cloakBack')
    f7.px(16, 9, 20)  # eyes flare while aiming

    f8 = base(dx=0, dy=0, ldx=-1, rdx=2, bow='bowLoose', cloak='cloakBack')
    # Enemy-faction violet + red shot burst & arrow streak at right edge
    for (x, y, col) in (
        (27, 13, 9), (28, 13, 8), (29, 13, 28),
        (27, 14, 10), (28, 14, 29), (29, 14, 29), (30, 14, 20), (31, 14, 29),
        (27, 15, 9), (28, 15, 8), (29, 15, 28),
        (27, 11, 8), (28, 11, 9),
        (27, 17, 8), (28, 17, 9),
    ):
        if f8.a[y][x] is None:
            f8.a[y][x] = col

    f9 = base(dx=0, dy=1, ldx=0, rdx=1, bow='bowReady', bow_off=(1, -1))
    # Trailing shot motes (2px clusters)
    for (x, y, col) in ((27, 12, 9), (28, 12, 8), (28, 15, 29), (29, 15, 28)):
        if f9.a[y][x] is None:
            f9.a[y][x] = col

    # 10-12 Death
    f10 = dissolve(f1, 1, 801)
    f11 = dissolve(f1, 2, 802)
    f12 = dissolve(f1, 3, 803)

    # 13-14 Hurt
    f13 = base(dx=-2, dy=0, ldx=1, rdx=1, bow_off=(-1, 1), cloak='cloakBack')
    for x in (13, 14, 15):
        f13.px(x, 9, 29)
    for (x, y, col) in ((20, 7, 29), (21, 7, 28), (22, 10, 9), (23, 10, 8)):
        if f13.a[y][x] is None:
            f13.a[y][x] = col

    f14 = base(dx=-1, dy=0, ldx=0, rdx=1, bow_off=(0, 1))
    for (x, y, col) in ((21, 8, 9), (22, 8, 8)):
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
        to_rgba(f).save(os.path.join(out, f'cursed_archer_f{i:02d}.png'))
    scale = 4
    bg = (48, 44, 58, 255)
    strip = Image.new('RGBA', (W * len(fs) * scale, H * scale), bg)
    for i, f in enumerate(fs):
        im = to_rgba(f).resize((W * scale, H * scale), Image.NEAREST)
        strip.alpha_composite(im, (i * W * scale, 0))
    strip.save(os.path.join(out, 'cursed_archer_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + 4x sheet to {out}')


if __name__ == '__main__':
    main()
