# Region 05 (The Shattered Throne): boss-arena interior on the dungeon autotiler (Map). Throne hall (encounters at the
# origin on the crimson runner; the shattered throne on its dais under the wall torn open onto the void), hall of the
# fallen knights (west), rift hall where the abyss breaks through (east, solid void with floating shards), antechamber
# (south). Data coords: x right, y DOWN.
# Usage: python throne_layout.py <throne_build_dir> <dungeon_sprite_dir> <out_layout.json> [preview.png]
import random, sys
from collections import deque
from dun_rooms import Map
from layout_common import *

rnd = random.Random(5505)
m = Map(); m.plain_choice = {}
ROOMS = {'ThroneHall': (-12, -16, 12, 5), 'FallenKnights': (-26, -10, -16, -1), 'RiftHall': (16, -10, 28, -1), 'Antechamber': (-5, 10, 5, 15)}
CORRIDORS = [(-2, 6, 2, 9), (-15, -6, -13, -4), (13, -6, 15, -4)]
for r in list(ROOMS.values()) + CORRIDORS: m.rect(*r)
m.rooms = ROOMS
PIECES = [(-1, -16, 'Throne_WallRift', 3), (-8, -16, 'Throne_Window', 2), (6, -16, 'Throne_Window', 2),
          (-10, -16, 'Throne_Pilaster', 1), (-4, -16, 'Throne_Pilaster', 1), (3, -16, 'Throne_Pilaster', 1), (9, -16, 'Throne_Pilaster', 1),
          (-22, -10, 'Throne_Window', 2), (-24, -10, 'Throne_Pilaster', 1), (-19, -10, 'Throne_Pilaster', 1),
          (23, -10, 'Throne_WallRift', 3), (18, -10, 'Throne_Pilaster', 1), (-3, 10, 'Throne_Pilaster', 1), (3, 10, 'Throne_Pilaster', 1)]
for (x, ytop, prefix, w) in PIECES: m.face_piece(x, ytop, prefix, w)
m.build_walls(rnd)
for k, v in list(m.wallsback.items()):
    if v.startswith('Face_'): m.wallsback[k] = 'Throne_' + v

# ---------------------------------------------------------------- floors
mat = {c: 'floor' for c in m.floor}
for y in range(-10, -2):
    for x in range(21, 29): mat[(x, y)] = 'abyss'             # the floor of the rift hall has fallen into the void
for (x, y) in ((21, -3), (21, -4), (22, -3)): mat[(x, y)] = 'floor'   # broken lip
close(mat, 'abyss', 'floor')
abyss = {}
for (x, y), v in mat.items():
    if v == 'abyss':
        abyss[(x, y)] = meta(f'Throne_Abyss{h(x // 2, y // 2, 3) % 2}', x, y); m.ground[(x, y)] = meta('Throne_Obsidian0', x, y); continue
    t = transition(mat, x, y, [('abyss', 'Throne_AbyssToFloor')])
    if t: m.ground[(x, y)] = t; continue
    if any(mat.get((x + dx, y + dy)) == 'abyss' for dx in (-1, 0, 1) for dy in (-1, 0, 1)): m.ground[(x, y)] = meta('Throne_Obsidian0', x, y); continue
    bx, by = x // 2, y // 2; r = h(bx, by, 11) % 100
    name = 'Throne_ObsidianRift0' if r < 5 else ('Throne_ObsidianCracked0' if r < 20 else f'Throne_Obsidian{r % 2}')
    if -16 <= y <= -13 and -6 <= x <= 7: name = 'Throne_Marble0'                # marble before the dais
    if 10 <= y <= 15: name = 'Throne_Marble0' if r < 60 else name                # antechamber
    m.ground[(x, y)] = meta(name, x, y)
for y in range(-12, 16):                                                         # the crimson runner
    for x, part in ((-1, 'L'), (0, 'C'), (1, 'R')):
        if (x, y) in m.floor and (x, y) not in m.faces: m.ground[(x, y)] = f'Throne_Carpet_{part}'
for c in abyss: m.wallsback[c] = abyss[c]

# ---------------------------------------------------------------- props (pivot = ground contact + 0.5 up)
def P(name, x, y): m.prop(name, float(x), float(y))
P('Shattered_Throne', 0.5, -13.0)
P('Anim_SoulBrazier', -4.5, -13.4); P('Anim_SoulBrazier', 5.5, -13.4); P('Anim_SoulBrazier', -7.0, 3.6); P('Anim_SoulBrazier', 8.0, 3.6); P('Anim_SoulBrazier', -7.5, -5.0); P('Anim_SoulBrazier', 8.5, -5.0)   # light the arena centre
for x in (-9.5, 10.5):
    for y in (-12.0, -8.0, -4.0, 0.0, 4.0): P('Marble_Column_Broken' if (x, y) in ((-9.5, -4.0), (10.5, 4.0), (10.5, -12.0)) else 'Marble_Column', x, y)
