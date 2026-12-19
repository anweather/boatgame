# The world's bend on the kit's poles against the island's ground (F27, tools/views/far/f27-bend-views.txt): in each view the top row of each pole and of the block of ground beside it, standing as tall on the sea at the same distance; the ground bends with the world as the sea does, so a pole drawn by a shader that does not bend stands higher by the world's drop at its distance. Passes when every pole's top is within a pixel of its block's.
import argparse
import os
import re
import sys

import numpy as np
from PIL import Image

Limit = 1.0
Line = re.compile(r"^(\S+): POLE (pole|land) (\d+) at \d+ m box ([0-9.]+),([0-9.]+),([0-9.]+),([0-9.]+)")


def top(pic, box):
    h, w = pic.shape[:2]
    x0, y0, x1, y1 = box
    a, b = int(round((x0 + (x1 - x0) * 0.3) * w)), int(round((x1 - (x1 - x0) * 0.3) * w)) + 1
    above = max(int(y0 * h) - 40, 1)
    sky = np.median(pic[max(above - 6, 0):above, a:b].reshape(-1, 3), axis=0)
    for r in range(above, h):
        row = pic[r, a:b].astype(np.float64)
        if np.median(np.abs(row - sky).sum(axis=1)) > 24:
            prev = np.median(np.abs(pic[r - 1, a:b].astype(np.float64) - sky).sum(axis=1))
            now = np.median(np.abs(row - sky).sum(axis=1))
            return r - 1 + (24 - prev) / max(now - prev, 1e-6) if now > prev else float(r)
    return None


def judge(take):
    said = open(os.path.join(take, "views.txt"), encoding="utf8").read().splitlines()
    boxes = {}
    for l in said:
        m = Line.match(l)
        if m:
            boxes.setdefault(m[1], {})[(m[2], int(m[3]))] = tuple(float(m[i]) for i in range(4, 8))
    rows, worst = [], 0.0
    for view, got in sorted(boxes.items()):
        pic = np.asarray(Image.open(os.path.join(take, view + ".png")).convert("RGB"))
        for d in sorted({d for _, d in got}):
            pole, land = got.get(("pole", d)), got.get(("land", d))
            tp = top(pic, pole) if pole else None
            tl = top(pic, land) if land else None
            gap = None if tp is None or tl is None else tl - tp
            if gap is not None:
                worst = max(worst, abs(gap))
            rows.append((view, d, tp, tl, gap))
    return rows, worst


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("take")
    a = ap.parse_args()
    rows, worst = judge(a.take)
    print(f"{'view':<14}{'m':>6}{'pole top':>10}{'land top':>10}{'pole higher, px':>17}")
    for view, d, tp, tl, gap in rows:
        f = lambda x: f"{x:.1f}" if x is not None else "-"
        print(f"{view:<14}{d:>6}{f(tp):>10}{f(tl):>10}{f(gap):>17}")
    over = sum(1 for r in rows if r[4] is None or abs(r[4]) > Limit)
    print(f"worst {worst:.2f} px (limit {Limit}); {over} over or not found")
    sys.exit(1 if over else 0)


if __name__ == "__main__":
    main()
