"""A village plan seen at eye height without Unity (C145): the raw ground and plan a village tool writes (heights.f32,
wooded.f32, plan.json), drawn as flat-shaded blocks in a small z-buffer: the ground with its lanes, yards and the
brook, each pad's cut scar and its retaining wall or batter, the buildings' walls and roofs, the works, stumps, clutter
and the trees left standing. A rough check of the plan's shape and lie, not its look.

python tools/measure/city/village_eye.py <folder> <out.png> <eye x,z> <look x,z> [width height]
"""

import json
import math
import sys

import numpy as np
from PIL import Image

SKY = np.array([0.72, 0.8, 0.88])
SUN = np.array([-0.5, 0.75, -0.35])
SUN = SUN / np.linalg.norm(SUN)


class Ground:
    def __init__(self, folder):
        plan = json.load(open(f"{folder}/plan.json"))
        x0, z0, nx, nz, step = plan["window"]
        self.x0, self.z0, self.nx, self.nz, self.step = x0, z0, int(nx), int(nz), step
        self.h = np.fromfile(f"{folder}/heights.f32", np.float32).reshape(self.nz, self.nx)
        self.w = np.fromfile(f"{folder}/wooded.f32", np.float32).reshape(self.nz, self.nx)
        self.water = plan["water"]
        self.plan = plan

    def at(self, x, z):
        fx = min(max((x - self.x0) / self.step, 0), self.nx - 1.001)
        fz = min(max((z - self.z0) / self.step, 0), self.nz - 1.001)
        i, j = int(fx), int(fz)
        tx, tz = fx - i, fz - j
        a = self.h[j, i] * (1 - tx) + self.h[j, i + 1] * tx
        b = self.h[j + 1, i] * (1 - tx) + self.h[j + 1, i + 1] * tx
        return float(a * (1 - tz) + b * tz)


def inside(poly, x, z):
    c = False
    n = len(poly)
    for i in range(n):
        xi, zi = poly[i]
        xj, zj = poly[i - 1]
        if (zi > z) != (zj > z) and x < (xj - xi) * (z - zi) / (zj - zi) + xi:
            c = not c
    return c


def seg_dist(p, a, b):
    ax, az = a
    bx, bz = b
    dx, dz = bx - ax, bz - az
    t = max(0.0, min(1.0, ((p[0] - ax) * dx + (p[1] - az) * dz) / max(1e-9, dx * dx + dz * dz)))
    return math.hypot(p[0] - ax - dx * t, p[1] - az - dz * t)


class Camera:
    def __init__(self, eye, look, width, height, fov=62.0):
        self.eye = np.array(eye, float)
        f = np.array(look, float) - self.eye
        f /= np.linalg.norm(f)
        r = np.cross(f, [0, 1, 0])
        r /= np.linalg.norm(r)
        u = np.cross(r, f)
        self.f, self.r, self.u = f, r, u
        self.width, self.height = width, height
        self.scale = (width / 2) / math.tan(math.radians(fov) / 2)

    def project(self, pts):
        d = pts - self.eye
        x = d @ self.r
        y = d @ self.u
        z = d @ self.f
        sx = self.width / 2 + x / np.maximum(z, 1e-3) * self.scale
        sy = self.height / 2 - y / np.maximum(z, 1e-3) * self.scale
        return sx, sy, z


