"""Reworked 32x32 HD-2D chibi Hero generator (45 frames, 16 tags, Palette v2).

Outputs 32x32 ASCII grid files (`hero_f01.txt`..`hero_f45.txt`) and `hero_legend.json`
into `ArtSource/Characters/build/hero/` for direct `draw` kind=`grid` import via
Aseprite AI Artist MCP.
"""
import json
import math
import os

OUT_DIR = os.path.join("ArtSource", "Characters", "build", "hero")

LEGEND = {
    ".": None,
    "K": "#120c1c",  # 01 outline ink
    "H": "#191920",  # 33 charcoal deep (hair dark)
    "h": "#26262f",  # 34 charcoal (hair mid)
    "v": "#2e2246",  # 03 deep indigo (hair cool / trousers)
    "V": "#43325e",  # 04 indigo mid (hair sheen / trousers highlight)
    "s": "#f4d3b5",  # 24 skin light
    "S": "#e0a585",  # 23 skin mid
    "d": "#a8675a",  # 22 skin shadow
    "w": "#e8e4d8",  # 25 eye highlight / white
    "R": "#e45a4a",  # 29 scarf/cape bright red
    "r": "#b82e36",  # 28 scarf/cape main crimson
    "c": "#7a1a2a",  # 27 scarf/cape shadow
    "C": "#3e0f1e",  # 26 scarf/cape deep crease
    "N": "#4b6a8f",  # 13 tunic/armor highlight
    "n": "#2f4466",  # 12 tunic mid
    "b": "#1d2a44",  # 11 tunic shadow
    "g": "#f2c14e",  # 19 gold light (buckle/crossguard)
    "G": "#d88a2c",  # 18 gold shadow
    "L": "#9a5223",  # 17 leather highlight
    "l": "#6b432c",  # 60 leather mid
    "o": "#45291e",  # 59 leather shadow
    "P": "#d9d8d6",  # 38 blade/steel bright
    "p": "#b3b5bf",  # 37 blade/steel mid
    "m": "#767a89",  # 36 blade/steel shadow
    "M": "#4a4d5c",  # 35 dark steel
    "Q": "#c4f3fb",  # 57 spectral white (slash/dodge)
    "q": "#52c7e0",  # 56 spectral cyan
    "z": "#23799a",  # 55 spectral deep
}

# --- Base 32x32 Idle Poses (watertight 1px #120c1c outline, feet bottom y=29) ---

IDLE_DOWN_1 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    "...........KK...KK..............",  # 03 spiky warrior crown
    ".........KKVVKKKvhKK............",  # 04
    "........KVvVhvhhvHHHK...........",  # 05 tousled hair volume
    ".......KVvhhhvvhhHHHK...........",  # 06
    "......KVvhhKhvvKhhHHHK..........",  # 07
    "......KvhhKshKKshKHHHK..........",  # 08 layered bangs over forehead
    ".......KhhKssSssSSKhHK..........",  # 09
    ".......KhKswKsssKwSKhK..........",  # 10 expressive JRPG eyes
    ".......KHKsKKssSKKSHK...........",  # 11
    "........KKdssssSSdKK............",  # 12 watertight chin/cheek
    "........KRRKddddKrcK............",  # 13 scarf wraps cleanly under chin
    ".......KRRrKRRRRrrcK............",  # 14 crimson scarf collar
    "......KRRrrKrrRrcrcK............",  # 15 cape shoulder + scarf knot
    "......KrrrcKpmrrccmpK...........",  # 16 steel pauldrons + scarf tail
    ".....KrrccKMNnRrrbnMMK..........",  # 17 armored navy tunic + cape drape
    ".....KrccKbnNnRrcbnnbK..........",  # 18
    ".....KccCKbnNncrcbnnbK..........",  # 19
    ".....KCCKKSKllGgGllKsK..........",  # 20 hands + leather belt + gold buckle
    "......KK.KbooGooobKgoK..........",  # 21 tunic hem + gold sword hilt
    "........KcvvVvvvvvKGpK..........",  # 22 trousers + slim diagonal steel blade
    "........KcvvvKvvvbK.KpK.........",  # 23
    "........KKvvvKvvvK...KpK........",  # 24 legs + blade
    ".........KLLlKllK.....KPk.......",  # 25 boots + bright sword tip (fixed below)
    ".........KLloKloK......KK.......",  # 26
    ".........KlooKooK...............",  # 27
    "........KLLooKloKK..............",  # 28 boots sole
    "........KKKKK.KKKK..............",  # 29 feet bottom (y=29)
    "................................",  # 30
    "................................",  # 31
]
# Fix lowercase 'k' typo on row 25 cleanly:
IDLE_DOWN_1[25] = ".........KLLlKllK.....KPK......."

