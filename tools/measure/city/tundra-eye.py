# The tundra ground at eye height (C143's biome test grounds): python tools/measure/city/tundra-eye.py <folder> <out-folder> [view ...] reads what `ground-tundra <png> <folder>` (core/Islands) wrote (the near ground at a quarter metre, the far at 2 m, the scatter) and draws each view from 1.7 m over the ground as a heightfield cast column by column, its stones and plants as shapes, and a 1.8 m figure for scale; each view is name:x,z,heading[,figure-distance[,figure-bearing]], heading in degrees from north toward east.
import math
import os
import sys

import numpy as np
from PIL import Image

W, H, FOV = 960, 540, 70.0
EYE = 1.7
SUN = np.array([-0.55, 0.42, -0.72])
SUN = SUN / np.linalg.norm(SUN)
SKY_TOP = np.array([0.50, 0.62, 0.78])
SKY_LOW = np.array([0.80, 0.84, 0.86])
FOG = np.array([0.74, 0.79, 0.83])

COVER = np.array([
    [0.36, 0.40, 0.20],
    [0.55, 0.55, 0.42],
    [0.47, 0.50, 0.26],
    [0.55, 0.53, 0.49],
    [0.66, 0.61, 0.48],
    [0.42, 0.33, 0.24],
    [0.27, 0.22, 0.17],
    [0.92, 0.94, 0.97],
    [0.20, 0.28, 0.36],
])

VIEWS = {
    'site': (182.0, 196.0, 140.0, 14.0, 6.0),
    'plain': (232.0, 268.0, 300.0, 22.0, 6.0),
    'pond': (262.0, 298.0, 350.0, 12.0, -28.0),
    'stream': (120.0, 140.0, 62.0, 16.0, 30.0),
    'lee': (300.0, 300.0, 250.0, 18.0, 10.0),
    'pingo': (196.0, 252.0, 306.0, 30.0, 8.0),
    'bars': (150.0, 121.0, 245.0, 14.0, 22.0),
    'polygons': (240.0, 40.0, 20.0, 16.0, 6.0),
    'shore': (294.0, 322.0, 340.0, 14.0, 30.0),
    'westpingo': (30.0, 300.0, 90.0, 14.0, 6.0),
}


def grid(folder, name):
    with open(os.path.join(folder, name + '.txt')) as f:
        x0, step, n = f.read().split()
    x0, step, n = float(x0), float(step), int(n)
    h = np.fromfile(os.path.join(folder, name + '-height.f32'), dtype=np.float32).reshape(n, n)
    w = np.fromfile(os.path.join(folder, name + '-water.f32'), dtype=np.float32).reshape(n, n)
    c = np.fromfile(os.path.join(folder, name + '-cover.u8'), dtype=np.uint8).reshape(n, n)
    return x0, step, n, h, w, c


def colours(x0, step, n, h, w, c):
    gz, gx = np.gradient(h, step)
    normal = np.stack([-gx, np.ones_like(h), -gz], axis=-1)
    normal /= np.linalg.norm(normal, axis=-1, keepdims=True)
    lit = np.clip(normal @ np.array([SUN[0], SUN[1], SUN[2]]), 0, 1) * 0.75 + 0.3
    base = COVER[c]
    rng = np.random.default_rng(7)
    grain = rng.normal(0, 1, size=(n, n)).astype(np.float32)
    k = 0.06 if step < 1 else 0.02
    base = base * (1 + k * grain[..., None])
    col = base * lit[..., None]
    wet = ~np.isnan(w)
    surf = np.where(wet, w, h)
    sky = np.array([0.55, 0.64, 0.74])
    col[wet] = col[wet] * 0.25 + sky * 0.55 + COVER[8] * 0.2
    return surf.astype(np.float32), col.astype(np.float32), h


def sample(x0, step, n, a, x, z):
    fx = (x - x0) / step
    fz = (z - x0) / step
    i = np.clip(np.floor(fx).astype(int), 0, n - 2)
    j = np.clip(np.floor(fz).astype(int), 0, n - 2)
    tx = np.clip(fx - i, 0, 1)
    tz = np.clip(fz - j, 0, 1)
    if a.ndim == 3:
        tx = tx[..., None]
        tz = tz[..., None]
    return (a[j, i] * (1 - tx) * (1 - tz) + a[j, i + 1] * tx * (1 - tz) + a[j + 1, i] * (1 - tx) * tz + a[j + 1, i + 1] * tx * tz)


