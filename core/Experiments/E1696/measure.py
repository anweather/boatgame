# How far the reef's water stands out from the same sea with no reef (#1696): `python3 measure.py <pictures' folder> <ways.json> <the work folder of pictures.mjs> <depths.f32> [out.txt]` takes each home picture with its bare one, finds the water over the reef within 25 m either side of the ship's course that her own parts do not hide, and prints how far its colour moved (CIELAB), that over how much the bare sea's own patches differ along the same rows, how much whiter it is, how tall it stands in the picture and how much of it is hidden.
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

W, H, FOV, PITCH = 1280, 720, 60.0, -6.0
SIDE, STEP = 900.0, 1.0
THIN, RAFT = 2.6, dict(up=1.9, back=2.0, right=0.0)
FOCAL = H / 2 / np.tan(np.radians(FOV / 2))


def lab(picture):
    c = np.asarray(picture.convert("RGB"), dtype=np.float64) / 255
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    xyz = c @ np.array([[0.4124, 0.2126, 0.0193], [0.3576, 0.7152, 0.1192], [0.1805, 0.0722, 0.9505]])
    xyz /= np.array([0.9505, 1.0, 1.089])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def axes(yaw):
    y, p = np.radians(yaw), np.radians(PITCH)
    ahead = np.array([np.sin(y) * np.cos(p), np.sin(p), np.cos(y) * np.cos(p)])
    right = np.array([np.cos(y), 0.0, -np.sin(y)])
    return right, np.cross(ahead, right), ahead


def seat(ways, way, eye, off):
    lip, yaw = np.array(ways["ways"][way]["lip"]), ways["ways"][way]["yaw"]
    e = RAFT if eye == "raft" else ways["eyes"][eye]
    a = np.radians(yaw)
    f, r = np.array([np.sin(a), np.cos(a)]), np.array([np.cos(a), -np.sin(a)])
    at = lip - f * (off + e["back"]) + r * e["right"]
    return np.array([at[0], e["up"], at[1]]), yaw, lip, f, r


def hidden(folder, eye, yaw):
    mask = Image.new("1", (W, H))
    if folder is None:
        return np.asarray(mask)
    v = np.fromfile(os.path.join(folder, "hull-vertices.bin"), np.float32).reshape(-1, 4, 8)[..., :3] - eye
    x, y, z = (v @ a for a in axes(yaw))
    draw = ImageDraw.Draw(mask)
    for fx, fy, fz in zip(x, y, z):
        if fz.max() < 0.1:
            continue
        ring = []
        for k in range(4):
            j = (k + 1) % 4
            if fz[k] >= 0.1:
                ring.append((fx[k], fy[k], fz[k]))
            if (fz[k] >= 0.1) != (fz[j] >= 0.1):
                t = (0.1 - fz[k]) / (fz[j] - fz[k])
                ring.append((fx[k] + t * (fx[j] - fx[k]), fy[k] + t * (fy[j] - fy[k]), 0.1))
        draw.polygon([(float(np.clip(W / 2 + FOCAL * a / c, -1e4, 1e4)), float(np.clip(H / 2 - FOCAL * b / c, -1e4, 1e4))) for a, b, c in ring], fill=1)
    return np.asarray(mask)


def water(eye, yaw):
    right, up, ahead = axes(yaw)
    j, i = np.mgrid[0:H, 0:W]
    way = ((i + 0.5 - W / 2) / FOCAL)[..., None] * right + ((H / 2 - j - 0.5) / FOCAL)[..., None] * up + ahead
    t = np.where(way[..., 1] < -1e-4, eye[1] / -np.minimum(way[..., 1], -1e-4), np.nan)
    return eye[0] + way[..., 0] * t, eye[2] + way[..., 2] * t


def patches(picture, mask, wide=40):
    out = []
    rows = np.nonzero(mask.any(1))[0]
    for i in range(0, W, wide):
        m = mask[rows, i:i + wide]
        if m.sum() >= 12:
            out.append(picture[rows, i:i + wide][m].mean(0))
    return np.array(out)


def measured(home, bare, target, open_water, shut):
    seen = target & ~shut
    share = seen.sum() / max(target.sum(), 1)
    tall = int(target.any(1).sum())
    if seen.sum() < 20:
        return dict(moved=0.0, out=0.0, white=0.0, tall=tall, hidden=1 - share)
    a, b = home[seen], bare[seen]
    moved = float(np.linalg.norm(a.mean(0) - b.mean(0)))
    beside = patches(bare, open_water & ~shut & target.any(1)[:, None])
    noise = float(np.sqrt((beside.std(0) ** 2).sum())) if len(beside) > 3 else float("nan")
    white = lambda p: float(((p[:, 0] > 72) & (np.hypot(p[:, 1], p[:, 2]) < 18)).mean())
    return dict(moved=moved, out=moved / max(noise, 0.5), white=white(a) - white(b), tall=tall, hidden=1 - share)


def main(folder, ways_file, work, depths_file, out=None):
    ways = json.load(open(ways_file))
    lines = ["way eye off light wind | colour moved (CIELAB) | over the sea's own patches | whiter by (share) | rows tall | hidden by the ship (share)"]
    kept = {}
    for name in sorted(os.listdir(folder)):
        if not name.endswith("-home.png"):
            continue
        way, eye, off, light, wind, _ = name[:-4].split("-")
        other = os.path.join(folder, name.replace("-home", "-bare"))
        if not os.path.exists(other):
            continue
        key = (way, eye, off)
        if key not in kept:
            at, yaw, lip, f, r = seat(ways, way, eye, float(off))
            x, z = water(at, yaw)
            n = int(SIDE / STEP)
            deep = -np.fromfile(depths_file, np.float32).reshape(n, n)
            i, j = (np.nan_to_num((v - c + SIDE / 2) / STEP, nan=-1).astype(int) for v, c in ((x, ways["ways"]["reef"]["lip"][0]), (z, ways["ways"]["reef"]["lip"][1])))
            inside = (i >= 0) & (i < n) & (j >= 0) & (j < n) & ~np.isnan(x)
            depth = np.where(inside, deep[np.clip(j, 0, n - 1), np.clip(i, 0, n - 1)], 99.0)
            along, aside = (x - lip[0]) * f[0] + (z - lip[1]) * f[1], (x - lip[0]) * r[0] + (z - lip[1]) * r[1]
            target = inside & (depth < THIN) & (depth > 0.1) & (np.abs(aside) < 25) & (along > -8) & (along < 24)
            kept[key] = target, inside & (depth > 0.1), hidden(None if eye == "raft" else os.path.join(work, f"hull-{way}-{off}"), at, yaw)
        m = measured(lab(Image.open(os.path.join(folder, name))), lab(Image.open(other)), *kept[key])
        lines.append(f"{way} {eye} {off} {light} {wind} | {m['moved']:.1f} | {m['out']:.1f} | {m['white']:.2f} | {m['tall']} | {m['hidden']:.2f}")
    text = "\n".join(lines) + "\n"
    if out:
        open(out, "w").write(text)
    print(text)


if __name__ == "__main__":
    main(*sys.argv[1:])