class Canvas:
    def __init__(self, cam):
        self.cam = cam
        self.c = np.tile(SKY, (cam.height, cam.width, 1))
        self.z = np.full((cam.height, cam.width), np.inf)

    def tri(self, pts, colour):
        pts = np.asarray(pts, float)
        sx, sy, z = self.cam.project(pts)
        if (z < 0.3).any() or (z > 900).all():
            return
        x0, x1 = int(max(0, math.floor(sx.min()))), int(min(self.cam.width - 1, math.ceil(sx.max())))
        y0, y1 = int(max(0, math.floor(sy.min()))), int(min(self.cam.height - 1, math.ceil(sy.max())))
        if x0 > x1 or y0 > y1:
            return
        n = np.cross(pts[1] - pts[0], pts[2] - pts[0])
        ln = np.linalg.norm(n)
        if ln < 1e-9:
            return
        n /= ln
        if n[1] < 0:
            n = -n
        lit = 0.45 + 0.55 * max(0.0, float(n @ SUN))
        gx, gy = np.meshgrid(np.arange(x0, x1 + 1) + 0.5, np.arange(y0, y1 + 1) + 0.5)
        (ax, bx, cx), (ay, by, cy) = sx, sy
        den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(den) < 1e-9:
            return
        l1 = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / den
        l2 = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / den
        l3 = 1 - l1 - l2
        m = (l1 >= -1e-6) & (l2 >= -1e-6) & (l3 >= -1e-6)
        if not m.any():
            return
        iz = l1 / z[0] + l2 / z[1] + l3 / z[2]
        depth = 1 / np.maximum(iz, 1e-9)
        zb = self.z[y0:y1 + 1, x0:x1 + 1]
        m &= depth < zb
        if not m.any():
            return
        zb[m] = depth[m]
        fog = np.clip((depth[m] - 60) / 500, 0, 0.75)[:, None]
        col = np.array(colour) * lit
        self.c[y0:y1 + 1, x0:x1 + 1][m] = col * (1 - fog) + SKY * fog

    def quad(self, a, b, c, d, colour):
        self.tri([a, b, c], colour)
        self.tri([a, c, d], colour)


def corners(o, wide, deep, grow=0.0):
    a = math.radians(o["facing"])
    f = np.array([math.cos(a), math.sin(a)])
    s = np.array([-f[1], f[0]])
    c = np.array([o["x"], o["z"]])
    hw, hd = wide / 2 + grow, deep / 2 + grow
    return [c - s * hw + f * hd, c + s * hw + f * hd, c + s * hw - f * hd, c - s * hw - f * hd], f, s, c


def P(p2, y):
    return [float(p2[0]), float(y), float(p2[1])]


def ground_colour(g, x, z, h):
    plan = g.plan
    if h < g.water:
        return (0.25, 0.36, 0.42)
    for y in plan["yards"]:
        if inside(y["edge"], x, z):
            return {"Chips": (0.62, 0.52, 0.36), "Ash": (0.12, 0.11, 0.1), "Garden": (0.36, 0.26, 0.18)}.get(y["surface"], (0.46, 0.4, 0.3))
    for wk in plan["works"]:
        if wk["kind"] in ("Clamp", "OldHearth") and math.hypot(x - wk["x"], z - wk["z"]) < wk["wide"] / 2 + 1.5:
            return (0.1, 0.09, 0.09) if wk["kind"] == "Clamp" else (0.2, 0.18, 0.15)
    for l in plan["lanes"]:
        for k in range(1, len(l["line"])):
            if seg_dist((x, z), l["line"][k - 1], l["line"][k]) < l["width"] / 2:
                return (0.5, 0.42, 0.3)
    if inside(plan["field"], x, z):
        return (0.45, 0.47, 0.24)
    wooded = g.w[int(round((z - g.z0) / g.step)), int(round((x - g.x0) / g.step))] if g.x0 <= x < g.x0 + g.nx - 1 and g.z0 <= z < g.z0 + g.nz - 1 else 1.0
    return tuple(np.array((0.42, 0.5, 0.25)) * (1 - wooded) + np.array((0.25, 0.27, 0.14)) * wooded)


def pad_floor_at(g, x, z):
    for o in g.plan["buildings"] + [w for w in g.plan["works"] if w["kind"] in ("Sawpit", "Clamp", "Terrace", "LogStack", "Cordwood")]:
        cs, f, s, c = corners(o, o["wide"], o["deep"], 0.5)
        if inside([tuple(p) for p in cs], x, z):
            return o["floor"] - (0.15 if "use" in o else 0.0)
    return None