# Facing RIGHT (Unity flips X for left)
IDLE_SIDE_1 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    "...........KK..KK...............",  # 03 spiky crown
    ".........KKVVKKvhK..............",  # 04
    "........KVvVhvhhHHK.............",  # 05 tousled back spikes
    ".......KVvhhhvvhHHHK............",  # 06
    "......KVvhhvvvhhKHHK............",  # 07
    "......KVvhhhvhhKshHK............",  # 08 bangs sweeping right
    ".......KvhhhvhKsssSK............",  # 09 forehead
    "......KVvhhhvKsswKssK...........",  # 10 side profile eye
    ".......KvhhhKssSKKssK...........",  # 11
    "........KhhKsssSSdSK............",  # 12 nose & cheek
    "........KKRKKddddKK.............",  # 13 watertight neck into scarf
    ".......KRRrKRRRRrcK.............",  # 14 crimson scarf collar
    ".....KKRrrrKrrRrccK.............",  # 15 billowing crimson cape
    "....KRrrrrcKpmNnnbK.............",  # 16 cape sweep + steel pauldron
    "...KRrrrccCKMMNnnnbK............",  # 17 cape flowing diagonally back
    "..KRrrrcCCK.KbnNnnbK............",  # 18
    "..KrrcCCCK..KbnNnnK.............",  # 19
    ".KrrccCK....KllGgGK.............",  # 20 cape tail + belt + gold buckle
    ".KrccCK.....KbooosKgK...........",  # 21 hand holding gold crossguard
    "..KCCK......KvvVvKGGpK..........",  # 22 trousers + sleek forward-angled sword
    "...KK.......KvvvvbK.KpK.........",  # 23
    "............KvvKvK...KpK........",  # 24
    "...........KLLlKllK...KPK.......",  # 25 boots + sword tip
    "...........KLloKloK....KK.......",  # 26
    "...........KlooKooK.............",  # 27
    "..........KLLooKloKK............",  # 28
    "..........KKKKK.KKKK............",  # 29 feet bottom (y=29)
    "................................",  # 30
    "................................",  # 31
]

