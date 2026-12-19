# The world's bend on the kit's poles against the island's ground (F27, tools/views/far/f27-bend-views.txt): in each view the row of each pole's top edge and of the block of ground's beside it (its strongest step down the middle of its box, within 14 rows of where the flat world would put it), standing as tall on the sea at the same distance; the ground bends with the world as the sea does, so a pole drawn by a shader that does not bend stands higher by the world's drop at its distance. Passes when every pole's top is within a pixel of its block's.
import argparse
import os
import re
import sys

import numpy as np
from PIL import Image

Limit = 1.0
Search = 14
Line = re.compile(r"^(\S+): POLE (pole|land) (\d+) at \d+ m box ([0-9.]+),([0-9.]+),([0-9.]+),([0-9.]+)")


def top(pic, box):
    h, w = pic.shape[:2]
    x0, y0, x1, y1 = box
    a, b = int(round((x0 + (x1 - x0) * 0.3) * w)), int(round((x1 - (x1 - x0) * 0.3) * w)) + 1
    r0, r1 = max(int(y0 * h) - Search, 1), min(int(y0 * h) + Search, h - 1)
    col = pic[r0 - 1:r1 + 1, a:b].astype(np.float64).mean(axis=1)
    step = np.abs(np.diff(col, axis=0)).sum(axis=1)
    k = int(np.argmax(step))
    if step[k] < 6:
        return None
    lo, hi = max(k - 1, 0), min(k + 2, len(step))
    weights = step[lo:hi]
    return r0 - 0.5 + float(np.dot(np.arange(lo, hi), weights) / weights.sum())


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
