# The mountain test ground's pictures (C143's biome grounds): python tools/measure/city/mountain-view.py <dump folder> <out.png> [noon|evening], from the folder `dotnet run --project core/Islands -c Release -- ground-mountain <png> <folder>` writes; a map from above (lit, tinted by cover, trees dark) beside eye-height views (1.7 m over the ground, cast shadows, haze, trees as cones and stones near the eye), one picture of them all, small enough to keep.
import csv
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

N = 641
FAR_N, FAR_FROM, FAR_STEP = 401, -480.0, 4.0
TINTS = np.array([
    (0.40, 0.50, 0.25), (0.33, 0.45, 0.24), (0.45, 0.36, 0.26), (0.52, 0.51, 0.49), (0.63, 0.61, 0.57),
    (0.58, 0.56, 0.50), (0.93, 0.95, 0.98), (0.30, 0.26, 0.20), (0.20, 0.30, 0.38)], dtype=np.float32)
MAP_TINTS = np.array([
    (0.55, 0.68, 0.35), (0.35, 0.55, 0.40), (0.62, 0.45, 0.30), (0.45, 0.43, 0.42), (0.75, 0.72, 0.62),
    (0.80, 0.78, 0.70), (1.0, 1.0, 1.0), (0.40, 0.32, 0.22), (0.25, 0.42, 0.62)], dtype=np.float32)

VIEWS = [
    ('from the site, south up the valley', (313, 554), 175, 3, 1.7),
    ('from the bench\'s south end, south to the riegel', (296, 432), 185, 6, 1.7),
    ('from the tarn\'s shore, south to the headwall', (300, 305), 190, 6, 1.7),
    ('from 120 m over the riegel, north', (300, 300), 2, -22, 120),
]


def load(folder):
    h = np.fromfile(os.path.join(folder, 'height.f32'), dtype=np.float32).reshape(N, N)
    w = np.fromfile(os.path.join(folder, 'water.f32'), dtype=np.float32).reshape(N, N)
    w = np.where(np.isfinite(w), w, -1e6).astype(np.float32)
    c = np.fromfile(os.path.join(folder, 'cover.u8'), dtype=np.uint8).reshape(N, N)
    a = np.fromfile(os.path.join(folder, 'around.f32'), dtype=np.float32).reshape(FAR_N, FAR_N)
    things = {'stone': [], 'tree': [], 'tuft': []}
    with open(os.path.join(folder, 'scatter.csv')) as f:
        for row in csv.reader(f):
            key = 'tree' if row[0].startswith('tree') else 'tuft' if row[0].startswith('tuft') else 'stone'
            kind = int(row[0][4:]) if key != 'stone' else 0
            things[key].append([float(v) for v in row[1:]] + [kind])
    for k in things:
        things[k] = np.array(things[k], dtype=np.float32) if things[k] else np.zeros((0, 7), np.float32)
    return h, w, c, a, things


def bilinear(grid, x, z, origin, step):
    n = grid.shape[0]
    gx = np.clip((x - origin) / step, 0, n - 1.001)
    gz = np.clip((z - origin) / step, 0, n - 1.001)
    i = gx.astype(np.int32)
    j = gz.astype(np.int32)
    fx = gx - i
    fz = gz - j
    a = grid[j, i]
    b = grid[j, i + 1]
    c = grid[j + 1, i]
    d = grid[j + 1, i + 1]
    return (a * (1 - fx) + b * fx) * (1 - fz) + (c * (1 - fx) + d * fx) * fz


def height_at(h, a, x, z):
    inside = (x >= 0) & (x <= 640) & (z >= 0) & (z <= 640)
    near = bilinear(h, x, z, 0.0, 1.0)
    far = bilinear(a, x, z, FAR_FROM, FAR_STEP)
    return np.where(inside, near, far)


def sun_of(hour):
    if hour == 'evening':
        az, el = math.radians(290), math.radians(14)
        colour = np.array([1.0, 0.78, 0.55], np.float32)
    else:
        az, el = math.radians(160), math.radians(55)
        colour = np.array([1.0, 0.97, 0.92], np.float32)
    d = np.array([math.sin(az) * math.cos(el), math.sin(el), math.cos(az) * math.cos(el)], np.float32)
    return d, colour


