# Region 02 (The Hollow Crypt): interior layout on the dungeon autotiler (Map: 3-row faces + WT_* wall tops), crypt faces,
# grave-slab / catacomb-earth floors, props. Rooms: ossuary hall (spawn + encounters at the origin), effigy chapel (north,
# sealed gate), burial gallery (west, loculi walls on both sides of a central wall), collapsed catacomb (east), entrance (south).
# Usage: python crypt_layout.py <crypt_build_dir> <dungeon_sprite_dir> <out_layout.json> [preview.png]
import random, sys
from collections import deque
from dun_rooms import Map
from layout_common import *

rnd = random.Random(2202)
m = Map(); m.plain_choice = {}
ROOMS = {'Hall': (-9, -5, 9, 5), 'Chapel': (-7, -20, 7, -13), 'Gallery': (-31, -6, -14, 5), 'Catacomb': (14, -7, 28, 6), 'Entrance': (-5, 11, 5, 15)}
CORRIDORS = [(-1, -12, 1, -6), (-13, -1, -10, 1), (10, -1, 13, 1), (-1, 6, 1, 10)]
for r in list(ROOMS.values()) + CORRIDORS: m.rect(*r)
for y in range(-2, 2):                                      # central burial wall of the gallery (4 rows: 3 face + cap)
    for x in range(-28, -16): m.floor.discard((x, y))
for y in range(-7, -3):                                     # collapsed north-east corner of the catacomb
    for x in range(24, 29): m.floor.discard((x, y))
m.rooms = ROOMS

# signature wall pieces (face_piece: x, floor row under the wall, prefix, width); everything else is hewn rock
PIECES = [(-7, -5, 'Crypt_Ossuary', 2), (5, -5, 'Crypt_Ossuary', 2), (-4, -5, 'Crypt_Alcove', 1), (3, -5, 'Crypt_Alcove', 1),
          (-1, -20, 'Crypt_Gate', 3), (-5, -20, 'Crypt_Ossuary', 2), (3, -20, 'Crypt_Ossuary', 2), (-3, -20, 'Crypt_Alcove', 1), (2, -20, 'Crypt_Alcove', 1),
          (-30, -6, 'Crypt_Loculi', 2), (-27, -6, 'Crypt_Loculi', 2), (-25, -6, 'Crypt_Alcove', 1), (-24, -6, 'Crypt_Loculi', 2),
          (-21, -6, 'Crypt_Loculi', 2), (-19, -6, 'Crypt_Alcove', 1), (-18, -6, 'Crypt_Loculi', 2),
          (-27, 2, 'Crypt_Loculi', 2), (-24, 2, 'Crypt_Ossuary', 2), (-22, 2, 'Crypt_Alcove', 1), (-21, 2, 'Crypt_Loculi', 2),
          (15, -7, 'Crypt_Loculi', 2), (18, -7, 'Crypt_Ossuary', 2), (21, -7, 'Crypt_Loculi', 2), (-3, 11, 'Crypt_Alcove', 1), (3, 11, 'Crypt_Alcove', 1)]
for (x, ytop, prefix, w) in PIECES: m.face_piece(x, ytop, prefix, w)
m.build_walls(rnd)
for k, v in list(m.wallsback.items()):                     # dungeon ashlar faces -> crypt hewn rock (same autotile rules)
    if v.startswith('Face_'): m.wallsback[k] = 'Crypt_' + v
    if v.startswith('Face_Plain') and k[0] >= 24: m.wallsback[k] = 'Crypt_Face_Plain' + ('2' if k[0] % 2 else '3') + v[-2:]   # cracked + roots at the collapse

# ---------------------------------------------------------------- floors: grave slabs in the hall, chapel and entrance; earth elsewhere
mat = {c: 'earth' for c in m.floor}
for name in ('Hall', 'Chapel', 'Entrance'):
    x0, y0, x1, y1 = ROOMS[name]
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): mat[(x, y)] = 'slab'
for y in range(-5, -1):
    for x in range(16, 23): mat[(x, y)] = 'slab'           # the catacomb's surviving paving around the sarcophagi
close(mat, 'slab', 'earth')

