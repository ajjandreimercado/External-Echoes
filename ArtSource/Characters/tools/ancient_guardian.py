# Ancient Guardian (32x32, 14 frames): rune-carved stone & antique-gold sentinel golem for M10.9.
# Layout: 1-2 Idle, 3-6 Move, 7-9 Attack (raise fist, heavy slam with violet/red arc, recover), 10-12 Death, 13-14 Hurt.
# Feet outline sits on y=29 (2px above canvas bottom) so pivot matches all 32x32 enemies.
# Usage: python ancient_guardian.py <out_dir>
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
            o.px(x + rnd.randint(-2, 2), y - rnd.randint(*rise), rnd.choice((8, 9, 9, 10, 36)))
    return o


def build_parts():
    P = {}

    # Thick stone pillar legs (end at y=28 -> outline y=29)
    for name, x0 in (('legL', 9), ('legR', 16)):
        c = part()
        paint(c, m_rect(x0, 22, x0 + 4, 28), STONE, 1, 5)
        for x in range(x0, x0 + 5):
            c.px(x, 27, 50)  # antique gold anklet band
        c.px(x0 + 1, 27, 51)
        P[name] = done(c)

    # Back stone arm (left side, hanging heavy)
    c = part()
    paint(c, m_rect(5, 13, 8, 22), STONE, 1, 5)
    paint(c, m_rect(4, 19, 8, 23), STONE, 2, 6)  # heavy fist
    c.px(5, 14, 47)  # moss tuft
    c.px(6, 14, 48)
    c.px(5, 15, 46)
    P['armL'] = done(c)

    # Broad monolithic stone torso + gold shoulder trim + glowing violet chest core
    c = part()
    body = m_poly([(7, 9), (22, 9), (21, 22), (8, 22)])
    paint(c, body, STONE, 1, 6)
    # Carved stone bevels & antique-gold collar/waist trim
    for x in range(8, 22):
        c.px(x, 10, 50)
        c.px(x, 21, 50)
    for x in range(9, 14):
        c.px(x, 10, 51)
    # Moss cluster creeping over top-left shoulder
    for (x, y, col) in ((7, 9, 48), (8, 9, 47), (9, 9, 47), (7, 10, 46), (8, 10, 47), (8, 11, 46)):
        c.px(x, y, col)
    # Recessed violet rune core in chest
    for (x, y) in m_rect(13, 13, 17, 18):
        c.px(x, y, 2)
    for (x, y) in ((15, 14), (14, 15), (15, 15), (16, 15), (14, 16), (15, 16), (16, 16), (15, 17)):
        c.px(x, y, 8)
    c.px(15, 15, 10)
    c.px(15, 16, 9)
    P['torso'] = done(c)

    # Monolith stone head sunken between shoulders with gold brow + glowing visor rune
    c = part()
    head = m_poly([(10, 4), (19, 4), (20, 10), (10, 10)])
    paint(c, head, STONE, 2, 6)
    for x in range(11, 19):
        c.px(x, 5, 51 if x < 15 else 50)  # antique gold brow
    # Visor slit + emissive red/violet cyclops rune eye
    for x in range(12, 19):
        c.px(x, 7, 1)
    c.px(14, 7, 9)
    c.px(15, 7, 29)
    c.px(16, 7, 29)
    c.px(17, 7, 9)
    P['head'] = done(c)

    # Front massive stone gauntlet / maul arm (Idle / Move)
    c = part()
    paint(c, m_rect(20, 11, 24, 17), STONE, 2, 6)  # broad pauldron/upper arm
    paint(c, m_rect(21, 17, 26, 23), STONE, 1, 6)  # huge runic fist
    for x in range(21, 27):
        c.px(x, 18, 50)
    c.px(23, 20, 8)  # rune glow on knuckle
    c.px(24, 20, 9)
    P['armR'] = done(c)

    # Attack Wind-up: massive stone fist raised high overhead
    c = part()
    paint(c, m_rect(19, 9, 23, 14), STONE, 2, 6)
    paint(c, m_rect(19, 3, 25, 9), STONE, 2, 7)
    for x in range(19, 26):
        c.px(x, 8, 51)
    c.px(21, 5, 9)
    c.px(22, 5, 10)
    c.px(22, 6, 8)
    P['armRUp'] = done(c)

    # Attack Strike: fist slammed forward & down
    c = part()
    paint(c, m_rect(20, 13, 24, 18), STONE, 2, 6)
    paint(c, m_rect(23, 18, 29, 25), STONE, 1, 6)
    for x in range(23, 30):
        c.px(x, 19, 50)
    c.px(26, 21, 29)
    c.px(27, 21, 10)
    c.px(26, 22, 9)
    P['armRSlam'] = done(c)

    return P