def draw_ground(cv, g, cam, reach):
    ex, ez = cam.eye[0], cam.eye[2]
    fwd = np.array([cam.f[0], cam.f[2]])
    fwd /= np.linalg.norm(fwd)
    for near, far, step in ((0, 60, 1.0), (60, 160, 2.0), (160, reach, 5.0)):
        xs = np.arange(math.floor((ex - far) / step) * step, ex + far + step, step)
        zs = np.arange(math.floor((ez - far) / step) * step, ez + far + step, step)
        hh = {}
        for x in xs:
            for z in zs:
                h = g.at(x, z)
                if step == 1.0:
                    pf = pad_floor_at(g, x, z)
                    if pf is not None:
                        h = pf
                hh[(x, z)] = h
        for x in xs[:-1]:
            for z in zs[:-1]:
                cx, cz = x + step / 2, z + step / 2
                d = math.hypot(cx - ex, cz - ez)
                if d < near - step or d > far:
                    continue
                if (cx - ex) * fwd[0] + (cz - ez) * fwd[1] < -step * 2:
                    continue
                h = [hh[(x, z)], hh[(x + step, z)], hh[(x + step, z + step)], hh[(x, z + step)]]
                col = ground_colour(g, cx, cz, min(h))
                cv.quad([x, h[0], z], [x + step, h[1], z], [x + step, h[2], z + step], [x, h[3], z + step], col)
                if min(h) < g.water and step <= 2:
                    w = g.water
                    cv.quad([x, w, z], [x + step, w, z], [x + step, w, z + step], [x, w, z + step], (0.3, 0.4, 0.45))


def box(cv, cs, lo, hi, colour):
    for k in range(4):
        a, b = cs[k], cs[(k + 1) % 4]
        cv.quad(P(a, lo), P(b, lo), P(b, hi), P(a, hi), colour)
    cv.quad(P(cs[0], hi), P(cs[1], hi), P(cs[2], hi), P(cs[3], hi), colour)


WALL = {"Log": (0.42, 0.3, 0.2), "Wattle": (0.66, 0.6, 0.48), "Plank": (0.5, 0.38, 0.26), "Open": (0.35, 0.27, 0.2)}
ROOF = {"Thatch": (0.55, 0.45, 0.28), "Shingle": (0.38, 0.32, 0.28), "Turf": (0.3, 0.36, 0.18), "Bark": (0.3, 0.24, 0.18)}


def draw_building(cv, g, b):
    cs, f, s, c = corners(b, b["wide"], b["deep"])
    floor = b["floor"]
    wall = WALL[b["walls"]]
    roof = ROOF[b["cover"]]
    lo = floor - 0.4
    if b["roof"] == "Cone":
        r = b["wide"] / 2
        top = [c[0], floor + b["ridge"], c[1]]
        n = 10
        for k in range(n):
            a0, a1 = 2 * math.pi * k / n, 2 * math.pi * (k + 1) / n
            p0 = [c[0] + r * math.cos(a0), floor, c[1] + r * math.sin(a0)]
            p1 = [c[0] + r * math.cos(a1), floor, c[1] + r * math.sin(a1)]
            cv.tri([p0, p1, top], roof)
        return
    eaves = floor + b["eaves"]
    if b["walls"] == "Open":
        for p in cs:
            box(cv, [p + d for d in ([-0.12, -0.12], [0.12, -0.12], [0.12, 0.12], [-0.12, 0.12])], lo, eaves, wall)
    else:
        box(cv, cs, lo, eaves, wall)
        door = c + f * (b["deep"] / 2 + 0.02)
        cv.quad(P(door - s * 0.45, floor), P(door + s * 0.45, floor), P(door + s * 0.45, floor + 1.8), P(door - s * 0.45, floor + 1.8), (0.1, 0.08, 0.07))
    o = 0.45
    ec, ef, es, _ = corners(b, b["wide"], b["deep"], o)
    ridge = floor + b["ridge"]
    if b["roof"] == "LeanTo":
        hi = [P(ec[2], ridge), P(ec[3], ridge)]
        cv.quad(P(ec[0], eaves), P(ec[1], eaves), hi[0], hi[1], roof)
        for a, bb in ((0, 3), (1, 2)):
            cv.tri([P(ec[a], eaves), P(ec[bb], eaves), P(ec[bb], ridge)], wall)
        return
    hw, hd = b["wide"] / 2 + o, b["deep"] / 2 + o
    if b["roof"] == "Hipped":
        inset = max(0.0, hw - hd)
        r0, r1 = c - s * inset, c + s * inset
        cv.quad(P(ec[0], eaves), P(ec[1], eaves), P(r1, ridge), P(r0, ridge), roof)
        cv.quad(P(ec[2], eaves), P(ec[3], eaves), P(r0, ridge), P(r1, ridge), roof)
        cv.tri([P(ec[1], eaves), P(ec[2], eaves), P(r1, ridge)], roof)
        cv.tri([P(ec[3], eaves), P(ec[0], eaves), P(r0, ridge)], roof)
    else:
        r0, r1 = c - s * hw, c + s * hw
        cv.quad(P(ec[0], eaves), P(ec[1], eaves), P(r1, ridge), P(r0, ridge), roof)
        cv.quad(P(ec[2], eaves), P(ec[3], eaves), P(r0, ridge), P(r1, ridge), roof)
        cv.tri([P(ec[3], eaves), P(ec[0], eaves), P(r0, ridge)], wall)
        cv.tri([P(ec[1], eaves), P(ec[2], eaves), P(r1, ridge)], wall)