def shadows(h, sun):
    lit = np.ones_like(h, dtype=np.float32)
    flat = math.hypot(sun[0], sun[2])
    dx, dz = sun[0] / flat, sun[2] / flat
    rise = sun[1] / flat
    jj, ii = np.mgrid[0:N, 0:N].astype(np.float32)
    for t in np.concatenate([np.arange(1.5, 40, 1.5), np.arange(40, 900, 4.0)]):
        x = ii + dx * t
        z = jj + dz * t
        inside = (x >= 0) & (x <= 640) & (z >= 0) & (z <= 640)
        hh = bilinear(h, x, z, 0.0, 1.0)
        lit = np.where(inside & (hh > h + rise * t + 0.3), 0.0, lit)
    return lit


def normals(h):
    gz, gx = np.gradient(h)
    n = np.stack([-gx, np.ones_like(h), -gz], axis=-1)
    return n / np.linalg.norm(n, axis=-1, keepdims=True)


def shade(h, c, w, sun, colour, lit):
    n = normals(h)
    lam = np.clip(n @ sun, 0, 1)
    sky = 0.5 + 0.5 * n[..., 1]
    tint = TINTS[c]
    light = lam[..., None] * lit[..., None] * colour[None, None, :] * 1.05 + sky[..., None] * np.array([0.35, 0.42, 0.55], np.float32)[None, None, :] * 0.8
    img = tint * light
    water = w > h
    img[water] = np.array([0.16, 0.24, 0.30], np.float32) * (0.7 + 0.3 * lit[water, None])
    return np.clip(img, 0, 1)


def top(h, c, w, things, sun, colour, lit):
    n = normals(h)
    lam = np.clip(n @ np.array([-0.5, 0.7, 0.5], np.float32) / np.linalg.norm([-0.5, 0.7, 0.5]), 0, 1)
    img = MAP_TINTS[c] * (0.25 + 0.75 * lam[..., None]) * (0.7 + 0.3 * lit[..., None])
    img = (np.clip(img, 0, 1) * 255).astype(np.uint8)[::-1]
    im = Image.fromarray(img).resize((640, 640), Image.LANCZOS)
    d = ImageDraw.Draw(im)
    for t in things['tree']:
        x, z, r = t[0], t[2], max(1.0, t[4] * 0.9)
        col = (40, 70, 45) if t[6] == 2 else (20, 48, 30)
        d.ellipse((x - r, 640 - z - r, x + r, 640 - z + r), fill=col)
    for s in things['stone']:
        if s[3] > 1.0:
            d.point((s[0], 640 - s[2]), fill=(60, 60, 60))
    for name, (x, z), yaw, _, _ in VIEWS:
        a = math.radians(yaw)
        d.line((x, 640 - z, x + 30 * math.sin(a), 640 - z - 30 * math.cos(a)), fill=(255, 220, 0), width=2)
        d.ellipse((x - 3, 640 - z - 3, x + 3, 640 - z + 3), outline=(255, 220, 0))
    return im


