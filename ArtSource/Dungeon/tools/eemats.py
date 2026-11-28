# Material + element painters for the Sequence 2 style reference (scratch generator)
from eepal import *

# ---------- stone ----------
def bsp(w, h, rnd, mn=7, mx=17):
    out = []
    def rec(x, y, w, h):
        cv_, ch_ = w >= 2*mn, h >= 2*mn
        if (w <= mx and h <= mx and rnd.random() < 0.6) or not (cv_ or ch_):
            out.append((x, y, w, h)); return
        if cv_ and (not ch_ or (w > h if w != h else rnd.random() < 0.5)):
            s = rnd.randint(mn, w-mn); rec(x, y, s, h); rec(x+s, y, w-s, h)
        else:
            s = rnd.randint(mn, h-mn); rec(x, y, w, s); rec(x, y+s, w, h-s)
    rec(0, 0, w, h); return out

def stone_block(cv, sx, sy, iw, ih, b, ramp, rnd, mortar, pits=True):
    """One bevelled stone: lit top-left edge, shaded bottom-right edge, flat face (plane rule)."""
    cv.rect(sx, sy, iw, ih, ramp[b])
    cv.hline(sx, sx+iw-1, sy, ramp[b+1]); cv.vline(sx, sy, sy+ih-1, ramp[b+1])
    cv.hline(sx, sx+iw-1, sy+ih-1, ramp[b-1]); cv.vline(sx+iw-1, sy, sy+ih-1, ramp[b-1])
    cv.px(sx+iw-1, sy, ramp[b]); cv.px(sx, sy+ih-1, ramp[b])
    if rnd.random() < 0.3:   # worn corner
        cx, cy = rnd.choice([(sx, sy), (sx+iw-1, sy), (sx, sy+ih-1), (sx+iw-1, sy+ih-1)])
        cv.px(cx, cy, mortar)
    if pits and iw >= 8 and ih >= 7 and rnd.random() < 0.3:   # one 2px pit cluster: dark top-left, lit lip bottom-right
        px_, py_ = sx+rnd.randint(2, iw-4), sy+rnd.randint(2, ih-4)
        cv.px(px_, py_, ramp[b-1]); cv.px(px_+1, py_, ramp[b-1]); cv.px(px_+1, py_+1, ramp[b+1])

def flagstones(cv, ox, oy, w, h, seed, ramp=STONE, bases=(2, 3), mortar_i=0):
    rnd = random.Random(seed); mortar = ramp[mortar_i]
    cv.rect(ox, oy, w, h, mortar)
    for my in range(0, h, 32):
        for mxx in range(0, w, 32):
            mw, mh = min(32, w-mxx), min(32, h-my)
            for (x, y, rw, rh) in bsp(mw, mh, rnd):
                b = rnd.choice(bases)
                if rnd.random() < 0.07: b = max(1, b-1)
                stone_block(cv, ox+mxx+x, oy+my+y, rw-1, rh-1, b, ramp, rnd, mortar)

