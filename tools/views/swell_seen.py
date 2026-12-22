# How plainly the swell's long crests are seen (B118, tools/views/near/b118-swell-views.txt): the sea from a little under the horizon to the picture's foot, each row's median brightness in 255ths (so foam and the sun's glitter do not count) with its smooth fall with distance taken out (a cubic in the row), and how much the rows still differ: the bands of light and shade the long crests lay across the view. The small waves average out along a row; the swell's crests, running across it, do not. With two takes it sets each view's number side by side.
import argparse
import json
import os

import numpy as np
from PIL import Image

Below = 0.01


def banding(path, horizon):
    pic = np.asarray(Image.open(path).convert("L")).astype(np.float64)
    h = pic.shape[0]
    top = int((horizon + Below) * h)
    rows = np.median(pic[top:], axis=1)
    x = np.linspace(-1.0, 1.0, len(rows))
    smooth = np.polyval(np.polyfit(x, rows, 3), x)
    return float(np.std(rows - smooth))


def take(folder):
    pictures = json.load(open(os.path.join(folder, "pictures.json"), encoding="utf8"))
    return {p["name"]: banding(os.path.join(folder, p["name"] + ".png"), p["rows"][1]) for p in pictures}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("takes", nargs="+")
    a = ap.parse_args()
    seen = [take(t) for t in a.takes]
    print(f"{'view':<20}" + "".join(f"{os.path.basename(t.rstrip('/')):>16}" for t in a.takes))
    for name in sorted(seen[0]):
        print(f"{name:<20}" + "".join(f"{s.get(name, float('nan')):>16.2f}" for s in seen))
    print(f"{'mean':<20}" + "".join(f"{np.mean(list(s.values())):>16.2f}" for s in seen))


if __name__ == "__main__":
    main()
