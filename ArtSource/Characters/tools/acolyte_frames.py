# Void Acolyte: staff-raise wind-up (orb gathers a halo), cast burst, recover; Hurt: recoil with eyes flaring red.
# The staff (and the hand on it) moves as one piece; the robe and its hem stay planted.
# Usage: python acolyte_frames.py <out_dir>
import sys
from enemy_frames import *

IDLE = ["................................"] * 8 + [
    "............BBBB....BB..........", "...........BIHHGB..BKJB.........", "..........BIHHHHHB.BJJB.........", "..........BIHHCCCB..BB..........",
    "..........BIHCKCKB..BQB.........", "..........BIHCCCCB..BQB.........", "..........BIHHCCB...BQB.........", "..........BIHHGGB...BQB.........",
    ".........BIHHHGGGB..BQB.........", ".........BIHHGGGGBBIIQB.........", ".........BIHHSGGGGB.BQB.........", ".........BIHHSGGGGB.BQB.........",
    "........BIHHHSGGGGGBBQB.........", "........BIHHHSGGGGGBBQB.........", "........BIHHSSGGGGGGBQB.........", "........BIHHSGGGGGGGBQB.........",
    "........BIHHHGGGGGGGBQB.........", "........BIHHHGGGGGGGBQB.........", "........BIIHHGGGGGGGBQB.........", "........BBIIHGGGGGGBBQB.........",
    ".........BBBBBBBBBBB.BQB........", ".....................BBB........", "................................", "................................"]
LEGEND = {"B": "#120c1c", "I": "#9a5fd6", "H": "#6e3fae", "G": "#4a2a7a", "K": "#ecd2ff", "J": "#c48ef0", "C": "#1f1630", "Q": "#5a2e1a",
          "S": "#d88a2c", "V": "#9a5fd6", "W": "#ecd2ff", "r": "#e45a4a", "R": "#b82e36"}

def staff_mask(x, y): return 8 <= y <= 29 and ((y <= 17 and x >= 19) or (18 <= y <= 21 and x >= 20) or (y >= 22 and x >= 21))
def move_staff(g, dx, dy):
    pts = [(x, y, g[y][x]) for y in range(len(g)) for x in range(len(g[0])) if staff_mask(x, y) and g[y][x] != '.']
    for (x, y, _) in pts: g[y][x] = '.'
    for (x, y, c) in pts: put(g, x + dx, y + dy, c)
    reoutline(g)
def reoutline(g, solid='GHIQCSK'):
    """Re-close outlines after a move: any empty cell touching robe/staff colours becomes outline."""
    h, w = len(g), len(g[0]); add = []
    for y in range(h):
        for x in range(w):
            if g[y][x] in solid:
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    if 0 <= x + dx < w and 0 <= y + dy < h and g[y + dy][x + dx] == '.': add.append((x + dx, y + dy))
    for (x, y) in add: g[y][x] = 'B'
def halo(g, cx, cy, rings):
    for r, c in rings: arc(g, cx, cy, r, 0, 359, c, step=4)    # dense enough that ring pixels touch

def windup():
    g = to_grid(IDLE); move_staff(g, 0, -3)
    halo(g, 21, 6, ((3, 'V'),))
    return g

def cast():
    g = to_grid(IDLE); move_staff(g, 2, -2)
    cx, cy = 23, 7
    halo(g, cx, cy, ((4, 'V'), (3, 'J')))
    for (dx, dy) in ((-1, 0), (1, 0), (0, -1), (0, 1), (0, 0)): put(g, cx + dx, cy + dy, 'W')
    for (dx, dy) in ((5, -3), (5, 3), (-3, -5), (3, -5)): put(g, cx + dx, cy + dy, 'r', True); put(g, cx + dx + 1, cy + dy, 'R', True)   # red sparks (enemy faction)
    return g

def recover():
    g = to_grid(IDLE); move_staff(g, 0, -1)
    for (x, y) in ((25, 5), (26, 10)): put(g, x, y, 'J', True); put(g, x + 1, y, 'V', True)
    return g

def hurt(k):
    g = to_grid(IDLE); move_rows(g, 8, 28, -k, 0)
    recolor(g, {'K': 'r'} if k > 1 else {}, 8, 16)                     # eyes flare red under the hit
    if k > 1:
        for (x, y) in ((22, 15), (21, 21)): put(g, x, y, 'V', True); put(g, x + 1, y, 'J', True)
    return g

if __name__ == '__main__':
    save(sys.argv[1], 'acolyte', {'attack1': windup(), 'attack2': cast(), 'attack3': recover(), 'hurt1': hurt(2), 'hurt2': hurt(1)}, LEGEND)
    print('ok')
