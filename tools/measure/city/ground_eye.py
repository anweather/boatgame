"""A biome test ground seen at eye height without Unity (C143's biome grounds): reads the dump the ground's tool writes (ground.bin, things.csv), ray-marches the heights with the water's surfaces, lights them by a sun with shadows, draws the scatter and a 1.8 m person for scale, and puts the views beside the hillshade on one small sheet. python3 tools/measure/city/ground_eye.py <dump folder> <hillshade png> <views file> <out png>."""
import math
import struct
import sys

import numpy as np
from PIL import Image, ImageDraw

KINDS = ["Stone", "Pebble", "Wrack", "Driftwood", "Marram", "Tussock", "Rush", "Thrift", "Gorse", "Thorn"]


def load(folder):
    with open(f"{folder}/ground.bin", "rb") as f:
        n, start, step = struct.unpack("<iff", f.read(12))
        h = np.frombuffer(f.read(4 * n * n), dtype="<f4").reshape(n, n).astype(np.float32)
        w = np.frombuffer(f.read(4 * n * n), dtype="<f4").reshape(n, n).astype(np.float32)
        c = np.frombuffer(f.read(3 * n * n), dtype=np.uint8).reshape(n, n, 3).astype(np.float32) / 255.0
    things = np.loadtxt(f"{folder}/things.csv", delimiter=",", skiprows=1, dtype=np.float32)
    return n, start, step, h, w, c, things


class Ground:
    def __init__(self, folder):
        self.n, self.start, self.step, self.h, self.w, self.c, self.things = load(folder)
        self.top = np.maximum(self.h, self.w)

    def idx(self, x, z):
        gx = np.clip((x - self.start) / self.step, 0, self.n - 1.001)
        gz = np.clip((z - self.start) / self.step, 0, self.n - 1.001)
        i = gx.astype(np.int32)
        j = gz.astype(np.int32)
        return i, j, gx - i, gz - j

    def sample(self, grid, x, z):
        i, j, fx, fz = self.idx(x, z)
        a = grid[j, i]
        b = grid[j, i + 1]
        c = grid[j + 1, i]
        d = grid[j + 1, i + 1]
        if grid.ndim == 3:
            fx = fx[..., None]
            fz = fz[..., None]
        return (a * (1 - fx) + b * fx) * (1 - fz) + (c * (1 - fx) + d * fx) * fz

    def normal(self, x, z):
        e = self.step
        dx = (self.sample(self.h, x + e, z) - self.sample(self.h, x - e, z)) / (2 * e)
        dz = (self.sample(self.h, x, z + e) - self.sample(self.h, x, z - e)) / (2 * e)
        n = np.stack([-dx, np.ones_like(dx), -dz], -1)
        return n / np.linalg.norm(n, axis=-1, keepdims=True)


LIGHTS = {
    "noon": dict(sun=(0.42, 0.85, -0.32), sun_col=(1.0, 0.96, 0.88), sky=(0.52, 0.66, 0.86), horizon=(0.75, 0.82, 0.88), amb=0.42, haze=0.0011),
    "golden": dict(sun=(-0.75, 0.16, -0.64), sun_col=(1.0, 0.72, 0.45), sky=(0.55, 0.62, 0.8), horizon=(0.95, 0.8, 0.62), amb=0.32, haze=0.0016),
}


