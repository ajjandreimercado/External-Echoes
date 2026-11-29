# Region 01 (The Forgotten Kingdom): modular layout for Unity (tilemaps + props), plus an unlit PIL preview.
# Data coords: x right, y DOWN (Unity: cell (x, -y-1), prop (x, -y)). The player spawns at (0, 0) and encounters spawn
# within |x|<=5.5, |y|<=3 of the origin, so the village plaza keeps that box clear of colliders.
# Usage: python kingdom_layout.py <kingdom_build_dir> <dungeon_sprite_dir> <out_layout.json> [preview.png]
import random, sys
from layout_common import *

X0, X1, Y0, Y1 = -30, 29, -27, 17          # inclusive cell bounds
WALL_TOP = -26                              # battlement row; faces -25..-23; courtyard floor from -22
rnd = random.Random(1101)

mat = {}                                    # (x, y) -> 'grass' | 'cobble' | 'dirt'
for y in range(WALL_TOP + 4, Y1 + 1):
    for x in range(X0, X1 + 1): mat[(x, y)] = 'grass'
def fill(m, x0, y0, x1, y1):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1): mat[(x, y)] = m

# ---------------------------------------------------------------- ground zones
fill('cobble', -13, -22, 12, -17)           # royal courtyard below the castle wall
fill('cobble', -2, -16, 1, -6)              # main street north to the gate
fill('cobble', -9, -5, 8, 5)                # village plaza (spawn + encounter box)
fill('cobble', 9, -1, 19, 1)                # east street
fill('cobble', 21, -1, 22, 0)               # broken street remnant, swallowed by grass
fill('dirt', -24, 0, -13, 1)                # overgrown west path ...
fill('dirt', -25, -6, -18, -1)              # ... into the wayside-shrine clearing
fill('dirt', -1, 9, 0, 13)                  # south trail into the forest
fill('dirt', 1, 12, 3, 13)

CANOPY_X, CANOPY_S = (-27, 26), 15          # forest boundary: x < -27 or x > 26, y >= 15
def canopy(x, y): return x < CANOPY_X[0] or x > CANOPY_X[1] or y >= CANOPY_S

# ---------------------------------------------------------------- transitions (ring cells on the grass side)
close(mat, 'cobble', 'grass'); close(mat, 'dirt', 'grass')
SETS = [('cobble', 'Kingdom_CobbleToGrass'), ('dirt', 'Kingdom_DirtToGrass')]
def transition_at(x, y): return transition(mat, x, y, SETS)

def cobble_variant(x, y):
    bx, by = x // 2, y // 2
    edge = any(mat.get((x + dx, y + dy)) != 'cobble' for dx in (-1, 0, 1) for dy in (-1, 0, 1))
    if edge: return 'Kingdom_Cobble0'                     # matches the transition tiles' cobble
    far = abs(bx) + abs(by) > 6                            # the further from the square, the more neglect
    r = h(bx, by, 7) % 100
    if (bx, by) == (2, -1): return 'Kingdom_CobblePuddle0'
    if r < (22 if far else 8): return f'Kingdom_CobbleBroken{r % 2}'
    if r < (45 if far else 22): return f'Kingdom_CobbleGrass{r % 2}'
    return f'Kingdom_Cobble{r % 3}'

ground, decor, walls_back, walls_front = {}, {}, {}, {}
for (x, y), v in mat.items():
    if canopy(x, y):
        (walls_front if y >= CANOPY_S else walls_back)[(x, y)] = 'Kingdom_Canopy'
        ground[(x, y)] = meta('Kingdom_Grass2', x, y)      # under the canopy, in case an edge pixel shows
        continue
    if v == 'cobble': ground[(x, y)] = meta(cobble_variant(x, y), x, y)
    elif v == 'dirt': ground[(x, y)] = meta(f'Kingdom_Dirt{h(x // 2, y // 2, 3) % 2}', x, y)
    else:
        t = transition_at(x, y)
        ground[(x, y)] = t or meta(f'Kingdom_Grass{0 if h(x // 2, y // 2, 5) % 3 else 1}', x, y)

# castle wall: battlement + 3 face rows; gate (reused dungeon Door_Open 3x3) centred on the main street
GATE = (-1, 1)
for x in range(X0, X1 + 1):
    if canopy(x, 0):
        for y in range(WALL_TOP, WALL_TOP + 4): walls_back[(x, y)] = 'Kingdom_Canopy'
        continue
    walls_back[(x, WALL_TOP)] = 'Castle_Battlement'
    if GATE[0] <= x <= GATE[1]:
        for r, row in enumerate('UML'): walls_back[(x, WALL_TOP + 1 + r)] = f'Door_Open_{row}{x - GATE[0]}'
        continue
    k = 3 if abs(x) > 16 or x in (-11, -10, 11, 12) else (2 if x in (-6, 7, 14, -15) else h(x, 0, 9) % 2)
    for r, row in enumerate('UML'): walls_back[(x, WALL_TOP + 1 + r)] = f'Castle_Face{k}_{row}'