IDLE_UP_1 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    "...........KK...KK..............",  # 03 spiky crown matching Down/Side
    ".........KKVVKKKvhKK............",  # 04
    "........KVvVhvhhvHHHK...........",  # 05
    ".......KVvhhhvvhhHHHK...........",  # 06
    "......KVvhhhvvhhhhHHHK..........",  # 07 side hair spikes
    ".......KvhhhvvvhhhhHHK..........",  # 08
    "......KVvhhvvvhhhhhHHK..........",  # 09 lower hair spikes
    ".......KhhhvvvhhhhHHK...........",  # 10
    "........KhhhvvhhhhHK............",  # 11 tapered nape spikes
    ".........KhhKhhKhhK.............",  # 12
    ".........KKRRRRRRKK.............",  # 13 scarf collar
    ".......KKRRrRRRRrrccK...........",  # 14
    "......KRRrrRRRRRrrrccK..........",  # 15 full flowing crimson cape across back
    ".....KRRrrrRRRRrrrrccK..........",  # 16
    ".....KRrrrrRRRrrrrrccK..........",  # 17
    ".....KRrrrRrrrrrrrccCK..........",  # 18
    ".....KrrrRrrrrrrrrccCK..........",  # 19
    ".....KrrrcrrrrrrrccCCK..........",  # 20
    ".....KrccKrrrrrrcccCKgK.........",  # 21 gold sword hilt peeking right
    "......KccKrrrrrcccCKGpK.........",  # 22 ragged cape hem + slim blade
    ".......KKKvvKvvKKK..KpK.........",  # 23
    ".........KvvKvvK.....KpK........",  # 24
    ".........KLLlKllK.....KPK.......",  # 25 boots + blade tip
    ".........KLloKloK......KK.......",  # 26
    ".........KlooKooK...............",  # 27
    "........KLLooKloKK..............",  # 28
    "........KKKKK.KKKK..............",  # 29 feet bottom (y=29)
    "................................",  # 30
    "................................",  # 31
]

# Hand-crafted Attack_Side Frame 2 (dynamic forward lunge + connected legs + lush crescent slash)
ATTACK_SIDE_2 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    ".............KK..KK.............",  # 03
    "...........KKVVKKvhK............",  # 04
    "..........KVvVhvhhHHK...........",  # 05
    ".........KVvhhhvvhHHHK..........",  # 06
    "........KVvhhvvvhhKHHK..........",  # 07
    "........KVvhhhvhhKshHK...zzz....",  # 08 sweeping spectral cyan arc top
    ".........KvhhhvhKsssSK..zqqQQ...",  # 09
    "........KVvhhhvKsswKssK..qqQQQ..",  # 10
    ".........KvhhhKssSKKssK...qQQQQ.",  # 11
    "..........KhhKsssSSdSK.....qQQQ.",  # 12
    ".........KKRKKddddKK........qQQQ",  # 13
    ".......KKRRrKRRRRrcK........zQQQ",  # 14 cape whips back horizontal
    ".....KKRrrrRKrrRrccK........zqQQ",  # 15
    "...KKRrrrrrcKpmNnnbK........zqQQ",  # 16
    "..KRrrrrcCCKMMNnnnbK........zqQQ",  # 17
    "..KrrcCCKK..KbnNnnbKKKgKKKKKKKQQ",  # 18 extended sword + crisp 1px gold guard
    "...KCCKK....KbnNnnsKgPPPPPPPPPKQ",  # 19 bright blade piercing through arc
    "....KK......KllGgGKKKgKKKKKKKKqQ",  # 20
    "............KboooobK........zqQ.",  # 21
    "...........KvvVvvvvK.......zqqQ.",  # 22 connected wide lunge stance!
    "..........KvvvKKvvvbK.....zqqQ..",  # 23
    ".........KvvvK..KvvvK...zzqqQ...",  # 24
    "........KLLlK....KllK..zzqq.....",  # 25
    "........KLloK....KloK........... ",  # 26 (trimmed below)
    "........KlooK....KooK...........",  # 27
    ".......KLLooK....KloKK..........",  # 28
    ".......KKKKK......KKKK..........",  # 29 feet bottom y=29
    "................................",  # 30
    "................................",  # 31
]
ATTACK_SIDE_2[26] = "........KLloK....KloK..........."

