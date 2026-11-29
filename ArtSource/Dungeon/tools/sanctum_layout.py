# Region 04 (The Sunken Cathedral): interior layout on the dungeon autotiler (Map), cathedral faces, teal flagstones,
# solid water channels (WallsBack, grid collider) in both aisles crossed by stone causeways to the side chapels.
# Rooms: nave (spawn + encounters on the mosaic crossing at the origin), apse (sunken altar, rose window), west chapel
# (baptismal font), east chapel (organ, fallen bell), narthex (south). Data coords: x right, y DOWN.
# Usage: python sanctum_layout.py <sanctum_build_dir> <dungeon_sprite_dir> <out_layout.json> [preview.png]
import random, sys
from collections import deque
from dun_rooms import Map
from layout_common import *

rnd = random.Random(4404)
m = Map(); m.plain_choice = {}
ROOMS = {'Nave': (-14, -14, 14, 7), 'Apse': (-6, -20, 6, -15), 'WestChapel': (-22, -7, -16, 1), 'EastChapel': (16, -7, 22, 1), 'Narthex': (-4, 8, 4, 12)}
CORRIDORS = [(-15, -3, -15, -2), (15, -3, 15, -2)]
for r in list(ROOMS.values()) + CORRIDORS: m.rect(*r)
m.rooms = ROOMS
PIECES = [(-1, -20, 'Sanctum_Rose', 3), (-5, -20, 'Sanctum_Lancet', 2), (3, -20, 'Sanctum_Lancet', 2), (-3, -20, 'Sanctum_Pilaster', 1), (2, -20, 'Sanctum_Pilaster', 1),
          (-12, -14, 'Sanctum_Lancet', 2), (10, -14, 'Sanctum_Lancet', 2), (-9, -14, 'Sanctum_Pilaster', 1), (8, -14, 'Sanctum_Pilaster', 1),
          (-20, -7, 'Sanctum_Lancet', 2), (18, -7, 'Sanctum_Organ', 2)]
for (x, ytop, prefix, w) in PIECES: m.face_piece(x, ytop, prefix, w)
m.build_walls(rnd)
for k, v in list(m.wallsback.items()):
    if v.startswith('Face_'): m.wallsback[k] = 'Sanctum_' + v

# ---------------------------------------------------------------- floors: flagstones, water channels, causeways, mosaic
mat = {c: 'flag' for c in m.floor}
for y in range(-14, 8):
    for x in list(range(-14, -10)) + list(range(11, 15)):
        if not (-3 <= y <= -2): mat[(x, y)] = 'water'          # rows -3..-2 stay as stone causeways
close(mat, 'water', 'flag')
water = {}
for (x, y), v in mat.items():
    if v == 'water':
        water[(x, y)] = meta(f'Sanctum_Water{h(x // 2, y // 2, 8) % 2}', x, y)
        m.ground[(x, y)] = meta('Sanctum_Flag0', x, y)
    else:
        t = transition(mat, x, y, [('water', 'Sanctum_WaterToFlag')])
        if t: m.ground[(x, y)] = t; continue
        bx, by = x // 2, y // 2; r = h(bx, by, 9) % 100
        name = 'Sanctum_FlagWet0' if r < 5 else ('Sanctum_FlagMossy0' if r < 17 else ('Sanctum_FlagCracked0' if r < 25 else f'Sanctum_Flag{r % 3}'))
        if any(mat.get((x + dx, y + dy)) == 'water' for dx in (-1, 0, 1) for dy in (-1, 0, 1)): name = 'Sanctum_Flag0'   # matches the transitions
        m.ground[(x, y)] = meta(name, x, y)
for j in range(4):
    for i in range(4): m.ground[(-2 + i, -2 + j)] = f'Sanctum_Mosaic_{j}{i}'   # rose mosaic on the crossing (encounter clearing)
for c in water: m.wallsback[c] = water[c]

# ---------------------------------------------------------------- props (pivot = ground contact + 0.5 up)
def P(name, x, y): m.prop(name, float(x), float(y))
for x in (-8.5, 8.5):                                          # arcade between nave and aisle walkways
    for y in (-10.6, -6.6, 1.4, 5.4): P('Cathedral_Pillar_Broken' if (x, y) in ((8.5, 1.4), (-8.5, -10.6)) else 'Cathedral_Pillar', x, y)
for y in (-5.0, -7.5, -10.0):
    P('Pew', -3.8, y); P('Pew_Broken' if y == -7.5 else 'Pew', 4.8, y)
