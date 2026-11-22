# The sea's drawn edge against the horizon (F05): for each picture of the sea alone on magenta (tools/sea-edge-views.txt, layer=sea) the first row of sea from the top in every fourth column, set beside the horizon's row there (pictures.json's rows at the left, middle and right, from the camera and IWorldShape.HorizonDip), in pixels; prints a table and exits 1 when any picture's worst column is more than a pixel off. Usage: python tools/sea_edge.py <take> [--limit 1]
import json
import sys
from pathlib import Path
from PIL import Image

MAGENTA = (255, 0, 255)


def edge_rows(img, step=4, tol=40):
    w, h = img.size
    px = img.load()
    rows = []
    for x in range(0, w, step):
        found = None
        for y in range(h):
            r, g, b = px[x, y][:3]
            if abs(r - MAGENTA[0]) + abs(g - MAGENTA[1]) + abs(b - MAGENTA[2]) > tol:
                found = y
                break
        rows.append((x, found))
    return rows


def horizon_at(p, x, w, h):
    left, mid, right = p['rows']
    t = x / (w - 1)
    share = left + (mid - left) * (t * 2) if t <= 0.5 else mid + (right - mid) * ((t - 0.5) * 2)
    return share * h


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