# Hand-crafted Dodge_Side Frame 2 (crouched forward dash, connected streaming cape, clean motion streaks)
DODGE_SIDE_2 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    "................................",  # 03
    "................................",  # 04
    ".............KK..KK.............",  # 05 crouched 2px lower, leaning forward
    "...........KKVVKKvhK............",  # 06
    "..........KVvVhvhhHHK...........",  # 07
    "...zzqq..KVvhhhvvhHHHK..........",  # 08 clean tapered speed lines
    "........KVvhhvvvhhKHHK..........",  # 09
    "........KVvhhhvhhKshHK..........",  # 10
    "..zzqqQ..KvhhhvhKsssSK..........",  # 11
    "........KVvhhhvKsswKssK.........",  # 12
    ".........KvhhhKssSKKssK.........",  # 13
    "..........KhhKsssSSdSK..........",  # 14
    "....KKKKKKKRKKddddKK............",  # 15 cape streaming straight back, fully connected!
    "..KKRRRRRrrRKRRRRrcK............",  # 16
    ".KRrrrrrrrrcKrrRrccK............",  # 17
    ".KrrrcrrcCCCKpmNnnbK............",  # 18
    "..KccCCKKKK.KMMNnnnbK...........",  # 19
    ".zzqqQ......KbnNnnbK............",  # 20
    "............KllGgGKsKgK.........",  # 21
    "...........KbooVvvKGpPK.........",  # 22 crouched legs + tucked sword
    "..........KvvvKKvvvK.KpK........",  # 23
    "..zzqq...KLLlK..KllK..KK........",  # 24
    ".........KLloK..KloK............",  # 25
    ".........KlooK..KooK............",  # 26
    "........KLLooK..KloKK...........",  # 27
    "........KKKKK....KKKK...........",  # 28
    "................................",  # 29 (mid-dash hover 1px off ground!)
    "................................",  # 30
    "................................",  # 31
]

# Hand-crafted Dead Frame 3 (full-size chibi head resting on ground, crimson cape draped, sword beside)
DEAD_3 = [
    "................................",  # 00
    "................................",  # 01
    "................................",  # 02
    "................................",  # 03
    "................................",  # 04
    "................................",  # 05
    "................................",  # 06
    "................................",  # 07
    "................................",  # 08
    "................................",  # 09
    "................................",  # 10
    "................................",  # 11
    "................................",  # 12
    "................................",  # 13
    "................................",  # 14
    "................................",  # 15
    "................................",  # 16
    "................................",  # 17
    "...................KKKK.........",  # 18
    ".........KKKKK...KKVVvhKK.......",  # 19 full-proportion chibi head right + cape mound left
    ".......KKRRRRRKKKVvhhhHHHK......",  # 20
    "......KRRrRRRRrcKVvhhKhhHK......",  # 21
    "...KKKRRrrRRrrrccKvhKsKshK......",  # 22 boots left, cape middle, face right
    "..KLLKRrrrcrrrcrcKHKsKKssK......",  # 23 closed eyes
    "..KloKvvKrrcccrrccKKsSSsdK......",  # 24
    "..KooKvvKbnNncrrccKKddddK.......",  # 25
    "..KloKvvKllGgKcccCK.KKKK........",  # 26
    "...KK.KKKboooKCCCK..............",  # 27
    "........KKKKKK..KK.KgGKK........",  # 28 sword resting cleanly on ground in front
    "...................KKKpPPPK.....",  # 29 bottom at y=29
    ".......................KKKK.....",  # 30
    "................................",  # 31
]
# Keep dead bottom strictly at y=29 (y=30..31 empty)
DEAD_3[28] = "........KKKKKK..KK.KgGpPPPK....."
DEAD_3[29] = "...................KKKKKKKK....."
DEAD_3[30] = "................................"


def to_grid(rows):
    assert len(rows) == 32, f"Expected 32 rows, got {len(rows)}"
    for i, r in enumerate(rows):
        assert len(r) == 32, f"Row {i} has length {len(r)}, expected 32: {r!r}"
        for ch in r:
            assert ch in LEGEND, f"Unknown glyph {ch!r} at row {i}"
    return [list(r) for r in rows]


def copy_grid(g):
    return [r[:] for r in g]


def put(g, x, y, ch, only_empty=False):
    if 0 <= x < 32 and 0 <= y < 32:
        if not only_empty or g[y][x] == ".":
            g[y][x] = ch