def render(g, eye, yaw, pitch, light, size=(640, 360), fov=62.0, person=None):
    wpx, hpx = size
    lt = LIGHTS[light]
    sun = np.array(lt["sun"], np.float32)
    sun /= np.linalg.norm(sun)
    ex, ez = eye[0], eye[1]
    ey = float(g.sample(g.top, np.array([ex]), np.array([ez]))[0]) + eye[2]
    cy, sy = math.cos(math.radians(yaw)), math.sin(math.radians(yaw))
    fwd0 = np.array([sy, 0.0, cy])
    right = np.array([cy, 0.0, -sy])
    cp, sp = math.cos(math.radians(pitch)), math.sin(math.radians(pitch))
    fwd = fwd0 * cp + np.array([0, 1.0, 0]) * sp
    up = np.cross(fwd, right)
    tan = math.tan(math.radians(fov) / 2)
    us = (np.arange(wpx) + 0.5) / wpx * 2 - 1
    vs = 1 - (np.arange(hpx) + 0.5) / hpx * 2
    u, v = np.meshgrid(us * tan, vs * tan * hpx / wpx)
    d = fwd[None, None] + u[..., None] * right[None, None] + v[..., None] * up[None, None]
    d /= np.linalg.norm(d, axis=-1, keepdims=True)
    d = d.reshape(-1, 3).astype(np.float32)
    count = d.shape[0]
    t = np.full(count, 0.2, np.float32)
    hit = np.zeros(count, bool)
    alive = np.ones(count, bool)
    far = 1400.0
    while alive.any():
        k = np.nonzero(alive)[0]
        tk = t[k]
        px = ex + d[k, 0] * tk
        py = ey + d[k, 1] * tk
        pz = ez + d[k, 2] * tk
        under = py < g.sample(g.top, px, pz)
        if under.any():
            kk = k[under]
            lo = t[kk] - (0.04 + 0.01 * t[kk])
            hi = t[kk].copy()
            for _ in range(7):
                mid = (lo + hi) * 0.5
                below = ey + d[kk, 1] * mid < g.sample(g.top, ex + d[kk, 0] * mid, ez + d[kk, 2] * mid)
                hi = np.where(below, mid, hi)
                lo = np.where(below, lo, mid)
            t[kk] = hi
            hit[kk] = True
            alive[kk] = False
        rest = k[~under]
        t[rest] += 0.04 + 0.01 * t[rest]
        gone = rest[(t[rest] > far) | ((ey + d[rest, 1] * t[rest]) > 120) & (d[rest, 1] > 0)]
        alive[gone] = False
    px = ex + d[:, 0] * t
    pz = ez + d[:, 2] * t
    py = ey + d[:, 1] * t
    sky_t = np.clip(d[:, 1] * 3, 0, 1)[:, None]
    col = np.array(lt["horizon"])[None] * (1 - sky_t) + np.array(lt["sky"])[None] * sky_t
    sun_dot = np.clip(d @ sun, 0, 1)
    col = col + np.array(lt["sun_col"])[None] * (sun_dot ** 200)[:, None] * 2 + np.array(lt["sun_col"])[None] * (sun_dot ** 8)[:, None] * 0.15
    depth = np.full(count, np.inf, np.float32)
    k = np.nonzero(hit)[0]
    if k.size:
        hx, hz, hy = px[k], pz[k], py[k]
        ground = g.sample(g.h, hx, hz)
        water = g.sample(g.w, hx, hz)
        wet = water > ground + 0.003
        nrm = g.normal(hx, hz)
        alb = g.sample(g.c, hx, hz)
        shade = shadow(g, hx, hy, hz, sun)
        lam = np.clip(nrm @ sun, 0, 1) * shade
        amb = lt["amb"] * (0.55 + 0.45 * nrm[:, 1])
        lit = alb * (np.array(lt["sun_col"])[None] * lam[:, None] * 1.05 + np.array(lt["sky"])[None] * amb[:, None])
        wdepth = np.clip(water - ground, 0, 5)
        fres = 0.04 + 0.96 * (1 - np.clip(-d[k, 1], 0, 1)) ** 5
        refl = np.array(lt["horizon"])[None] * 0.85
        body = np.stack([0.06 + 0.1 * np.exp(-wdepth * 1.5), 0.14 + 0.16 * np.exp(-wdepth * 1.2), 0.2 + 0.08 * np.exp(-wdepth)], -1)
        seen = lit * np.exp(-wdepth * 2.2)[:, None] + body * (1 - np.exp(-wdepth * 2.2))[:, None]
        wcol = seen * (1 - fres[:, None]) + refl * fres[:, None]
        hv = (sun - d[k]) / np.linalg.norm(sun - d[k], axis=-1, keepdims=True)
        wcol += np.array(lt["sun_col"])[None] * (np.clip(hv[:, 1], 0, 1) ** 300)[:, None] * 3 * shade[:, None]
        foam = np.clip(1 - wdepth / 0.12, 0, 1) * (water < 0.05)
        wcol = wcol * (1 - foam[:, None] * 0.6) + 0.85 * foam[:, None] * 0.6
        out = np.where(wet[:, None], wcol, lit)
        fog = np.exp(-t[k] * lt["haze"])[:, None]
        col[k] = out * fog + np.array(lt["horizon"])[None] * (1 - fog)
        depth[k] = t[k]
    img = col.reshape(hpx, wpx, 3)
    zbuf = depth.reshape(hpx, wpx)
    cam = (np.array([ex, ey, ez]), fwd, right, up, tan, wpx, hpx)
    draw_things(img, zbuf, g, cam, lt, sun)
    if person is not None:
        draw_person(img, zbuf, g, cam, person, lt)
    img = np.clip(img, 0, 1) ** (1 / 1.15)
    return Image.fromarray((img * 255).astype(np.uint8))


