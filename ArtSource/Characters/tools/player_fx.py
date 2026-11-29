# Player Attack & Dodge Effect Sprites (M10.9):
#   - PlayerSlashArc (32x32, 4 frames, tag Slash)
#   - PlayerHitSpark (16x16, 4 frames, tag HitSpark)
#   - PlayerDodgeTrail (32x32, 4 frames, tag DodgeTrail)
# Strictly player-faction colours on palette v2: spectral cyan (55, 56, 57) + gold (18, 19, 20, 51).
# Usage: python player_fx.py <out_dir>
import math, os, sys
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..', '..', 'Dungeon', 'tools'))
from PIL import Image
from eepal import Cv, RGB


def draw_arc(c, cx, cy, r_in, r_out, a0, a1, col):
    for y in range(c.h):
        for x in range(c.w):
            dx, dy = x - cx, y - cy
            r = math.hypot(dx, dy)
            if r_in <= r <= r_out:
                ang = math.degrees(math.atan2(dy, dx))
                if a0 <= ang <= a1:
                    c.px(x, y, col)


def slash_frames():
    W = H = 32
    # Frame 1: sharp leading crescent initiation (upper-right)
    f1 = Cv(W, H)
    draw_arc(f1, 13, 16, 9.5, 13.0, -78, -22, 55)
    draw_arc(f1, 13, 16, 10.5, 13.0, -74, -26, 56)
    draw_arc(f1, 13, 16, 11.8, 13.0, -68, -32, 57)
    # Gold leading spark at tip
    for (x, y, col) in ((24, 9, 19), (25, 10, 20), (25, 11, 19)):
        f1.px(x, y, col)

    # Frame 2: full sweeping crescent cleave (peak impact)
    f2 = Cv(W, H)
    draw_arc(f2, 11, 16, 8.5, 15.5, -78, 52, 55)
    draw_arc(f2, 11, 16, 10.5, 15.5, -72, 48, 56)
    draw_arc(f2, 11, 16, 13.0, 15.5, -62, 42, 57)
    # Gold cutting-edge glints along outer crest
    for (x, y, col) in (
        (24, 8, 19), (25, 9, 20),
        (26, 15, 20), (26, 16, 19),
        (24, 23, 19), (23, 24, 20),
    ):
        f2.px(x, y, col)

    # Frame 3: thinner trailing follow-through breaking at top
    f3 = Cv(W, H)
    draw_arc(f3, 11, 16, 11.5, 14.8, -32, 58, 55)
    draw_arc(f3, 11, 16, 12.8, 14.8, -18, 54, 56)
    draw_arc(f3, 11, 16, 13.8, 14.8, 2, 48, 57)
    # Trailing cyan & gold spark pairs
    for (x, y, col) in (
        (21, 5, 56), (22, 5, 55),
        (25, 11, 19), (26, 11, 20),
        (21, 27, 19), (22, 27, 51),
    ):
        f3.px(x, y, col)

    # Frame 4: dissipating wake motes (2px clusters, no single-pixel strays)
    f4 = Cv(W, H)
    for (x, y, col) in (
        (24, 12, 56), (25, 12, 55),
        (25, 20, 57), (26, 20, 56),
        (21, 26, 19), (22, 26, 51),
    ):
        f4.px(x, y, col)

    return [f1, f2, f3, f4]


def hit_spark_frames():
    W = H = 16
    # Frame 1: crisp 4-point impact star
    f1 = Cv(W, H)
    for y in range(4, 12):
        f1.px(7, y, 56); f1.px(8, y, 56)
    for x in range(4, 12):
        f1.px(x, 7, 56); f1.px(x, 8, 56)
    for (x, y) in ((6, 6), (9, 6), (6, 9), (9, 9)):
        f1.px(x, y, 19)
    for (x, y) in ((7, 6), (8, 6), (6, 7), (9, 7), (6, 8), (9, 8), (7, 9), (8, 9)):
        f1.px(x, y, 57)
    for (x, y) in ((7, 7), (8, 7), (7, 8), (8, 8)):
        f1.px(x, y, 20)

    # Frame 2: expanding rays + gold diagonals
    f2 = Cv(W, H)
    for y in range(2, 14):
        f2.px(7, y, 55 if y in (2, 13) else 56)
        f2.px(8, y, 55 if y in (2, 13) else 56)
    for x in range(2, 14):
        f2.px(x, 7, 55 if x in (2, 13) else 56)
        f2.px(x, 8, 55 if x in (2, 13) else 56)
    for d in (2, 3, 4):
        col = 20 if d == 2 else (19 if d == 3 else 51)
        f2.px(7 - d, 7 - d, col); f2.px(8 + d, 7 - d, col)
        f2.px(7 - d, 8 + d, col); f2.px(8 + d, 8 + d, col)
    for (x, y) in ((7, 7), (8, 7), (7, 8), (8, 8)):
        f2.px(x, y, 57)

    # Frame 3: hollow ring burst (4 outward chevrons)
    f3 = Cv(W, H)
    for (x, y, col) in (
        # Top
        (7, 2, 57), (8, 2, 57), (6, 3, 56), (9, 3, 56),
        # Bottom
        (7, 13, 57), (8, 13, 57), (6, 12, 56), (9, 12, 56),
        # Left
        (2, 7, 57), (2, 8, 57), (3, 6, 56), (3, 9, 56),
        # Right
        (13, 7, 57), (13, 8, 57), (12, 6, 56), (12, 9, 56),
        # Gold diagonal sparks (2px pairs)
        (4, 4, 19), (5, 4, 20), (11, 4, 20), (12, 4, 19),
        (4, 11, 19), (5, 11, 20), (11, 11, 20), (12, 11, 19),
    ):
        f3.px(x, y, col)

    # Frame 4: fading spark pairs
    f4 = Cv(W, H)
    for (x, y, col) in (
        (7, 1, 56), (8, 1, 55),
        (7, 14, 56), (8, 14, 55),
        (1, 7, 56), (1, 8, 55),
        (14, 7, 56), (14, 8, 55),
        (3, 3, 19), (4, 3, 51),
        (12, 12, 19), (11, 12, 51),
    ):
        f4.px(x, y, col)

    return [f1, f2, f3, f4]


