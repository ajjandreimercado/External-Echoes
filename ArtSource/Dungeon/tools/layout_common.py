# Shared helpers for Sequence 5 region layouts: material transitions, metatile naming, JSON export, unlit preview.
# Data coords: x right, y DOWN (Unity: cell (x, -y-1), prop (x, -y)).
import json, os
from PIL import Image

DIRS = {'n': (0, -1), 's': (0, 1), 'e': (1, 0), 'w': (-1, 0)}
DIAG = {'se': (1, 1), 'sw': (-1, 1), 'ne': (1, -1), 'nw': (-1, -1)}
ORTH_POS = {'s': 'T', 'n': 'B', 'e': 'L', 'w': 'R'}
DIAG_POS = {'se': 'TL', 'sw': 'TR', 'ne': 'BL', 'nw': 'BR'}

def h(x, y, s=0): return (x * 73856093 ^ y * 19349663 ^ s * 83492791) & 0xffff
def meta(name, x, y): return f'{name}_{y % 2}{x % 2}'

def close(mat, m, base):
    """`base` cells pinched by m on opposite or three orthogonal sides become m (concave corners get inner-corner tiles)."""
    changed = True
    while changed:
        changed = False
        for (x, y), v in list(mat.items()):
            if v != base: continue
            o = {k for k, (dx, dy) in DIRS.items() if mat.get((x + dx, y + dy)) == m}
            if len(o) >= 3 or {'n', 's'} <= o or {'e', 'w'} <= o:
                mat[(x, y)] = m; changed = True

def transition(mat, x, y, sets):
    """Ring tile for a base cell next to another material. sets: [(material, nine-slice set name)], first match wins."""
    for m, setname in sets:
        o = [k for k, (dx, dy) in DIRS.items() if mat.get((x + dx, y + dy)) == m]
        if len(o) == 2: return f"{setname}_I{''.join(sorted(o, key='nsew'.index)).upper()}"
        if o: return f'{setname}_{ORTH_POS[o[0]]}'
        d = [k for k, (dx, dy) in DIAG.items() if mat.get((x + dx, y + dy)) == m]
        if d: return f'{setname}_{DIAG_POS[d[0]]}'
    return None

def blocks(p, entries):
    """Collider footprint of a prop as a data rect (x0, y0, x1, y1), y down; None if it does not collide."""
    e = entries[p['name']]
    if not e['colW']: return None
    w, hgt = e['colW'] / 16, e['colH'] / 16
    return (p['x'] - w / 2, p['y'] + 0.5 - hgt, p['x'] + w / 2, p['y'] + 0.5)

def encounter_box_clear(props, entries, half=(6.2, 3.6)):
    for p in props:
        b = blocks(p, entries)
        if b and b[0] < half[0] and b[2] > -half[0] and b[1] < half[1] and b[3] > -half[1]: raise SystemExit(f'collider in encounter box: {p}')

def tm(name, cells): return dict(name=name, cells=[dict(x=x, y=y, t=t) for (x, y), t in sorted(cells.items())])

def export(path, tilemaps, props, room, spawn=(0.0, 0.0)):
    """tilemaps: [(Unity tilemap name, {cell: tile})]; room: (name, x0, y0, x1, y1)."""
    n, x0, y0, x1, y1 = room
    out = dict(tilemaps=[tm(k, v) for k, v in tilemaps], props=props, rooms=[dict(name=n, x0=x0, y0=y0, x1=x1, y1=y1)],
               spawnX=float(spawn[0]), spawnY=float(spawn[1]))
    json.dump(out, open(path, 'w'), separators=(',', ':'))

def load_entries(build_dir, manifest, ddir):
    """Sprites of a region build (manifest + <Sheet>_art.png) plus the Unity environment library in ddir."""
    entries, images = {}, {}
    for sh in json.load(open(os.path.join(build_dir, manifest))):
        img = os.path.join(build_dir, f"{sh['name']}_art.png")
        if not os.path.exists(img): img = os.path.join(build_dir, f"{sh['name']}_f0.png")
        images[sh['name']] = Image.open(img).convert('RGBA')
        for e in sh['entries']:
            piv = e.get('pivot') or [e['w'] / 2, e['h'] / 2]; col = e.get('collider') or [0, 0]
            entries[e['name']] = dict(sheet=sh['name'], x=e['x'], y=e['y'], w=e['w'], h=e['h'], px=piv[0], py=piv[1], layer=e.get('layer', 'Default'), colW=col[0], colH=col[1])
    root = os.path.normpath(os.path.join(ddir, '..', '..', '..', '..'))   # project root (ddir = <root>/Assets/Art/Sprites/Dungeon)
    for sh in json.load(open(os.path.join(ddir, 'dungeon_unity.json')))['sheets']:
        p = os.path.join(root, sh['dir'], f"{sh['name']}.png") if sh.get('dir') else os.path.join(ddir, f"{sh['name']}.png")
        if not os.path.exists(p): continue
        images.setdefault(sh['name'], Image.open(p).convert('RGBA'))
        for e in sh['entries']:
            entries.setdefault(e['name'], dict(sheet=sh['name'], x=e['x'], y=e['y'], w=e['w'], h=e['h'], px=e['px'], py=e['py'], layer=e['layer'], colW=e['colW'], colH=e['colH']))
    return entries, images

def missing(entries, tile_maps, props):
    return {t for cells in tile_maps for t in cells.values() if t not in entries} | {p['name'] for p in props if p['name'] not in entries}

def preview(path, entries, images, below, props, above, region):
    """Unlit composite for layout iteration only: `below` tile maps, then WallsBack props, Y-sorted props, `above` maps, FX."""
    x0, y0, x1, y1 = region
    W, H = (x1 - x0 + 1) * 16, (y1 - y0 + 1) * 16
    im = Image.new('RGBA', (W, H), (18, 12, 28, 255))
    def crop(n): e = entries[n]; return images[e['sheet']].crop((e['x'], e['y'], e['x'] + e['w'], e['y'] + e['h']))
    def tiles(cells):
        for (x, y), t in cells.items():
            if x0 <= x <= x1 and y0 <= y <= y1: im.alpha_composite(crop(t), ((x - x0) * 16, (y - y0) * 16))
    def sprite(p):
        e = entries[p['name']]; spr = crop(p['name'])
        left, top = round((p['x'] - x0) * 16 - e['px']), round((p['y'] - y0) * 16 - (e['h'] - e['py']))
        if -200 < left < W and -200 < top < H: im.paste(spr, (left, top), spr)
    for cells in below: tiles(cells)
    for p in sorted([p for p in props if entries[p['name']]['layer'] == 'WallsBack'], key=lambda p: p['y']): sprite(p)
    for p in sorted([p for p in props if entries[p['name']]['layer'] in ('Default', 'GroundDecor')], key=lambda p: (entries[p['name']]['layer'] != 'GroundDecor', p['y'])): sprite(p)
    for cells in above: tiles(cells)
    for p in [p for p in props if entries[p['name']]['layer'] in ('Foreground', 'FX')]: sprite(p)
    im.save(path)
