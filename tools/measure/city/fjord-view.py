# The fjord test ground seen without Unity (C143's biome grounds): python tools/measure/city/fjord-view.py <raw> <png> <x> <z> <eye> <yaw> [pitch] [fov] [width] [height] [--person dx,dz] renders the raw dump of `ground-fjord <png> <raw>` (core/Islands) from a camera at (x, z), eye metres over the ground (or over the water), facing yaw degrees from north toward east, by marching each column of the picture over the heights, with the covers tinted, lit by a low south-west sun, hazed with distance, its birches, stones and plants drawn as plain shapes and a 1.8 m person standing at (dx, dz) metres right and ahead of the eye.
import math
import struct
import sys

import numpy as np
from PIL import Image

TINTS = np.array([
    (0.20, 0.30, 0.36),
    (0.36, 0.31, 0.25),
    (0.70, 0.64, 0.50),
    (0.55, 0.53, 0.50),
    (0.45, 0.55, 0.28),
    (0.36, 0.33, 0.30),
    (0.33, 0.45, 0.22),
    (0.50, 0.50, 0.49),
    (0.44, 0.44, 0.45),
    (0.55, 0.54, 0.52),
    (0.92, 0.94, 0.97),
], dtype=np.float32)

PLANT_TINTS = [(0.40, 0.30, 0.30), (0.55, 0.58, 0.30), (0.45, 0.52, 0.25), (0.35, 0.55, 0.22), (0.20, 0.32, 0.20)]


def load(path):
    with open(path, 'rb') as f:
        data = f.read()
    n, start, step = struct.unpack_from('<iff', data, 0)
    at = 12
    heights = np.frombuffer(data, dtype='<f4', count=n * n, offset=at).reshape(n, n)
    at += n * n * 4
    covers = np.frombuffer(data, dtype=np.uint8, count=n * n, offset=at).reshape(n, n)
    at += n * n
    lists = []
    for _ in range(4):
        (count,) = struct.unpack_from('<i', data, at)
        at += 4
        lists.append(np.frombuffer(data, dtype='<f4', count=count * 6, offset=at).reshape(count, 6))
        at += count * 24
    return n, start, step, heights, covers, lists


def hashed(ix, iz, salt):
    h = (ix.astype(np.uint32) * np.uint32(0x8DA6B343)) ^ (iz.astype(np.uint32) * np.uint32(0xD8163841)) ^ np.uint32(salt * 0x9E3779B1 & 0xFFFFFFFF)
    h ^= h >> np.uint32(13)
    h *= np.uint32(0x5BD1E995)
    h ^= h >> np.uint32(15)
    return (h & np.uint32(0xFFFF)).astype(np.float32) / 65535.0


def smooth(n, cell, salt):
    m = n // cell + 2
    jz, jx = np.mgrid[0:m, 0:m]
    coarse = Image.fromarray((hashed(jx, jz, salt) * 255).astype(np.uint8))
    return np.asarray(coarse.resize((m * cell, m * cell), Image.BICUBIC), dtype=np.float32)[:n, :n] / 255.0


def colours(heights, covers, step, sun):
    gz, gx = np.gradient(heights, step)
    normal = np.stack([-gx, np.ones_like(gx), -gz], axis=-1)
    normal /= np.linalg.norm(normal, axis=-1, keepdims=True)
    lit = np.clip(normal @ sun, 0.0, 1.0)
    up = normal[..., 1]
    around = (np.roll(heights, 2, 0) + np.roll(heights, -2, 0) + np.roll(heights, 2, 1) + np.roll(heights, -2, 1)) * 0.25
    hollow = np.clip((around - heights) * 0.25, -0.35, 0.35)
    n = heights.shape[0]
    iz, ix = np.mgrid[0:n, 0:n]
    grain = hashed(ix, iz, 7) * 0.35 + smooth(n, 5, 8) * 0.45 + smooth(n, 23, 9) * 0.35
    base = TINTS[covers]
    base = base * (0.78 + 0.32 * grain)[..., None]
    shade = 0.32 + 0.30 * up + 0.85 * lit - hollow
    col = base * shade[..., None] * np.array([1.06, 1.0, 0.92], dtype=np.float32)
    return col.astype(np.float32)


