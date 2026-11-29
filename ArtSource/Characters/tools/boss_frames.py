# Bosses (48x48): Ruined Warden (longsword) and Abyssal Sovereign (scythe). New Attack (wind-up, strike + smear, recover)
# and a 2-frame Damage animation, built from each idle frame. Feet rows never move. The weapon is found per row from its
# blade/grip/guard colours, moved as one piece, then outlines are re-closed.
# Usage: python boss_frames.py <out_dir>
import sys
from enemy_frames import *

WARDEN = ["................................................"] * 15 + [
    "..................BBBBBBB.......................", ".................BOOONNNNB......................", "................BOONNNNNNMB.....................",
    "................BONNNNNNNMB.....................", "................BONNNCCCCCB.....................", "................BONNNCJKJCB.....................",
    "................BONNNCCCCCB.....................", "................BONNNNNNNMB.....................", ".................BMNNNNNMB.....BSB..............",
    "..............BBBBBMMMMMBBBB...BQB..............", ".............BOONNNBccccBOONB..BQB..............", "............BONNNNMBcccbBNNNMB.BQB..............",
    "............BONNNMBccccbBBNNMBSSSSS.............", "............BNNNMBcccccbB.BNMBOSOB..............", "............BMMMBcccSccbB..BBONOPB..............",
    ".............BBBccccSccbB...BBBPB...............", "...............BccccSccbB....BPPB...............", "...............BccccSccbB....BPgB...............",
    "...............BcccccccbB....BPgB...............", "..............BQQQQSQQQQB....BPgB...............", "..............BMNNNNNNNMB....BPgB...............",
    "..............BbcccccccbB....BPgB...............", "..............BbcccBcccbB....BPgB...............", "..............BbccB.BccbB....BPgB...............",
    "..............BMNNB.BNNMB....BPgB...............", "..............BMNNB.BNNMB....BPgB...............", "..............BMNNB.BNNMB....BPgB...............",
    "..............BMONB.BONMB.....BPB...............", ".............BMNNNB.BNNNMB....BPB...............", ".............BOONNB.BONNNB.....B................",
    ".............BBBBBB.BBBBBB......................", "................................................", "................................................"]
SOVEREIGN = ["................................................"] * 14 + [
    ".......................BB.......................", "...............BBBBB..BPPB......................", "..............BTSTSTB.BPPPB.....................",
    ".............BSTSTSTSBBPPPPB....................", "............BDDDDDDDDDBBPPPPB...................", "...........BDDDZZZZZDDDBBBPPPB..................",
    "...........BDDZZZZZZZDDDB.BPPPB.................", "...........BDDZZCZZCZDDDB..BPPB.................", "...........BDDZZJdZJdZDDB...BPB.................",
    "...........BDDZZZZZZZZDDB...BQB.................", "...........BDDDZBZBZBDDDB...BQB.................", "............BDDDZBZBDDDB....BQB.................",
    "...........BBDDDDDDDDDDBBB..BQB.................", "..........BEDDDDDDDDDDDDDEB.BQB.................", ".........BEDDDDDDGGDDDDDDDEBBQB.................",
    ".........BDDDDDDGIIGDDDDDDDBZQB.................", ".........BDDDDDGIJJIGDDDDDDBZQB.................", ".........BDDDDDGIJJIGDDDDDDDBQB.................",
    ".........BDDDDDDGIIGDDDDDDDDBQB.................", ".........BDDDDDDDGGDDDDDDDDDBQB.................", "..........BDDDDDDDDDDDDDDDDDBQB.................",
    "..........BDDDDDDDDDDDDDDDDDBQB.................", "..........BDDDDDDDDDDDDDDDDDBQB.................", "..........BEDDDDDDDDDDDDDDDEBQB.................",
    "...........BDDDDDDDDDDDDDDDB.BQB................", "...........BEDDDDDDDDDDDDDEB.BQB................", "............BDDDDDDDDDDDDDB..BQB................",
    "............BEDDDDDDDDDDDEB..BQB................", ".............BDDDDDDDDDDDB...BQB................", ".............BEDDDBDDDBDEB...BQB................",
    "..............BDDB.BDB.BDB...BQB................", "...............BB...B...BB...BBB................", "................................................",
    "................................................"]
COMMON = {"B": "#120c1c", "J": "#c48ef0", "K": "#ecd2ff", "S": "#d88a2c", "Q": "#5a2e1a", "P": "#b4cde0", "C": "#1f1630",
          "V": "#9a5fd6", "W": "#ecd2ff", "r": "#e45a4a", "R": "#b82e36", "T": "#f2c14e"}
LEG_W = dict(COMMON, O="#7798b8", N="#4b6a8f", M="#2f4466", c="#b82e36", b="#7a1a2a", g="#8d90a0")
LEG_S = dict(COMMON, D="#2e2246", Z="#e8e4d8", d="#e45a4a", E="#43325e", G="#4a2a7a", I="#9a5fd6")

def weapon_cells(g, rows, weapon='PSQg', extra='', min_x=0):
    """Cells of the weapon: from one left of the first weapon-coloured pixel in each row (its outline / gripping hand)."""
    cells = []
    for y in rows:
        idx = next((x for x, c in enumerate(g[y]) if c in weapon and x >= min_x), None)
        if idx is None: continue
        start = idx - 1
        while start - 1 >= 0 and g[y][start - 1] in extra: start -= 1    # include the gripping hand
        cells += [(x, y) for x in range(start, len(g[y])) if g[y][x] != '.']
    return cells