for y in (4.6, 6.6): P('Pew_Broken' if y == 6.6 else 'Pew', -3.8, y); P('Pew', 4.8, y)
P('Anim_Candelabra', -6.4, -12.6); P('Anim_Candelabra', 7.4, -12.6)
P('Crystal_Cyan', -10.4, -12.4); P('Crystal_Cyan', 10.6, 5.4); P('Kelp', -12.0, -7.0); P('Kelp', 12.6, 2.0); P('Barnacle_Rock', -12.6, 4.4); P('Kelp', 13.0, -10.0)
P('Anim_Wisp', -6.0, 3.0); P('Lectern', 0.5, -12.4)
# apse
P('Sunken_Altar', 0.5, -17.6); P('Anim_Candelabra', -3.6, -18.8); P('Anim_Candelabra', 4.6, -18.8)
P('Saint_Statue', -5.4, -15.4); P('Saint_Statue', 6.4, -15.4); P('Kelp', -5.6, -19.4); P('Web_CornerR', 6.5, -22.5)
# west chapel: the baptismal font
P('Font', -19.0, -3.4); P('Crystal_Cyan', -21.4, -6.2); P('Lectern', -17.4, -5.6); P('Skeleton_Lying', -19.6, 0.4); P('Kelp', -21.6, 0.6); P('Web_CornerL', -21.5, -9.5)
# east chapel: organ and the fallen bell
P('Bell_Fallen', 19.0, -2.6); P('Chandelier_Fallen', 18.0, 0.6); P('Crystal_Cyan', 21.4, -6.2); P('Rubble_Mound', 21.0, 0.4); P('Barnacle_Rock', 16.8, -5.6)
# narthex: the flood came in through here
P('Rubble_Mound', -2.6, 11.4); P('Barnacle_Rock', 3.0, 11.6); P('Kelp', 3.8, 8.6); P('Anim_Wisp', 1.5, 10.0); P('Urn', -3.6, 8.6)

DECOR = {(-10, -13): 'Sanctum_Glass', (10, -13): 'Sanctum_Glass', (-5, -19): 'Sanctum_Glass', (4, -19): 'Sanctum_Glass', (-20, -6): 'Sanctum_Glass',
         (-6, 2): 'Sanctum_Puddle', (5, -3): 'Sanctum_Puddle', (-1, 5): 'Sanctum_Kelp', (7, -11): 'Sanctum_Moss', (-7, 6): 'Sanctum_Moss', (-9, -1): 'Sanctum_Barnacles',
         (9, 3): 'Sanctum_Barnacles', (-18, -1): 'Sanctum_Kelp', (20, -1): 'Sanctum_Puddle', (0, 10): 'Sanctum_Kelp', (-2, 9): 'Sanctum_Barnacles', (17, -2): 'Sanctum_Moss'}
for c, t in DECOR.items():
    assert mat.get(c) == 'flag', c
    m.decor[c] = t

# ---------------------------------------------------------------- self-checks
def check(entries):
    encounter_box_clear(m.props, entries)
    for y in range(-4, 4):
        for x in range(-6, 7): assert mat.get((x, y)) == 'flag' and (x, y) not in m.faces, (x, y)
    rects = [b for b in (blocks(p, entries) for p in m.props) if b]
    def clear(x, y):
        cx, cy = x + 0.5, y + 0.5
        return not any(r[0] - 0.3 < cx < r[2] + 0.3 and r[1] - 0.2 < cy < r[3] + 0.2 for r in rects)
    free = {c for c in m.floor if c not in m.faces and mat[c] != 'water' and clear(*c)}
    seen, q = {(0, 0)}, deque([(0, 0)])
    while q:
        x, y = q.popleft()
        for dx, dy in DIRS.values():
            n = (x + dx, y + dy)
            if n in free and n not in seen: seen.add(n); q.append(n)
    for name, (x0, y0, x1, y1) in ROOMS.items():
        assert any(x0 <= x <= x1 and y0 <= y <= y1 for (x, y) in seen), f'{name} unreachable'
    lost = free - seen
    assert len(lost) <= 0.03 * len(free), f'{len(lost)} walkable cells cut off: {sorted(lost)[:20]}'
    return len(seen), len(lost)

LIGHTS = ('Sunken_Altar', 'Font', 'Crystal_Cyan', 'Anim_Candelabra', 'Anim_Wisp')
if __name__ == '__main__':
    sdir, ddir, out = sys.argv[1:4]
    entries, images = load_entries(sdir, 'sanctum_manifest.json', ddir)
    maps = [('Void', m.void), ('Ground', m.ground), ('GroundAO', m.ao), ('GroundDecor', m.decor), ('WallsBack', m.wallsback), ('WallsFront', m.wallsfront)]
    miss = missing(entries, [t for _, t in maps], m.props); assert not miss, miss
    reach = check(entries)
    bx0, by0, bx1, by1 = m.bounds
    export(out, maps, m.props, ('Sanctum', bx0, by0, bx1, by1))
    if len(sys.argv) > 4: preview(sys.argv[4], entries, images, [m.void, m.ground, m.ao, m.decor, m.wallsback], m.props, [m.wallsfront], m.bounds)
    print('props', len(m.props), 'lights', sum(p['name'] in LIGHTS for p in m.props), 'reachable/cut-off', reach, 'bounds', m.bounds,
          'cells', {k: len(v) for k, v in maps})
