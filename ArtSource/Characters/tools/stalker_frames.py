# Shadow Stalker: crouch wind-up, pounce strike with a three-claw rake, recover; Hurt: recoil shedding shadow wisps.
# Usage: python stalker_frames.py <out_dir>
import sys
from enemy_frames import *

IDLE = ["................................"] * 12 + [
    "...............BBBBB............", "..............BEEDDDB...........", ".............BEDDDDDDB..........", "............BEDDDDDddB..........",
    "..........BBEDDDDDDDDB..........", ".........BEDDDDDDDDDDBB.........", "........BEDDDDDDDDDDDDDB........", ".......BEDDDDCDDDDDDDDDDB.......",
    "......BEDDDCCDDDDDBBDDDDB.......", "......BDDCCCDDDDDB..BDDDJB......", ".......BDCCDDDDDB....BDJB.......", "........BBCDDDDB......BJB.......",
    "......B..BDDDDDB.......B........", "......DB.BDDBDDB................", ".......BBDDB.BDDB...............", ".........BDB..BDDB..............",
    "........BDDB...BDB..............", "........BBBB...BBBB.............", "................................", "................................"]
LEGEND = {"B": "#120c1c", "E": "#43325e", "D": "#2e2246", "d": "#e45a4a", "C": "#1f1630", "J": "#c48ef0", "V": "#9a5fd6", "W": "#ecd2ff", "r": "#b82e36", "F": "#5c4a7d"}
BODY = (12, 23)                                                         # rows that lean and lunge; legs (24-29) stay planted

def windup():
    g = to_grid(IDLE); move_rows(g, *BODY, -1, 2)                       # coil back and low
    recolor(g, {'d': 'W'}, 12, 26)                                      # eye flares white-hot
    for x in range(10, 20): put(g, x, 13, 'F', only_empty=False) if g[13][x] == 'E' else None
    return g

def strike():
    g = to_grid(IDLE); move_rows(g, *BODY, 3, 0)                        # pounce forward (stays joined to the legs)
    put(g, 23, 24, '.')                                                 # claw-tip outline left behind by the move
    for i, (x0, y0) in enumerate(((25, 14), (26, 17), (25, 20))):       # three-claw rake, violet edge, red core
        line(g, x0, y0, x0 + 5, y0 + 5, 'V')
        line(g, x0 + 1, y0, x0 + 6, y0 + 5, 'J')
        if i == 1: line(g, x0 + 2, y0, x0 + 6, y0 + 4, 'r')
    return g

def recover():
    g = to_grid(IDLE); move_rows(g, *BODY, 1, 0)
    for (x, y) in ((27, 19), (28, 22)): put(g, x, y, 'V', True); put(g, x + 1, y, 'J', True)   # rake fading
    return g

def hurt(k):
    g = to_grid(IDLE); move_rows(g, *BODY, -k, 0)
    put(g, 23, 24, '.')
    recolor(g, {'d': 'W' if k > 1 else 'd', 'E': 'F' if k > 1 else 'E'}, 12, 24)
    if k > 1:
        for (x, y) in ((5, 15), (4, 18), (6, 12)): put(g, x, y, 'V', True); put(g, x + 1, y, 'D', True)   # torn shadow wisps
    return g

if __name__ == '__main__':
    save(sys.argv[1], 'stalker', {'attack1': windup(), 'attack2': strike(), 'attack3': recover(), 'hurt1': hurt(2), 'hurt2': hurt(1)}, LEGEND)
    print('ok')