def ashlar(cv, ox, oy, w, h, seed, ramp=STONE, bases=(4, 5), bw=16, bh=8, ao_rows=2):
    """Castle wall blocks: pitch bw x bh (divides 16), half-offset courses, AO toward the floor."""
    rnd = random.Random(seed); mortar = ramp[1]
    cv.rect(ox, oy, w, h, mortar)
    rows = h // bh
    for r in range(rows):
        y = oy + r*bh
        off = (bw//2) if r % 2 else 0
        x = ox - off
        while x < ox+w:
            b = rnd.choice(bases)
            if r >= rows-ao_rows: b -= 1
            if rnd.random() < 0.12: b = max(2, b-1)
            x0, x1 = max(x, ox), min(x+bw-2, ox+w-1)
            if x1 >= x0:
                sub = Cv(bw-1, bh-1)
                stone_block(sub, 0, 0, bw-1, bh-1, b, ramp, rnd, mortar, pits=False)
                if rnd.random() < 0.15: sub.hline(1, bw-3, 0, ramp[b])            # sunk block: loses its highlight
                if rnd.random() < 0.25:                                            # chipped top edge (2px)
                    cx_ = rnd.randint(2, bw-5); sub.px(cx_, 0, mortar); sub.px(cx_+1, 0, mortar); sub.px(cx_+1, 1, ramp[b+1])
                for yy in range(bh-1):
                    for xx in range(bw-1):
                        if x0 <= x+xx <= x1: cv.px(x+xx, y+yy, sub.a[yy][xx])
            x += bw

def plinth(cv, ox, oy, w, ramp=STONE):
    """Baseboard course at the wall foot (4px): lit ledge, dark face, contact line."""
    for i, c in enumerate([ramp[6], ramp[4], ramp[2], ramp[1]]): cv.hline(ox, ox+w-1, oy+i, c)
    for x in range(ox+5, ox+w, 16): cv.vline(x, oy+1, oy+2, ramp[1])

def wall_cap(cv, ox, oy, w, seed, ramp=STONE):
    """Top of a wall seen from above (8px): dark top edge, lit cap, front edge catch-light, lip shadow."""
    rnd = random.Random(seed)
    rows = [1, ramp[7], ramp[5], ramp[5], ramp[5], ramp[6], ramp[3], ramp[1]]
    for i, c in enumerate(rows): cv.hline(ox, ox+w-1, oy+i, c)
    x = ox + rnd.randint(3, 10)
    while x < ox+w:
        cv.vline(x, oy+1, oy+4, ramp[3]); cv.vline(x+1, oy+2, oy+4, ramp[6])
        cv.vline(x, oy+6, oy+7, ramp[1])
        x += rnd.randint(14, 20)
    for _ in range(w//12):
        px_ = ox+rnd.randint(1, w-3); cv.px(px_, oy+3, ramp[4]); cv.px(px_+1, oy+3, ramp[4])

def floor_ao(cv, ox, oy, w):
    for x in range(ox, ox+w):
        c = cv.get(x, oy)
        if c is not None: cv.px(x, oy, shade(c, -3))
        c = cv.get(x, oy+1)
        if c is not None: cv.px(x, oy+1, shade(c, -2 if (x % 2) else -1))
        c = cv.get(x, oy+2)
        if c is not None and x % 3 == 0: cv.px(x, oy+2, shade(c, -1))

def crack(cv, x, y, n, rnd, ramp=STONE, lip=True):
    dark = ramp[0]
    pts = []
    for k in range(n):
        pts.append((x, y))
        step = rnd.choice([(1, 0), (0, 1), (0, 1), (1, 0), (-1, 0) if k % 4 else (0, 1)])   # orthogonal steps: a continuous staircase, never diagonal-only joins
        x += step[0]; y += step[1]
    for i, (px_, py_) in enumerate(pts):
        cv.px(px_, py_, dark)
        if lip and i % 2 == 0:
            c = cv.get(px_+1, py_+1)
            if c is not None and c != dark: cv.px(px_+1, py_+1, shade(c, 1))
    ex, ey = pts[-1]; c = cv.get(ex, ey+1)
    if c is not None: cv.px(ex, ey, shade(c, 1))   # thin crack ends in a lighter chip
    return pts

def moss(cv, cx, cy, rx, ry, seed, dens=0.9, ramp=MOSS):
    rnd = random.Random(seed); placed = set()
    for y in range(int(cy-ry), int(cy+ry)+1):
        for x in range(int(cx-rx), int(cx+rx)+1):
            d = math.hypot((x-cx)/rx, (y-cy)/ry)
            c = cv.get(x, y)
            if d >= 1 or c is None: continue
            crevice = LUM[c] < 48
            if rnd.random() < (1-d)*dens*(1.0 if crevice else 0.3): placed.add((x, y))
    for _ in range(2):
        placed = {p for p in placed if sum((p[0]+dx, p[1]+dy) in placed for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))) >= 1}
    for (x, y) in placed:
        up, dn = (x, y-1) in placed, (x, y+1) in placed
        col = ramp[1]
        if not up: col = ramp[2] if rnd.random() < 0.75 else ramp[3]
        elif not dn: col = ramp[0]
        cv.px(x, y, col)

# ---------- shapes ----------
def arch_hw(dy, S, R): return math.sqrt(max(0, R*R-dy*dy)) - (R - S/2)
def arch_mask(S, H, R=None):
    R = R or S*0.8
    hap = math.sqrt(R*R - (R-S/2)**2)
    m = set()
    for y in range(H):
        for x in range(S):
            if y < hap:
                dy = hap - y - 0.5
                if abs(x+0.5 - S/2) < arch_hw(dy, S, R): m.add((x, y))
            else: m.add((x, y))
    return m, hap

