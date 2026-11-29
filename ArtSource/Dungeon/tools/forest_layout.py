# Region 03 (The Weeping Forest): exterior layout. A stone-circle clearing at the origin (spawn + encounter box clear),
# paths north to the weeping shrine glade, west to the hollow-tree grove, east over a plank bridge across the bog, and
# south out of the wood. Forest canopy bounds all four sides. Data coords: x right, y DOWN.
# Usage: python forest_layout.py <forest_build_dir> <dungeon_sprite_dir> <out_layout.json> [preview.png]
import math, random, sys
from layout_common import *

X0, X1, Y0, Y1 = -30, 29, -24, 17
CAN_W, CAN_E, CAN_N, CAN_S = -27, 26, -21, 15          # canopy where x < -27, x > 26, y < -21, y >= 15
def canopy(x, y): return x < CAN_W or x > CAN_E or y < CAN_N or y >= CAN_S
rnd = random.Random(3303)

mat = {(x, y): 'floor' for y in range(Y0, Y1 + 1) for x in range(X0, X1 + 1)}
def fill(m, x0, y0, x1, y1):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): mat[(x, y)] = m
fill('path', -1, -20, 0, -8)                            # north to the shrine glade
fill('path', -3, -21, 2, -19)                           # shrine forecourt
fill('path', -24, 0, -9, 1)                             # west to the grove
fill('path', 8, -1, 11, 0)                              # east to the bridge ...
fill('path', 21, -1, 25, 0)                             # ... and beyond it
fill('path', 0, 9, 1, 14)                               # south, out of the wood
BOG = [(12, -10, 20, 9), (11, -6, 11, 5), (21, -5, 21, 6), (14, 10, 18, 11)]
for r in BOG: fill('bog', *r)
BRIDGE_X, BRIDGE_ROWS = (11, 21), (-2, -1, 0, 1)        # T, M, M, B across the bog
for x in range(BRIDGE_X[0], BRIDGE_X[1] + 1):
    for y in BRIDGE_ROWS:
        if mat[(x, y)] == 'bog': mat[(x, y)] = 'bridge'
close(mat, 'path', 'floor'); close(mat, 'bog', 'floor')

ground, decor, walls_back, walls_front = {}, {}, {}, {}
SETS = [('bog', 'Forest_BogToFloor'), ('path', 'Forest_PathToFloor')]
for (x, y), v in mat.items():
    if canopy(x, y):
        (walls_front if y >= CAN_S else walls_back)[(x, y)] = 'Forest_Canopy'
        ground[(x, y)] = meta('Forest_Floor0', x, y)
        continue
    if v == 'bog': walls_back[(x, y)] = meta(f'Forest_Bog{h(x // 2, y // 2, 2) % 2}', x, y); ground[(x, y)] = meta('Forest_Floor0', x, y)
    elif v == 'bridge':
        row = BRIDGE_ROWS.index(y)
        if row == 0: walls_back[(x, y)] = 'Forest_Bridge_T'
        elif row == 3: walls_front[(x, y)] = 'Forest_Bridge_B'
        ground[(x, y)] = 'Forest_Bridge_M'
    elif v == 'path': ground[(x, y)] = meta(f'Forest_Path{h(x // 2, y // 2, 3) % 2}', x, y)
    else:
        ground[(x, y)] = transition(mat, x, y, SETS) or meta(f'Forest_Floor{2 if h(x // 2, y // 2, 5) % 4 == 0 else h(x // 2, y // 2, 6) % 2}', x, y)

# ---------------------------------------------------------------- props (pivot = ground contact + 0.5 up)
props = []
def P(name, x, y): props.append(dict(name=name, x=float(x), y=float(y)))
# stone circle around the clearing (outside the encounter box), three stones still carry their light
for k, (x, y) in enumerate(((6.9, -3.6), (3.6, -6.9), (-3.4, -6.9), (-6.9, -3.6), (-6.9, 4.2), (-3.4, 7.2), (3.8, 7.2), (6.9, 4.2))):
    P('Standing_Stone' if k in (1, 4, 7) else 'Standing_Stone_Broken', x, y)
# weeping shrine glade (north)
P('Weeping_Shrine', -0.5, -19.8); P('Willow_Weeping', -6.5, -16.4); P('Willow_Weeping', 6.0, -16.6)
P('Glowcaps', -3.6, -17.6); P('Glowcaps', 3.0, -18.2); P('Anim_VioletWisp', -2.5, -14.0)
P('Stump', 3.5, -12.4); P('Thorns0', -4.5, -11.6)
# hollow-tree grove (west)
P('Tree_Hollow', -20.5, -7.6); P('Fallen_Giant', -18.0, 6.6); P('Thorns1', -14.0, -3.8); P('Stump', -24.0, -2.6)
P('Glowcaps', -17.4, -6.0); P('Anim_VioletWisp', -23.0, -5.0); P('Lantern_Post', -9.8, -1.2); P('Log_Fallen', -13.0, 3.8)
P('Skeleton_Sitting', -18.8, -6.8)
# bog and bridge (east)
P('Lantern_Post', 10.4, -2.7); P('Lantern_Post', 22.8, 2.4)
P('Willow_Young', 10.0, -9.0); P('Willow_Young', 22.6, 7.6); P('Standing_Stone_Broken', 16.0, -6.2); P('Anim_VioletWisp', 16.5, 5.0)
P('Mushrooms_Glow', 23.2, -4.6); P('Mushrooms_Glow', 24.6, 3.6); P('Thorns0', 24.0, -7.0)
# south road out of the wood
P('Signpost', -1.6, 10.6); P('Skeleton_Lying', 3.2, 12.4); P('Fence_Broken', 2.6, 9.0); P('Tombstone1', -2.4, 13.4)

