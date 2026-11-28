# Flatten manifest + rooms into one JsonUtility-friendly file for DungeonArtSetup.cs
import json, sys, os
src, dst = sys.argv[1], sys.argv[2]
man = json.load(open(os.path.join(src, 'dungeon_manifest.json')))
rooms = json.load(open(os.path.join(src, 'dungeon_rooms.json')))
sheets = []
for sh in man:
    ents = []
    for e in sh['entries']:
        lt = e.get('light') or {}
        col = e.get('collider') or [0, 0]
        piv = e.get('pivot') or [e['w']/2, e['h']/2]
        ents.append(dict(name=e['name'], x=e['x'], y=e['y'], w=e['w'], h=e['h'], kind=e.get('kind', 'sprite'),
                         px=piv[0], py=piv[1], emissive=bool(e.get('emissive')), layer=e.get('layer', 'Default'),
                         order=e.get('order', 0), tileCollider=e.get('tileCollider', 'none'), colW=col[0], colH=col[1],
                         shadow=e.get('shadow', ''), lightColor=lt.get('color', ''), lightIntensity=lt.get('intensity', 0.0),
                         lightRadius=lt.get('radius', 0.0), lightY=lt.get('y', 0.0), frames=e.get('frames', 1),
                         frameMs=e.get('frameMs', [])))
    sheets.append(dict(name=sh['name'], frames=sh.get('frames', 1), frameWidth=sh['w'] if sh.get('frames') else 0, entries=ents))
tms = [dict(name=k, cells=[dict(x=c[0], y=c[1], t=c[2]) for c in v]) for k, v in rooms['tilemaps'].items()]
props = [dict(name=p['name'], x=p['x'], y=p['y']) for p in rooms['props']]
rl = [dict(name=k, x0=v[0], y0=v[1], x1=v[2], y1=v[3]) for k, v in rooms['rooms'].items()]
json.dump(dict(sheets=sheets, tilemaps=tms, props=props, rooms=rl, spawnX=rooms['spawn'][0], spawnY=rooms['spawn'][1]),
          open(dst, 'w'), separators=(',', ':'))
print('props', len(props), 'tilemaps', [(t['name'], len(t['cells'])) for t in tms])