def shift_region(g, y0, y1, dx, dy, x0=0, x1=31):
    buf = [[g[y][x] for x in range(x0, x1 + 1)] for y in range(y0, y1 + 1)]
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            g[y][x] = "."
    for j, row in enumerate(buf):
        ty = y0 + j + dy
        if 0 <= ty < 32:
            for i, ch in enumerate(row):
                tx = x0 + i + dx
                if ch != "." and 0 <= tx < 32:
                    g[ty][tx] = ch


def draw_line(g, x0, y0, x1, y1, ch, only_empty=False):
    steps = max(abs(x1 - x0), abs(y1 - y0), 1)
    for i in range(steps + 1):
        x = round(x0 + (x1 - x0) * i / steps)
        y = round(y0 + (y1 - y0) * i / steps)
        put(g, x, y, ch, only_empty)


def stamp_outline_around(g, coords, outline_ch="K"):
    for x, y in coords:
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            put(g, x + dx, y + dy, outline_ch, only_empty=True)


def clear_idle_sword(g, x0=19, y0=20, y1=27):
    for y in range(y0, y1 + 1):
        for x in range(x0, 32):
            g[y][x] = "."


def draw_sword(g, hx, hy, tx, ty, guard_pts):
    blade = []
    steps = max(abs(tx - hx), abs(ty - hy), 1)
    for i in range(steps + 1):
        x = round(hx + (tx - hx) * i / steps)
        y = round(hy + (ty - hy) * i / steps)
        blade.append((x, y))
    stamp_outline_around(g, blade + guard_pts, "K")
    for i, (x, y) in enumerate(blade):
        put(g, x, y, "P" if i >= steps * 0.45 else "p")
    for i, (x, y) in enumerate(guard_pts):
        put(g, x, y, "g" if i == 0 else "G")


def draw_ribbon_arc(g, cx, cy, r_inner, r_outer, a0_deg, a1_deg):
    """Draw a smooth, solid, tapered luminous cyan/white crescent slash ribbon."""
    steps = 90
    for i in range(steps + 1):
        t = i / steps
        ang = math.radians(a0_deg + (a1_deg - a0_deg) * t)
        # Taper thickness at ends, thickest in middle
        taper = math.sin(math.pi * t)
        thickness = max(1.0, (r_outer - r_inner) * (0.35 + 0.65 * taper))
        r_start = r_outer - thickness
        r_samples = max(4, int(thickness * 3))
        for j in range(r_samples + 1):
            u = j / r_samples
            r = r_start + thickness * u
            x = round(cx + r * math.cos(ang))
            y = round(cy + r * math.sin(ang))
            if u > 0.65 and taper > 0.35:
                ch = "Q"
            elif u > 0.25:
                ch = "q"
            else:
                ch = "z"
            put(g, x, y, ch, only_empty=False)


def make_idle_frame2(base):
    """Subtle 1px breathing settle of head/torso while boots stay planted at y=29."""
    g = copy_grid(base)
    shift_region(g, 2, 23, 0, 1)
    return g


def make_walk_down(base):
    f1 = copy_grid(base)
    shift_region(f1, 2, 23, 0, -1)
    shift_region(f1, 25, 29, 0, -1, 7, 13)
    f2 = copy_grid(base)
    f3 = copy_grid(base)
    shift_region(f3, 2, 23, 0, -1)
    shift_region(f3, 25, 29, 0, -1, 14, 20)
    f4 = copy_grid(base)
    shift_region(f4, 2, 22, 0, 1)
    return [f1, f2, f3, f4]