def shadow(g, x, y, z, sun):
    s = np.ones(x.shape, np.float32)
    t = np.full(x.shape, 0.3, np.float32)
    alive = np.ones(x.shape, bool)
    for _ in range(140):
        k = np.nonzero(alive)[0]
        if k.size == 0:
            break
        tk = t[k]
        px = x[k] + sun[0] * tk
        py = y[k] + 0.05 + sun[1] * tk
        pz = z[k] + sun[2] * tk
        under = py < g.sample(g.h, px, pz)
        s[k[under]] = 0.0
        alive[k[under]] = False
        t[k] += 0.25 + 0.04 * tk
        alive[k[(t[k] > 400) | (py > 80)]] = False
    return s


def project(cam, p):
    pos, fwd, right, up, tan, wpx, hpx = cam
    r = p - pos
    zc = r @ fwd
    xc = r @ right
    yc = r @ up
    sx = (xc / (zc * tan) + 1) * 0.5 * wpx
    sy = (1 - yc / (zc * tan * hpx / wpx)) * 0.5 * hpx
    return sx, sy, zc


def blob(img, zbuf, cx, cy, rx, ry, depth, colour, top_only=False):
    x0, x1 = int(max(0, cx - rx - 1)), int(min(img.shape[1], cx + rx + 2))
    y0, y1 = int(max(0, cy - ry - 1)), int(min(img.shape[0], cy + (0 if top_only else ry) + 2))
    if x0 >= x1 or y0 >= y1:
        return
    yy, xx = np.mgrid[y0:y1, x0:x1]
    m = ((xx + 0.5 - cx) / max(rx, 0.5)) ** 2 + ((yy + 0.5 - cy) / max(ry, 0.5)) ** 2 <= 1
    if top_only:
        m &= yy + 0.5 <= cy
    m &= zbuf[y0:y1, x0:x1] > depth - 0.05
    shade = np.clip(1.15 - 0.5 * (yy + 0.5 - (cy - ry)) / max(2 * ry, 1), 0.55, 1.15)[..., None]
    img[y0:y1, x0:x1][m] = (np.array(colour)[None, None] * shade)[m]
    zbuf[y0:y1, x0:x1][m] = depth


def line(img, zbuf, a, b, depth, colour, width=1.0):
    n = int(max(abs(b[0] - a[0]), abs(b[1] - a[1])) * 1.5) + 2
    for s in np.linspace(0, 1, n):
        x = a[0] + (b[0] - a[0]) * s
        y = a[1] + (b[1] - a[1]) * s
        r = width * 0.5
        xi0, xi1 = int(max(0, x - r)), int(min(img.shape[1], x + r + 1))
        yi0, yi1 = int(max(0, y - r)), int(min(img.shape[0], y + r + 1))
        if xi0 >= xi1 or yi0 >= yi1:
            continue
        m = zbuf[yi0:yi1, xi0:xi1] > depth - 0.05
        img[yi0:yi1, xi0:xi1][m] = colour
        zbuf[yi0:yi1, xi0:xi1][m] = depth


