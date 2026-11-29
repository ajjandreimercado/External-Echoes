# Skeleton Sentinel: new Attack (wind-up, strike + slash smear, recover) and Hurt frames, built from the idle frame.
# Feet rows (26-29) never move, so the pivot and collider stay put. Output: one grid file per frame for `draw` kind 'grid'.
# Usage: python skeleton_frames.py <out_dir>
import json, math, os, sys

IDLE = ["................................", "................................", "................................", "................................",
        "................................", "................................", "............BBBBBB..............", "...........BZZZZZZB.............",
        "..........BZZZZZZZZB............", "..........BZZZZZCCZB............", "..........BgZZZZCdZB............", "..........BgZZZZZZZB............",
        "...........BgZZBZBZB............", "............BBZBZBB.............", "...........bbBBBBB..............", "..........bccBgZgB..............",
        ".........BbccBZfZBB.............", ".........BbccBgZgBZB............", ".........BbccBZfZBBZB...........", ".........BbccBgZgB.BZB..........",
        ".........BbcbBBBBB..BSB.........", ".........BbcbBQQQB..BPB.........", ".........BbbBBgBgB..BPB.........", "..........BbBgBBgB..BPB.........",
        "..........BbBgB.BgB.BPB.........", "...........BBgB.BgB..B..........", "............BgB..BgB............", "............BgB..BgB............",
        "...........BZZB.BZZZB...........", "...........BBBBB.BBBBB..........", "................................", "................................"]
LEGEND = {"B": "#120c1c", "Z": "#e8e4d8", "C": "#1f1630", "g": "#8d90a0", "d": "#e45a4a", "b": "#7a1a2a", "c": "#b82e36", "f": "#5d6170",
          "S": "#d88a2c", "Q": "#5a2e1a", "P": "#b4cde0", "O": "#7798b8", "v": "#c48ef0", "V": "#9a5fd6", "r": "#e45a4a", "W": "#ecd2ff"}

def grid(): return [list(r) for r in IDLE]
def strip_arm(g):
    """Remove the sword arm (right of the torso) so it can be redrawn in a new pose."""
    for y in range(16, 26):
        for x in range(18 if y < 20 else 19, 32):
            if not (y == 24 and x == 18): g[y][x] = '.'
    return g
def shift_rows(g, y0, y1, dx):
    for y in range(y0, y1 + 1):
        row = g[y]
        g[y] = (['.'] * dx + row[:32 - dx]) if dx > 0 else (row[-dx:] + ['.'] * (-dx))
def put(g, x, y, c, only_empty=False):
    if 0 <= x < 32 and 0 <= y < 32 and (not only_empty or g[y][x] == '.'): g[y][x] = c
def outline(g, pts):
    """Outline a set of filled pixels with B where the neighbour is empty."""
    for (x, y) in pts:
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)): put(g, x + dx, y + dy, 'B', only_empty=True)
def limb(g, pts, c):
    for (x, y) in pts: put(g, x, y, c)
    outline(g, pts)

def windup():
    g = strip_arm(grid())
    shift_rows(g, 6, 21, -1)                                            # lean back
    arm = [(17, 15), (18, 14), (19, 13)]; limb(g, arm, 'Z')
    blade = [(20, y) for y in range(3, 11)]
    for p in blade: put(g, *p, 'P')
    for y in range(3, 11): put(g, 21, y, 'O')                           # blade shade side
    put(g, 20, 2, 'B'); put(g, 21, 2, 'B')
    for x in (19, 20, 21, 22): put(g, x, 11, 'S')                       # crossguard
    put(g, 20, 12, 'Z')                                                 # fist on the grip
    outline(g, blade + [(21, y) for y in range(3, 11)] + [(x, 11) for x in (19, 20, 21, 22)] + [(20, 12)])
    return g

def strike():
    g = strip_arm(grid())
    shift_rows(g, 6, 21, 1)                                             # lunge into the blow
    # slash smear first (behind everything): quarter arc above-right of the shoulder, violet outside, red inside
    cx, cy = 20, 18
    for a in range(-95, 1, 3):
        r = math.radians(a)
        for rad, col in ((11, 'V'), (10, 'v'), (9, 'r')):
            put(g, round(cx + rad * math.cos(r)), round(cy + rad * math.sin(r)), col, only_empty=True)
    arm = [(19, 17), (20, 17), (21, 17)]; limb(g, arm, 'Z')
    put(g, 22, 17, 'Z')
    for y in (16, 17, 18): put(g, 23, y, 'S')
    blade = [(x, 17) for x in range(24, 31)]
    for p in blade: put(g, *p, 'P')
    for x in range(24, 31): put(g, x, 18, 'O')
    put(g, 31, 17, 'B')
    outline(g, blade + [(x, 18) for x in range(24, 31)] + [(23, y) for y in (16, 17, 18)] + [(22, 17)])
    for x in range(24, 30, 2): put(g, x, 17, 'W')                       # bright edge glint
    return g

def recover():
    g = strip_arm(grid())
    arm = [(18, 17), (19, 18), (20, 19)]; limb(g, arm, 'Z')
    put(g, 21, 20, 'Z')
    put(g, 22, 20, 'S'); put(g, 21, 21, 'S')
    blade = [(22 + i, 21 + i) for i in range(5)]
    for p in blade: put(g, *p, 'P')
    for (x, y) in blade: put(g, x, y + 1, 'O', only_empty=True)
    outline(g, blade + [(x, y + 1) for x, y in blade] + [(22, 20), (21, 21), (21, 20)])
    for (x, y) in ((26, 12), (28, 15), (29, 18)): put(g, x, y, 'v', only_empty=True); put(g, x + 1, y, 'V', only_empty=True)   # smear dissipating (2px streaks)
    return g

def hurt(knock):
    g = grid()
    shift_rows(g, 6, 13, -knock)                                        # skull knocked back
    shift_rows(g, 14, 21, -(knock // 2))
    for y in range(6, 14):                                              # eye flares
        for x in range(32):
            if g[y][x] == 'd': g[y][x] = 'W' if knock > 1 else 'r'
    if knock > 1:
        for (x, y) in ((21, 7), (22, 4)): put(g, x, y, 'Z', only_empty=True); put(g, x + 1, y, 'g', only_empty=True)   # bone chips flying (2px)
    return g

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    frames = {'attack1': windup(), 'attack2': strike(), 'attack3': recover(), 'hurt1': hurt(2), 'hurt2': hurt(1)}
    for name, g in frames.items():
        open(os.path.join(out, f'skeleton_{name}.txt'), 'w').write('\n'.join(''.join(r) for r in g))
        assert all(len(r) == 32 for r in g) and len(g) == 32
    json.dump(LEGEND, open(os.path.join(out, 'skeleton_legend.json'), 'w'))
    for name, g in frames.items(): print(name); print('\n'.join(''.join(r) for r in g[:30])); print()
