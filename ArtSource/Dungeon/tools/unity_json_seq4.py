# Append the Sequence 4 sheets (ambient, particles, portal) to dungeon_unity.json
import json, sys
seq4, target = sys.argv[1], sys.argv[2]
data = json.load(open(target)); man = json.load(open(seq4))
data['sheets'] = [s for s in data['sheets'] if s['name'] not in {m['name'] for m in man}]
for sh in man:
    ents = []
    for e in sh['entries']:
        lt = e.get('light') or {}; col = e.get('collider') or [0, 0]; piv = e.get('pivot') or [e['w']/2, e['h']/2]
        ms = e.get('frameMs', [])
        if sh['name'] == 'Dungeon_Ambient': ms = [150, 120, 170, 120]   # match the Aseprite frame timing
        ents.append(dict(name=e['name'], x=e['x'], y=e['y'], w=e['w'], h=e['h'], kind=e.get('kind', 'sprite'), px=piv[0], py=piv[1],
                         emissive=bool(e.get('emissive')), layer=e.get('layer', 'Default'), order=e.get('order', 0), tileCollider='none',
                         colW=col[0], colH=col[1], shadow=e.get('shadow', ''), lightColor=lt.get('color', ''), lightIntensity=lt.get('intensity', 0.0),
                         lightRadius=lt.get('radius', 0.0), lightY=lt.get('y', 0.0), frames=e.get('frames', 1), frameMs=ms))
    fw = sh.get('frameWidth') or (sh['w'] if sh.get('frames') else 0)
    data['sheets'].append(dict(name=sh['name'], frames=sh.get('frames', 1), frameWidth=fw, entries=ents))
json.dump(data, open(target, 'w'), separators=(',', ':'))
print([(s['name'], s['frames'], s['frameWidth'], len(s['entries'])) for s in data['sheets']])