def make_walk_side(base):
    # Keep hips connected while boots alternate stride cleanly!
    f1 = copy_grid(base)
    shift_region(f1, 2, 23, 0, -1)
    shift_region(f1, 25, 29, -1, -1, 9, 14)   # back boot lifts 1px
    shift_region(f1, 25, 29, 1, 0, 15, 21)    # front boot steps 1px forward
    f2 = copy_grid(base)
    f3 = copy_grid(base)
    shift_region(f3, 2, 23, 0, -1)
    shift_region(f3, 25, 29, 1, -1, 9, 14)
    shift_region(f3, 25, 29, -1, 0, 15, 21)
    f4 = copy_grid(base)
    shift_region(f4, 2, 22, 0, 1)
    return [f1, f2, f3, f4]


def make_walk_up(base):
    f1 = copy_grid(base)
    shift_region(f1, 2, 23, 0, -1)
    shift_region(f1, 25, 29, 0, -1, 7, 13)
    f2 = copy_grid(base)
    f3 = copy_grid(base)
    shift_region(f3, 2, 23, 0, -1)
    shift_region(f3, 25, 29, 0, -1, 14, 20)
    f4 = copy_grid(base)
    shift_region(f4, 2, 22, 0, 1)
    return [f1, f2, f3, f4]


def make_attack_down(base):
    # Frame 1: Wind-up — sword raised high-left
    f1 = copy_grid(base)
    clear_idle_sword(f1)
    shift_region(f1, 2, 23, -1, -1)
    draw_sword(f1, 6, 17, 4, 7, [(5, 17), (6, 18), (7, 17)])
    # Frame 2: Strike — downward lunge + lush solid cyan crescent slash below!
    f2 = copy_grid(base)
    clear_idle_sword(f2)
    shift_region(f2, 2, 23, 1, 1)
    draw_ribbon_arc(f2, 15.5, 19.5, 6.5, 10.5, 15, 165)
    draw_sword(f2, 17, 22, 24, 28, [(16, 22), (18, 21)])
    # Frame 3: Follow-through
    f3 = copy_grid(base)
    clear_idle_sword(f3)
    shift_region(f3, 2, 23, 1, 0)
    draw_sword(f3, 20, 21, 27, 27, [(19, 22), (21, 20)])
    return [f1, f2, f3]


def make_attack_side(base):
    # Frame 1: Wind-up — lean back slightly (connected to hips), sword drawn back-up
    f1 = copy_grid(base)
    clear_idle_sword(f1)
    shift_region(f1, 2, 23, -1, -1)
    draw_sword(f1, 10, 17, 4, 8, [(9, 17), (11, 16)])
    # Frame 2: Hand-crafted lunge + solid crescent slash!
    f2 = to_grid(ATTACK_SIDE_2)
    # Frame 3: Follow-through — low forward finish
    f3 = copy_grid(base)
    clear_idle_sword(f3)
    shift_region(f3, 2, 23, 1, 1)
    draw_sword(f3, 20, 21, 28, 27, [(19, 22), (21, 20)])
    return [f1, f2, f3]


def make_attack_up(base):
    # Frame 1: Wind-up — sword raised high-right
    f1 = copy_grid(base)
    clear_idle_sword(f1)
    shift_region(f1, 2, 23, 1, 0)
    draw_sword(f1, 21, 17, 25, 7, [(20, 17), (22, 17)])
    # Frame 2: Strike — overhead solid cyan crescent slash!
    f2 = copy_grid(base)
    clear_idle_sword(f2)
    shift_region(f2, 2, 23, 0, -1)
    draw_ribbon_arc(f2, 15.5, 11.5, 6.5, 10.0, 200, 340)
    # Frame 3: Follow-through — low-left finish
    f3 = copy_grid(base)
    clear_idle_sword(f3)
    shift_region(f3, 2, 23, -1, 0)
    draw_sword(f3, 9, 20, 3, 26, [(8, 19), (10, 21)])
    return [f1, f2, f3]


