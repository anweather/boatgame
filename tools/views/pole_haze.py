# The haze on the white poles against the haze on the land beside them (F08, tools/views/far/f08-pole-views.txt): for each view and distance, how far toward the haze over the horizon the pole and the land block are drawn, each against its own block at 100 m (whose haze is a few hundredths at most; the 10 m blocks lie in the shadows and the clouds' shade near the eye), and the pole's colour against the colour the land's share of haze would give it (CIE76 delta E, the golden views' mean limit 3.5).
import argparse
import json
import os
import re
import sys

import numpy as np
from PIL import Image

Limit = 3.5
Near = 100
Line = re.compile(r"^(\S+): POLE (pole|land) (\d+) at \d+ m box ([0-9.]+),([0-9.]+),([0-9.]+),([0-9.]+)")


def linear(c):
    c = c / 255.0
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def lab(rgb_linear):
    m = np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]])
    xyz = m @ rgb_linear / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > (6 / 29) ** 3, np.cbrt(xyz), xyz / (3 * (6 / 29) ** 2) + 4 / 29)
    return np.array([116 * f[1] - 16, 500 * (f[0] - f[1]), 200 * (f[1] - f[2])])


def inner(pic, box):
    h, w = pic.shape[:2]
    x0, y0, x1, y1 = box
    cx, cy, hw, hh = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) * 0.3, (y1 - y0) * 0.3
    a, b = int(round((cx - hw) * w)), int(round((cx + hw) * w)) + 1
    c, d = int(round((cy - hh) * h)), int(round((cy + hh) * h)) + 1
    patch = pic[max(c, 0):min(d, h), max(a, 0):min(b, w)].reshape(-1, 3)
    return np.median(linear(patch), axis=0) if len(patch) else None


def haze(pic, row, boxes):
    h, w = pic.shape[:2]
    r = int(row * h)
    band = pic[max(r - 6, 0):max(r - 1, 1)].astype(np.float64)
    keep = np.ones(w, bool)
    for x0, _, x1, _ in boxes:
        keep[max(int(x0 * w) - 4, 0):min(int(x1 * w) + 5, w)] = False
    return np.median(linear(band[:, keep].reshape(-1, 3)), axis=0)


def share(seen, near, hz):
    way = near - hz
    return float(np.dot(seen - hz, way) / max(np.dot(way, way), 1e-9))


def judge(take):
    said = open(os.path.join(take, "views.txt"), encoding="utf8").read().splitlines()
    pictures = {p["name"]: p for p in json.load(open(os.path.join(take, "pictures.json"), encoding="utf8"))}
    boxes = {}
    for l in said:
        m = Line.match(l)
        if m:
            boxes.setdefault(m[1], {})[(m[2], int(m[3]))] = tuple(float(m[i]) for i in range(4, 8))
    rows, worst = [], 0.0
    for view, got in sorted(boxes.items()):
        pic = np.asarray(Image.open(os.path.join(take, view + ".png")).convert("RGB"))
        hz = haze(pic, pictures[view]["rows"][1], got.values())
        seen = {k: inner(pic, b) for k, b in got.items()}
        near = {kind: seen.get((kind, Near)) for kind in ("pole", "land")}
        for d in sorted({d for _, d in got if d > Near}):
            pole, land = seen.get(("pole", d)), seen.get(("land", d))
            if pole is None or land is None or near["pole"] is None or near["land"] is None:
                rows.append((view, d, None, None, None))
                continue
            tp, tl = share(pole, near["pole"], hz), share(land, near["land"], hz)
            told = hz + tl * (near["pole"] - hz)
            de = float(np.linalg.norm(lab(np.clip(pole, 0, 1)) - lab(np.clip(told, 0, 1))))
            worst = max(worst, de)
            rows.append((view, d, tp, tl, de))
    return rows, worst


def main():
    a = argparse.ArgumentParser()
    a.add_argument("take")
    o = a.parse_args()
    rows, worst = judge(o.take)
    if not rows:
        print("no poles said in views.txt")
        return 2
    print(f"{'view':20} {'metres':>6} {'pole haze':>9} {'land haze':>9} {'delta E':>7}")
    bad = 0
    for view, d, tp, tl, de in rows:
        if de is None:
            print(f"{view:20} {d:6d}   not seen")
            bad += 1
            continue
        mark = "" if de <= Limit else "  OVER"
        bad += de > Limit
        print(f"{view:20} {d:6d} {1 - tp:9.3f} {1 - tl:9.3f} {de:7.2f}{mark}")
    print(f"worst {worst:.2f} against {Limit}; {bad} over")
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())