def draw_things(img, zbuf, g, cam, lt, sun):
    pos, fwd = cam[0], cam[1]
    th = g.things
    rel = th[:, 1:4] - pos[None]
    dist = np.linalg.norm(rel, axis=1)
    ahead = rel @ fwd
    kind = th[:, 0].astype(int)
    reach = np.where(kind == 1, 18, np.where(kind == 9, 600, np.where(kind == 8, 300, 160)))
    keep = (ahead > 0.4) & (dist < reach)
    order = np.argsort(-dist[keep])
    rows = th[keep][order]
    sunlit = np.array(lt["sun_col"]) * 0.9 + np.array(lt["sky"]) * lt["amb"]
    rng_tone = lambda tone, a, b: np.array(a) * (1 - tone) + np.array(b) * tone
    for k, x, y, z, size, high, turn, tone, shape in rows:
        k = int(k)
        foot = np.array([x, y, z])
        sx, sy, zc = project(cam, foot)
        if zc <= 0.3 or sx < -50 or sx > img.shape[1] + 50 or sy < -50 or sy > img.shape[0] + 200:
            continue
        scale = img.shape[1] / (2 * cam[4] * zc)
        if k in (0, 1):
            col = rng_tone(tone, (0.42, 0.4, 0.37), (0.62, 0.59, 0.54)) * sunlit
            rx = max(size * 0.5 * scale, 0.6)
            ry = max(size * high * scale, 0.5)
            blob(img, zbuf, sx, sy, rx, ry, zc, col, top_only=True)
        elif k == 2:
            col = rng_tone(tone, (0.14, 0.12, 0.05), (0.25, 0.2, 0.08)) * sunlit
            blob(img, zbuf, sx, sy, max(size * 0.5 * scale, 0.6), max(high * scale * 1.5, 0.5), zc, col, top_only=True)
        elif k == 3:
            a = math.radians(turn)
            half = np.array([math.sin(a), 0, math.cos(a)]) * size * 0.5
            p0 = project(cam, foot - half + [0, high * 0.5, 0])
            p1 = project(cam, foot + half + [0, high * 0.5, 0])
            if p0[2] > 0.3 and p1[2] > 0.3:
                line(img, zbuf, p0, p1, zc, rng_tone(tone, (0.6, 0.55, 0.48), (0.8, 0.76, 0.68)) * sunlit, max(high * scale, 1))
        elif k in (4, 5, 6):
            base = {4: ((0.55, 0.56, 0.35), (0.72, 0.7, 0.48)), 5: ((0.33, 0.4, 0.18), (0.5, 0.52, 0.28)), 6: ((0.16, 0.28, 0.1), (0.3, 0.38, 0.16))}[k]
            col = rng_tone(tone, *base) * sunlit
            blades = 9 if k != 5 else 7
            for b in range(blades):
                ang = (b + 0.5) / blades * math.pi * 2 + turn * 0.017
                lean = (0.55 if k == 4 else 0.35) * ((b * 37 % 11) / 11.0)
                tip = foot + np.array([math.cos(ang) * size * 0.5 * (0.3 + lean), high * (0.7 + 0.3 * ((b * 13 % 7) / 7.0)), math.sin(ang) * size * 0.5 * (0.3 + lean)])
                base_p = foot + np.array([math.cos(ang) * size * 0.12, 0, math.sin(ang) * size * 0.12])
                p0 = project(cam, base_p)
                p1 = project(cam, tip)
                if p0[2] > 0.3 and p1[2] > 0.3:
                    line(img, zbuf, p0, p1, zc, col * (0.75 + 0.25 * ((b * 7) % 5) / 4), max(0.02 * scale, 1))
        elif k == 7:
            col = rng_tone(tone, (0.32, 0.4, 0.2), (0.4, 0.45, 0.24)) * sunlit
            blob(img, zbuf, sx, sy, max(size * 0.5 * scale, 0.5), max(high * scale, 0.5), zc, col, top_only=True)
            if size * scale > 3:
                blob(img, zbuf, sx, sy - high * scale * 0.9, max(size * 0.3 * scale, 0.5), max(size * 0.12 * scale, 0.5), zc - 0.01, (0.85, 0.55, 0.65), top_only=False)
        elif k == 8:
            col = rng_tone(tone, (0.14, 0.2, 0.06), (0.22, 0.27, 0.08)) * sunlit
            blob(img, zbuf, sx, sy, max(size * 0.5 * scale, 0.6), max(high * scale, 0.6), zc, col, top_only=True)
        elif k == 9:
            a = math.radians(turn)
            leanv = np.array([math.sin(a), 0, math.cos(a)])
            crown = foot + np.array([0, high * 0.8, 0]) + leanv * high * 0.35
            p0 = project(cam, foot)
            p1 = project(cam, crown)
            if p1[2] > 0.3:
                line(img, zbuf, p0, p1, zc, np.array((0.25, 0.2, 0.15)) * sunlit, max(0.25 * scale, 1))
                cs = img.shape[1] / (2 * cam[4] * p1[2])
                blob(img, zbuf, p1[0], p1[1], max(size * 0.5 * cs, 0.8), max(high * 0.3 * cs, 0.6), p1[2], rng_tone(tone, (0.12, 0.18, 0.07), (0.2, 0.25, 0.1)) * sunlit)


