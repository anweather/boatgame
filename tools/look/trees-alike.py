# The table and the sheet of the far trees beside the near ones (#1766), out of the pieces -tree-measure takes: how far each kind's far level is from its near one at the same place, light and distance.
import collections
import os
import sys

import numpy as np
from PIL import Image, ImageDraw


def read(folder, name):
    return np.asarray(Image.open(os.path.join(folder, name)).convert("RGB")).astype(float)


def light(rgb):
    return rgb @ np.array([0.2126, 0.7152, 0.0722])


def seen(tree, none):
    return np.clip(np.abs(tree - none).max(axis=2) / 40.0, 0.0, 1.0)


def apart(folder, stem, level):
    none, near, far = (read(folder, f"{stem}_{which}.png") for which in ("None", "Low", level))
    a, b = seen(near, none), seen(far, none)
    both = np.minimum(a, b).sum() / max(np.maximum(a, b).sum(), 1.0)
    cover = b.sum() / max(a.sum(), 1.0) - 1.0
    inside_a, inside_b = a > 0.95, b > 0.95
    if inside_a.sum() < 20 or inside_b.sum() < 20:
        return both, cover, float("nan"), float("nan"), float("nan")
    na, nb = near[inside_a], far[inside_b]
    colour = np.abs(nb.mean(axis=0) - na.mean(axis=0)).max()
    la, lb = light(na), light(nb)
    return both, cover, colour, np.percentile(lb, 90) - np.percentile(la, 90), np.percentile(lb, 10) - np.percentile(la, 10)


def main():
    folder, out = sys.argv[1], sys.argv[2]
    stems = sorted({f[: -len("_OldFar.png")] for f in os.listdir(folder) if f.endswith("_OldFar.png")})
    rows = collections.defaultdict(list)
    for stem in stems:
        view, kind, share = stem.split("_")
        for level in ("OldFar", "Picture"):
            rows[(kind.split("-")[0], share, level)].append(apart(folder, stem, level))
    print("kind         share level     same outline  cover    colour  lit side  dark side   (colours of 255)")
    for (kind, share, level), all_ in sorted(rows.items()):
        m = np.nanmean(np.abs(np.array(all_)), axis=0)
        signed = np.nanmean(np.array(all_), axis=0)
        print(f"{kind:12} {share:>5} {level:9} {m[0]:9.0%} {signed[1]:+11.0%} {m[2]:9.1f} {signed[3]:+9.1f} {signed[4]:+10.1f}")
    print("the shade within a crown at 40 m, as light: with its own cast shadow, with none, with the crown's sum whole")
    shades = collections.defaultdict(list)
    for f in sorted(os.listdir(folder)):
        if f.endswith("_shade_Crown.png"):
            stem = f[: -len("_Crown.png")]
            none = read(folder, stem + "_None.png")
            means = [light(p[seen(p, none) > 0.95]).mean() for p in (read(folder, f"{stem}_{w}.png") for w in ("Low", "Bare", "Crown"))]
            shades[stem.split("_")[1].split("-")[0]].append(means)
    for kind, all_ in sorted(shades.items()):
        print(f"{kind:12}" + "".join(f"{x:9.1f}" for x in np.mean(all_, axis=0)))
    views = sorted({s.split("_")[0] for s in stems})
    kinds = sorted({s.split("_")[1] for s in stems if s.split("_")[1].endswith("-0")})
    side = 200
    sheet = Image.new("RGB", (side * 4 * len(views) + 110, side * len(kinds) + 20), "white")
    draw = ImageDraw.Draw(sheet)
    for r, kind in enumerate(kinds):
        draw.text((4, 20 + r * side + 80), kind[:-2], fill="black")
        for v, view in enumerate(views):
            none, near = (read(folder, f"{view}_{kind}_1_{w}.png") for w in ("None", "Low"))
            pieces = [near, read(folder, f"{view}_{kind}_1_OldFar.png"), read(folder, f"{view}_{kind}_1_Picture.png")]
            pieces.append(np.clip(128 + (pieces[2] - near), 0, 255))
            for c, piece in enumerate(pieces):
                x = 110 + (v * 4 + c) * side
                sheet.paste(Image.fromarray(piece.astype("uint8")).resize((side, side), Image.LANCZOS), (x, 20 + r * side))
                draw.text((x + 4, 4), f"{view}: " + ("near", "far before", "far now", "now less near")[c], fill="black")
    sheet.save(out, quality=92)
    steps = [k for k in kinds if os.path.exists(os.path.join(folder, f"{views[0]}_{k}_step0_Own.png"))]
    if steps:
        big = 320
        film = Image.new("RGB", (big * 8, big * len(steps)))
        for r, kind in enumerate(steps):
            for k in range(8):
                film.paste(Image.open(os.path.join(folder, f"{views[0]}_{kind}_step{k}_Own.png")).convert("RGB").resize((big, big), Image.LANCZOS), (k * big, r * big))
        film.save(os.path.splitext(out)[0] + "-steps.jpg", quality=92)


main()
