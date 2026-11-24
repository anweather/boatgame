# The sea's drawn edge against the horizon (F05): for each picture of the sea alone on magenta (tools/views/far/sea-edge-views.txt, layer=sea, a level camera) the first row of sea from the top in every fourth column (the first of four rows of sea running down, so a thin spray streak or wind line over the sea is not taken for it), set beside the horizon's row in that column (the middle row in pictures.json, from the camera and IWorldShape.HorizonDip, carried across the picture as a level pinhole camera sees a circle of one dip: lower toward the sides by 1 / cos of the bearing off the middle; checked against the rows at the left and right edges), in pixels; prints a table and exits 1 when any picture's worst column is more than a pixel off. Usage: python tools/views/sea_edge.py <take> [--limit 1]
import json
import math
import sys
from pathlib import Path
from PIL import Image

MAGENTA = (255, 0, 255)
SOLID = 4


def edge_rows(img, step=4, tol=40):
    w, h = img.size
    px = img.load()
    rows = []
    for x in range(0, w, step):
        found, run = None, 0
        for y in range(h):
            r, g, b = px[x, y][:3]
            run = run + 1 if abs(r - MAGENTA[0]) + abs(g - MAGENTA[1]) + abs(b - MAGENTA[2]) > tol else 0
            if run == SOLID:
                found = y - SOLID + 1
                break
        rows.append((x, found))
    return rows


def horizon_at(p, x, w, h):
    f = (h / 2) / math.tan(math.radians(p['fov']) / 2)
    left, mid, right = p['rows']
    below = (mid * h - h / 2) / f
    return h / 2 + below * f * math.sqrt(1 + ((x + 0.5 - w / 2) / f) ** 2)


def main():
    take = Path(sys.argv[1])
    limit = float(sys.argv[sys.argv.index('--limit') + 1]) if '--limit' in sys.argv else 1.0
    pictures = [p for p in json.loads((take / 'pictures.json').read_text()) if p.get('layer') == 'sea']
    print('| view | world | eye (m) | horizon row | worst column off (px) | mean off (px) | columns with no sea |')
    print('|---|---|---|---|---|---|---|')
    bad = 0
    for p in pictures:
        img = Image.open(take / p['file']).convert('RGB')
        w, h = img.size
        for x, row in ((0, p['rows'][0]), (w - 1, p['rows'][2])):
            if abs(horizon_at(p, x, w, h) - row * h) > 1.0:
                raise SystemExit(f"{p['view']}: the horizon carried to column {x} is {horizon_at(p, x, w, h):.1f}, pictures.json says {row * h:.1f}: not a level camera")
        offs, none = [], 0
        for x, y in edge_rows(img):
            if y is None:
                none += 1
                continue
            offs.append(y - horizon_at(p, x, w, h))
        worst = max(offs, key=abs) if offs else float('nan')
        mean = sum(offs) / len(offs) if offs else float('nan')
        fail = not offs or abs(worst) > limit
        bad += fail
        world = p.get('world', '')
        print(f"| {p['view']} | {'flat' if world == 0 else world} | {p['eye']:.1f} | {horizon_at(p, w / 2, w, h):.1f} | {'FAIL ' if fail else ''}{worst:+.1f} | {mean:+.2f} | {none} |")
    print(f'{len(pictures)} pictures, {bad} with a column more than {limit} px from the horizon')
    sys.exit(1 if bad else 0)


if __name__ == '__main__':
    main()
