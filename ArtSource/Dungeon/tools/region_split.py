# Split a Sequence 5 region build into per-layer PNGs for the native .aseprite sources (one image per Aseprite layer,
# one image per frame for animated sheets). Usage: python region_split.py <build_dir> <manifest.json> <out_dir>
import json, os, shutil, sys
from PIL import Image

VILLAGE = ('Fountain', 'Shrine', 'King_Statue', 'Well', 'Market', 'Cart', 'Lamp', 'Signpost', 'Fence')
CRYPT_GROUND = {'slab': 'slabs', 'slab_var': 'slabs', 'earth': 'earth', 'decal': 'decals', 'face': 'walls', 'face_piece': 'wall_pieces'}

def layer(sheet, e):
    n, g = e['name'], e.get('group', '')
    if sheet == 'Kingdom_Ground':
        if g in ('cobble', 'cobble_var'): return 'cobble'
        if g in ('grass', 'dirt'): return 'grass_dirt'
        if g == 'decal': return 'decals'
        if g.startswith('castle'): return 'castle'
        if g == 'canopy': return 'forest_edge'
        return 'transitions'
    if sheet == 'Kingdom_Structures':
        if n.startswith(('House_', 'Castle_')): return 'buildings'
        return 'royal_village' if n.startswith(VILLAGE) else 'nature'
    if sheet == 'Crypt_Ground': return CRYPT_GROUND.get(g, 'transitions')
    if sheet == 'Crypt_Props': return 'bones_relics' if n.startswith(('Bone_', 'Reliquary', 'Angel_')) else 'burial'
    if sheet == 'Forest_Ground': return {'floor': 'floor', 'path': 'path', 'bog': 'bog', 'decal': 'decals', 'bridge': 'bridge', 'canopy': 'forest_edge'}.get(g, 'transitions')
    if sheet == 'Forest_Flora': return 'trees' if n.startswith(('Willow_', 'Tree_', 'Fallen_', 'Stump')) else ('stones_shrine' if n.startswith(('Standing_', 'Weeping_')) else 'undergrowth')
    if sheet == 'Sanctum_Ground': return {'flag': 'flagstones', 'flag_var': 'flagstones', 'water': 'water', 'mosaic': 'mosaic', 'decal': 'decals', 'face': 'walls', 'face_piece': 'windows_organ'}.get(g, 'transitions')
    if sheet == 'Sanctum_Props': return 'architecture' if n.startswith(('Cathedral_', 'Saint_', 'Sunken_', 'Font')) else 'furnishings_flood'
    if sheet == 'Throne_Ground': return {'obsidian': 'obsidian', 'obsidian_var': 'obsidian', 'marble': 'marble', 'abyss': 'abyss', 'carpet': 'carpet', 'decal': 'decals', 'face': 'walls', 'face_piece': 'window_rift'}.get(g, 'transitions')
    if sheet == 'Throne_Props': return 'throne' if n.startswith(('Shattered_', 'Crown_')) else 'marble'
    return 'art'

def main(src, manifest, dst):
    os.makedirs(dst, exist_ok=True); out = {}
    for sh in json.load(open(os.path.join(src, manifest))):
        name = sh['name']
        if sh.get('frames', 1) > 1:                                     # animated: one PNG per frame (and glow per frame)
            fw = sh.get('frameWidth') or sh['w']
            strip = os.path.join(src, f'{name}_art.png')
            for f in range(sh['frames']):
                if os.path.exists(strip):
                    for kind, suffix in (('art', ''), ('emissive', '_glow')):
                        p = os.path.join(src, f'{name}_{kind}.png')
                        if os.path.exists(p): Image.open(p).crop((f * fw, 0, (f + 1) * fw, sh['h'])).save(os.path.join(dst, f'{name}_f{f}{suffix}.png'))
                else: shutil.copy(os.path.join(src, f'{name}_f{f}.png'), os.path.join(dst, f'{name}_f{f}.png'))
            out[name] = ['frames']; continue
        art = Image.open(os.path.join(src, f'{name}_art.png')).convert('RGBA')
        layers = {}
        for e in sh['entries']:
            L = layers.setdefault(layer(name, e), Image.new('RGBA', art.size))
            box = (e['x'], e['y'], e['x'] + e['w'], e['y'] + e['h'])
            L.paste(art.crop(box), box[:2])
        emis = os.path.join(src, f'{name}_emissive.png')
        if os.path.exists(emis): layers['glow'] = Image.open(emis).convert('RGBA')
        for k, im in layers.items(): im.save(os.path.join(dst, f'{name}__{k}.png'))
        out[name] = list(layers)
    shutil.copy(os.path.join(src, manifest), dst)
    return out

if __name__ == '__main__':
    print(main(*sys.argv[1:4]))