def arch_frame(cv, ox, oy, S, H, ring, ramp=STONE, seed=1, interior=None):
    """Pointed stone arch: voussoir ring around an opening of S x H. Returns opening set in sheet coords."""
    rnd = random.Random(seed)
    So, Ho = S+2*ring, H+ring
    outer, hapo = arch_mask(So, Ho, So*0.8)
    inner_l, hapi = arch_mask(S, H, S*0.8)
    inner = {(x+ring, y+ring) for x, y in inner_l}
    cx, ys = So/2, hapo
    for (x, y) in outer:
        if (x, y) in inner: continue
        if y < hapo + 1:
            ang = math.atan2(ys - y, x + 0.5 - cx)
            seg = int((ang / math.pi) * 9)
            frac = (ang / math.pi) * 9 - seg
        else:
            seg = (y - int(hapo)) // 6 + (0 if x < cx else 50)
            frac = ((y - int(hapo)) % 6) / 6
        b = 5 if seg % 2 else 4
        if y < hapo and abs(x+0.5-cx) < 2: b = 6           # keystone
        c = ramp[b]
        if frac < 0.12: c = ramp[2]                           # joint
        cv.px(ox+x, oy+y, c)
    for (x, y) in outer:   # outer edge dark, inner reveal: left side shadowed, right side lit
        if (x, y) in inner: continue
        nb = [(x+1, y), (x-1, y), (x, y+1), (x, y-1)]
        if any(n not in outer for n in nb if not (n[1] >= Ho)): cv.px(ox+x, oy+y, ramp[1])
        elif any(n in inner for n in nb):
            cv.px(ox+x, oy+y, ramp[6] if x > cx else ramp[2])
    return {(ox+x, oy+y) for x, y in inner}

def cyl_light(t):   # light from upper-left on a vertical cylinder
    return max(-2, min(2, round(2 - abs(t-0.28)*6)))

