# How plumb and how even the edges of a picture's rock are (#1770): the share of the long edges within 5 degrees of plumb, by length and by count, how the edges' directions are spread, and how even the steep ones' spacing is (the standard deviation over the mean of the gaps along level lines, those half as long counted too; 0 is a fence, 1 is chance, - too few to say). python3 edges.py <picture>[@x0,y0,x1,y1[+x0,y0,x1,y1...]] ... : each box in shares of the picture, the rock alone, no trees or water. With --draw <folder> the edges are drawn on it, the plumb ones red.
import sys
from pathlib import Path

import cv2
import numpy as np

Tall, Least, Plumb, Steep = 900, 0.045, 5.0, 40.0


def edges(box):
    grey = cv2.GaussianBlur(cv2.cvtColor(box, cv2.COLOR_BGR2GRAY), (0, 0), 1.6)
    found = cv2.createLineSegmentDetector(cv2.LSD_REFINE_STD).detect(grey)[0]
    return np.zeros((0, 4)) if found is None else found.reshape(-1, 4)


def joined(lines):
    lines = lines[np.argsort(-np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]))]
    lines = lines[np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]) > 9]
    kept, many = np.zeros((len(lines), 4)), 0
    for l in lines:
        c, d = kept[:many, :2], kept[:many, 2:]
        whole = np.linalg.norm(d - c, axis=1)
        way = (d - c) / np.maximum(whole, 1e-6)[:, None]
        across = np.stack([-way[:, 1], way[:, 0]], 1)
        a, b = l[:2] - c, l[2:] - c
        s, t = (a * way).sum(1), (b * way).sum(1)
        meets = (abs((a * across).sum(1)) <= 4) & (abs((b * across).sum(1)) <= 4) & (np.minimum(s, t) <= whole + 9) & (np.maximum(s, t) >= -9)
        if not meets.any():
            kept[many] = l
            many += 1
            continue
        k = int(np.argmax(meets))
        kept[k] = [*(c[k] + way[k] * min(0, s[k], t[k])), *(c[k] + way[k] * max(whole[k], s[k], t[k]))]
    return kept[:many]


def evenness(steep, tall):
    gaps = []
    for y in np.linspace(0.04, 0.96, 24) * tall:
        at = sorted(l[0] + (y - l[1]) * (l[2] - l[0]) / (l[3] - l[1]) for l in steep if min(l[1], l[3]) <= y <= max(l[1], l[3]))
        gaps += [b - a for a, b in zip(at, at[1:]) if b - a > 4]
    return (float(np.std(gaps) / np.mean(gaps)), len(gaps)) if len(gaps) > 12 else (float("nan"), len(gaps))


def measured(picture, boxes):
    tall, wide = picture.shape[:2]
    kept, steeps = [], []
    for x0, y0, x1, y1 in boxes:
        x, y = int(x0 * wide), int(y0 * tall)
        box = picture[y:int(y1 * tall), x:int(x1 * wide)]
        lines = joined(edges(box))
        if len(lines) == 0:
            continue
        long = lines[np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]) > Least * Tall]
        off = np.degrees(np.arctan2(np.abs(long[:, 2] - long[:, 0]), np.abs(long[:, 3] - long[:, 1])))
        half = lines[np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]) > 0.5 * Least * Tall]
        leans = np.degrees(np.arctan2(np.abs(half[:, 2] - half[:, 0]), np.abs(half[:, 3] - half[:, 1])))
        steeps.append(evenness(half[leans < Steep], box.shape[0]))
        kept.append(long + np.array([x, y, x, y]))
    all_ = np.concatenate(kept)
    length = np.hypot(all_[:, 2] - all_[:, 0], all_[:, 3] - all_[:, 1])
    off = np.degrees(np.arctan2(np.abs(all_[:, 2] - all_[:, 0]), np.abs(all_[:, 3] - all_[:, 1])))
    many = sum(n for _, n in steeps)
    even = sum(e * n for e, n in steeps if e == e) / sum(n for e, n in steeps if e == e) if any(e == e for e, _ in steeps) else float('nan')
    return all_, off, dict(edges=len(all_), plumb=float(length[off < Plumb].sum() / length.sum()), plumb_many=float((off < Plumb).mean()), steep=float(length[off < Steep].sum() / length.sum()), aslant=float(length[(off >= 15) & (off < 75)].sum() / length.sum()), level=float(length[off >= 75].sum() / length.sum()), uneven=even, gaps=many)


def main(args):
    folder = None
    if "--draw" in args:
        k = args.index("--draw")
        folder = Path(args[k + 1])
        folder.mkdir(parents=True, exist_ok=True)
        del args[k:k + 2]
    print(f"{'picture':44} edges  plumb  (count)  steep  aslant  level  uneven")
    for one in args:
        name, _, said = one.partition("@")
        name, _, called = name.partition("=")
        picture = cv2.imread(name)
        if picture is None:
            print(f"{name}: no such picture")
            continue
        picture = cv2.resize(picture, (round(picture.shape[1] * Tall / picture.shape[0]), Tall), interpolation=cv2.INTER_AREA)
        boxes = [tuple(map(float, b.split(","))) for b in said.split("+")] if said else [(0, 0, 1, 1)]
        lines, off, m = measured(picture, boxes)
        print(f"{(called or Path(name).stem)[-44:]:44} {m['edges']:5}  {m['plumb']:5.0%}  {m['plumb_many']:5.0%}    {m['steep']:5.0%}  {m['aslant']:5.0%}   {m['level']:5.0%}  {m['uneven']:5.2f}".replace('nan', '  -'))
        if folder:
            for l, o in zip(lines, off):
                cv2.line(picture, tuple(map(int, l[:2])), tuple(map(int, l[2:])), (0, 0, 255) if o < Plumb else (255, 220, 0), 2)
            for x0, y0, x1, y1 in boxes:
                cv2.rectangle(picture, (int(x0 * picture.shape[1]), int(y0 * Tall)), (int(x1 * picture.shape[1]), int(y1 * Tall)), (0, 255, 0), 1)
            cv2.imwrite(str(folder / f"{called or Path(name).stem}.jpg"), picture)


if __name__ == "__main__":
    main(sys.argv[1:])
