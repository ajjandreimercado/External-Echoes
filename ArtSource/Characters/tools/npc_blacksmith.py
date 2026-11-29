# Haven Blacksmith (NPC, 32x32, 6 frames + 24x24 portrait): equipment/weapons hub NPC for M10.9.
# Layout: 1-2 Idle, 3-6 Talk (friendly hammer gesture, mouth motion, warm gold ember glint).
# Feet outline sits on y=29 (2px above canvas bottom) matching all 32x32 characters.
# Portrait: 24x24 framed to match Assets/Art/Sprites/UI/HudPortrait.aseprite.
# Usage: python npc_blacksmith.py <out_dir>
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

    # Sturdy boots & dark trousers (boots end at y=28 -> outline at y=29)
    c = part()
    paint(c, m_rect(10, 23, 13, 28), STONE, 0, 2)
    paint(c, m_rect(17, 23, 20, 28), STONE, 0, 2)
    for x in (10, 11, 12, 13, 17, 18, 19, 20):
        c.px(x, 26, WOOD[0])
        c.px(x, 27, WOOD[1])
        c.px(x, 28, WOOD[0])
    P['legs'] = done(c)

    # Broad torso: muted-crimson tunic sleeves + heavy leather forge apron + gold buckle
    c = part()
    # Broad shoulders / tunic
    paint(c, m_rect(9, 14, 21, 22), RED, 0, 2)
    # Left arm resting
    paint(c, m_rect(7, 15, 10, 21), RED, 0, 1)
    c.px(8, 21, 23); c.px(9, 21, 22)
    # Heavy brown leather forge apron
    apron = m_poly([(11, 15), (19, 15), (20, 26), (10, 26)])
    paint(c, apron, WOOD, 1, 2)
    # Apron highlight & straps
    for y in range(15, 25):
        c.px(11, y, 22)
    c.px(12, 14, 22); c.px(18, 14, 21)
    # Leather belt + antique gold forge buckle
    for x in range(10, 21):
        c.px(x, 20, 58)
    c.px(14, 20, 51); c.px(15, 20, 19); c.px(16, 20, 50)
    # Iron/gold left shoulder guard
    paint(c, m_rect(8, 13, 11, 16), STONE, 2, 5)
    c.px(9, 16, 50); c.px(10, 16, 51)
    P['torso'] = done(c)

    # Head: dark tousled hair, bushy brows, short dark-brown beard, warm skin
    for mouth_open, key in ((False, 'head'), (True, 'headTalk')):
        c = part()
        # Hair crown
        hair = m_ell(15.5, 9, 5.2, 4.2)
        paint(c, hair, STONE, 0, 2)
        # Warm face
        for y in range(9, 14):
            for x in range(12, 19):
                c.px(x, y, 24 if y <= 10 else 23)
        # Hair bangs / sideburns
        for x in (11, 12, 18, 19):
            c.px(x, 9, 34)
        for x in (12, 14, 16, 18):
            c.px(x, 8, 33)
        # Eyes
        c.px(13, 10, 1); c.px(17, 10, 1)
        # Rugged short dark-brown beard
        beard = m_poly([(11, 12), (19, 12), (18, 16), (15, 17), (12, 16)])
        paint(c, beard, WOOD, 0, 1)
        # Nose / mouth
        c.px(15, 12, 22)
        if mouth_open:
            c.px(14, 13, 24); c.px(15, 13, 21); c.px(16, 13, 21)
        else:
            c.px(14, 13, 22); c.px(15, 13, 22); c.px(16, 13, 22)
        P[key] = done(c)

    # Right arm + forging hammer (Idle & raised Talk)
    for raised, key in ((False, 'hammer'), (True, 'hammerUp')):
        c = part()
        if not raised:
            paint(c, m_rect(20, 16, 23, 20), RED, 0, 1)
            c.px(22, 19, 23); c.px(23, 19, 22)
            # Hammer handle
            for y in range(15, 24):
                c.px(24, y, 60 if y % 2 == 0 else 59)
            # Heavy iron hammer head with warm gold glint
            paint(c, m_rect(22, 12, 27, 15), STONE, 2, 6)
            c.px(23, 12, 19)  # warm forge highlight
            c.px(24, 12, 18)
        else:
            paint(c, m_rect(20, 14, 23, 18), RED, 0, 1)
            c.px(22, 16, 23); c.px(23, 16, 22)
            for y in range(12, 21):
                c.px(24, y, 60 if y % 2 == 0 else 59)
            paint(c, m_rect(22, 9, 27, 12), STONE, 2, 6)
            c.px(23, 9, 20)
            c.px(24, 9, 19)
        P[key] = done(c)

    # Left gesturing hand for Talk frames
    c = part()
    paint(c, m_rect(5, 16, 9, 18), RED, 0, 2)
    c.px(5, 16, 24); c.px(6, 16, 23)
    P['gesture'] = done(c)

    return P


