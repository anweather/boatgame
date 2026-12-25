# The horizon's sky measured for B389's faults, a film's frames or a picture: the wavy dashes (the fine grain in
# the band just over the horizon line, each pixel against the 5 by 5 round it, and from one frame to the next in a
# film held still) and the combing (across the cloud edges higher up, each pixel against the two beside it and
# against the two over and under it: combed or striped edges raise one or both).
import argparse
import glob
import json
import os

import numpy as np
from PIL import Image


def luma(path):
    return np.asarray(Image.open(path).convert('L'), dtype=np.float32)


def box(a, r):
    k = 2 * r + 1
    p = np.pad(a, r, mode='edge')
    c = p.cumsum(0).cumsum(1)
    c = np.pad(c, ((1, 0), (1, 0)))
    return (c[k:, k:] - c[:-k, k:] - c[k:, :-k] + c[:-k, :-k]) / (k * k)


def measure(a, horizon, per_degree, band, clouds):
    h = int(round(horizon * a.shape[0]))
    lo, hi = h - int(band[1] * per_degree), h - int(band[0] * per_degree)
    grain = np.abs(a - box(a, 2))[max(lo, 2):hi, 2:-2]
    top = max(h - int(clouds[1] * per_degree), 1)
    bottom = h - int(clouds[0] * per_degree)
    s = a[top:bottom]
    across = np.abs(2 * s[:, 1:-1] - s[:, :-2] - s[:, 2:])[1:-1]
    up = np.abs(2 * s[1:-1] - s[:-2] - s[2:])[:, 1:-1]
    return float(grain.mean()), float(across.mean()), float(up.mean()), (max(lo, 2), hi)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('inputs', nargs='+', help='film folders (f0000.jpg ...) or pictures')
    ap.add_argument('--horizon', type=float, default=0.5215, help="the horizon's row as a share of the height from the top")
    ap.add_argument('--fov', type=float, default=8.5, help="the view's height in degrees")
    ap.add_argument('--band', default='0.1,2.5', help='the dashes band, degrees over the horizon')
    ap.add_argument('--clouds', default='2.5,4.3', help='the clouds band, degrees over the horizon')
    ap.add_argument('--every', type=int, default=10, help="a film's frames measured, one in so many")
    ap.add_argument('--json', help='write the numbers here too')
    a = ap.parse_args()
    band = tuple(map(float, a.band.split(',')))
    clouds = tuple(map(float, a.clouds.split(',')))
    out = []
    print(f"{'what':40s} {'dashes':>7s} {'flicker':>7s} {'across':>7s} {'up':>7s}")
    for inp in a.inputs:
        files = sorted(glob.glob(os.path.join(inp, 'f*.jpg'))) if os.path.isdir(inp) else [inp]
        if not files:
            continue
        per_degree = luma(files[0]).shape[0] / a.fov
        rows, flick, last = [], [], None
        for f in files[::a.every]:
            img = luma(f)
            g, x, y, (lo, hi) = measure(img, a.horizon, per_degree, band, clouds)
            rows.append((g, x, y))
        for i in range(0, len(files) - 1, a.every):
            p, q = luma(files[i]), luma(files[i + 1])
            h = int(round(a.horizon * p.shape[0]))
            lo, hi = h - int(band[1] * per_degree), h - int(band[0] * per_degree)
            flick.append(float(np.abs(p[lo:hi] - q[lo:hi]).mean()))
        m = np.mean(rows, axis=0)
        fl = float(np.mean(flick)) if flick else 0.0
        name = os.path.basename(os.path.normpath(inp))
        print(f'{name:40s} {m[0]:7.3f} {fl:7.3f} {m[1]:7.3f} {m[2]:7.3f}')
        out.append({'what': inp, 'dashes': m[0], 'flicker': fl, 'across': m[1], 'up': m[2], 'frames': len(rows)})
    if a.json:
        with open(a.json, 'w') as f:
            json.dump(out, f, indent=1)


if __name__ == '__main__':
    main()