def draw_person(img, zbuf, g, cam, at, lt):
    x, z = at
    y = float(g.sample(g.top, np.array([x]), np.array([z]))[0])
    foot = np.array([x, y, z])
    sx, sy, zc = project(cam, foot)
    if zc <= 0.3:
        return
    scale = img.shape[1] / (2 * cam[4] * zc)
    sunlit = np.array(lt["sun_col"]) * 0.8 + np.array(lt["sky"]) * lt["amb"]
    legs = np.array((0.15, 0.15, 0.2)) * sunlit
    coat = np.array((0.7, 0.12, 0.08)) * sunlit
    skin = np.array((0.75, 0.55, 0.42)) * sunlit
    line(img, zbuf, (sx - 0.08 * scale, sy), (sx - 0.08 * scale, sy - 0.85 * scale), zc, legs, max(0.13 * scale, 1))
    line(img, zbuf, (sx + 0.08 * scale, sy), (sx + 0.08 * scale, sy - 0.85 * scale), zc, legs, max(0.13 * scale, 1))
    blob(img, zbuf, sx, sy - 1.17 * scale, 0.22 * scale, 0.34 * scale, zc - 0.01, coat)
    blob(img, zbuf, sx, sy - 1.68 * scale, 0.11 * scale, 0.12 * scale, zc - 0.01, skin)


def views(path):
    out = []
    for raw in open(path):
        raw = raw.strip()
        if not raw or raw.startswith("#"):
            continue
        parts = raw.split()
        name, light = parts[0], parts[1]
        ex, ez, eh, yaw, pitch = map(float, parts[2:7])
        person = tuple(map(float, parts[7].split(","))) if len(parts) > 7 else None
        out.append((name, light, (ex, ez, eh), yaw, pitch, person))
    return out


def main():
    folder, hill, spec, into = sys.argv[1:5]
    g = Ground(folder)
    shots = []
    for name, light, eye, yaw, pitch, person in views(spec):
        im = render(g, eye, yaw, pitch, light, person=person)
        ImageDraw.Draw(im).text((6, 4), name, fill=(255, 255, 255))
        shots.append(im)
        print(name, flush=True)
    above = Image.open(hill).convert("RGB").resize((360, 360), Image.LANCZOS)
    cols = 2
    rows = (len(shots) + cols - 1) // cols
    sheet = Image.new("RGB", (360 + cols * 640, max(360, rows * 360)), (20, 20, 20))
    sheet.paste(above, (0, 0))
    for i, im in enumerate(shots):
        sheet.paste(im, (360 + (i % cols) * 640, (i // cols) * 360))
    sheet.save(into, optimize=True)
    for i, im in enumerate(shots):
        im.save(into.replace(".png", f"-{i}.png"))


if __name__ == "__main__":
    main()
