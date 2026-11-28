# Room compositions A-F for the Castle Ruins dungeon: one walkable map, auto-tiled walls, JSON for Unity + lit previews.
import json, os, sys
from dun_props import *

E4 = ['N', 'E', 'S', 'W']
def wt_name(edges, corners):
    return 'WT_' + (''.join(e for e in E4 if e in edges) or 'X') + ('_' + '_'.join(sorted(corners)) if corners else '')

class Map:
    def __init__(s):
        s.floor = set(); s.ground = {}; s.decor = {}; s.ao = {}; s.glow = {}
        s.props = []; s.faces = {}; s.face_override = {}; s.rooms = {}
    def rect(s, x0, y0, x1, y1):
        for y in range(y0, y1+1):
            for x in range(x0, x1+1): s.floor.add((x, y))
    def prop(s, name, gx, gy, **kw):
        s.props.append(dict(name=name, x=gx, y=gy, **kw))
    def face_piece(s, x, ytop, prefix, width):
        """Override `width` face columns starting at x for the wall above floor row ytop."""
        for i in range(width):
            for r, row in enumerate('ULM'[::-1]):
                pass
            s.face_override[(x+i, ytop)] = (prefix, i, width)

    # ---------------- auto walls
    def build_walls(s, rnd):
        F = s.floor
        for (x, y) in F:
            if (x, y-1) not in F:
                for k, row in enumerate('LMU'):
                    s.faces[(x, y-1-k)] = (row, x, y)
        s.wallsback, s.wallsfront = {}, {}
        for (cell, (row, x, ytop)) in s.faces.items():
            if (x, ytop) in s.face_override:
                prefix, i, width = s.face_override[(x, ytop)]
                s.wallsback[cell] = f'{prefix}_{row}{i}' if width > 1 else f'{prefix}_{row}'
            else:
                left = s.faces.get((x-1, cell[1])); right = s.faces.get((x+1, cell[1]))
                lf = left is not None and left[2] == ytop; rf = right is not None and right[2] == ytop
                if not lf: base = 'Face_EdgeL'
                elif not rf: base = 'Face_EdgeR'
                else:
                    key = s.plain_choice.get((x, ytop))
                    if key is None:
                        key = rnd.choice(['Face_Plain0', 'Face_Plain1', 'Face_Plain2', 'Face_Plain3', 'Face_Plain1', 'Face_Plain2'])
                        s.plain_choice[(x, ytop)] = key
                    base = key
                s.wallsback[cell] = f'{base}_{row}'
        O = F | set(s.faces)
        xs = [x for x, _ in O]; ys = [y for _, y in O]
        s.bounds = (min(xs)-2, min(ys)-2, max(xs)+2, max(ys)+2)
        bx0, by0, bx1, by1 = s.bounds
        s.void = {}
        for y in range(by0, by1+1):
            for x in range(bx0, bx1+1):
                if (x, y) in O: continue
                edges = {d for d, (dx, dy) in zip(E4, ((0, -1), (1, 0), (0, 1), (-1, 0))) if (x+dx, y+dy) in O}
                corners = set()
                for k, (dx, dy) in (('NE', (1, -1)), ('SE', (1, 1)), ('SW', (-1, 1)), ('NW', (-1, -1))):
                    if k[0] not in edges and k[1] not in edges and (x+dx, y+dy) in O: corners.add(k)
                if not edges and not corners: s.void[(x, y)] = 'WT_X'; continue
                (s.wallsfront if 'N' in edges else s.wallsback)[(x, y)] = wt_name(edges, corners)
        for (x, y) in F:   # wall-foot ambient occlusion
            if (x, y-1) in s.faces: s.ao[(x, y)] = 'Decal_AO_N'
            elif (x-1, y) not in F: s.ao[(x, y)] = 'Decal_AO_W'
            elif (x+1, y) not in F: s.ao[(x, y)] = 'Decal_AO_E'

    # ---------------- floors
    def paint_floor(s, x0, y0, x1, y1, rnd, std=('Floor_Std0', 'Floor_Std1', 'Floor_Std2', 'Floor_Std3', 'Floor_Detail0', 'Floor_Detail1'), weights=(3, 3, 3, 3, 1, 1)):
        for by in range(y0//2*2, y1+1, 2):
            for bx in range(x0//2*2, x1+1, 2):
                meta = rnd.choices(std, weights)[0]
                s.meta(bx, by, meta)
    def meta(s, bx, by, name):
        for j in range(2):
            for i in range(2):
                if (bx+i, by+j) in s.floor: s.ground[(bx+i, by+j)] = f'{name}_{j}{i}'
    def block(s, x, y, prefix, w, h):
        for j in range(h):
            for i in range(w): s.ground[(x+i, y+j)] = f'{prefix}_{j}{i}'
    def frame(s, x0, y0, x1, y1, prefix='Floor_Border'):
        for y in range(y0, y1+1):
            for x in range(x0, x1+1):
                v = 'T' if y == y0 else ('B' if y == y1 else '')
                if y0 < y < y1 and x0 < x < x1:   # frame interior: engraved slabs in a checker of plain ones
                    s.ground[(x, y)] = ['Floor_Engraved_eye', 'Floor_Deco0', 'Floor_Engraved_moon', 'Floor_Deco1'][((x-x0)+(y-y0)*2) % 4] if (x+y) % 2 else 'Floor_Border_C'
                    continue
                h = 'L' if x == x0 else ('R' if x == x1 else '')
                k = (v + h) or ('T' if False else '')
                if not k: k = 'C'
                elif k in ('T', 'B', 'L', 'R'): pass
                s.ground[(x, y)] = f'{prefix}_{k}'
    def wear(s, cx, cy, kind):
        bx, by = cx//2*2, cy//2*2
        s.meta(bx, by, f'Floor_{kind}{(cx+cy) % 2}')

def place_torch(m, x, ytop):
    m.prop('Anim_Torch', x+0.5, ytop-1.85)
def place_banner(m, x, ytop, torn=False):
    m.prop('Banner_Torn' if torn else 'Banner_Crimson', x+0.5, ytop-2.0)

def build_map():
    m = Map(); m.plain_choice = {}; rnd = random.Random(2026)
    R = {'A': (1, 6, 28, 11), 'B': (31, 3, 52, 16), 'C': (55, 3, 76, 16), 'D': (79, 3, 100, 16), 'E': (103, 3, 124, 16), 'F': (127, 3, 146, 16)}
    m.rooms = R
    for (x0, y0, x1, y1) in R.values(): m.rect(x0, y0, x1, y1)
    for x0 in (29, 53, 77, 101, 125): m.rect(x0, 8, x0+1, 10)          # passages between rooms

    # ================= ROOM A: exploration corridor =================
    x0, y0, x1, y1 = R['A']
    for x in range(x0+3, x1-1, 6): m.face_piece(x, y0, 'Face_Pilaster', 1)
    for x in (x0+6, x0+18): m.face_piece(x, y0, 'Face_Alcove', 1)
    m.face_piece(x0+11, y0, 'Face_Collapsed', 1); m.face_piece(x0+12, y0, 'Face_Cracked0', 1)
    m.face_piece(x0+22, y0, 'Face_Mossy0', 1); m.face_piece(x0+23, y0, 'Face_Mossy1', 1)
    m.paint_floor(x0, y0, x1, y1, rnd)
    m.paint_floor(29, 8, 30, 10, rnd)
    for (cx, cy, k) in ((x0+11, y0, 'Rubble'), (x0+13, y0+1, 'Broken'), (x0+10, y0+2, 'Cracked'), (x0+22, y0+1, 'Wet'), (x0+24, y0+3, 'Moss'), (x0+2, y0+4, 'Cracked')):
        m.wear(cx, cy, k)
    for x in (x0+9, x0+15, x0+21, x0+27): place_torch(m, x, y0) if x < x1 else None
    place_banner(m, x0+1, y0); place_banner(m, x0+14, y0, torn=True)
    m.prop('Rubble_Mound', x0+11.5, y0+1.0)
    m.prop('Skeleton_Sitting', x0+13.6, y0+0.6); m.prop('Torch_Unlit', x0+12.5, y0-1.8)
    m.prop('Web_CornerL', x0+0.5, y0-0.5 - 2); m.prop('Roots0', x0+23.5, y0-2.6)
    for (x, y, d) in ((x0+5, y0+4, 'Decal_Crack0'), (x0+17, y0+3, 'Decal_Rubble1'), (x0+25, y0+4, 'Decal_Puddle0'), (x0+8, y0+1, 'Decal_Bones0'), (x0+19, y0+5, 'Decal_Crack2')):
        m.decor[(x, y)] = d
    m.prop('Barrel', x0+3.5, y0+0.6); m.prop('Crate', x0+4.6, y0+0.7); m.prop('Barrel_Broken', x0+5.4, y0+1.5)
    m.prop('Pottery_Broken', x0+19.5, y0+0.8); m.prop('Urn', x0+20.5, y0+0.6)

    # ================= ROOM B: ancient chamber with pillars =================
    x0, y0, x1, y1 = R['B']; cxm = (x0+x1)//2
    m.face_piece(cxm-1, y0, 'Door_Open', 3)
    m.face_piece(cxm-5, y0, 'Face_Niche', 2); m.face_piece(cxm+3, y0, 'Face_Niche', 2)
    for x in (x0+2, x1-2): m.face_piece(x, y0, 'Face_Pilaster', 1)
    m.face_piece(x0+4, y0, 'Face_Relief', 1); m.face_piece(x1-4, y0, 'Face_Relief', 1)
    m.paint_floor(x0, y0, x1, y1, rnd)
    m.frame(cxm-4, y0+4, cxm+5, y0+10)
    for (cx, cy, k) in ((x1-2, y1-2, 'Rubble'), (x1-4, y1-1, 'Broken'), (x1-1, y1-4, 'Cracked'), (x0+1, y1-1, 'Moss')):
        m.wear(cx, cy, k)
    for px_ in (x0+3, x1-3):
        for py in (y0+3, y0+7, y0+11):
            if px_ == x1-3 and py == y0+11: m.prop('Pillar_BrokenB', px_+0.5, py+0.5)
            else: m.prop('Pillar_A', px_+0.5, py+0.5)
    m.prop('Rubble_Mound', x1-4.5, y1-1.2)
    for (px_, py) in ((cxm-4, y0+4), (cxm+5, y0+4), (cxm-4, y0+10), (cxm+5, y0+10)): m.prop('Column_Brazier', px_+0.5, py+0.5)
    m.prop('Statue_Sentinel', cxm-1.6, y0+0.55); m.prop('Statue_Sentinel', cxm+2.6, y0+0.55)
    for x in (x0+6, x1-6): place_torch(m, x, y0)
    place_banner(m, x0+1, y0); place_banner(m, x1-1, y0)
    m.prop('Web_CornerL', x0+0.5, y0-2.5); m.prop('Web_CornerR', x1+0.5, y0-2.5)
    m.prop('Armor_Pile', cxm+0.5, y1-1.5); m.prop('Skeleton_Lying', cxm-2.0, y1-1.0)
    for (x, y, d) in ((cxm, y1-2, 'Decal_Blood0'), (x0+5, y0+12, 'Decal_Crack1'), (x1-6, y0+2, 'Decal_Rubble0'), (cxm+7, y1-1, 'Decal_Bones1')):
        m.decor[(x, y)] = d

    # ================= ROOM C: forgotten library =================
    x0, y0, x1, y1 = R['C']
    m.face_piece(x0+10, y0, 'Face_Window', 1); m.face_piece(x0+11, y0, 'Face_Window', 1)
    m.paint_floor(x0, y0, x1, y1, rnd, std=('Floor_Detail0', 'Floor_Detail1', 'Floor_Std1', 'Floor_Std3'), weights=(3, 3, 1, 1))
    m.frame(x0+3, y0+6, x1-3, y0+8)   # carved runner down the reading hall
    shelves = [x0+1, x0+3, x0+6, x0+14, x0+17, x0+19]
    for k, x in enumerate(shelves): m.prop('Bookshelf_Ruined' if k in (2, 4) else 'Bookshelf', x+1.0, y0+0.55)
    m.prop('Cabinet', x0+0.5, y0+5.5); m.prop('Cabinet_Open', x0+0.5, y0+8.5); m.prop('Cabinet', x1+0.5, y0+6.5)
    m.prop('Anim_Candelabra', x0+9.5, y0+0.7); m.prop('Anim_Candelabra', x0+12.5, y0+0.7)
    for (dx, dy) in ((x0+4, y0+4), (x0+15, y0+4), (x0+4, y0+9), (x0+15, y0+9)):
        m.prop('Chair', dx+1.0, dy-0.35); m.prop('Desk', dx+1.0, dy+0.5)
    m.prop('Chair_Toppled', x0+16.2, y0+11.2)
    m.prop('Skeleton_Sitting', x0+6.6, y0+9.6)
    m.prop('Cursed_Tome', x0+11.0, y0+7.5)
    m.prop('Book_Open', x0+8.5, y0+12.5); m.prop('Scroll', x0+13.5, y0+12.2); m.prop('Book_Open', x0+18.5, y0+7.2)
    for (x, y, d) in ((x0+9, y0+11, 'Decal_Papers0'), (x0+14, y0+5, 'Decal_Papers1'), (x0+18, y0+10, 'Decal_Papers0'), (x0+3, y0+12, 'Decal_Papers1'), (x0+12, y1-1, 'Decal_Crack0')):
        m.decor[(x, y)] = d
    m.prop('Web_CornerL', x0+0.5, y0-2.5); m.prop('Web_CornerR', x1+0.5, y0-2.5); m.prop('Web_Hanging', x0+16.5, y0-1.5)
    m.prop('Table', x0+11.0, y1-1.4); m.prop('Anim_Candles', x0+10.5, y1-1.0)
    m.prop('Crate_Stack', x1-0.5, y1-0.4); m.prop('Crate_Broken', x1-1.6, y1-0.2)

    # ================= ROOM D: burial chamber =================
    x0, y0, x1, y1 = R['D']
    m.face_piece(x0+3, y0, 'Face_Ossuary', 2); m.face_piece(x1-4, y0, 'Face_Ossuary', 2)
    m.face_piece(x0+8, y0, 'Face_Niche', 2); m.face_piece(x1-9, y0, 'Face_Niche', 2)
    m.face_piece(x0+10, y0, 'Face_Mossy1', 1); m.face_piece(x0+11, y0, 'Face_Alcove', 1)
    m.paint_floor(x0, y0, x1, y1, rnd)
    for (cx, cy, k) in ((x0+1, y1-1, 'Wet'), (x0+2, y1-3, 'Moss'), (x1-1, y0+1, 'Moss'), (x0+11, y0+7, 'Dark'), (x1-2, y1-1, 'Damaged')):
        m.wear(cx, cy, k)
    for row, sy in enumerate((y0+4, y0+9)):
        for k, sx in enumerate((x0+3, x0+9, x1-12, x1-6)):
            nm = 'Sarcophagus_Broken' if (row, k) in ((0, 2), (1, 0)) else 'Sarcophagus'
            m.prop(nm, sx+1.0, sy+0.6)
            m.prop('Anim_Candles', sx-0.4, sy+1.5) if (row+k) % 2 == 0 else None
    for y in (y0+3, y0+7): m.prop('Coffin_Open' if y == y0+7 else 'Coffin', x0+0.5, y+1.2)
    m.prop('Coffin', x1+0.5, y0+4.2); m.prop('Coffin_Open', x1+0.5, y0+8.2)
    m.prop('Cage_Skeleton', x1-1.0, y1-0.4)
    m.prop('Skull_Pile', x0+6.5, y0+0.8); m.prop('Skull_Pile', x1-6.5, y0+0.8)
    for (x, y) in ((x0+1, y0+0.6), (x0+2, y0+0.5), (x1-2, y0+0.6), (x0+15, y0+0.6)): m.prop('Urn' if x % 2 else 'Jar', x+0.5, y)
    m.prop('Tombstone0', x0+12.5, y1-0.6); m.prop('Tombstone2', x0+14.5, y1-0.5)
    for (x, y, d) in ((x0+7, y0+7, 'Decal_Bones0'), (x0+15, y0+12, 'Decal_Bones1'), (x0+11, y0+3, 'Decal_Crack1'), (x0+4, y1-1, 'Decal_Puddle1'), (x0+18, y0+8, 'Decal_Bones0'), (x0+10, y0+12, 'Decal_Soot')):
        m.decor[(x, y)] = d
    for x in (x0+6, x1-7): place_torch(m, x, y0)
    m.prop('Web_CornerL', x0+0.5, y0-2.5); m.prop('Web_CornerR', x1+0.5, y0-2.5); m.prop('Roots1', x0+10.5, y0-2.6)
    m.prop('Chain_Wall14', x0+13.5, y0-1.6)

    # ================= ROOM E: magical ritual chamber =================
    x0, y0, x1, y1 = R['E']; cxm = (x0+x1)//2
    m.face_piece(cxm-1, y0, 'Face_Relief', 1); m.face_piece(cxm+2, y0, 'Face_Relief', 1)
    m.face_piece(cxm, y0, 'Face_Window', 1); m.face_piece(cxm+1, y0, 'Face_Window', 1)
    m.face_piece(x0+3, y0, 'Face_Alcove', 1); m.face_piece(x1-3, y0, 'Face_Alcove', 1)
    m.paint_floor(x0, y0, x1, y1, rnd, std=('Floor_Std0', 'Floor_Std1', 'Floor_Dark0', 'Floor_Dark1', 'Floor_Cracked0'), weights=(3, 3, 1, 1, 1))
    cy_ = y0+6
    m.frame(cxm-3, cy_-1, cxm+4, cy_+4)
    m.block(cxm-1, cy_, 'Floor_MagicCircle', 4, 4)
    for (x, y) in ((cxm-1, cy_-1), (cxm+2, cy_-1)): pass
    for k, (x, y) in enumerate(((cxm-4, cy_-2), (cxm+5, cy_-2), (cxm-4, cy_+5), (cxm+5, cy_+5))):
        m.prop('Crystal_Violet' if k % 3 == 0 else 'Crystal_Shards', x+0.5, y+0.5)
    m.prop('Dais', cxm+1.0, y0+1.2); m.prop('Altar', cxm+1.0, y0+1.3)
    m.prop('Cursed_Idol', cxm-3.5, y0+0.6); m.prop('Cursed_Chalice', cxm+5.5, y0+0.8)
    m.prop('Anim_EnergyOrb', cxm+1.0, cy_+1.6)
    m.prop('Magic_Seal', x0+3.5, y1-2.5)
    for (x, y, d) in ((cxm-2, cy_+5, 'Decal_Rune0'), (cxm+4, cy_+5, 'Decal_Rune1'), (cxm-3, cy_+2, 'Decal_Rune2'), (cxm+5, cy_+1, 'Decal_Rune3'),
                      (cxm+1, cy_+6, 'Decal_Blood1'), (x1-3, y1-1, 'Decal_Crack2'), (x0+8, y0+3, 'Decal_Soot')):
        m.decor[(x, y)] = d
    m.prop('Skeleton_Lying', cxm+1.0, cy_+6.2)
    m.prop('Chain_Wall8', x0+6.5, y0-1.4); m.prop('Chain_Wall14', x1-6.5, y0-1.6)
    place_banner(m, x0+1, y0, torn=True); place_banner(m, x1-1, y0, torn=True)
    m.prop('Anim_Candles', x0+2.5, y0+0.7); m.prop('Anim_Candles', x1-1.5, y0+0.7)
    m.prop('Crystal_Cyan', x1-1.5, y1-0.5); m.prop('Crystal_Shards', x0+1.5, y0+6.5)

    # ================= ROOM F: portal chamber =================
    x0, y0, x1, y1 = R['F']; cxm = (x0+x1)//2
    for x in (x0+3, x1-3): m.face_piece(x, y0, 'Face_Pilaster', 1)
    m.face_piece(x0+6, y0, 'Face_Window', 1); m.face_piece(x1-6, y0, 'Face_Window', 1)
    m.paint_floor(x0, y0, x1, y1, rnd)
    m.frame(cxm-2, y0+3, cxm+3, y1)
    m.block(cxm-1, y0+8, 'Floor_Ritual', 4, 4)
    for y in (y0+4, y0+6): m.ground[(cxm-1, y)] = 'Floor_Engraved_eye'; m.ground[(cxm+2, y)] = 'Floor_Engraved_crown'
    m.prop('Portal_Arch', cxm+1.0, y0+1.4); m.prop('Anim_PortalSwirl', cxm+1.0, y0+1.4 - 0.25)
    for (x, y) in ((cxm-3, y0+2), (cxm+4, y0+2)): m.prop('Column_Brazier', x+0.5, y+0.5)
    for (x, y) in ((cxm-4, y0+6), (cxm+5, y0+6), (cxm-4, y0+10), (cxm+5, y0+10)): m.prop('Statue_Mourner', x+0.5, y+0.5)
    m.prop('Crystal_Cyan', x0+1.5, y0+1.6); m.prop('Crystal_Cyan', x1-0.5, y0+1.6); m.prop('Crystal_Shards', x1-1.5, y1-0.6)
    for x in (x0+1, x1-1): place_banner(m, x, y0)
    for x in (x0+9, x1-9): place_torch(m, x, y0)
    m.prop('Crest_Shield', cxm-4.5, y0-2.0); m.prop('Plaque_Gold', x1-4.5, y0-2.2)
    for (x, y, d) in ((x0+2, y1-2, 'Decal_Moss1'), (x1-2, y1-1, 'Decal_Crack1'), (x0+5, y0+12, 'Decal_Rubble2')):
        m.decor[(x, y)] = d
    m.build_walls(rnd)
    return m

# ---------------------------------------------------------------- export + preview
def sprite_lookup(man, sheets_dir):
    from PIL import Image
    L = {}
    for sh in man:
        if sh['name'] == 'Dungeon_Animated':
            frame0 = Image.open(os.path.join(sheets_dir, 'Dungeon_Animated_f0.png'))
            for e in sh['entries']: L[e['name']] = (e, frame0.crop((e['x'], e['y'], e['x']+e['w'], e['y']+e['h'])), None)
            continue
        art = Image.open(os.path.join(sheets_dir, f"{sh['name']}_art.png"))
        em = Image.open(os.path.join(sheets_dir, f"{sh['name']}_emissive.png")) if 'emissive' in sh['layers'] else None
        for e in sh['entries']:
            box = (e['x'], e['y'], e['x']+e['w'], e['y']+e['h'])
            L[e['name']] = (e, art.crop(box), em.crop(box) if em else None)
    return L

def to_cv(im):
    from PIL import Image
    inv = {tuple(RGB[i]): i for i in range(1, len(RGB))}
    c = Cv(im.width, im.height)
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a: c.a[y][x] = inv[(r, g, b)]
    return c

LIGHT_TINT = {'#ea7424': WARM_T, '#d88a2c': WARM_T, '#9a5fd6': VIO_T, '#52c7e0': CYAN_T}

def render(m, L, out_png, region=None, extra=()):
    bx0, by0, bx1, by1 = m.bounds if region is None else region
    W, H = (bx1-bx0+1)*16, (by1-by0+1)*16
    c = Cv(W, H, 1); emis = Cv(W, H)
    cache = {}
    def spr(name):
        if name not in cache:
            e, a, g = L[name]; cache[name] = (e, to_cv(a), to_cv(g) if g is not None else None)
        return cache[name]
    def tile(layer):
        for (x, y), nm in layer.items():
            if bx0 <= x <= bx1 and by0 <= y <= by1:
                e, a, g = spr(nm); c.stamp(a, (x-bx0)*16, (y-by0)*16)
                if g: emis.stamp(g, (x-bx0)*16, (y-by0)*16)
    def put(p):
        e, a, g = spr(p['name'])
        px_ = round((p['x']-bx0)*16 - e['pivot'][0]); py_ = round((p['y']-by0)*16 - (e['h'] - e['pivot'][1]))
        c.stamp(a, px_, py_)
        if g: emis.stamp(g, px_, py_)
        if e.get('kind') == 'anim': emis.stamp(a, px_, py_)
    tile(m.void); tile(m.ground); tile(m.ao); tile(m.decor)
    props = list(m.props) + list(extra)
    layer_of = lambda p: p.get('layer') or spr(p['name'])[0].get('layer', 'Default')
    for p in props:
        if layer_of(p) == 'GroundDecor': put(p)
    for p in props:   # shadows
        e = spr(p['name'])[0]
        if e.get('shadow') and layer_of(p) == 'Default':
            se, sa, _ = spr(e['shadow'])
            c.stamp(sa, round((p['x']-bx0)*16 - se['w']/2), round((p['y']-by0)*16 + e['pivot'][1] - 2 - se['h']/2))
    tile(m.wallsback)
    for p in sorted([p for p in props if layer_of(p) == 'WallsBack'], key=lambda p: p['y']): put(p)
    for p in sorted([p for p in props if layer_of(p) == 'Default'], key=lambda p: p['y']): put(p)
    tile(m.wallsfront)
    for p in props:
        if layer_of(p) == 'Foreground': put(p)
    # lighting: night ambient one step down, then banded light pools, then emissive on top
    for p in props:
        e = spr(p['name'])[0]; lt = e.get('light')
        if not lt: continue
        lx = (p['x']-bx0)*16; ly = (p['y']-by0)*16 - (lt['y'] - e['pivot'][1])
        light_pool(c, lx, ly, 0, lt['radius']*16*0.85, LIGHT_TINT.get(lt['color'], WARM_T), gain=lt['intensity'], ey=0.75, soft=True)
    c.stamp(emis, 0, 0)
    c.save(out_png)
    return c

def export(m, path):
    def cells(d): return [[x, y, n] for (x, y), n in sorted(d.items())]
    data = dict(bounds=m.bounds, rooms={k: list(v) for k, v in m.rooms.items()},
                tilemaps=dict(Void=cells(m.void), Ground=cells(m.ground), GroundAO=cells(m.ao), GroundDecor=cells(m.decor),
                              WallsBack=cells(m.wallsback), WallsFront=cells(m.wallsfront)),
                props=m.props, spawn=[4.5, 8.5])
    json.dump(data, open(path, 'w'), indent=0)

# ---------------------------------------------------------------- M10.2: GameScene arena (origin-centred)
# DungeonRoomManager spawns encounters at world (0,0) + offsets (max |x| 5.5, |y| 3); the player starts at (0,0).
# World = (gx, -gy), so floor cells x -12..11, gy -7..6 span world x -12..12, y -7..7.
ARENA_CLEAR = (-7, -4, 6, 3)   # grid cells kept free of solid props (covers every spawn offset + margin)

def build_arena():
    m = Map(); m.plain_choice = {}; rnd = random.Random(7)
    x0, y0, x1, y1 = -12, -7, 11, 6
    m.rooms = {'Arena': (x0, y0, x1, y1)}
    m.rect(x0, y0, x1, y1)
    for x, piece, w in ((-11, 'Face_Alcove', 1), (10, 'Face_Alcove', 1), (-9, 'Face_Pilaster', 1), (8, 'Face_Pilaster', 1),
                        (-7, 'Face_Relief', 1), (6, 'Face_Relief', 1), (-5, 'Face_Niche', 2), (3, 'Face_Niche', 2), (-1, 'Door_Open', 3)):
        m.face_piece(x, y0, piece, w)
    m.paint_floor(x0, y0, x1, y1, rnd)
    for (cx, cy, k) in ((x0+1, y1-1, 'Moss'), (x0+2, y1-3, 'Cracked'), (x1-2, y1-1, 'Rubble'), (x1-4, y1-1, 'Broken'), (x1-1, y1-4, 'Cracked'),
                        (x1-1, y0+1, 'Moss'), (x0+1, y0+2, 'Wet'), (4, y1-1, 'Damaged')):
        m.wear(cx, cy, k)
    m.frame(-6, -4, 5, 3)
    m.block(-2, -2, 'Floor_Ritual', 4, 4)
    for px_ in (-11, 10):                      # colonnades, outside the combat zone
        for py in (-4, 0, 4):
            m.prop('Pillar_BrokenB' if (px_, py) == (10, 4) else 'Pillar_A', px_+0.5, py+0.5)
    for (px_, py) in ((-8, -5), (7, -5), (-8, 4), (7, 4)): m.prop('Column_Brazier', px_+0.5, py+0.5)
    m.prop('Statue_Sentinel', -1.6, y0+0.55); m.prop('Statue_Sentinel', 2.6, y0+0.55)
    for x in (-9, 8): place_torch(m, x, y0)
    for x in (-6, 5): place_banner(m, x, y0)
    m.prop('Web_CornerL', x0+0.5, y0-2.5); m.prop('Web_CornerR', x1+0.5, y0-2.5); m.prop('Roots0', 7.5, y0-2.6)
    m.prop('Rubble_Mound', x1-1.5, y1-0.9)
    m.prop('Barrel', x0+0.6, y1-0.4); m.prop('Crate', x0+1.7, y1-0.3); m.prop('Barrel_Broken', x0+2.6, y1+0.3)
    m.prop('Skeleton_Lying', -3.0, y1-0.6); m.prop('Armor_Shield', 3.6, y1-0.4)
    # freestanding gothic arch on the south side (outside the combat zone): posts Y-sort, the top is Foreground
    m.prop('Arch_PostL', -0.5, y1-0.5); m.prop('Arch_PostR', 1.5, y1-0.5); m.prop('Arch_Top', 0.5, y1-0.5-2.25)
    m.prop('Urn', x0+0.5, y0+0.6); m.prop('Jar', x1+0.5, y0+0.6)
    for (x, y, d) in ((-8, 5, 'Decal_Bones0'), (7, -2, 'Decal_Crack1'), (-7, 1, 'Decal_Crack0'), (6, 5, 'Decal_Rubble1'), (-10, -6, 'Decal_Puddle0'), (1, 5, 'Decal_Blood0')):
        m.decor[(x, y)] = d
    m.build_walls(rnd)
    return m

def check_arena(m, L):
    """Fail the build if a solid prop footprint touches the clear zone, or a spawn point is not open floor."""
    cx0, cy0, cx1, cy1 = ARENA_CLEAR
    for p in m.props:
        e = L[p['name']][0]
        if not e.get('collider') or e.get('layer', 'Default') != 'Default': continue
        w = e['collider'][0] / 16
        left, right = p['x'] - w/2, p['x'] + w/2
        top_gy, bot_gy = p['y'] + e['pivot'][1]/16 - e['collider'][1]/16, p['y'] + e['pivot'][1]/16
        assert right <= cx0 or left >= cx1+1 or bot_gy <= cy0 or top_gy >= cy1+1, f"solid prop {p['name']} inside the combat zone"
    for (wx, wy) in ((0, 0), (5.5, -2), (4.5, 1.5), (5, 0), (5.5, 0), (-2.5, 1.5), (2.5, 1.5), (0, 3)):
        cell = (math.floor(wx), math.floor(-wy) if -wy != math.floor(-wy) else int(-wy))
        assert cell in m.floor, f'spawn {wx},{wy} not on floor'