def make_pillar(ws=8, h=48, broken=False, seed=3, ramp=STONE):
    rnd = random.Random(seed)
    W = ws+6; cv = Cv(W+2, h+2)
    def row(x0, x1, y, b):
        for x in range(x0, x1+1):
            t = (x-x0+0.5)/(x1-x0+1)
            cv.px(x+1, y+1, ramp[max(1, min(8, b+cyl_light(t)))])
    # capital
    row(1, W-2, 0, 6); row(1, W-2, 1, 5); row(1, W-2, 2, 4); row(2, W-3, 3, 2); row(2, W-3, 4, 5); row(3, W-4, 5, 2)
    # shaft with flutes and drum joints
    for y in range(6, h-6):
        for x in range(3, 3+ws):
            t = (x-3+0.5)/ws; b = 4 + cyl_light(t)
            if (x-3) in (ws//3, 2*ws//3): b -= 1
            if (y-6) % 12 == 11: b -= 2
            elif (y-6) % 12 == 0 and y > 6: b += 1
            cv.px(x+1, y+1, ramp[max(1, min(8, b))])
    # base
    row(2, W-3, h-6, 5); row(2, W-3, h-5, 3); row(1, W-2, h-4, 5); row(1, W-2, h-3, 3); row(0, W-1, h-2, 4); row(0, W-1, h-1, 2)
    if broken:
        cut = rnd.randint(h//3, h//2)
        for x in range(W+2):
            yc = cut + rnd.choice([0, 1, 2, 1, 3])
            for y in range(0, yc): cv.a[y][x] = None
            if cv.get(x, yc) is not None: cv.px(x, yc, ramp[6])
            if cv.get(x, yc+1) is not None and x % 2: cv.px(x, yc+1, ramp[5])
    cv.outline(1)
    return cv

def lathe(halfw, ramp, lo=1, outline=1, bias=0.3):
    W = int(max(halfw)*2) + 4; cv = Cv(W, len(halfw)+2); cx = W/2
    for y, hw in enumerate(halfw):
        if hw <= 0: continue
        x0, x1 = int(round(cx-hw)), int(round(cx+hw))-1
        for x in range(x0, x1+1):
            t = (x-x0+0.5)/(x1-x0+1)
            v = 1 - abs(t-bias)*1.9
            idx = lo + round(max(0, v)*(len(ramp)-1-lo))
            if t > 0.86: idx = max(0, lo-1)
            cv.px(x, y+1, ramp[max(0, min(len(ramp)-1, idx))])
    if outline: cv.outline(outline)
    return cv

def candle(cv, x, yb, h, flame=True):
    for y in range(yb-h+1, yb+1):
        cv.px(x, y, 25); cv.px(x+1, y, 61)
    cv.px(x+1, yb-h+1, 25)
    if flame: put_flame(cv, x, yb-h)
def put_flame(cv, x, ytop):
    cv.px(x, ytop, 52); cv.px(x, ytop-1, 19); cv.px(x, ytop-2, 20); cv.px(x+1, ytop, 18)

def sphere(r, ramp, spec=None, refl=None, outline=1, bands=None):
    n = 2*r+1; cv = Cv(n+2, n+2)
    L = (-0.55, -0.65, 0.52); ln = math.sqrt(sum(v*v for v in L)); L = [v/ln for v in L]
    for y in range(n):
        for x in range(n):
            nx, ny = (x-r)/(r+0.5), (y-r)/(r+0.5); d2 = nx*nx+ny*ny
            if d2 > 1: continue
            nz = math.sqrt(1-d2); dif = nx*L[0]+ny*L[1]+nz*L[2]
            v = max(0, dif)
            k = min(len(ramp)-1, int(v*len(ramp)*0.999)) if bands is None else bands(v)
            c = ramp[k]
            if refl and nx+ny > 0.95 and d2 > 0.55: c = refl
            if spec and dif > 0.93: c = spec
            cv.px(x+1, y+1, c)
    if outline: cv.outline(outline)
    return cv

def blob(w, h, seed, jitter=0.25):
    rnd = random.Random(seed); m = set()
    cx, cy = w/2, h/2
    k = [rnd.uniform(-jitter, jitter) for _ in range(8)]
    for y in range(h):
        for x in range(w):
            a = math.atan2(y+0.5-cy, x+0.5-cx); r = 1 + k[int(((a+math.pi)/(2*math.pi))*8) % 8]
            if math.hypot((x+0.5-cx)/(w/2), (y+0.5-cy)/(h/2)) < r*0.95: m.add((x, y))
    return m

def prism(cv, xb, yb, w, h, lean, faces, ridge):
    light, dark, base = faces
    tip = (xb + w/2 + lean, yb - h)
    pts = [(xb, yb), (xb+w, yb), (xb+w+lean, yb-h+3), tip, (xb+lean, yb-h+3)]
    m = cv.mask(lambda d: d.polygon(pts, fill=1))
    for y in range(cv.h):
        for x in range(cv.w):
            if m.getpixel((x, y)):
                # split along the line from base-centre to tip
                bxm = xb + w/2; t = (yb - y)/max(1, h)
                midx = bxm + (tip[0]-bxm)*t
                c = light if x < midx else dark
                if yb - y <= 1: c = base
                cv.px(x, y, c)
    tx, ty = int(round(tip[0])), int(round(tip[1]))
    for k in range(min(5, h//3)):   # ridge highlight runs down from the tip
        cv.px(tx - (1 if k > 2 else 0), ty+1+k, ridge)

def pointed_window(cv, ox, oy, S=10, H=28, ring=2, seed=2):
    inner = arch_frame(cv, ox, oy, S, H, ring, seed=seed)
    panes = [(28, 29), (13, 14), (19, 20), (8, 9)]
    xs = sorted({x for x, _ in inner}); ys = sorted({y for _, y in inner})
    x0, y0 = xs[0], ys[0]; midx = x0 + S//2
    for (x, y) in inner:
        if x == midx or (y-y0) % 7 == 6: cv.px(x, y, 1); continue
        r, cc = (y-y0)//7, (0 if x < midx else 1)
        base, hi = panes[(r + cc*2) % 4]
        top = (x, y-1) not in inner or (y-1-y0) % 7 == 6
        left = (x-1, y) not in inner or x-1 == midx
        cv.px(x, y, hi if (top and left) or (top and x % 3 == 0) else base)
    sy = oy + H + ring
    cv.hline(ox-1, ox+S+2*ring, sy, 37); cv.hline(ox-1, ox+S+2*ring, sy+1, 30)
    return inner
