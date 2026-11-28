import json, os, sys
from dun_rooms import *
out = sys.argv[1]; os.makedirs(out, exist_ok=True)
man = build_tilesets(out) + build_props(out)
json.dump(man, open(os.path.join(out, 'dungeon_manifest.json'), 'w'), indent=0)
L = sprite_lookup(man, out)
names = {e['name'] for sh in man for e in sh['entries']}
m = build_map()
missing = sorted({n for d in (m.void, m.ground, m.ao, m.decor, m.wallsback, m.wallsfront) for n in d.values() if n not in names} | {p['name'] for p in m.props if p['name'] not in names})
print('missing:', missing)
export(m, os.path.join(out, 'dungeon_rooms.json'))
hero = {'name': 'Hero', 'x': 4.5, 'y': 8.5}
os.makedirs(os.path.join(out, 'rooms'), exist_ok=True)
for k, (x0, y0, x1, y1) in m.rooms.items():
    render(m, L, os.path.join(out, 'rooms', f'Room_{k}.png'), region=(x0-1, y0-5, x1+1, y1+1))
render(m, L, os.path.join(out, 'rooms', 'Map_Full.png'))
print('ok', len(m.props), 'props')
a = build_arena(); check_arena(a, L)
export(a, os.path.join(out, 'dungeon_arena.json'))
render(a, L, os.path.join(out, 'rooms', 'Arena.png'))
print('arena ok', len(a.props))
