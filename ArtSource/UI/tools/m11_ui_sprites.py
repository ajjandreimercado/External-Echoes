"""Generates Palette v2 pixel-art grids for M11 Main Menu UI sprites:
- TitleCrest (64x48): Moonlit Shattered Crown / Echo Sigil Crest
- MenuButtonFrame (48x16): Dark-gothic beveled button frame with antique gold trim
"""
import math
import os

OUT_DIR = os.path.join("ArtSource", "UI", "build", "m11")


def build_menu_button():
    w, h = 48, 16
    g = [["." for _ in range(w)] for _ in range(h)]
    for y in range(h):
        for x in range(w):
            # Chamfered corners (cut 1px at corners)
            if (x == 0 or x == w - 1) and (y == 0 or y == h - 1):
                continue
            # Outer 1px ink outline
            if x == 0 or x == w - 1 or y == 0 or y == h - 1:
                g[y][x] = "K"
            elif (x == 1 or x == w - 2) and (y == 1 or y == h - 2):
                g[y][x] = "K"
            # Inner antique gold trim border
            elif x == 1 or x == w - 2 or y == 1 or y == h - 2:
                g[y][x] = "g" if (y == 1 or x == 1) else "G"
            # Subtle inner shadow bevel
            elif x == 2 or x == w - 3 or y == 2 or y == h - 3:
                g[y][x] = "d" if (y == 2 or x == 2) else "b"
            else:
                g[y][x] = "n" if y < h // 2 else "b"
    # Corner gold rivets
    for cx, cy in ((3, 3), (w - 4, 3), (3, h - 4), (w - 4, h - 4)):
        g[cy][cx] = "g"
    return g


def build_title_crest():
    w, h = 64, 48
    g = [["." for _ in range(w)] for _ in range(h)]
    cx, cy = 31.5, 25.0

    # Outer spectral/lavender arcane ring
    for y in range(h):
        for x in range(w):
            dx, dy = x - cx, y - cy
            r = math.hypot(dx, dy)
            if 18.0 <= r <= 20.5:
                g[y][x] = "V" if dy < 0 else "v"
            elif 17.0 <= r < 18.0 or 20.5 < r <= 21.5:
                g[y][x] = "K"
            elif 13.0 <= r <= 15.0:
                g[y][x] = "q" if (abs(dx) < 6 or abs(dy) < 6) else "z"

    # Inner dark-indigo medallion backing
    for y in range(h):
        for x in range(w):
            r = math.hypot(x - cx, y - cy)
            if r < 13.0:
                g[y][x] = "b" if y > cy else "n"

    # Glowing Echo diamond core at center
    for y in range(h):
        for x in range(w):
            md = abs(x - cx) + abs(y - cy) * 1.15
            if md <= 3.2:
                g[y][x] = "Q"
            elif md <= 5.5:
                g[y][x] = "q"
            elif md <= 7.2:
                g[y][x] = "z"

    # Vertical spectral sword spire piercing the sigil
    for y in range(3, 45):
        if y < 9:
            g[y][31] = "Q"; g[y][32] = "Q"
            g[y][30] = "K"; g[y][33] = "K"
        elif y < 38:
            if abs(y - cy) > 4:
                g[y][31] = "P"; g[y][32] = "p"
                g[y][30] = "K"; g[y][33] = "K"
        else:
            g[y][31] = "g"; g[y][32] = "G"
            g[y][30] = "K"; g[y][33] = "K"

    # Ornate gold crown / cross-wings left & right
    for x in range(12, 52):
        if abs(x - cx) >= 6:
            g[24][x] = "g"
            g[25][x] = "G"
            g[23][x] = "K"
            g[26][x] = "K"
    # Crown tines on top
    for tx, ty0, ty1 in ((22, 10, 18), (31, 6, 15), (41, 10, 18)):
        for y in range(ty0, ty1):
            g[y][tx] = "g"
            g[y][tx + 1] = "G"
            if g[y][tx - 1] == ".":
                g[y][tx - 1] = "K"
            if g[y][tx + 2] == ".":
                g[y][tx + 2] = "K"

    return g


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    for name, grid in (("MenuButtonFrame", build_menu_button()), ("TitleCrest", build_title_crest())):
        path = os.path.join(OUT_DIR, f"{name}.txt")
        with open(path, "w", encoding="utf-8", newline="\n") as fh:
            fh.write("\n".join("".join(r) for r in grid))
        print(f"Wrote {name}: {len(grid[0])}x{len(grid)} -> {path}")


if __name__ == "__main__":
    main()