def frames():
    P = build_parts()

    def base(dy=0, dx=0, ldx=0, ldy=0, rdx=0, rdy=0, arm='armR', arm_off=(0, 0), al_off=(0, 0)):
        return compose([
            (P['armL'], dx + al_off[0], dy + al_off[1]),
            (P['legL'], dx + ldx, ldy),
            (P['legR'], dx + rdx, rdy),
            (P['torso'], dx, dy),
            (P['head'], dx, dy),
            (P[arm], dx + arm_off[0], dy + arm_off[1]),
        ])

    # 1-2 Idle
    f1 = base()
    f2 = base(dy=1, arm_off=(0, 0), al_off=(0, 0))
    # Chest core pulses brighter on idle 2
    f2.px(15, 16, 10)
    f2.px(16, 16, 10)

    # 3-6 Move (heavy 4-beat stomp)
    f3 = base(dy=0, ldx=-1, ldy=0, rdx=1, rdy=-1, arm_off=(1, -1), al_off=(-1, 0))
    f4 = base(dy=1, ldx=-1, ldy=0, rdx=1, rdy=0, arm_off=(0, 0), al_off=(0, 1))
    f5 = base(dy=0, ldx=1, ldy=-1, rdx=-1, rdy=0, arm_off=(-1, 0), al_off=(1, -1))
    f6 = base(dy=1, ldx=1, ldy=0, rdx=-1, rdy=0, arm_off=(0, 0), al_off=(0, 1))

    # 7-9 Attack (raise maul fist, slam with violet/red shockwave arc, recover)
    f7 = base(dx=-1, dy=0, ldx=-1, rdx=0, arm='armRUp', al_off=(-1, 1))
    # Eye & core flare bright on wind-up
    f7.px(14, 7, 29)
    f7.px(15, 7, 20)
    f7.px(14, 15, 10)

    f8 = base(dx=1, dy=1, ldx=-1, rdx=1, arm='armRSlam', al_off=(-1, 1))
    # Enemy-faction violet + red overhead slam arc & ground shockwave
    arc(f8, 22, 16, 10, -75, 25, 8)
    arc(f8, 22, 16, 9, -68, 20, 9)
    arc(f8, 22, 16, 8, -55, 10, 28)
    arc(f8, 22, 16, 7, -45, 5, 29)
    # Ground impact flare at bottom-right (y=26..27)
    for (x, y, col) in ((25, 27, 29), (26, 27, 28), (28, 27, 9), (29, 27, 8), (27, 26, 10)):
        if f8.a[y][x] is None:
            f8.a[y][x] = col

    f9 = base(dx=1, dy=1, ldx=0, rdx=1, arm='armR', arm_off=(1, 1), al_off=(-1, 1))
    # Trailing rubble & violet/red energy motes (2px clusters)
    for (x, y, col) in ((27, 14, 9), (28, 14, 8), (28, 18, 28), (29, 18, 29), (26, 26, 36), (27, 26, 9)):
        if f9.a[y][x] is None:
            f9.a[y][x] = col

    # 10-12 Death
    f10 = dissolve(f1, 1, 901)
    f11 = dissolve(f1, 2, 902)
    f12 = dissolve(f1, 3, 903)

    # 13-14 Hurt
    f13 = base(dx=-2, dy=0, ldx=1, rdx=1, arm_off=(-1, -1), al_off=(-1, -1))
    for x in (12, 13, 14, 15):
        f13.px(x, 7, 29)
    for (x, y, col) in ((23, 8, 29), (24, 8, 28), (24, 11, 36), (25, 11, 9)):
        if f13.a[y][x] is None:
            f13.a[y][x] = col

    f14 = base(dx=-1, dy=0, ldx=0, rdx=1, arm_off=(0, 0))
    for (x, y, col) in ((24, 9, 9), (25, 9, 8)):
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
        to_rgba(f).save(os.path.join(out, f'ancient_guardian_f{i:02d}.png'))
    scale = 4
    bg = (48, 44, 58, 255)
    strip = Image.new('RGBA', (W * len(fs) * scale, H * scale), bg)
    for i, f in enumerate(fs):
        im = to_rgba(f).resize((W * scale, H * scale), Image.NEAREST)
        strip.alpha_composite(im, (i * W * scale, 0))
    strip.save(os.path.join(out, 'ancient_guardian_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + 4x sheet to {out}')


if __name__ == '__main__':
    main()