def render(near, far, scatter, view):
    vx, vz, heading, figure, aside = view
    nx0, nstep, nn, nsurf, ncol, nground = near
    fx0, fstep, fn, fsurf, fcol, _ = far
    eye = float(sample(nx0, nstep, nn, nsurf, np.array([vx]), np.array([vz]))[0]) + EYE
    f = (W / 2) / math.tan(math.radians(FOV / 2))
    cy = H * 0.5
    ds = [0.4]
    while ds[-1] < 1400:
        ds.append(ds[-1] * 1.0045 + 0.012)
    ds = np.array(ds)
    cols = np.arange(W)
    off = np.arctan((cols - W / 2 + 0.5) / f)
    ang = math.radians(heading) + off
    dx, dz = np.sin(ang), np.cos(ang)
    X = vx + ds[:, None] * dx[None, :]
    Z = vz + ds[:, None] * dz[None, :]
    inside = (X > nx0 + 1) & (X < nx0 + (nn - 2) * nstep) & (Z > nx0 + 1) & (Z < nx0 + (nn - 2) * nstep)
    hs = sample(fx0, fstep, fn, fsurf, X, Z)
    cs = sample(fx0, fstep, fn, fcol, X, Z)
    hn = sample(nx0, nstep, nn, nsurf, X, Z)
    cn = sample(nx0, nstep, nn, ncol, X, Z)
    hs = np.where(inside, hn, hs)
    cs = np.where(inside[..., None], cn, cs)
    depth = ds[:, None] * np.cos(off)[None, :]
    y = cy - (hs - eye) / depth * f
    m = np.minimum.accumulate(y, axis=0)
    img = np.zeros((H, W, 3), dtype=np.float32)
    zbuf = np.full((H, W), np.inf, dtype=np.float32)
    rows = np.arange(H)
    for c in range(W):
        idx = np.searchsorted(-m[:, c], -rows - 0.5, side='left')
        ok = idx < len(ds)
        k = np.where(ok, idx, 0)
        col = cs[k, c]
        d = ds[k]
        fog = 1 - np.exp(-d / 900.0)
        col = col * (1 - fog[:, None]) + FOG * fog[:, None]
        t = np.clip(rows / (H * 0.5), 0, 1)[:, None]
        sky = SKY_TOP * (1 - t) + SKY_LOW * t
        img[:, c] = np.where(ok[:, None], col, sky)
        zbuf[:, c] = np.where(ok, depth[k, c], np.inf)
    things = []
    for s in scatter:
        kind, x, yy, z, a, b, tilt, tone = s
        ddx, ddz = x - vx, z - vz
        dist = math.hypot(ddx, ddz)
        if dist > 90 or dist < 0.5:
            continue
        rel = math.atan2(ddx, ddz) - math.radians(heading)
        rel = (rel + math.pi) % (2 * math.pi) - math.pi
        if abs(rel) > math.radians(FOV / 2 + 3):
            continue
        things.append((dist * math.cos(rel), rel, s))
    if figure:
        fxp = vx + math.sin(math.radians(heading + aside)) * figure
        fzp = vz + math.cos(math.radians(heading + aside)) * figure
        back = figure
        while back > 3:
            fxp = vx + math.sin(math.radians(heading + aside)) * back
            fzp = vz + math.cos(math.radians(heading + aside)) * back
            ax, az = np.array([fxp]), np.array([fzp])
            if float(sample(nx0, nstep, nn, nsurf, ax, az)[0]) - float(sample(nx0, nstep, nn, nground, ax, az)[0]) < 0.01:
                break
            back -= 0.5
        figure = back
        fy = float(sample(nx0, nstep, nn, nsurf, np.array([fxp]), np.array([fzp]))[0])
        things.append((figure * math.cos(math.radians(aside)), math.radians(aside), ('figure', fxp, fy, fzp, 0.5, 1.8, 0, 0)))
    things.sort(key=lambda t: -t[0])
    for depth_c, rel, s in things:
        kind, x, yy, z, a, b, tilt, tone = s
        sx = W / 2 + math.tan(rel) * f
        scale = f / depth_c
        if kind == 'stone':
            wide, high = a * scale, a * b * 0.75 * scale * (1 + tilt / 90.0)
            base = np.array([0.50, 0.49, 0.46]) * (0.7 + 0.5 * tone)
            sy = cy - (yy - eye) * scale
            shape(img, zbuf, sx, sy, wide, high, base, depth_c, 'stone')
        elif kind == 'figure':
            sy = cy - (yy - eye) * scale
            shape(img, zbuf, sx, sy, 0.45 * scale, 1.45 * scale, np.array([0.18, 0.2, 0.26]), depth_c, 'box')
            shape(img, zbuf, sx, sy - 1.45 * scale, 0.26 * scale, 0.35 * scale, np.array([0.75, 0.6, 0.5]), depth_c, 'stone')
        else:
            sy = cy - (yy - eye) * scale
            wide, high = a * scale, b * scale
            tint = {
                'tussock': np.array([0.52, 0.52, 0.30]),
                'sedge': np.array([0.40, 0.48, 0.24]),
                'cotton': np.array([0.42, 0.48, 0.26]),
                'willow': np.array([0.30, 0.36, 0.16]),
                'birch': np.array([0.40, 0.30, 0.18]),
            }[kind] * (0.8 + 0.4 * tone)
            shape(img, zbuf, sx, sy, wide, high, tint, depth_c, 'tuft' if kind in ('sedge', 'cotton') else 'bush')
            if kind == 'cotton':
                shape(img, zbuf, sx, sy - high, max(wide * 0.5, 1.5), max(wide * 0.4, 1.5), np.array([0.95, 0.95, 0.93]), depth_c - 0.01, 'stone')
    return np.clip(img, 0, 1)