def view(h, a, img, w, things, eye, yaw, pitch, sun, colour, W=800, H=450, fov=70.0, up=1.7):
    ex, ez = eye
    ey = float(height_at(h, a, np.array([ex], np.float32), np.array([ez], np.float32))[0]) + up
    yaw_r = math.radians(yaw)
    fwd = np.array([math.sin(yaw_r), math.cos(yaw_r)], np.float32)
    right = np.array([fwd[1], -fwd[0]], np.float32)
    focal = (W / 2) / math.tan(math.radians(fov / 2))
    horizon = H / 2 + math.tan(math.radians(pitch)) * focal
    cols = (np.arange(W, dtype=np.float32) - W / 2) / focal
    rows = np.arange(H, dtype=np.float32)[:, None]
    sky_t = np.clip((horizon - rows) / H + 0.3, 0, 1)
    sky = (np.array([0.78, 0.84, 0.90], np.float32) * (1 - sky_t[..., None]) + np.array([0.38, 0.55, 0.80], np.float32) * sky_t[..., None])
    out = np.broadcast_to(sky, (H, W, 3)).copy()
    depth = np.full((H, W), 1e9, np.float32)
    ybuf = np.full(W, H, np.float32)
    dist = 0.4
    haze = np.array([0.74, 0.80, 0.88], np.float32)
    while dist < 2400:
        x = ex + (fwd[0] + right[0] * cols) * dist
        z = ez + (fwd[1] + right[1] * cols) * dist
        hh = height_at(h, a, x, z)
        inside = (x >= 0) & (x <= 640) & (z >= 0) & (z <= 640)
        ww = np.where(inside, bilinear(w, x, z, 0.0, 1.0), -1e9)
        top_h = np.maximum(hh, ww)
        sy = horizon - (top_h - ey) / dist * focal
        sy = np.clip(sy, -1, H)
        draw = sy < ybuf
        if draw.any():
            colr = np.where(inside[:, None], bilinear_img(img, x, z), far_colour(h, a, x, z, sun, colour))
            fog = 1 - np.exp(-dist / 2600.0)
            colr = colr * (1 - fog) + haze * fog
            mask = (rows >= sy[None, :]) & (rows < ybuf[None, :]) & draw[None, :]
            out[mask] = np.broadcast_to(colr[None, :, :], (H, W, 3))[mask]
            depth[mask] = np.broadcast_to(np.full(W, dist, np.float32)[None, :], (H, W))[mask]
            ybuf = np.where(draw, sy, ybuf)
        dist += 0.05 + dist * 0.008
    draw_things(out, depth, things, ex, ey, ez, fwd, right, focal, horizon, W, H)
    return Image.fromarray((np.clip(out, 0, 1) * 255).astype(np.uint8))


def bilinear_img(img, x, z):
    i = np.clip(np.round(x).astype(np.int32), 0, N - 1)
    j = np.clip(np.round(z).astype(np.int32), 0, N - 1)
    return img[j, i]