P('Banner_Crimson', -5.5, -18.0); P('Banner_Crimson', 5.5, -18.0)
P('Anim_FloatingShard', -7.5, -14.8); P('Anim_FloatingShard', 8.5, -14.6)
P('Armor_Pile', -6.6, -9.8); P('Armor_Shield', 7.2, -6.4); P('Skeleton_Lying', -4.0, 4.6); P('Crown_Fallen', 3.0, -10.6); P('Armor_Pile', 6.0, 4.8)
P('Web_CornerL', -11.5, -18.5); P('Web_CornerR', 12.5, -18.5)
# hall of the fallen knights (west)
for x in (-25.0, -21.0, -17.5): P('Statue_Sentinel', x, -9.4)
P('Banner_Torn', -20.5, -12.0); P('Marble_Bust', -23.5, -2.0); P('Marble_Bust', -18.5, -2.0); P('Armor_Pile', -24.4, -5.6); P('Weapon_Rack', -16.8, -9.4)
P('Anim_Candelabra', -21.0, -5.0); P('Marble_Column_Broken', -25.4, -1.6); P('Skeleton_Sitting', -16.6, -1.6)
# rift hall (east): the abyss, shards drifting over it, violet crystals at the edge
P('Anim_FloatingShard', 24.5, -7.0); P('Anim_FloatingShard', 26.5, -4.4); P('Anim_FloatingShard', 22.8, -8.8)
P('Crystal_Violet', 17.4, -9.0); P('Crystal_Violet', 27.0, -1.4); P('Rubble_Mound', 18.6, -1.6); P('Pillar_BrokenB', 19.6, -8.2); P('Skull_Pile', 16.8, -1.4)
# antechamber (south)
P('Statue_Gargoyle', -4.2, 10.6); P('Statue_Gargoyle', 4.8, 10.6); P('Anim_Candelabra', -3.6, 14.6); P('Anim_Candelabra', 4.6, 14.6)

DECOR = {(-2, -11): 'Throne_RiftCrack', (2, -12): 'Throne_RiftCrack', (-3, -8): 'Throne_Blood', (4, 2): 'Throne_Blood', (-5, -2): 'Throne_Shards', (6, -10): 'Throne_Shards',
         (-8, 1): 'Throne_Ash', (7, -1): 'Throne_Ash', (20, -3): 'Throne_Eyes', (19, -6): 'Throne_RiftCrack', (-22, -3): 'Throne_Ash', (-19, -7): 'Throne_Blood',
         (2, 12): 'Throne_Shards', (-3, 13): 'Throne_Ash', (17, -7): 'Throne_Shards'}
for c, t in DECOR.items():
    assert mat.get(c) == 'floor' and c not in m.faces, c
    m.decor[c] = t

# ---------------------------------------------------------------- self-checks
def check(entries):
    encounter_box_clear(m.props, entries)
    for y in range(-4, 4):
        for x in range(-6, 7): assert mat.get((x, y)) == 'floor' and (x, y) not in m.faces, (x, y)
    rects = [b for b in (blocks(p, entries) for p in m.props) if b]
    def clear(x, y):
        cx, cy = x + 0.5, y + 0.5
        return not any(r[0] - 0.3 < cx < r[2] + 0.3 and r[1] - 0.2 < cy < r[3] + 0.2 for r in rects)
    free = {c for c in m.floor if c not in m.faces and mat[c] != 'abyss' and clear(*c)}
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

LIGHTS = ('Shattered_Throne', 'Anim_SoulBrazier', 'Anim_FloatingShard', 'Crystal_Violet', 'Anim_Candelabra')
if __name__ == '__main__':
    tdir, ddir, out = sys.argv[1:4]
    entries, images = load_entries(tdir, 'throne_manifest.json', ddir)
    maps = [('Void', m.void), ('Ground', m.ground), ('GroundAO', m.ao), ('GroundDecor', m.decor), ('WallsBack', m.wallsback), ('WallsFront', m.wallsfront)]
    miss = missing(entries, [t for _, t in maps], m.props); assert not miss, miss
    reach = check(entries)
    bx0, by0, bx1, by1 = m.bounds
    export(out, maps, m.props, ('Throne', bx0, by0, bx1, by1))
    if len(sys.argv) > 4: preview(sys.argv[4], entries, images, [m.void, m.ground, m.ao, m.decor, m.wallsback], m.props, [m.wallsfront], m.bounds)
    print('props', len(m.props), 'lights', sum(p['name'] in LIGHTS for p in m.props), 'reachable/cut-off', reach, 'bounds', m.bounds,
          'cells', {k: len(v) for k, v in maps})
