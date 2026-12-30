# How plumb and how even the edges of a picture's rock are (#1770): the share of the long edges within 5 degrees of plumb, by length and by count, how the edges' directions are spread, and how even the steep ones' spacing is (the standard deviation over the mean of the gaps along level lines, those half as long counted too; 0 is a fence, 1 is chance, - too few to say). python3 edges.py <picture>[@x0,y0,x1,y1[+x0,y0,x1,y1...]] ... : each box in shares of the picture, the rock alone, no trees or water. With --told the picture's twin <name>_rock.png (bench.mjs --rock-told) says which dots are rock, and only an edge with rock on both its sides counts. With --lit-alike dark rock's edges count as much as bright rock's. With --pitch <degrees> the eye looks up by so much (at a field of 60 degrees) and plumb is counted as it stands in the world, not on the picture. With --draw <folder> the edges are drawn on it, the plumb ones red.
import sys
from pathlib import Path

import cv2
import numpy as np

Tall, Least, Plumb, Steep = 900, 0.045, 5.0, 40.0


def edges(box, lit_alike=False):
    grey = cv2.cvtColor(box, cv2.COLOR_BGR2GRAY)
    if lit_alike:
        fine = grey.astype(np.float32)
        middle = cv2.GaussianBlur(fine, (0, 0), 28)
        spread = np.sqrt(cv2.GaussianBlur((fine - middle) ** 2, (0, 0), 28))
        grey = np.clip(128 + 42 * (fine - middle) / np.maximum(spread, 4), 0, 255).astype(np.uint8)
    grey = cv2.GaussianBlur(grey, (0, 0), 1.6)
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


def told_by(name):
    whole, twin = cv2.imread(name).astype(int), cv2.imread(str(Path(name).with_name(f"{Path(name).stem}_rock.png"))).astype(int)
    return cv2.morphologyEx((np.abs(whole - twin).max(2) > 14).astype(np.uint8), cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))


def within(lines, rock):
    kept = []
    for l in lines:
        way = np.array([l[2] - l[0], l[3] - l[1]]) / max(np.hypot(l[2] - l[0], l[3] - l[1]), 1e-6)
        along = l[:2] + np.linspace(0.04, 0.96, 24)[:, None] * (l[2:] - l[:2])
        shares = []
        for side in (6, -6):
            at = np.round(along + side * np.array([-way[1], way[0]])).astype(int)
            shares.append(rock[np.clip(at[:, 1], 0, rock.shape[0] - 1), np.clip(at[:, 0], 0, rock.shape[1] - 1)].mean())
        kept.append(min(shares) > 0.75)
    return lines[np.array(kept, bool)] if len(lines) else lines


def off_plumb(lines, size, pitch, fov=60.0):
    wide, tall = size
    if abs(pitch) < 0.2:
        up = np.tile([0.0, -1.0], (len(lines), 1))
    else:
        far = 0.5 * tall / np.tan(np.radians(fov / 2)) / np.tan(np.radians(pitch))
        up = np.array([0.5 * wide, 0.5 * tall - far]) - (lines[:, :2] + lines[:, 2:]) / 2
        up /= np.linalg.norm(up, axis=1)[:, None]
    way = lines[:, 2:] - lines[:, :2]
    return np.degrees(np.arctan2(np.abs(way[:, 0] * up[:, 1] - way[:, 1] * up[:, 0]), np.abs((way * up).sum(1))))


def measured(picture, boxes, rock=None, pitch=0.0, lit_alike=False):
    tall, wide = picture.shape[:2]
    kept, steeps = [], []
    for x0, y0, x1, y1 in boxes:
        x, y = int(x0 * wide), int(y0 * tall)
        box = picture[y:int(y1 * tall), x:int(x1 * wide)]
        lines = joined(edges(box, lit_alike))
        if rock is not None:
            lines = within(lines, rock[y:int(y1 * tall), x:int(x1 * wide)])
        if len(lines) == 0:
            continue
        long = lines[np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]) > Least * Tall]
        half = lines[np.hypot(lines[:, 2] - lines[:, 0], lines[:, 3] - lines[:, 1]) > 0.5 * Least * Tall]
        leans = off_plumb(half + np.array([x, y, x, y]), (wide, tall), pitch)
        steeps.append(evenness(half[(leans < Steep) & (abs(half[:, 3] - half[:, 1]) > 1)], box.shape[0]))
        kept.append(long + np.array([x, y, x, y]))
    all_ = np.concatenate(kept) if kept else np.zeros((0, 4))
    if len(all_) == 0:
        return all_, np.zeros(0), dict(edges=0, plumb=0.0, plumb_many=0.0, steep=0.0, aslant=0.0, level=0.0, uneven=float('nan'), gaps=0)
    length = np.hypot(all_[:, 2] - all_[:, 0], all_[:, 3] - all_[:, 1])
    off = off_plumb(all_, (wide, tall), pitch)
    many = sum(n for _, n in steeps)
    even = sum(e * n for e, n in steeps if e == e) / sum(n for e, n in steeps if e == e) if any(e == e for e, _ in steeps) else float('nan')
    return all_, off, dict(edges=len(all_), plumb=float(length[off < Plumb].sum() / length.sum()), plumb_many=float((off < Plumb).mean()), steep=float(length[off < Steep].sum() / length.sum()), aslant=float(length[(off >= 15) & (off < 75)].sum() / length.sum()), level=float(length[off >= 75].sum() / length.sum()), uneven=even, gaps=many)


def main(args):
    folder, told = None, "--told" in args
    lit_alike = "--lit-alike" in args
    args = [a for a in args if a not in ("--told", "--lit-alike")]
    pitch = 0.0
    if "--pitch" in args:
        k = args.index("--pitch")
        pitch = float(args[k + 1])
        del args[k:k + 2]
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
        rock = told_by(name) if told else None
        if rock is not None:
            rock = cv2.resize(rock, (round(picture.shape[1] * Tall / picture.shape[0]), Tall), interpolation=cv2.INTER_NEAREST)
        picture = cv2.resize(picture, (round(picture.shape[1] * Tall / picture.shape[0]), Tall), interpolation=cv2.INTER_AREA)
        boxes = [tuple(map(float, b.split(","))) for b in said.split("+")] if said else [(0, 0, 1, 1)]
        lines, off, m = measured(picture, boxes, rock, pitch, lit_alike)
        print(f"{(called or Path(name).stem)[-44:]:44} {m['edges']:5}  {m['plumb']:5.0%}  {m['plumb_many']:5.0%}    {m['steep']:5.0%}  {m['aslant']:5.0%}   {m['level']:5.0%}  {m['uneven']:5.2f}".replace('nan', '  -'))
        if folder:
            for l, o in zip(lines, off):
                cv2.line(picture, tuple(map(int, l[:2])), tuple(map(int, l[2:])), (0, 0, 255) if o < Plumb else (255, 220, 0), 2)
            for x0, y0, x1, y1 in boxes:
                cv2.rectangle(picture, (int(x0 * picture.shape[1]), int(y0 * Tall)), (int(x1 * picture.shape[1]), int(y1 * Tall)), (0, 255, 0), 1)
            cv2.imwrite(str(folder / f"{called or Path(name).stem}.jpg"), picture)


if __name__ == "__main__":
    main(sys.argv[1:])