def draw_pad_faces(cv, g, o, floor):
    cs, f, s, c = corners(o, o["wide"], o["deep"], 0.5)
    for k in range(4):
        a, b = cs[k], cs[(k + 1) % 4]
        for t in np.linspace(0, 1, 6)[:-1]:
            p = a + (b - a) * t
            q = a + (b - a) * (t + 0.2)
            out = (p + q) / 2 - c
            out = out / max(1e-6, np.linalg.norm(out))
            gp, gq = g.at(*(p + out * 0.6)), g.at(*(q + out * 0.6))
            if min(gp, gq) > floor + 0.25:
                cv.quad(P(p, floor), P(q, floor), P(q + out * 0.6, gq), P(p + out * 0.6, gp), (0.42, 0.3, 0.2))
            elif max(gp, gq) < floor - 0.5:
                cv.quad(P(p, min(gp, gq) - 0.2), P(q, min(gp, gq) - 0.2), P(q, floor + 0.15), P(p, floor + 0.15), (0.5, 0.49, 0.45))
            elif max(gp, gq) < floor - 0.15:
                cv.quad(P(p, floor), P(q, floor), P(q + out * 0.6, gq), P(p + out * 0.6, gp), (0.4, 0.42, 0.24))


def draw_work(cv, g, w):
    cs, f, s, c = corners(w, w["wide"], w["deep"])
    fl = w["floor"]
    k = w["kind"]
    if k in ("LogStack", "Cordwood"):
        box(cv, cs, fl, fl + w["high"], (0.5, 0.36, 0.22) if k == "LogStack" else (0.45, 0.33, 0.22))
    elif k == "Clamp":
        r = w["wide"] / 2 - 0.5
        top = [c[0], fl + w["high"], c[1]]
        for i in range(12):
            a0, a1 = 2 * math.pi * i / 12, 2 * math.pi * (i + 1) / 12
            cv.tri([[c[0] + r * math.cos(a0), fl, c[1] + r * math.sin(a0)], [c[0] + r * math.cos(a1), fl, c[1] + r * math.sin(a1)], top], (0.16, 0.15, 0.13))
    elif k == "Sawpit":
        box(cv, cs, fl - 0.05, fl + 0.05, (0.08, 0.06, 0.05))
        for t in (-0.4, 0.0, 0.4):
            p = c + s * t * w["wide"]
            box(cv, [p - s * 0.12 - f * 1.0, p + s * 0.12 - f * 1.0, p + s * 0.12 + f * 1.0, p - s * 0.12 + f * 1.0], fl, fl + 0.25, (0.45, 0.33, 0.2))
    elif k == "KeptTree":
        draw_tree(cv, [w["x"], fl, w["z"], w["high"], w["wide"] / 2, "Broadleaf", 0.25])
    elif k == "Bridge":
        box(cv, cs, g.water + 0.6, g.water + 0.8, (0.42, 0.3, 0.2))
    elif k == "Ford":
        box(cv, cs, g.water - 0.25, g.water + 0.02, (0.5, 0.48, 0.42))
    elif k == "Dipping":
        box(cv, cs, g.water - 0.1, g.water + 0.15, (0.55, 0.53, 0.5))