def add_vertical_dodge_trails(g, direction):
    if direction == "down":
        for x in (9, 14, 19):
            draw_line(g, x, 1, x, 3, "z", only_empty=True)
            draw_line(g, x, 4, x, 5, "q", only_empty=True)
    elif direction == "up":
        for x in (9, 14, 19):
            draw_line(g, x, 27, x, 29, "z", only_empty=True)
            draw_line(g, x, 25, x, 26, "q", only_empty=True)


def make_dodge(base, direction):
    f1 = copy_grid(base)
    shift_region(f1, 2, 23, 0, 2)
    if direction == "side":
        f2 = to_grid(DODGE_SIDE_2)
    else:
        f2 = copy_grid(base)
        shift_region(f2, 2, 23, 0, 2)
        add_vertical_dodge_trails(f2, direction)
    f3 = copy_grid(base)
    shift_region(f3, 2, 23, 1 if direction == "side" else 0, 1)
    return [f1, f2, f3]


def make_hurt(base, direction):
    f1 = copy_grid(base)
    dx = -1 if direction == "side" else 0
    shift_region(f1, 2, 23, dx, -1)
    if direction == "down":
        for x in (10, 11, 17, 18):
            put(f1, x, 10, "K")
            put(f1, x, 9, "s")
    f2 = copy_grid(base)
    shift_region(f2, 2, 23, dx, 1)
    return [f1, f2]


def make_dead(base_down):
    f1 = copy_grid(base_down)
    clear_idle_sword(f1)
    shift_region(f1, 2, 23, 0, 3)
    for x in (10, 11, 17, 18):
        put(f1, x, 13, "K")
        put(f1, x, 14, "S")
    f2 = copy_grid(base_down)
    clear_idle_sword(f2)
    shift_region(f2, 2, 23, 1, 5)
    f3 = to_grid(DEAD_3)
    return [f1, f2, f3]


def build_all_frames():
    id_d1 = to_grid(IDLE_DOWN_1)
    id_d2 = make_idle_frame2(id_d1)
    id_s1 = to_grid(IDLE_SIDE_1)
    id_s2 = make_idle_frame2(id_s1)
    id_u1 = to_grid(IDLE_UP_1)
    id_u2 = make_idle_frame2(id_u1)

    frames = []
    frames += [id_d1, id_d2]             # 1-2   Idle_Down
    frames += [id_s1, id_s2]             # 3-4   Idle_Side
    frames += [id_u1, id_u2]             # 5-6   Idle_Up
    frames += make_walk_down(id_d1)      # 7-10  Walk_Down
    frames += make_walk_side(id_s1)      # 11-14 Walk_Side
    frames += make_walk_up(id_u1)        # 15-18 Walk_Up
    frames += make_attack_down(id_d1)    # 19-21 Attack_Down
    frames += make_attack_side(id_s1)    # 22-24 Attack_Side
    frames += make_attack_up(id_u1)      # 25-27 Attack_Up
    frames += make_dodge(id_d1, "down")  # 28-30 Dodge_Down
    frames += make_dodge(id_s1, "side")  # 31-33 Dodge_Side
    frames += make_dodge(id_u1, "up")    # 34-36 Dodge_Up
    frames += make_hurt(id_d1, "down")   # 37-38 Hurt_Down
    frames += make_hurt(id_s1, "side")   # 39-40 Hurt_Side
    frames += make_hurt(id_u1, "up")     # 41-42 Hurt_Up
    frames += make_dead(id_d1)           # 43-45 Dead
    assert len(frames) == 45
    return frames


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    frames = build_all_frames()
    for idx, g in enumerate(frames, start=1):
        path = os.path.join(OUT_DIR, f"hero_f{idx:02d}.txt")
        with open(path, "w", encoding="utf-8", newline="\n") as fh:
            fh.write("\n".join("".join(row) for row in g))
    with open(os.path.join(OUT_DIR, "hero_legend.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(LEGEND, fh, indent=2)
    print(f"Wrote {len(frames)} frames + hero_legend.json to {OUT_DIR}")


if __name__ == "__main__":
    main()