# ---------------------------------------------------------------- props (pivot positions; pivot = ground contact + 0.5 up)
props = []
def P(name, x, y): props.append(dict(name=name, x=float(x), y=float(y)))

# royal courtyard and castle exterior
P('Castle_Tower', -4.0, -21.6); P('Castle_Tower', 5.0, -21.6)
P('Fountain_Ruined', 0.5, -18.6)
P('King_Statue', -8.5, -19.8); P('Statue_Mourner', 9.5, -19.8)
P('Banner_Torn', -8.5, -23.6); P('Banner_Torn', 9.5, -23.6)
P('Lamp_Post', -2.4, -17.6); P('Lamp_Post', 3.4, -17.6)
P('Pillar_BrokenA', -12.0, -20.2); P('Pillar_BrokenA', 12.5, -20.2)
P('Rubble_Mound', -11.0, -17.4); P('Crate_Stack', 11.5, -17.6); P('Barrel', 10.6, -17.2); P('Urn', -6.2, -21.4); P('Urn', 7.2, -21.4)
# main street
P('House_Collapsed', -6.0, -11.8); P('Fence_H', -3.5, -9.0); P('Fence_Broken', -4.5, -9.0); P('Fence_Post', -5.5, -9.0)
P('Rubble_Mound', 5.5, -12.0); P('Fence_Broken', 3.5, -9.2); P('Fence_H', 4.5, -9.2); P('Tree_Dead', 7.0, -15.0)
P('Lamp_Post', 2.6, -13.2)
# village plaza: houses frame it, the centre stays open for encounters
P('House_Ruined', -6.0, -6.6); P('House_Abandoned', 5.5, -6.6)
P('Barrel', -3.2, -6.3); P('Crate', 8.4, -6.0)
P('Lamp_Post', -8.6, -3.6); P('Lamp_Post', 7.8, -3.6); P('Lamp_Post', -8.6, 4.6); P('Lamp_Post', 7.8, 4.6)
P('Well', -7.4, -1.2); P('Cart_Broken', -7.2, 2.4); P('Market_Stall', 7.4, 1.6); P('Signpost', 2.8, -4.6)
P('Pottery_Broken', 6.2, 3.2); P('Barrel', 8.6, 3.0)
# south: houses then the forest trail
P('House_Abandoned', -6.0, 9.4); P('House_Collapsed', 6.5, 9.4); P('Crate_Broken', -2.6, 8.4)
# east street
P('House_Ruined', 14.5, -2.6); P('Market_Stall', 18.5, 3.4); P('Cart_Broken', 12.0, 3.2); P('Barrel', 17.2, -2.0)
P('Rubble_Mound', 22.5, 2.6); P('Signpost', 20.4, -1.6)
# west: overgrown path to the wayside shrine (old graves, glow mushrooms, a wisp)
P('Shrine_Wayside', -21.5, -4.6); P('Tombstone0', -24.0, -6.4); P('Tombstone1', -19.0, -6.6); P('Tombstone2', -24.6, -2.0)
P('Mushrooms_Glow', -18.6, -1.8); P('Mushrooms_Glow', -25.6, -4.4); P('Anim_Wisp', -19.5, -3.5)
P('Fence_Broken', -15.5, -0.6); P('Fence_Post', -16.5, -0.6); P('Fence_Broken', -14.5, 2.6); P('Log_Fallen', -11.5, 2.8)
P('Tree_Twisted', -25.0, -9.0)

# forest reclamation: trees on grass, never on paths, plaza, courtyard or colliders
taken = [(-30, -27, 29, -17), (-3, -16, 2, -6), (-10, -6, 9, 6), (8, -2, 20, 2), (-25, -7, -12, 2), (-2, 8, 4, 14),
         (-8.5, -14.5, -3.5, -8.5), (3, -14, 8, -8.5), (-9, -9.5, -3, -5), (3, -9.5, 8.5, -5), (-9, 6, -3, 10), (4, 6, 9.5, 10),
         (12, -5, 17, -1.5), (10.5, 2, 20, 4.5), (20, -3, 24, 3.5)]
def free(x, y, r):
    if canopy(int(x), int(y)) or (y < -16 and abs(x) < 14.5) or y < -21.5: return False
    if any(x0 - r < x < x1 + r and y0 - r < y < y1 + r for x0, y0, x1, y1 in taken): return False
    if any(abs(x - p['x']) < 4.5 and -5.5 < y - p['y'] < 4.0 for p in props if p['name'].startswith(('House_', 'Castle_Tower'))):
        return False                                        # keep tree crowns off roofs and facades
    return all((x - p['x']) ** 2 + (y - p['y']) ** 2 > (r + 1.2) ** 2 for p in props)