def far_colour(h, a, x, z, sun, colour):
    e = 4.0
    hx = height_at(h, a, x + e, z) - height_at(h, a, x - e, z)
    hz = height_at(h, a, x, z + e) - height_at(h, a, x, z - e)
    n = np.stack([-hx / (2 * e), np.ones_like(hx), -hz / (2 * e)], axis=-1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    lam = np.clip(n @ sun, 0, 1)
    hh = height_at(h, a, x, z)
    slope = np.hypot(hx, hz) / (2 * e)
    base = np.where((hh > 235)[:, None] & (slope < 1.0)[:, None], TINTS[6], np.where((slope > 0.8)[:, None], TINTS[3], TINTS[0]))
    return base * (0.3 + 0.8 * lam[:, None] * colour[None, :])


def draw_things(out, depth, things, ex, ey, ez, fwd, right, focal, horizon, W, H):
    items = []
    for t in things['tree']:
        dx, dz = t[0] - ex, t[2] - ez
        d = dx * fwd[0] + dz * fwd[1]
        if d < 4 or d > 900:
            continue
        sx = W / 2 + (dx * right[0] + dz * right[1]) / d * focal
        if sx < -60 or sx > W + 60:
            continue
        items.append((d, 'tree', sx, t))
    for s in things['stone']:
        dx, dz = s[0] - ex, s[2] - ez
        d = dx * fwd[0] + dz * fwd[1]
        if d < 1.0 or d > 120 or s[3] < 0.15:
            continue
        sx = W / 2 + (dx * right[0] + dz * right[1]) / d * focal
        if sx < -20 or sx > W + 20:
            continue
        items.append((d, 'stone', sx, s))
    for t in things['tuft']:
        dx, dz = t[0] - ex, t[2] - ez
        d = dx * fwd[0] + dz * fwd[1]
        if d < 4.0 or d > 40:
            continue
        sx = W / 2 + (dx * right[0] + dz * right[1]) / d * focal
        if sx < -10 or sx > W + 10:
            continue
        items.append((d, 'tuft', sx, t))
    items.sort(key=lambda v: -v[0])
    for d, kind, sx, t in items:
        base_y = horizon - (t[1] - ey) / d * focal
        fog = 1 - math.exp(-d / 2600.0)
        if kind == 'tree':
            high, crown, tree_kind = t[3], t[4], int(t[6])
            top_y = horizon - (t[1] + high - ey) / d * focal
            half = crown / d * focal
            col = np.array([0.09, 0.16, 0.10] if tree_kind != 1 else [0.12, 0.18, 0.10], np.float32) * (0.8 + 0.4 * t[5])
            if tree_kind == 2:
                col = np.array([0.14, 0.20, 0.12], np.float32)
            col = col * (1 - fog) + np.array([0.74, 0.80, 0.88]) * fog
            y0, y1 = int(max(0, top_y)), int(min(H, base_y + 1))
            for y in range(y0, y1):
                f = (y - top_y) / max(1.0, base_y - top_y)
                w = half * (0.15 + 0.85 * f) if tree_kind == 0 else half * (0.5 + 0.5 * math.sqrt(max(f, 0))) if tree_kind == 1 else half
                xa, xb = int(max(0, sx - w)), int(min(W, sx + w + 1))
                if xb <= xa:
                    continue
                seg = depth[y, xa:xb] > d
                out[y, xa:xb][seg] = col
                depth[y, xa:xb][seg] = d
        elif kind == 'stone':
            size = t[3]
            r = size / d * focal
            top_y = horizon - (t[1] + size * t[4] - ey) / d * focal
            col = np.array([0.42, 0.41, 0.39], np.float32) * (0.75 + 0.4 * t[5])
            col = col * (1 - fog) + np.array([0.74, 0.80, 0.88]) * fog
            y0, y1 = int(max(0, top_y)), int(min(H, base_y + 1))
            for y in range(y0, y1):
                f = (y - top_y) / max(1.0, base_y - top_y)
                w = r * math.sqrt(max(0.0, 1 - (1 - f) ** 2))
                xa, xb = int(max(0, sx - w)), int(min(W, sx + w + 1))
                if xb <= xa:
                    continue
                seg = depth[y, xa:xb] > d
                out[y, xa:xb][seg] = col * (0.8 + 0.3 * (1 - f))
                depth[y, xa:xb][seg] = d
        else:
            high = t[4]
            top_y = horizon - (t[1] + high - ey) / d * focal
            half = t[3] / d * focal
            kind_t = int(t[6])
            col = [np.array([0.45, 0.50, 0.26]), np.array([0.30, 0.40, 0.22]), np.array([0.22, 0.28, 0.16]), np.array([0.40, 0.48, 0.30])][kind_t]
            y0, y1 = int(max(0, top_y)), int(min(H, base_y + 1))
            for y in range(y0, y1):
                f = (y - top_y) / max(1.0, base_y - top_y)
                hw = half * (0.3 + 0.7 * f)
                xa, xb = int(max(0, sx - hw)), int(min(W, sx + hw + 1))
                if xb <= xa:
                    continue
                seg = depth[y, xa:xb] > d
                out[y, xa:xb][seg] = col
                depth[y, xa:xb][seg] = d


def main():
    if len(sys.argv) < 3:
        print('python tools/measure/city/mountain-view.py <dump folder> <out.png> [noon|evening]')
        return 1
    folder, into = sys.argv[1], sys.argv[2]
    hour = sys.argv[3] if len(sys.argv) > 3 else 'evening'
    h, w, c, a, things = load(folder)
    sun, colour = sun_of(hour)
    lit = shadows(h, sun)
    img = shade(h, c, w, sun, colour, lit)
    tiles = [top(h, c, w, things, sun, colour, shadows(h, np.array([-0.5, 0.7, 0.5], np.float32) / np.linalg.norm([-0.5, 0.7, 0.5])))]
    for name, eye, yaw, pitch, up in VIEWS:
        v = view(h, a, img, w, things, eye, yaw, pitch, sun, colour, up=up)
        ImageDraw.Draw(v).text((8, 6), name, fill=(255, 255, 0))
        tiles.append(v)
    sheet = Image.new('RGB', (640 + 1600, 900), (0, 0, 0))
    sheet.paste(tiles[0], (0, 130))
    for k, t in enumerate(tiles[1:]):
        sheet.paste(t, (640 + (k % 2) * 800, (k // 2) * 450))
    sheet.save(into, optimize=True)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
