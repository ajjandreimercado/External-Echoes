# Memory Archivist (NPC, 32x32, 6 frames + 24x24 portrait): memories & upgrades hub NPC for M10.9.
# Layout: 1-2 Idle, 3-6 Talk (tome gesture, mouth motion, hovering ally spectral-cyan memory orb).
# Feet/hem outline sits on y=29 (2px above canvas bottom) matching all 32x32 characters.
# Portrait: 24x24 framed to match Assets/Art/Sprites/UI/HudPortrait.aseprite.
# Usage: python npc_archivist.py <out_dir>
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

    # Midnight-blue scholar gown & antique-gold central stole (hem ends at y=28 -> outline at y=29)
    c = part()
    gown = m_poly([(10, 15), (21, 15), (23, 28), (8, 28)])
    paint(c, gown, BLUE, 0, 3)
    # Central spectral-teal/deep stole + antique-gold edges
    for y in range(16, 28):
        c.px(14, y, 50)
        c.px(15, y, 55)
        c.px(16, y, 55)
        c.px(17, y, 50)
    # Gold hem trim
    for x in range(9, 23):
        c.px(x, 27, 50)
    for x in range(11, 16):
        c.px(x, 27, 51)
    # Shoulder mantle in steel blue with gold collar clasp
    mantle = m_poly([(9, 13), (22, 13), (23, 19), (18, 20), (13, 20), (8, 19)])
    paint(c, mantle, BLUE, 1, 3)
    c.px(15, 16, 19); c.px(16, 16, 51)
    P['gown'] = done(c)

    # Head: silver/pale-blue hair, antique-gold circlet, warm face, bright eyes
    for mouth_open, key in ((False, 'head'), (True, 'headTalk')):
        c = part()
        # Flowing pale-blue/silver hair framing face
        hair = m_ell(15.5, 9.5, 5.4, 4.6) | m_rect(10, 10, 12, 16) | m_rect(19, 10, 21, 16)
        paint(c, hair, BLUE, 2, 4)
        for (x, y) in ((12, 6), (13, 6), (14, 6), (11, 7)):
            c.px(x, y, 25)  # silver hair highlight
        # Antique-gold circlet across brow
        for x in range(12, 20):
            c.px(x, 8, 51 if x < 16 else 50)
        c.px(15, 8, 57)  # tiny cyan gem at circlet center
        # Warm face
        for y in range(9, 15):
            for x in range(12, 19):
                c.px(x, y, 24 if y <= 10 else 23)
        # Eyes (deep blue with bright cyan highlight)
        c.px(13, 11, 1); c.px(13, 12, 56)
        c.px(17, 11, 1); c.px(17, 12, 56)
        # Mouth
        if mouth_open:
            c.px(15, 13, 21); c.px(16, 13, 21)
        else:
            c.px(15, 13, 22); c.px(16, 13, 22)
        P[key] = done(c)

    # Left hand holding open chronicle tome (wood cover + bone pages + gold spine)
    c = part()
    paint(c, m_rect(5, 17, 11, 21), WOOD, 1, 2)
    for y in range(18, 21):
        for x in range(6, 11):
            c.px(x, y, 25 if x != 8 else 50)
    c.px(7, 19, 55); c.px(9, 19, 55)  # faint cyan ink lines
    P['tome'] = done(c)

    # Right hand extended beneath hovering ally-faction spectral cyan memory orb
    c = part()
    paint(c, m_rect(21, 18, 25, 20), BLUE, 1, 3)
    c.px(24, 18, 24); c.px(25, 18, 23)
    P['handR'] = done(c)

    # Floating spectral cyan memory orb (ally faction: 55, 56, 57, selective dark-blue outline 11)
    for bright, key in ((False, 'orb'), (True, 'orbBright')):
        c = part()
        orb = m_ell(25, 13.5, 2.5, 2.5)
        for (x, y) in orb:
            c.px(x, y, 56 if bright else 55)
        c.px(24, 13, 57)
        c.px(25, 13, 57 if bright else 56)
        c.px(24, 12, 57 if bright else 56)
        c.outline(11)  # selective dark-blue crystal outline (style guide §3)
        P[key] = c

    return P