def dodge_trail_frames():
    W = H = 32

    def hline(c, x0, x1, y, col):
        for x in range(max(0, x0), min(W, x1 + 1)):
            c.px(x, y, col)

    # Frame 1: spectral-cyan afterimage ghost + gold scarf ribbon + speed streaks
    f1 = Cv(W, H)
    # Spectral afterimage silhouette (right-leaning dash posture)
    for y in range(8, 14):
        hline(f1, 15, 21, y, 56 if y < 11 else 55)
    for y in range(14, 23):
        hline(f1, 14, 22, y, 56 if y < 18 else 55)
    for y in range(23, 28):
        hline(f1, 14, 17, y, 55)
        hline(f1, 19, 22, y, 55)
    # Bright spectral-white leading edge on right
    for y in range(9, 22):
        f1.px(21 if y < 14 else 22, y, 57)
    # Golden scarf-ribbon streak streaming left
    hline(f1, 6, 15, 14, 19)
    hline(f1, 8, 16, 15, 20)
    hline(f1, 5, 12, 15, 51)
    # Cyan speed lines trailing left
    hline(f1, 4, 13, 10, 56)
    hline(f1, 7, 13, 19, 56)
    hline(f1, 5, 13, 25, 55)

    # Frame 2: stretched horizontal ribbons + fading ghost core
    f2 = Cv(W, H)
    hline(f2, 10, 23, 10, 56); hline(f2, 18, 24, 10, 57)
    hline(f2, 8, 22, 13, 55); hline(f2, 14, 23, 13, 56)
    hline(f2, 4, 18, 15, 19); hline(f2, 12, 20, 15, 20)
    hline(f2, 7, 23, 18, 55); hline(f2, 15, 24, 18, 56)
    hline(f2, 10, 21, 21, 55); hline(f2, 16, 22, 21, 56)
    hline(f2, 6, 18, 25, 55)

    # Frame 3: broken horizontal wake streaks
    f3 = Cv(W, H)
    hline(f3, 12, 19, 10, 56)
    hline(f3, 6, 13, 15, 19); hline(f3, 14, 16, 15, 51)
    hline(f3, 10, 18, 18, 55); hline(f3, 16, 19, 18, 56)
    hline(f3, 8, 14, 24, 55)

    # Frame 4: dissipating wake motes (2px pairs)
    f4 = Cv(W, H)
    for (x, y, col) in (
        (13, 10, 56), (14, 10, 55),
        (8, 15, 19), (9, 15, 51),
        (12, 18, 56), (13, 18, 55),
        (10, 24, 55), (11, 24, 55),
    ):
        f4.px(x, y, col)

    return [f1, f2, f3, f4]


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
    sets = [
        ('player_slash_arc', slash_frames(), 32),
        ('player_hit_spark', hit_spark_frames(), 16),
        ('player_dodge_trail', dodge_trail_frames(), 32),
    ]
    for name, fs, _ in sets:
        for i, f in enumerate(fs, 1):
            to_rgba(f).save(os.path.join(out, f'{name}_f{i:02d}.png'))

    # Combined 3-row 4x review sheet on dark neutral background
    scale = 4
    bg = (36, 32, 46, 255)
    cell = 32 * scale
    sheet = Image.new('RGBA', (cell * 4, cell * 3), bg)
    for row, (_, fs, sz) in enumerate(sets):
        for col, f in enumerate(fs):
            im = to_rgba(f).resize((sz * scale, sz * scale), Image.NEAREST)
            ox = col * cell + (cell - sz * scale) // 2
            oy = row * cell + (cell - sz * scale) // 2
            sheet.alpha_composite(im, (ox, oy))
    sheet.save(os.path.join(out, 'player_fx_sheet_4x.png'))
    print(f'Wrote 3 player FX sets (12 frames) + 4x sheet to {out}')


if __name__ == '__main__':
    main()