def shape(img, zbuf, sx, sy, wide, high, colour, depth, kind):
    if wide < 0.6 and high < 0.6:
        return
    x0, x1 = int(math.floor(sx - wide / 2)), int(math.ceil(sx + wide / 2))
    y0, y1 = int(math.floor(sy - high)), int(math.ceil(sy + 1))
    x0c, x1c, y0c, y1c = max(0, x0), min(W, x1 + 1), max(0, y0), min(H, y1 + 1)
    if x0c >= x1c or y0c >= y1c:
        return
    yy, xx = np.mgrid[y0c:y1c, x0c:x1c]
    u = (xx + 0.5 - sx) / max(wide / 2, 0.5)
    v = (sy - (yy + 0.5)) / max(high, 0.5)
    if kind == 'box':
        mask = (np.abs(u) <= 1) & (v >= 0) & (v <= 1)
        shade = np.ones_like(u)
    elif kind == 'tuft':
        mask = (v >= 0) & (v <= 1) & (np.abs(u) <= 1 - 0.6 * v) & ((np.floor((u + 3) * 3) % 2) == 0)
        shade = 0.75 + 0.35 * v
    elif kind == 'bush':
        mask = (v >= -0.05) & (u * u + (v - 0.35) ** 2 / 0.45 <= 1) & (v <= 1)
        shade = 0.7 + 0.45 * np.clip(v + u * 0.2, 0, 1)
    else:
        mask = (v >= -0.05) & (u * u + v * v <= 1)
        shade = 0.65 + 0.5 * np.clip(v - u * 0.25, 0, 1)
    near = zbuf[y0c:y1c, x0c:x1c] > depth - 0.3
    mask &= near
    fog = 1 - math.exp(-depth / 900.0)
    c = colour[None, None, :] * shade[..., None]
    c = c * (1 - fog) + FOG * fog
    region = img[y0c:y1c, x0c:x1c]
    region[mask] = c[mask]
    zb = zbuf[y0c:y1c, x0c:x1c]
    zb[mask] = depth


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python tools/measure/city/tundra-eye.py <folder> <out-folder> [name:x,z,heading[,figure] ...]')
        return 0
    folder, out = sys.argv[1], sys.argv[2]
    os.makedirs(out, exist_ok=True)
    views = dict(VIEWS)
    for arg in sys.argv[3:]:
        name, rest = arg.split(':')
        parts = [float(p) for p in rest.split(',')]
        views[name] = (parts[0], parts[1], parts[2], parts[3] if len(parts) > 3 else 0.0, parts[4] if len(parts) > 4 else 6.0)
    nx0, nstep, nn, nh, nw, nc = grid(folder, 'near')
    fx0, fstep, fn, fh, fw, fc = grid(folder, 'far')
    near = (nx0, nstep, nn) + colours(nx0, nstep, nn, nh, nw, nc)
    far = (fx0, fstep, fn) + colours(fx0, fstep, fn, fh, fw, fc)
    scatter = []
    with open(os.path.join(folder, 'scatter.txt')) as f:
        for line in f:
            p = line.split()
            scatter.append((p[0],) + tuple(float(v) for v in p[1:]))
    for name, view in views.items():
        img = render(near, far, scatter, view)
        into = os.path.join(out, name + '.png')
        Image.fromarray((img ** (1 / 1.1) * 255).astype(np.uint8)).save(into)
        print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