def render(raw, cam, eye, yaw, pitch, fov, width, height, person):
    n, start, step, heights, covers, lists = raw
    sun = np.array([-math.sin(math.radians(215)) * math.cos(math.radians(32)), math.sin(math.radians(32)), -math.cos(math.radians(215)) * math.cos(math.radians(32))], dtype=np.float32)
    sun = np.array([sun[0], sun[1], sun[2]], dtype=np.float32)
    col = colours(heights, covers, step, sun)
    ground = np.maximum(heights, 0.0)
    cx, cz = cam
    i0 = (cx - start) / step
    j0 = (cz - start) / step
    base = ground[int(round(j0)), int(round(i0))]
    cy = base + eye
    yr = math.radians(yaw)
    fwd = np.array([math.sin(yr), math.cos(yr)])
    right = np.array([math.cos(yr), -math.sin(yr)])
    focal = (width / 2) / math.tan(math.radians(fov) / 2)
    horizon = height / 2 + math.tan(math.radians(pitch)) * focal
    cols = (np.arange(width) + 0.5 - width / 2) / focal
    depths = []
    d = 0.4
    while d < 4000:
        depths.append(d)
        d = d * 1.0035 + 0.03
    depths = np.array(depths, dtype=np.float32)
    k = len(depths)
    tops = np.empty((k, width), dtype=np.float32)
    paint = np.empty((k, width, 3), dtype=np.float32)
    sky_top = np.array([0.42, 0.58, 0.80], dtype=np.float32)
    haze = np.array([0.78, 0.83, 0.88], dtype=np.float32)
    for s, d in enumerate(depths):
        px = cx + fwd[0] * d + right[0] * d * cols
        pz = cz + fwd[1] * d + right[1] * d * cols
        fi = np.clip((px - start) / step, 0, n - 1.001)
        fj = np.clip((pz - start) / step, 0, n - 1.001)
        ii = fi.astype(np.int32)
        jj = fj.astype(np.int32)
        ax = fi - ii
        az = fj - jj
        h = (ground[jj, ii] * (1 - ax) * (1 - az) + ground[jj, ii + 1] * ax * (1 - az) + ground[jj + 1, ii] * (1 - ax) * az + ground[jj + 1, ii + 1] * ax * az)
        tops[s] = horizon - (h - cy) / d * focal
        c = col[jj, ii]
        wet = heights[jj, ii] < 0.0
        if wet.any():
            ray = d * math.sqrt(1 + 0) / max(cy, 0.5)
            graze = np.clip(1.0 - cy / np.sqrt(cy * cy + (d * np.sqrt(1 + cols * cols)) ** 2) * 6.0, 0.15, 0.85)
            depth = np.clip(-heights[jj, ii] / 6.0, 0, 1)[..., None]
            water = (np.array([0.16, 0.25, 0.27]) * depth + np.array([0.30, 0.36, 0.33]) * (1 - depth))
            c = np.where(wet[..., None], water * (1 - graze[..., None]) + haze * 0.9 * graze[..., None], c)
        fog = 1.0 - math.exp(-d / 2600.0)
        paint[s] = c * (1 - fog) + haze * fog
    reach = np.minimum.accumulate(tops, axis=0)
    image = np.zeros((height, width, 3), dtype=np.float32)
    depth = np.full((height, width), np.inf, dtype=np.float32)
    rows = np.arange(height, dtype=np.float32) + 0.5
    for x in range(width):
        r = reach[:, x]
        idx = np.searchsorted(-r, -rows, side='left')
        hit = idx < k
        safe = np.minimum(idx, k - 1)
        image[:, x] = np.where(hit[:, None], paint[safe, x], 0)
        depth[:, x] = np.where(hit, depths[safe], np.inf)
    sky_rows = np.clip((rows - 0) / max(horizon, 1), 0, 1)[:, None]
    sky = sky_top * (1 - sky_rows) + haze * sky_rows
    image = np.where(np.isinf(depth)[..., None], sky[:, None, :], image)

    def project(x, y, z):
        dx, dz = x - cx, z - cz
        f = dx * fwd[0] + dz * fwd[1]
        r = dx * right[0] + dz * right[1]
        return f, width / 2 + r / f * focal if f > 0.3 else None, horizon - (y - cy) / f * focal if f > 0.3 else None

    things = []
    trees, stones, plants, fall = lists
    for t in trees:
        things.append(('tree', t))
    for s_ in stones:
        if (s_[0] - cx) ** 2 + (s_[2] - cz) ** 2 < 250 ** 2:
            things.append(('stone', s_))
    for p in plants:
        if (p[0] - cx) ** 2 + (p[2] - cz) ** 2 < 90 ** 2:
            things.append(('plant', p))
    if person is not None:
        px_, pz_ = cx + right[0] * person[0] + fwd[0] * person[1], cz + right[1] * person[0] + fwd[1] * person[1]
        pi = int(round((px_ - start) / step))
        pj = int(round((pz_ - start) / step))
        things.append(('person', np.array([px_, ground[pj, pi], pz_, 1.8, 0.45, 0])))
    keyed = []
    for kind, t in things:
        f, sx, sy = project(t[0], t[1], t[2])
        if sx is None or sx < -200 or sx > width + 200:
            continue
        keyed.append((f, kind, t, sx, sy))
    keyed.sort(key=lambda e: -e[0])

    def blob(x0, y0, rx, ry, colour, f):
        if rx < 0.35 or ry < 0.35:
            return
        xa, xb = int(max(0, x0 - rx)), int(min(width, x0 + rx + 1))
        ya, yb = int(max(0, y0 - ry)), int(min(height, y0 + ry + 1))
        if xa >= xb or ya >= yb:
            return
        yy, xx = np.mgrid[ya:yb, xa:xb]
        inside = ((xx + 0.5 - x0) / rx) ** 2 + ((yy + 0.5 - y0) / ry) ** 2 <= 1.0
        inside &= depth[ya:yb, xa:xb] > f - 0.5
        fog = 1.0 - math.exp(-f / 2600.0)
        c = np.array(colour) * (1 - fog) + haze * fog
        shade = 1.0 - 0.35 * np.clip((yy + 0.5 - (y0 - ry)) / (2 * ry), 0, 1)
        image[ya:yb, xa:xb][inside] = (c[None, :] * shade[..., None])[inside]
        depth[ya:yb, xa:xb][inside] = f

    for f, kind, t, sx, sy in keyed:
        scale = focal / f
        if kind == 'tree':
            high, crown, tone = t[3], t[4], t[5]
            trunk = (0.85, 0.84, 0.80)
            tw = max(0.6, 0.12 * scale)
            blob(sx, sy - high * 0.3 * scale, tw, high * 0.3 * scale, trunk, f)
            g = (0.30 + 0.12 * tone, 0.42 + 0.12 * tone, 0.16)
            for a, b, r in ((0, 0.68, 1.0), (-0.45, 0.58, 0.7), (0.4, 0.62, 0.75), (0.1, 0.85, 0.65)):
                blob(sx + a * crown * scale, sy - b * high * scale, r * crown * scale, r * crown * 1.25 * scale, g, f - 0.01)
        elif kind == 'stone':
            size, flat, tone = t[3], t[4], t[5]
            g = 0.40 + 0.2 * tone
            blob(sx, sy - size * flat * 0.4 * scale, size * 0.5 * scale, size * flat * 0.5 * scale, (g, g, g * 0.97), f)
        elif kind == 'plant':
            wide, high, k_ = t[3], t[4], int(t[5])
            blob(sx, sy - high * 0.45 * scale, wide * 0.5 * scale, high * 0.55 * scale, PLANT_TINTS[k_], f)
        else:
            blob(sx, sy - 0.45 * scale, 0.2 * scale, 0.45 * scale, (0.25, 0.22, 0.30), f - 0.1)
            blob(sx, sy - 1.2 * scale, 0.24 * scale, 0.38 * scale, (0.55, 0.20, 0.15), f - 0.1)
            blob(sx, sy - 1.68 * scale, 0.12 * scale, 0.13 * scale, (0.85, 0.70, 0.60), f - 0.1)
    if len(fall) > 1:
        top = fall[0]
        for a, b in zip(fall[:-1], fall[1:]):
            for u in np.linspace(0, 1, 6):
                x_, z_ = a[0] + (b[0] - a[0]) * u, a[2] + (b[2] - a[2]) * u
                y0 = a[1] + (b[1] - a[1]) * u + 2.5
                f, sx, sy = project(x_, y0, z_)
                if sx is None:
                    continue
                _, _, sy1 = project(x_, a[1] + (b[1] - a[1]) * u, z_)
                ya, yb = int(max(0, sy)), int(min(height, sy1))
                xa, xb = int(max(0, sx - 1.5 * focal / f)), int(min(width, sx + 1.5 * focal / f + 1))
                if xa < xb and ya < yb:
                    region = depth[ya:yb, xa:xb]
                    mask = region > f - 3
                    image[ya:yb, xa:xb][mask] = 0.92 * image[ya:yb, xa:xb][mask] * 0.2 + 0.8 * np.array([0.92, 0.94, 0.95])
    out = np.clip(image, 0, 1) ** (1 / 1.1)
    return Image.fromarray((out * 255).astype(np.uint8))


def main():
    args = [a for a in sys.argv[1:] if not a.startswith('--')]
    person = None
    if '--person' in sys.argv:
        dx, dz = sys.argv[sys.argv.index('--person') + 1].split(',')
        person = (float(dx), float(dz))
        args = [a for a in args if a != sys.argv[sys.argv.index('--person') + 1]]
    if len(args) < 6:
        print(__doc__ or 'python tools/measure/city/fjord-view.py <raw> <png> <x> <z> <eye> <yaw> [pitch] [fov] [width] [height] [--person dx,dz]')
        return 1
    raw = load(args[0])
    pitch = float(args[6]) if len(args) > 6 else 0.0
    fov = float(args[7]) if len(args) > 7 else 70.0
    width = int(args[8]) if len(args) > 8 else 960
    height = int(args[9]) if len(args) > 9 else 540
    picture = render(raw, (float(args[2]), float(args[3])), float(args[4]), float(args[5]), pitch, fov, width, height, person)
    picture.save(args[1])
    print(args[1])
    return 0


if __name__ == '__main__':
    sys.exit(main())