def slab_variant(x, y):
    if any(mat.get((x + dx, y + dy)) != 'slab' for dx in (-1, 0, 1) for dy in (-1, 0, 1)): return 'Crypt_Slab0'   # matches the transitions
    bx, by = x // 2, y // 2; r = h(bx, by, 21) % 100
    if bx >= 7: return f'Crypt_SlabBroken0' if r < 35 else 'Crypt_SlabCracked0'
    if by <= -7 and r < 45: return f'Crypt_SlabEngraved{r % 2}'   # the chapel floor is all inscribed graves
    if r < 18: return f'Crypt_SlabEngraved{r % 2}'
    if r < 26: return 'Crypt_SlabCracked0'
    if r < 30: return 'Crypt_SlabBroken0'
    return f'Crypt_Slab{r % 3}'
for (x, y), v in mat.items():
    if v == 'slab': m.ground[(x, y)] = meta(slab_variant(x, y), x, y)
    else:
        t = transition(mat, x, y, [('slab', 'Crypt_SlabToEarth')])
        bones = x >= 14 or h(x // 2, y // 2, 4) % 4 == 0
        m.ground[(x, y)] = t or meta('Crypt_EarthBones0' if bones else f'Crypt_Earth{h(x // 2, y // 2, 6) % 2}', x, y)

# ---------------------------------------------------------------- props (pivot = ground contact + 0.5 up)
def P(name, x, y): m.prop(name, float(x), float(y))
# ossuary hall: bone pillars and lights frame the open centre
for (x, y) in ((-7.5, -2.6), (8.5, -2.6), (-7.5, 3.4), (8.5, 3.4)): P('Bone_Pillar', x, y)
P('Anim_SoulBrazier', -4.5, -4.3); P('Anim_SoulBrazier', 5.5, -4.3)
P('Anim_SkullCandles', -2.4, -4.6); P('Anim_SkullCandles', 3.4, -4.6)
P('Coffin', -8.4, -4.2); P('Coffin_Open', 9.4, -4.2)
P('Anim_SkullCandles', -5.0, 5.3); P('Anim_SkullCandles', 5.6, 5.3)
P('Bone_Heap', -7.6, 5.2); P('Skull_Pile', 7.4, 5.3); P('Skeleton_Sitting', 9.3, 4.4); P('Shroud_Remains', -4.0, 4.7); P('Urn', -8.6, 4.4)
P('Web_CornerL', -8.5, -7.5); P('Web_CornerR', 9.5, -7.5)
# effigy chapel: the tomb, braziers and reliquaries before the sealed gate
P('Effigy_Tomb', 0.5, -15.6); P('Sarcophagus', -4.2, -16.0); P('Sarcophagus_Broken', 5.2, -16.0)
P('Anim_SoulBrazier', -2.5, -18.7); P('Anim_SoulBrazier', 3.5, -18.7)
P('Reliquary', -5.6, -19.0); P('Reliquary', 6.6, -19.0)
P('Angel_Statue', -6.0, -13.6); P('Angel_Statue', 7.0, -13.6)
P('Web_CornerL', -6.5, -22.5); P('Web_CornerR', 7.5, -22.5); P('Shroud_Remains', 4.5, -14.0)
# burial gallery: biers along both aisles, loculi on every wall
P('Bier_Shrouded', -29.0, -3.4); P('Bier_Shrouded', -22.5, -3.4); P('Anim_SkullCandles', -25.4, -5.3); P('Anim_SkullCandles', -18.6, -5.3)
P('Shroud_Remains', -16.5, -4.6); P('Coffin', -15.4, -5.4); P('Bone_Heap', -30.2, -5.2)
P('Bier_Shrouded', -26.0, 5.2); P('Bier_Shrouded', -19.5, 5.2); P('Coffin_Open', -30.5, 2.8); P('Skeleton_Lying', -23.0, 4.0)
P('Anim_Candles', -22.0, 2.6); P('Sarcophagus', -15.8, 4.9); P('Web_CornerL', -30.5, -8.5); P('Web_Hanging', -14.5, 2.6)
P('Roots0', -16.5, -8.6)
# collapsed catacomb: broken sarcophagi, rubble under the fallen ceiling, roots, a cage
P('Sarcophagus_Broken', 17.5, -4.4); P('Sarcophagus', 21.0, -4.4); P('Rubble_Mound', 25.8, -2.3); P('Rubble_Mound', 23.6, -1.3)
P('Roots1', 17.5, -9.6); P('Roots0', 26.5, -5.6); P('Web_CornerR', 23.5, -9.5)
P('Bone_Heap', 15.8, 5.2); P('Skeleton_Lying', 21.5, 2.0); P('Pillar_BrokenB', 19.5, 0.8); P('Cage_Skeleton', 27.5, 5.0)
P('Anim_SkullCandles', 15.2, -5.7); P('Anim_Candles', 26.0, 1.6); P('Anim_SoulBrazier', 23.5, 4.4); P('Tombstone2', 24.5, 5.4); P('Pottery_Broken', 18.0, 4.6)
# entrance: graves of the last keepers
for (x, y) in ((-3.5, 13.4), (-1.6, 14.6), (3.0, 13.6)): P('Grave_Cross', x, y)
P('Tombstone0', -4.4, 15.4); P('Tombstone1', 4.6, 15.2); P('Anim_Candles', 2.4, 11.6); P('Urn', -4.6, 11.6); P('Web_CornerR', 5.5, 8.5)

# ground decor
DECOR = {(0, 0): 'Crypt_Sigil', (-1, -19): 'Crypt_Sigil', (1, -19): 'Crypt_Sigil', (-3, -4): 'Crypt_Wax', (3, -4): 'Crypt_Wax',
         (-25, -5): 'Crypt_Wax', (-19, -5): 'Crypt_Wax', (15, -5): 'Crypt_Wax', (-6, 3): 'Crypt_Bones0', (6, -1): 'Crypt_Bones1',
         (24, -1): 'Crypt_Rubble', (26, -3): 'Crypt_Rubble', (22, 0): 'Crypt_Rubble', (20, 3): 'Crypt_Blood', (-20, 3): 'Crypt_Bones0',
         (-28, -4): 'Crypt_Bones1', (17, 2): 'Crypt_Bones0', (-2, 13): 'Crypt_Bones1'}
for c, t in DECOR.items():
    assert c in m.floor, c
    m.decor[c] = t

# ---------------------------------------------------------------- self-checks
def walkable(entries):
    """Floor cells whose centre is clear of walls and prop footprints (with body clearance)."""
    rects = [b for b in (blocks(p, entries) for p in m.props) if b]
    def clear(x, y):
        cx, cy = x + 0.5, y + 0.5
        return not any(r[0] - 0.3 < cx < r[2] + 0.3 and r[1] - 0.2 < cy < r[3] + 0.2 for r in rects)
    return {c for c in m.floor if c not in m.faces and clear(*c)}

def check(entries):
    encounter_box_clear(m.props, entries)
    for y in range(-4, 4):
        for x in range(-6, 7): assert (x, y) in m.floor and (x, y) not in m.faces, (x, y)
    free = walkable(entries)
    seen, q = {(0, 0)}, deque([(0, 0)])
    while q:
        x, y = q.popleft()
        for dx, dy in DIRS.values():
            n = (x + dx, y + dy)
            if n in free and n not in seen: seen.add(n); q.append(n)
    lost = free - seen
    for name, (x0, y0, x1, y1) in ROOMS.items():
        assert any(x0 <= x <= x1 and y0 <= y <= y1 for (x, y) in seen), f'{name} unreachable'
    assert len(lost) <= 0.03 * len(free), f'{len(lost)} walkable cells cut off: {sorted(lost)[:20]}'
    return len(seen), len(lost)

LIGHTS = ('Anim_SoulBrazier', 'Anim_SkullCandles', 'Anim_Candles', 'Reliquary')
if __name__ == '__main__':
    cdir, ddir, out = sys.argv[1:4]
    entries, images = load_entries(cdir, 'crypt_manifest.json', ddir)
    maps = [('Void', m.void), ('Ground', m.ground), ('GroundAO', m.ao), ('GroundDecor', m.decor), ('WallsBack', m.wallsback), ('WallsFront', m.wallsfront)]
    miss = missing(entries, [t for _, t in maps], m.props); assert not miss, miss
    reach = check(entries)
    bx0, by0, bx1, by1 = m.bounds
    export(out, maps, m.props, ('Crypt', bx0, by0, bx1, by1))
    if len(sys.argv) > 4: preview(sys.argv[4], entries, images, [m.void, m.ground, m.ao, m.decor, m.wallsback], m.props, [m.wallsfront], m.bounds)
    print('props', len(m.props), 'lights', sum(p['name'] in LIGHTS for p in m.props), 'reachable/cut-off', reach, 'bounds', m.bounds,
          'cells', {k: len(v) for k, v in maps})