def sprite_frames():
    P = build_parts()

    def base(hdy=0, head='head', ham='hammer', gesture=False):
        parts = [
            (P['legs'], 0, 0),
            (P['torso'], 0, 0),
            (P[head], 0, hdy),
            (P[ham], 0, 0),
        ]
        if gesture:
            parts.append((P['gesture'], 0, 0))
        return compose(parts)

    # 1-2 Idle
    f1 = base(hdy=0, head='head', ham='hammer')
    f2 = base(hdy=1, head='head', ham='hammer')

    # 3-6 Talk
    f3 = base(hdy=0, head='headTalk', ham='hammerUp', gesture=True)
    f4 = base(hdy=1, head='head', ham='hammerUp', gesture=True)
    # Warm gold forge glint beside raised hammer on f4
    for (x, y, col) in ((26, 7, 19), (27, 7, 18)):
        if f4.a[y][x] is None:
            f4.a[y][x] = col
    f5 = base(hdy=0, head='headTalk', ham='hammerUp', gesture=True)
    f6 = base(hdy=0, head='head', ham='hammer', gesture=False)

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

    # Bust silhouette
    im = Image.new('1', (PW, PH), 0)
    d = ImageDraw.Draw(im)
    d.ellipse([5, 4, 18, 16], fill=1)
    d.rectangle([4, 16, 19, 21], fill=1)
    mask = {(x, y) for y in range(2, 22) for x in range(2, 22) if im.getpixel((x, y))}

    # Fill shoulders/tunic crimson + apron straps
    for (x, y) in mask:
        if y >= 16:
            c.px(x, y, 27 if x < 14 else 26)
        else:
            c.px(x, y, 34 if x < 12 else 33)
    # Apron leather front + straps
    for y in range(17, 22):
        for x in range(8, 16):
            c.px(x, y, 60 if x < 12 else 59)
    c.px(7, 16, 22); c.px(16, 16, 21)
    # Gold shoulder stud
    c.px(5, 17, 51); c.px(6, 17, 50)

    # Outline inside frame
    for (x, y) in mask:
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nx, ny = x + dx, y + dy
            if 2 <= nx <= 21 and 2 <= ny <= 21 and (nx, ny) not in mask:
                c.px(nx, ny, 1)

    # Face
    for y in range(8, 15):
        for x in range(7, 17):
            c.px(x, y, 24 if y <= 10 else 23)
    # Hair fringe & top highlight
    for x in range(7, 17):
        c.px(x, 7, 33)
    for x in (8, 9, 10):
        c.px(x, 5, 30)
    # Eyes
    c.px(9, 10, 1); c.px(9, 11, 12)
    c.px(14, 10, 1); c.px(14, 11, 12)
    # Nose
    c.px(11, 12, 22); c.px(12, 12, 22)
    # Rugged beard
    for y in range(13, 18):
        span = 5 if y < 16 else 4
        for x in range(12 - span, 12 + span):
            if 2 <= x <= 21:
                c.px(x, y, 59 if x < 13 else 58)
    # Warm smile/lip pixel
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
        to_rgba(f).save(os.path.join(out, f'blacksmith_f{i:02d}.png'))
    port = build_portrait()
    to_rgba(port).save(os.path.join(out, 'blacksmith_portrait.png'))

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
    strip.save(os.path.join(out, 'blacksmith_sheet_4x.png'))
    print(f'Wrote {len(fs)} frames + portrait + 4x sheet to {out}')


if __name__ == '__main__':
    main()