def draw_fence(cv, g, a, b, kind):
    col = {"Wattle": (0.55, 0.45, 0.3), "DeadHedge": (0.33, 0.27, 0.2), "Hedge": (0.18, 0.3, 0.12), "Pales": (0.62, 0.58, 0.5)}.get(kind)
    if col is None:
        return
    high = {"Wattle": 1.1, "DeadHedge": 1.0, "Hedge": 1.6, "Pales": 1.2}[kind]
    thick = {"Hedge": 0.5, "DeadHedge": 0.6}.get(kind, 0.06)
    a, b = np.array(a), np.array(b)
    n = max(1, int(np.linalg.norm(b - a) / 2.0))
    d = (b - a) / max(1e-6, np.linalg.norm(b - a))
    side = np.array([-d[1], d[0]]) * thick / 2
    for i in range(n):
        p, q = a + (b - a) * i / n, a + (b - a) * (i + 1) / n
        gp, gq = g.at(*p), g.at(*q)
        cv.quad(P(p + side, gp), P(q + side, gq), P(q + side, gq + high), P(p + side, gp + high), col)
        if thick > 0.1:
            cv.quad(P(p - side, gp), P(q - side, gq), P(q - side, gq + high), P(p - side, gp + high), col)
            cv.quad(P(p + side, gp + high), P(q + side, gq + high), P(q - side, gq + high), P(p - side, gp + high), col)


def draw_tree(cv, t):
    x, y, z, high, crown, kind, clear = t
    if kind in ("Log", "Mat"):
        return
    if kind == "Snag":
        crown = 0.0
    trunk = (0.3, 0.24, 0.17)
    r = max(0.12, high * 0.012)
    cut = high * (clear if kind != "Conifer" else max(clear, 0.1))
    box(cv, [np.array([x - r, z - r]), np.array([x + r, z - r]), np.array([x + r, z + r]), np.array([x - r, z + r])], y, y + max(cut, 1.0) if crown > 0 else y + high, trunk)
    if crown <= 0:
        return
    n = 7
    if kind == "Conifer":
        top = [x, y + high, z]
        for i in range(n):
            a0, a1 = 2 * math.pi * i / n, 2 * math.pi * (i + 1) / n
            cv.tri([[x + crown * math.cos(a0), y + cut, z + crown * math.sin(a0)], [x + crown * math.cos(a1), y + cut, z + crown * math.sin(a1)], top], (0.1, 0.2, 0.1))
    else:
        mid = y + (cut + high) / 2
        hr = (high - cut) / 2
        green = (0.2, 0.3, 0.12) if kind != "Shrub" else (0.22, 0.3, 0.14)
        rings = [(mid - hr, 0.0), (mid - hr * 0.4, crown), (mid + hr * 0.4, crown), (mid + hr, 0.0)]
        for (y0, r0), (y1, r1) in zip(rings, rings[1:]):
            for i in range(n):
                a0, a1 = 2 * math.pi * i / n, 2 * math.pi * (i + 1) / n
                p = [[x + r0 * math.cos(a0), y0, z + r0 * math.sin(a0)], [x + r0 * math.cos(a1), y0, z + r0 * math.sin(a1)], [x + r1 * math.cos(a1), y1, z + r1 * math.sin(a1)], [x + r1 * math.cos(a0), y1, z + r1 * math.sin(a0)]]
                cv.quad(*p, green)