# trees: lines hugging the canopy, then dense random fill away from paths, bog and clearing
taken = [(-9.5, -9.5, 9.5, 9.5), (-2.5, -21.5, 1.5, -7), (-4, -22, 3.5, -18), (-25, -1, -8, 2.5), (7, -2.5, 26, 1.5), (-1, 8, 2.5, 15),
         (10.5, -11, 22, 12.5), (-23.5, -10, -17, -5.5), (-22, 5, -13, 8), (-8.5, -19, -4, -14), (4, -19, 8.5, -14)]
def free(x, y, r):
    if canopy(int(math.floor(x)), int(math.floor(y))): return False
    if any(x0 - r < x < x1 + r and y0 - r < y < y1 + r for x0, y0, x1, y1 in taken): return False
    return all((x - p['x']) ** 2 + (y - p['y']) ** 2 > (r + 1.1) ** 2 for p in props)
TREES = ['Willow_Weeping'] * 3 + ['Willow_Young'] * 2 + ['Tree_Gnarled'] * 3 + ['Tree_Dead']
edge = [(x + rnd.uniform(-0.6, 0.6), 14.3) for x in range(-26, 27, 3) if not -2 < x < 4]
edge += [(-26.3, y + rnd.uniform(-0.5, 0.5)) for y in range(-20, 14, 3) if not -1 <= y <= 2]
edge += [(25.8, y + rnd.uniform(-0.5, 0.5)) for y in range(-20, 14, 3) if not -2 <= y <= 1]
edge += [(x + rnd.uniform(-0.6, 0.6), -20.2) for x in range(-25, 26, 3) if not -5 < x < 4]
for (x, y) in edge:
    if free(x, y, 0.9): P(rnd.choice(TREES), round(x * 2) / 2, round(y * 2) / 2 - 0.4)
tries = 0
while tries < 5000:
    tries += 1
    x, y = rnd.uniform(-26.5, 26), rnd.uniform(-20, 14.5)
    if free(x, y, 1.4): P(rnd.choice(TREES), round(x * 2) / 2, round(y * 2) / 2 - 0.4)
for name, n, r in (('Bush0', 6, 0.9), ('Bush1', 6, 0.9), ('Rock0', 4, 0.6), ('Rock1', 3, 0.7), ('Stump', 3, 0.8), ('Thorns1', 3, 1.0)):
    k = 0
    while k < n and tries < 12000:
        tries += 1
        x, y = rnd.uniform(-26.5, 26), rnd.uniform(-20, 14.5)
        if free(x, y, r): P(name, round(x * 2) / 2, round(y * 2) / 2 - 0.4); k += 1

# ground decor: litter, ferns, glowing flowers in the clearing and glade, reeds on the bog's edge, roots under trees
def is_ring(t): return t.startswith(('Forest_BogToFloor', 'Forest_PathToFloor'))
for (x, y), t in ground.items():
    if canopy(x, y) or mat[(x, y)] != 'floor': continue
    near_bog = any(mat.get((x + dx, y + dy)) == 'bog' for dx in (-1, 0, 1) for dy in (-1, 0, 1))
    r = h(x, y, 17) % 100
    if near_bog and r < 45: decor[(x, y)] = 'Forest_Reeds'
    elif is_ring(t): continue
    elif (x * x + y * y < 64 or (abs(x) < 8 and y < -12)) and r < 14: decor[(x, y)] = f'Forest_Flowers{r % 2}'
    elif r < 8: decor[(x, y)] = 'Forest_Litter'
    elif r < 13: decor[(x, y)] = f'Forest_Fern{r % 2}'
for p in props:
    if p['name'].startswith(('Willow_', 'Tree_')):
        c = (int(p['x'] // 1) - 1, int((p['y'] + 0.5) // 1))
        if mat.get(c) == 'floor' and not canopy(*c) and h(*c, 19) % 2: decor[c] = 'Forest_Roots'

# ---------------------------------------------------------------- self-checks
def check(entries):
    encounter_box_clear(props, entries)
    for y in range(-4, 4):
        for x in range(-6, 7): assert mat[(x, y)] in ('floor', 'path') and not canopy(x, y), (x, y)
    for x in range(BRIDGE_X[0], BRIDGE_X[1] + 1):
        for y in (-1, 0): assert ground[(x, y)] == 'Forest_Bridge_M' or mat[(x, y)] == 'path', ('bridge deck', x, y)
    for p in props:                                    # nothing solid stands on the bridge deck or in the bog
        b = blocks(p, entries)
        if b and any(mat.get((int(math.floor(cx)), int(math.floor(cy)))) in ('bridge', 'bog') for cx in (b[0], b[2]) for cy in (b[1], b[3])) and p['name'] != 'Standing_Stone_Broken':
            raise SystemExit(f'solid prop on bog/bridge: {p}')

LIGHTS = ('Standing_Stone', 'Weeping_Shrine', 'Tree_Hollow', 'Lantern_Post', 'Glowcaps', 'Anim_VioletWisp', 'Mushrooms_Glow')
if __name__ == '__main__':
    fdir, ddir, out = sys.argv[1:4]
    entries, images = load_entries(fdir, 'forest_manifest.json', ddir)
    maps = [('Ground', ground), ('GroundDecor', decor), ('WallsBack', walls_back), ('WallsFront', walls_front)]
    miss = missing(entries, [m for _, m in maps], props); assert not miss, miss
    check(entries)
    export(out, maps, props, ('Forest', X0, Y0, X1, Y1))
    if len(sys.argv) > 4: preview(sys.argv[4], entries, images, [ground, decor, walls_back], props, [walls_front], (X0, Y0, X1, Y1))
    print('props', len(props), 'lights', sum(p['name'] in LIGHTS for p in props), 'cells', {k: len(v) for k, v in maps})
