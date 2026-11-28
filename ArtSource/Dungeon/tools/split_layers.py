import json, os, sys, shutil
from PIL import Image
src, dst = sys.argv[1], sys.argv[2]; os.makedirs(dst, exist_ok=True)
man = json.load(open(os.path.join(src, 'dungeon_manifest.json')))
def rule(sheet, e):
    n = e['name']; g = e.get('group', ''); cat = e.get('category', '')
    if sheet == 'Dungeon_Floor':
        if n.startswith(('Floor_Std', 'Floor_Detail')): return 'standard'
        if n.startswith(('Floor_Deco', 'Floor_Engraved', 'Floor_Border')): return 'decorative'
        if n.startswith(('Floor_ToEarth', 'Floor_EarthIsle', 'Floor_Earth')): return 'transitions'
        if n.startswith(('Floor_Ritual', 'Floor_MagicCircle')): return 'ritual'
        return 'wear'
    if sheet == 'Dungeon_Walls':
        if n.startswith('WT_'): return 'wall_tops'
        if n.startswith(('Door_', 'Face_Ossuary', 'Face_Niche')): return 'doors_pieces'
        if n.startswith(('Face_Plain', 'Face_Edge')): return 'faces_plain'
        return 'faces_special'
    if sheet == 'Dungeon_Decals':
        if 'Rune' in n: return 'arcane'
        if any(k in n for k in ('Moss', 'Puddle')): return 'organic'
        if 'AO' in n: return 'occlusion'
        return 'damage_story'
    if sheet == 'Dungeon_Architecture':
        if n.startswith(('Pillar', 'Column')): return 'pillars'
        if n.startswith(('Arch', 'Portal')): return 'arches'
        return 'structures'
    if sheet == 'Dungeon_Props': return cat or 'misc'
out = {}
for sh in man:
    if sh['name'] == 'Dungeon_Animated':
        for f in range(4): shutil.copy(os.path.join(src, f'Dungeon_Animated_f{f}.png'), os.path.join(dst, f'Dungeon_Animated_f{f}.png'))
        out[sh['name']] = {'w': sh['w'], 'h': sh['h'], 'frames': 4}
        continue
    art = Image.open(os.path.join(src, f"{sh['name']}_art.png")); layers = {}
    for e in sh['entries']:
        l = rule(sh['name'], e)
        if l not in layers: layers[l] = Image.new('RGBA', art.size, (0, 0, 0, 0))
        box = (e['x'], e['y'], e['x']+e['w'], e['y']+e['h']); layers[l].paste(art.crop(box), box[:2])
    order = []
    for l, im in layers.items():
        im.save(os.path.join(dst, f"{sh['name']}__{l}.png")); order.append(l)
    if 'emissive' in sh['layers']:
        em = Image.open(os.path.join(src, f"{sh['name']}_emissive.png"))
        if em.getbbox(): em.save(os.path.join(dst, f"{sh['name']}__glow.png")); order.append('glow')
    out[sh['name']] = {'w': sh['w'], 'h': sh['h'], 'layers': order}
json.dump(out, open(os.path.join(dst, 'layers.json'), 'w'), indent=1)
shutil.copy(os.path.join(src, 'dungeon_manifest.json'), dst); shutil.copy(os.path.join(src, 'dungeon_rooms.json'), dst)
print(json.dumps(out))