def thing(cv, g, kind, x, z, facing):
    y = g.at(x, z)
    pad = pad_floor_at(g, x, z)
    if pad is not None:
        y = pad
    size = {"Cart": (3.2, 1.6, 1.2), "Sledge": (2.6, 1.0, 0.4), "Woodpile": (2.6, 0.9, 1.3), "Bench": (1.6, 0.4, 0.45), "Trestle": (2.2, 0.5, 0.9),
            "Sawhorse": (1.1, 0.5, 0.8), "Ladder": (0.5, 0.2, 3.4), "Washing": (4.0, 0.05, 1.6), "Hurdle": (1.8, 0.1, 1.0), "Barrow": (1.4, 0.6, 0.6),
            "HenCoop": (1.2, 0.8, 0.8), "Kindling": (1.4, 1.4, 0.8), "WaterButt": (0.7, 0.7, 0.95), "Barrel": (0.6, 0.6, 0.85), "CharcoalSacks": (1.4, 0.9, 0.7),
            "Grindstone": (0.9, 0.5, 1.0), "ChoppingBlock": (0.5, 0.5, 0.55), "Skep": (0.5, 0.5, 0.5)}.get(kind, (0.45, 0.45, 0.4))
    o = {"x": x, "z": z, "facing": facing}
    cs, f, s, c = corners(o, size[0], size[1])
    col = (0.2, 0.18, 0.17) if kind == "CharcoalSacks" else (0.55, 0.42, 0.28) if kind in ("Woodpile", "Kindling") else (0.4, 0.3, 0.22)
    box(cv, cs, y, y + size[2], col)


def main():
    folder, out = sys.argv[1], sys.argv[2]
    ex, ez = map(float, sys.argv[3].split(","))
    lx, lz = map(float, sys.argv[4].split(","))
    width = int(sys.argv[5]) if len(sys.argv) > 5 else 640
    height = int(sys.argv[6]) if len(sys.argv) > 6 else 360
    g = Ground(folder)
    eye = [ex, g.at(ex, ez) + 1.65, ez]
    look = [lx, g.at(lx, lz) + 1.4, lz]
    cam = Camera(eye, look, width, height)
    cv = Canvas(cam)
    reach = 260.0
    fwd = np.array([lx - ex, lz - ez])
    fwd /= np.linalg.norm(fwd)

    def ahead(x, z, slack=4.0):
        return (x - ex) * fwd[0] + (z - ez) * fwd[1] > -slack and math.hypot(x - ex, z - ez) < reach

    draw_ground(cv, g, cam, reach)
    plan = g.plan
    pads = [(b, b["floor"] - 0.15) for b in plan["buildings"]] + [(w, w["floor"]) for w in plan["works"] if w["kind"] in ("Sawpit", "Clamp", "Terrace", "LogStack", "Cordwood")]
    for o, floor in pads:
        if ahead(o["x"], o["z"], 12):
            draw_pad_faces(cv, g, o, floor)
    for b in plan["buildings"]:
        if ahead(b["x"], b["z"], 10):
            draw_building(cv, g, b)
    for w in plan["works"]:
        if ahead(w["x"], w["z"], 10):
            draw_work(cv, g, w)
    for p in plan["plots"]:
        e = p["edge"]
        for k in range(len(e)):
            a, b = e[k], e[(k + 1) % len(e)]
            if ahead(*a, 6) or ahead(*b, 6):
                draw_fence(cv, g, a, b, p["bounds"][k])
    for st in plan["stumps"]:
        if ahead(st[0], st[1]) and math.hypot(st[0] - ex, st[1] - ez) < 90:
            y = g.at(st[0], st[1])
            r = st[2] / 2
            box(cv, [np.array([st[0] - r, st[1] - r]), np.array([st[0] + r, st[1] - r]), np.array([st[0] + r, st[1] + r]), np.array([st[0] - r, st[1] + r])], y, y + st[3], (0.48, 0.36, 0.24))
    for t in plan["things"]:
        if ahead(t["x"], t["z"]) and math.hypot(t["x"] - ex, t["z"] - ez) < 120:
            thing(cv, g, t["kind"], t["x"], t["z"], t["facing"])
    for t in plan["trees"]:
        if ahead(t[0], t[2], 6):
            draw_tree(cv, t)
    img = Image.fromarray((np.clip(cv.c, 0, 1) ** (1 / 1.1) * 255).astype(np.uint8))
    img.save(out)
    print(f"{out}: eye {ex:.0f},{ez:.0f} at {eye[1]:.1f} m looking to {lx:.0f},{lz:.0f}")


if __name__ == "__main__":
    main()
