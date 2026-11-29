# Elder Veylan (NPC, 32x32, 6 frames + 24x24 portrait): upgrade for M10.9.
# Layout: 1-2 Idle, 3-6 Talk (gesturing with staff, beard/mouth bob, friendly cyan-gold lantern crystal pulse).
# Feet/hem outline sits on y=29 (2px above canvas bottom) matching existing ElderVeylan.aseprite.
# Portrait: 24x24 framed to match Assets/Art/Sprites/UI/HudPortrait.aseprite.
# Usage: python npc_elder_veylan.py <out_dir>
import math, os, sys
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..', '..', 'Dungeon', 'tools'))
from PIL import Image, ImageDraw
from eepal import Cv, RGB, STONE, BLUE, RED, GOLD, INK, VIOLET, BONE, WOOD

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


def build_parts():
    P = {}

    # Royal purple sage cloak & robe hem (hem ends at y=28 -> outline at y=29)
    c = part()
    robe = m_poly([(10, 15), (21, 15), (23, 28), (8, 28)])
    paint(c, robe, VIOLET, 0, 2)
    # Deeper inner robe front panel + gold hem trim
    inner = m_rect(12, 18, 19, 27)
    paint(c, inner, INK, 2, 4)
    for x in range(9, 23):
        c.px(x, 27, 50)
    for x in range(11, 16):
        c.px(x, 27, 51)
    # Cloak shoulder drape + antique-gold twin clasps
    drape = m_poly([(9, 13), (22, 13), (23, 20), (19, 21), (12, 21), (8, 20)])
    paint(c, drape, VIOLET, 1, 3)
    c.px(12, 19, 19)
    c.px(13, 19, 50)
    c.px(18, 19, 19)
    c.px(19, 19, 50)
    P['robe'] = done(c)

    # Hooded head + warm face + long cream-white sage beard
    for mouth_open, key in ((False, 'head'), (True, 'headTalk')):
        c = part()
        hood = m_ell(15.5, 11, 5.5, 5.2) | m_rect(10, 10, 21, 15)
        paint(c, hood, VIOLET, 0, 3)
        # Top-left hood highlight
        for (x, y) in ((12, 7), (13, 7), (11, 8)):
            c.px(x, y, 9)
        # Shadow recess & face
        for (x, y) in m_rect(12, 9, 19, 14):
            c.px(x, y, 2)
        for (x, y) in m_rect(13, 10, 18, 13):
            c.px(x, y, 23 if y > 10 else 24)
        # Kind dark eyes
        c.px(14, 11, 1)
        c.px(17, 11, 1)
        # Nose / mouth
        if mouth_open:
            c.px(15, 13, 21)
            c.px(16, 13, 21)
        else:
            c.px(15, 13, 22)
            c.px(16, 13, 22)
        # Long flowing sage beard (bone/cream ramp 61, 25)
        beard = m_poly([(12, 14), (19, 14), (20, 17), (18, 20), (15, 22), (13, 20), (11, 17)])
        paint(c, beard, BONE, 1, 2)
        if mouth_open:
            c.px(15, 14, 21)
            c.px(16, 14, 21)
        P[key] = done(c)

    # Sage wooden staff with ally-faction spectral cyan + gold crystal tip
    for glow, key in ((False, 'staff'), (True, 'staffGlow')):
        c = part()
        # Hand holding staff
        c.px(23, 18, 23)
        c.px(24, 18, 22)
        # Wooden shaft (ends at y=28 -> outline at y=29)
        for y in range(13, 29):
            c.px(25, y, 59 if y % 3 == 0 else 60)
        # Gold cradle around crystal
        c.px(24, 13, 50)
        c.px(25, 13, 51)
        c.px(26, 13, 50)
        # Friendly spectral cyan crystal (55, 56, 57)
        c.px(25, 10, 57 if glow else 56)
        c.px(24, 11, 56)
        c.px(25, 11, 57)
        c.px(26, 11, 55)
        c.px(25, 12, 56 if glow else 55)
        P[key] = done(c)

    # Left gesturing hand for Talk frames
    c = part()
    paint(c, m_rect(7, 17, 10, 19), VIOLET, 1, 2)
    c.px(7, 17, 23)
    c.px(8, 17, 24)
    P['gesture'] = done(c)

    return P


def sprite_frames():
    P = build_parts()

    def base(dy=0, head='head', staff='staff', st_off=(0, 0), gesture=False):
        parts = [
            (P['robe'], 0, dy),
            (P[head], 0, dy),
            (P[staff], st_off[0], st_off[1]),
        ]
        if gesture:
            parts.append((P['gesture'], 0, dy))
        return compose(parts)

    # 1-2 Idle
    f1 = base(dy=0, head='head', staff='staff')
    f2 = base(dy=0, head='head', staff='staffGlow')
    # Subtle 1px hood/beard settle on Idle 2 without dropping hem below y=29
    f2 = compose([
        (P['robe'], 0, 0),
        (P['head'], 0, 1),
        (P['staffGlow'], 0, 0),
    ])

    # 3-6 Talk (speaking mouth, gentle staff raise, cyan crystal pulse, gesturing hand)
    f3 = base(dy=0, head='headTalk', staff='staffGlow', st_off=(0, -1), gesture=True)
    f4 = compose([(P['robe'], 0, 0), (P['head'], 0, 1), (P['staffGlow'], 0, -2), (P['gesture'], 0, 0)])
    # Subtle cyan aura sparkle beside raised staff crystal on f4
    for (x, y, col) in ((23, 8, 56), (24, 8, 57), (27, 9, 56), (28, 9, 55)):
        if f4.a[y][x] is None:
            f4.a[y][x] = col
    f5 = base(dy=0, head='headTalk', staff='staffGlow', st_off=(0, -1), gesture=True)
    f6 = base(dy=0, head='head', staff='staff', st_off=(0, 0), gesture=False)

    return [f1, f2, f3, f4, f5, f6]