def sprite_frames():
    P = build_parts()

    def base(hdy=0, head='head', tome_dy=0, orb='orb', orb_dy=0):
        return compose([
            (P['gown'], 0, 0),
            (P[head], 0, hdy),
            (P['tome'], 0, tome_dy),
            (P['handR'], 0, 0),
            (P[orb], 0, orb_dy),
        ])

    # 1-2 Idle
    f1 = base(hdy=0, head='head', tome_dy=0, orb='orb', orb_dy=0)
    f2 = base(hdy=1, head='head', tome_dy=0, orb='orbBright', orb_dy=-1)

    # 3-6 Talk (speaking mouth, tome lifted, orb rises and pulses with ally cyan + gold sparkles)
    f3 = base(hdy=0, head='headTalk', tome_dy=-1, orb='orbBright', orb_dy=-1)
    f4 = base(hdy=1, head='head', tome_dy=-1, orb='orbBright', orb_dy=-2)
    for (x, y, col) in ((22, 8, 57), (23, 8, 56), (27, 9, 19), (28, 9, 51)):
        if f4.a[y][x] is None:
            f4.a[y][x] = col
    f5 = base(hdy=0, head='headTalk', tome_dy=-1, orb='orbBright', orb_dy=-1)
    f6 = base(hdy=0, head='head', tome_dy=0, orb='orb', orb_dy=0)

    return [f1, f2, f3, f4, f5, f6]


def build_portrait():
    """24x24 framed portrait matching HudPortrait.aseprite."""
    PW = PH = 24
    c = Cv(PW, PH)
    for x in range(PW):
        c.px(x, 0, 1); c.px(x, PH - 1, 1)
    for y in range(PH):
        c.px(0, y, 1); c.px(PW - 1, y, 1)
    for x in range(1, PW - 1):
        c.px(x, 1, 18); c.px(x, PH - 2, 18)
    for y in range(1, PH - 1):
        c.px(1, y, 18); c.px(PW - 2, y, 18)
    for (x, y) in ((1, 1), (PW - 2, 1), (1, PH - 2), (PW - 2, PH - 2)):
        c.px(x, y, 19)
    for y in range(2, PH - 2):
        for x in range(2, PW - 2):
            c.px(x, y, 11 if y == 2 else 12)

    im = Image.new('1', (PW, PH), 0)
    d = ImageDraw.Draw(im)
    d.ellipse([4, 4, 19, 17], fill=1)
    d.rectangle([4, 16, 19, 21], fill=1)
    mask = {(x, y) for y in range(2, 22) for x in range(2, 22) if im.getpixel((x, y))}

    # Hair & shoulders
    for (x, y) in mask:
        if y >= 17:
            c.px(x, y, 13 if x < 12 else 11)
        else:
            c.px(x, y, 15 if x < 11 else 14)
    # Gold collar & cyan brooch
    for x in range(8, 16):
        c.px(x, 18, 50)
    c.px(11, 18, 56); c.px(12, 18, 57)

    # Outline inside frame
    for (x, y) in mask:
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nx, ny = x + dx, y + dy
            if 2 <= nx <= 21 and 2 <= ny <= 21 and (nx, ny) not in mask:
                c.px(nx, ny, 1)

    # Silver hair highlight
    for x in (8, 9, 10, 11):
        c.px(x, 5, 25)
    # Antique-gold circlet + cyan gem
    for x in range(7, 17):
        c.px(x, 7, 51 if x < 13 else 50)
    c.px(11, 7, 57); c.px(12, 7, 56)

    # Warm face
    for y in range(8, 16):
        for x in range(7, 17):
            c.px(x, y, 24 if y <= 10 else 23)
    # Side hair strands
    for y in range(8, 17):
        c.px(6, y, 14); c.px(17, y, 13)
    # Bright cyan eyes
    c.px(9, 11, 1); c.px(9, 12, 56)
    c.px(14, 11, 1); c.px(14, 12, 56)
    # Gentle smile
    c.px(11, 14, 22); c.px(12, 14, 22)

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
        to_rgba(f).save(os.path.join(out, f'archivist_f{i:02d}.png'))
    port = build_portrait()
    to_rgba(port).save(os.path.join(out, 'archivist_portrait.png'))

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
    strip.save(os.path.join(out, 'archivist_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + portrait + 4x sheet to {out}')


if __name__ == '__main__':
    main()