def move_cells(g, cells, dx, dy):
    vals = [(x, y, g[y][x]) for (x, y) in cells]
    for (x, y, _) in vals: g[y][x] = '.'
    for (x, y, c) in vals: put(g, x + dx, y + dy, c)
def reoutline(g, solid):
    h, w = len(g), len(g[0]); add = []
    for y in range(h):
        for x in range(w):
            if g[y][x] in solid:
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    if 0 <= x + dx < w and 0 <= y + dy < h and g[y + dy][x + dx] == '.': add.append((x + dx, y + dy))
    for (x, y) in add: g[y][x] = 'B'

def drop_orphans(g):
    """Remove pixels with no 4-neighbour (outline left behind where a weapon used to be)."""
    h, w = len(g), len(g[0])
    lone = [(x, y) for y in range(h) for x in range(w) if g[y][x] != '.' and
            all(not (0 <= x + dx < w and 0 <= y + dy < h) or g[y + dy][x + dx] == '.' for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    for (x, y) in lone: g[y][x] = '.'

# ---------------------------------------------------------------- Ruined Warden
W_BODY = 'ONMcbSQCJKPg'
def warden(kind, k=0):
    g = to_grid(WARDEN)
    sword = weapon_cells(g, range(23, 46), min_x=29)                # only the sword side (the belt buckle is also gold)
    sword += [(x, 44) for x in range(30, 48) if g[44][x] != '.']        # pommel-end outline row (no blade colour to find)
    if kind == 'windup':
        move_cells(g, sword, -1, -12); move_rows(g, 15, 33, -1, 0)    # blade raised overhead, torso leans back
    elif kind == 'strike':
        move_cells(g, sword, 3, 0); move_rows(g, 15, 33, 1, 0)
        cx, cy = 30, 30                                                # downward cleave smear: arc from overhead to the ground
        for r, c in ((15, 'V'), (14, 'J'), (13, 'r')): arc(g, cx, cy, r, -100, 10, c, step=2)
        for (x, y) in ((36, 45), (39, 44), (33, 46), (41, 46)): put(g, x, y, 'r', True); put(g, x + 1, y, 'S', True)   # impact sparks
    elif kind == 'recover':
        move_cells(g, sword, 2, 1)
        for (x, y) in ((40, 42), (42, 45)): put(g, x, y, 'V', True); put(g, x + 1, y, 'J', True)
    elif kind == 'damage':
        move_rows(g, 15, 33, -k, 0); move_cells(g, weapon_cells(g, range(23, 46), min_x=27), -k, 0)
        if k > 1:
            recolor(g, {'J': 'r', 'K': 'W'}, 15, 22)                  # visor flares
            for (x, y) in ((12, 26), (11, 29)): put(g, x, y, 'O', True); put(g, x - 1, y, 'N', True)   # armour chips
    reoutline(g, W_BODY); drop_orphans(g)
    return g

# ---------------------------------------------------------------- Abyssal Sovereign
S_BODY = 'DZEGIJTSPQd'
def sovereign(kind, k=0):
    g = to_grid(SOVEREIGN)
    scythe = weapon_cells(g, range(14, 46), weapon='PQ', extra='Z')
    scythe += [(x, 14) for x in range(22, 48) if g[14][x] != '.'] + [(x, 45) for x in range(28, 48) if g[45][x] != '.']   # blade tip / staff foot outline rows
    if kind == 'windup':
        move_cells(g, scythe, 2, -3)
        recolor(g, {'J': 'K', 'I': 'J'}, 28, 33)                       # chest orb flares
    elif kind == 'strike':
        move_cells(g, scythe, 5, 4); move_rows(g, 14, 44, 1, 0)        # scythe swept down and forward
        cx, cy = 26, 30
        for r, c in ((17, 'V'), (16, 'J'), (15, 'r')): arc(g, cx, cy, r, -90, 60, c, step=2)
    elif kind == 'recover':
        move_cells(g, scythe, -2, 2)
        for (x, y) in ((40, 36), (39, 42)): put(g, x, y, 'V', True); put(g, x + 1, y, 'J', True)
    elif kind == 'damage':
        move_rows(g, 14, 45, -k, 0)
        if k > 1:
            recolor(g, {'J': 'W', 'd': 'W', 'I': 'K'}, 14, 34)          # eyes and orb blaze
            for (x, y) in ((8, 30), (7, 34), (9, 38)): put(g, x, y, 'V', True); put(g, x + 1, y, 'J', True)   # void tearing loose
    reoutline(g, S_BODY); drop_orphans(g)
    return g

if __name__ == '__main__':
    out = sys.argv[1]
    save(out, 'warden', {'attack1': warden('windup'), 'attack2': warden('strike'), 'attack3': warden('recover'),
                         'damage1': warden('damage', 2), 'damage2': warden('damage', 1)}, LEG_W)
    save(out, 'sovereign', {'attack1': sovereign('windup'), 'attack2': sovereign('strike'), 'attack3': sovereign('recover'),
                            'damage1': sovereign('damage', 2), 'damage2': sovereign('damage', 1)}, LEG_S)
    print('ok')
