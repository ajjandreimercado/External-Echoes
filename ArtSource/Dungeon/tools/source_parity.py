# Verify a native .aseprite source reproduces the shipped Unity PNGs pixel for pixel (art + _Glow composited).
# Usage: python source_parity.py <file.aseprite> <unity_sheet.png> [frame_width]
# Animated sheets: frame f of the source must equal column f of the Unity strip.
import sys
from PIL import Image
from eepal import load_aseprite, RGB

def parity(src, png, fw=None):
    frames = load_aseprite(src)
    art = Image.open(png).convert('RGBA')
    glow_path = png[:-4] + '_Glow.png'
    try: art.alpha_composite(Image.open(glow_path).convert('RGBA'))
    except FileNotFoundError: pass
    bad = 0
    for f, cv in enumerate(frames):
        ox = f * fw if fw else 0
        for y in range(cv.h):
            for x in range(cv.w):
                v = cv.get(x, y); r, g, b, a = art.getpixel((ox + x, y))
                want = None if a == 0 else (r, g, b)
                have = None if v is None else RGB[v]
                if want != have: bad += 1
    return len(frames), bad

if __name__ == '__main__':
    n, bad = parity(sys.argv[1], sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else None)
    print(f'{sys.argv[1].split("/")[-1]}: {n} frame(s), {bad} mismatched pixels')
    sys.exit(1 if bad else 0)