trees = ['Tree_Overgrown'] * 6 + ['Tree_Dead'] * 2 + ['Tree_Twisted']
# tree lines hug the canopy so the map edge reads as forest, not a flat border
edge = [(x + rnd.uniform(-0.6, 0.6), 14.3) for x in range(-26, 27, 3) if not -3 < x < 5]
edge += [(-26.3, y + rnd.uniform(-0.5, 0.5)) for y in range(-21, 14, 3)] + [(25.8, y + rnd.uniform(-0.5, 0.5)) for y in range(-21, 14, 3)]
edge += [(x + rnd.uniform(-0.5, 0.5), -20.8) for x in list(range(-24, -14, 3)) + list(range(15, 25, 3))]
for (x, y) in edge:
    if free(x, y, 0.9): P('Tree_Dead' if rnd.random() < 0.2 else 'Tree_Overgrown', round(x * 2) / 2, round(y * 2) / 2 - 0.4)
tries = 0
while tries < 4000:
    tries += 1
    x, y = rnd.uniform(-27, 26.5), rnd.uniform(-15.5, 14.5)
    near_edge = x < -20 or x > 18 or y > 9 or (y < -7 and abs(x) > 9)
    if not near_edge and rnd.random() < 0.8: continue
    if free(x, y, 1.6):
        name = rnd.choice(trees)
        if name == 'Tree_Twisted' and sum(p['name'] == 'Tree_Twisted' for p in props) >= 2: name = 'Tree_Overgrown'
        P(name, round(x * 2) / 2, round(y * 2) / 2 - 0.4)
for name, n, r in (('Bush0', 9, 0.9), ('Bush1', 9, 0.9), ('Rock0', 5, 0.6), ('Rock1', 4, 0.7), ('Log_Fallen', 2, 1.2), ('Mushrooms_Glow', 2, 0.6)):
    k = 0
    while k < n and tries < 9000:
        tries += 1
        x, y = rnd.uniform(-27, 26.5), rnd.uniform(-15.5, 14.5)
        if free(x, y, r): P(name, round(x * 2) / 2, round(y * 2) / 2 - 0.4); k += 1
P('Anim_Wisp', 2.5, 11.0); P('Anim_Wisp', 23.5, -9.0)

# ground decor: grass tufts, ghost bells near the shrine and forest, roots and leaf litter under trees
for (x, y), t in ground.items():
    if canopy(x, y) or mat[(x, y)] != 'grass' or t.startswith('Kingdom_CobbleToGrass') or t.startswith('Kingdom_DirtToGrass'): continue
    r = h(x, y, 11) % 100
    if r < 7: decor[(x, y)] = f'Kingdom_Tuft{r % 3}'
    elif r < 9 and (x < -14 or y > 8): decor[(x, y)] = f'Kingdom_GhostBells{r % 2}'
for p in props:
    if p['name'].startswith('Tree_'):
        cx, cy = int(p['x'] // 1), int((p['y'] + 0.5) // 1)
        for (dx, dy, t) in ((-1, 0, 'Kingdom_Roots'), (1, 0, 'Kingdom_Leaves'), (0, 1, 'Kingdom_Leaves')):
            c = (cx + dx, cy + dy)
            if mat.get(c) == 'grass' and not canopy(*c) and h(*c, 13) % 3: decor[c] = t

# ---------------------------------------------------------------- self-checks: encounter box clear, streets connected
def check(entries):
    encounter_box_clear(props, entries)
    for y in range(-3, 4):
        for x in range(-6, 7): assert mat[(x, y)] == 'cobble', (x, y)
    for y in range(-22, 6): assert mat[(0, y)] == 'cobble', ('street', y)   # courtyard, main street and plaza connect

if __name__ == '__main__':
    kdir, ddir, out = sys.argv[1:4]
    entries, images = load_entries(kdir, 'kingdom_manifest.json', ddir)
    maps = [('Ground', ground), ('GroundDecor', decor), ('WallsBack', walls_back), ('WallsFront', walls_front)]
    miss = missing(entries, [m for _, m in maps], props); assert not miss, miss
    check(entries)
    export(out, maps, props, ('Kingdom', X0, WALL_TOP, X1, Y1))
    if len(sys.argv) > 4: preview(sys.argv[4], entries, images, [ground, decor, walls_back], props, [walls_front], (X0, WALL_TOP - 1, X1, Y1))
    print('props', len(props), 'lights', sum(p['name'] in ('Lamp_Post', 'Shrine_Wayside', 'Tree_Twisted', 'Mushrooms_Glow', 'Anim_Wisp') for p in props),
          'cells', {k: len(v) for k, v in maps})