def build_portrait():
    """24x24 framed portrait matching Assets/Art/Sprites/UI/HudPortrait.aseprite."""
    PW = PH = 24
    c = Cv(PW, PH)
    # Outer 1px ink border (#120c1c)
    for x in range(PW):
        c.px(x, 0, 1); c.px(x, PH - 1, 1)
    for y in range(PH):
        c.px(0, y, 1); c.px(PW - 1, y, 1)
    # 1px antique gold frame (#d88a2c = 18, corners #f2c14e = 19) matching HudPortrait
    for x in range(1, PW - 1):
        c.px(x, 1, 18); c.px(x, PH - 2, 18)
    for y in range(1, PH - 1):
        c.px(1, y, 18); c.px(PW - 2, y, 18)
    for (x, y) in ((1, 1), (PW - 2, 1), (1, PH - 2), (PW - 2, PH - 2)):
        c.px(x, y, 19)
    # Portrait backdrop (midnight mid #2f4466 = 12, top shadow strip #1d2a44 = 11)
    for y in range(2, PH - 2):
        for x in range(2, PW - 2):
            c.px(x, y, 11 if y == 2 else 12)

    # Elder Veylan bust inside (2..21, 2..21)
    im = Image.new('1', (PW, PH), 0)
    d = ImageDraw.Draw(im)
    # Hood silhouette
    d.ellipse([4, 3, 19, 18], fill=1)
    d.rectangle([4, 12, 19, 21], fill=1)
    hood_mask = {(x, y) for y in range(2, 22) for x in range(2, 22) if im.getpixel((x, y))}
    # Paint hood in violet ramp
    for (x, y) in hood_mask:
        if x < 9 and y < 12:
            c.px(x, y, 8)
        elif x > 15:
            c.px(x, y, 6)
        else:
            c.px(x, y, 7)
    # Top-left hood highlight
    for (x, y) in ((7, 5), (8, 5), (6, 6), (7, 6)):
        c.px(x, y, 9)

    # Outline around hood/shoulders inside portrait frame
    for (x, y) in hood_mask:
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nx, ny = x + dx, y + dy
            if 2 <= nx <= 21 and 2 <= ny <= 21 and (nx, ny) not in hood_mask:
                c.px(nx, ny, 1)

    # Inner dark hood recess
    for y in range(7, 15):
        for x in range(7, 17):
            c.px(x, y, 2)
    # Warm face
    for y in range(8, 14):
        for x in range(8, 16):
            c.px(x, y, 24 if y <= 9 else 23)
    # Eyes (kind dark eyes with subtle highlight)
    c.px(9, 10, 1); c.px(9, 11, 13)
    c.px(14, 10, 1); c.px(14, 11, 13)
    # Nose
    c.px(11, 12, 22); c.px(12, 12, 22)
    # Long cream-white beard
    for y in range(13, 21):
        span = 4 if y < 17 else (3 if y < 19 else 2)
        for x in range(12 - span, 12 + span):
            col = 25 if (x < 13 and y < 18) else 61
            c.px(x, y, col)
    # Gold shoulder clasps on robe
    c.px(6, 19, 19); c.px(7, 19, 50)
    c.px(16, 19, 19); c.px(17, 19, 50)

    return c


def to_rgba(cv):
    im = Image.new('RGBA', (cv.w, cv.h), (0, 0, 0, 0))
    px = im.load()
    for y in range(cv.h):
        for x in range(cv.w):
            v = cv.a[y][x]
            if v:
                px[x, y] = (*RGB[v], 255)
    return im


def main():
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    fs = sprite_frames()
    for i, f in enumerate(fs, 1):
        to_rgba(f).save(os.path.join(out, f'elder_veylan_f{i:02d}.png'))
    port = build_portrait()
    to_rgba(port).save(os.path.join(out, 'elder_veylan_portrait.png'))

    # Combined 4x preview sheet: 6 animation frames + framed 24x24 portrait on the right
    scale = 4
    bg = (48, 44, 58, 255)
    pad = 16
    strip_w = W * len(fs) * scale + pad + 24 * scale + pad
    strip_h = H * scale
    strip = Image.new('RGBA', (strip_w, strip_h), bg)
    for i, f in enumerate(fs):
        im = to_rgba(f).resize((W * scale, H * scale), Image.NEAREST)
        strip.alpha_composite(im, (i * W * scale, 0))
    pim = to_rgba(port).resize((24 * scale, 24 * scale), Image.NEAREST)
    strip.alpha_composite(pim, (W * len(fs) * scale + pad, (strip_h - 24 * scale) // 2))
    strip.save(os.path.join(out, 'elder_veylan_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + portrait + 4x sheet to {out}')


if __name__ == '__main__':
    main()
