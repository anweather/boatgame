"""The base shapes every generator here is made of. Units: 1 = 3.048 m, z up; every piece a closed convex solid."""
import itertools, math, random
import numpy as np
IN = .02


class Level:
    def __init__(s, name): s.name, s.parts, s.spawns, s.pads = name, [], [], []

    def prism(s, tag, poly, z0, z1, top=None):
        """Convex counter-clockwise footprint from z0 to z1; top = heights per corner for ramps, or a second polygon."""
        a = np.array(poly, float); n = len(a)
        if sum(a[i][0] * a[(i + 1) % n][1] - a[(i + 1) % n][0] * a[i][1] for i in range(n)) < 0: a = a[::-1]; top = top[::-1] if top is not None else None
        up = np.array(top, float) if top is not None and np.ndim(top) == 2 else a
        zs = np.array(top, float) if top is not None and np.ndim(top) == 1 else np.full(n, float(z1))
        v = np.vstack([np.c_[a, np.full(n, z0)], np.c_[up, zs]])
        f = [list(range(n))[::-1], list(range(n, 2 * n))] + [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)]
        s.parts.append((tag, v, f))

    def box(s, tag, x, y, z0, z1, w, d, yaw=0):
        c, k = math.cos(yaw), math.sin(yaw)
        s.prism(tag, [(x + c * u - k * t, y + k * u + c * t) for u, t in ((-w/2, -d/2), (w/2, -d/2), (w/2, d/2), (-w/2, d/2))], z0, z1)

    def ramp(s, tag, a, b, width, thick=.3):
        """Walkable slope from point a to point b (x, y, z)."""
        dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy); nx, ny = -dy / L * width / 2, dx / L * width / 2
        s.prism(tag, [(a[0] - nx, a[1] - ny), (b[0] - nx, b[1] - ny), (b[0] + nx, b[1] + ny), (a[0] + nx, a[1] + ny)],
                min(a[2], b[2]) - thick, 0, [a[2], b[2], b[2], a[2]])

    def ngon(s, tag, x, y, r, n, z0, z1, r1=None, rot=0):
        p = lambda q: [(x + q * math.cos(rot + 2 * math.pi * i / n), y + q * math.sin(rot + 2 * math.pi * i / n)) for i in range(n)]
        s.prism(tag, p(r), z0, z1, p(r1) if r1 is not None else None)

    def arc(s, tag, x, y, r0, r1, a0, a1, z0, z1, seg):
        for i in range(seg):
            t, u = (math.radians(a0 + (a1 - a0) * k / seg) for k in (i, i + 1))
            s.prism(tag, [(x + r0 * math.cos(t), y + r0 * math.sin(t)), (x + r1 * math.cos(t), y + r1 * math.sin(t)),
                          (x + r1 * math.cos(u), y + r1 * math.sin(u)), (x + r0 * math.cos(u), y + r0 * math.sin(u))], z0, z1)


def hull(p):
    """Triangles of the convex hull of a few dozen points in general position (tries every triple)."""
    p = np.array(p); t = np.array(list(itertools.combinations(range(len(p)), 3))); n = np.cross(p[t[:, 1]] - p[t[:, 0]], p[t[:, 2]] - p[t[:, 0]])
    d = np.einsum("ij,kj->ik", n, p) - np.einsum("ij,ij->i", n, p[t[:, 0]])[:, None]; d[np.arange(len(t))[:, None], t] = 0
    f = t[(d <= 0).all(1) | (d >= 0).all(1)]; used = sorted(set(f.ravel())); at = {v: i for i, v in enumerate(used)}
    return p[used], [[at[i] for i in q] for q in f]


class Castle(Level):
    def __init__(s, name, seed): super().__init__(name); s.lights = []; s.R = random.Random(seed)

    def solid(s, tag, v, f):
        v = np.array(v, float); c = v.mean(0)
        s.parts.append((tag, v, [q if np.cross(v[q[1]] - v[q[0]], v[q[2]] - v[q[0]]) @ (v[q[0]] - c) > 0 else q[::-1] for q in map(list, f)]))

    def slab(s, tag, a, d, poly, n0, n1, lean=0.):
        """Convex outline (along the wall, height) pushed through the wall from n0 to n1; lean = sideways shift per unit of height."""
        n = len(poly); nx, ny = -d[1], d[0]; z0 = min(z for _, z in poly)
        p = lambda u, z, w: (a[0] + d[0] * u + nx * (w + lean * (z - z0)), a[1] + d[1] * u + ny * (w + lean * (z - z0)), z)
        s.solid(tag, [p(u, z, n0) for u, z in poly] + [p(u, z, n1) for u, z in poly],
                [range(n), range(n, 2 * n)] + [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)])

    def wall(s, a, b, z, h, t=.8, doors=(), windows=(), ruin=0., merlons=True, outer=1, buttress=0., tag="wall"):
        """Wall from a to b. doors/windows: (middle, width, sill, height), arched. outer: side (+1 left of a>b, -1 right) with plinth and battlements."""
        R = s.R; L = math.dist(a, b); d = ((b[0] - a[0]) / L, (b[1] - a[1]) / L); T = t / 2; holes = [(*o, "door") for o in doors] + [(*o, "win") for o in windows]
        top = lambda u: z + h - ruin * h * (.5 + .5 * math.sin(u * 1.7 + a[0])) * (.6 + .4 * math.sin(u * 4.1 + a[1]))
        cut = {0., L} | {e for m, w, *_ in holes for e in (m - w / 2, m + w / 2)}; k = 1
        while k * 1.3 < L: 
            if all(abs(k * 1.3 - m) > w / 2 + .25 for m, w, *_ in holes): cut.add(k * 1.3)
            k += 1
        cut = sorted(cut)
        for u, v in zip(cut, cut[1:]):
            if v - u < 1e-6: continue
            hole = next((o for o in holes if abs((u + v) / 2 - o[0]) < o[1] / 2), None); tu, tv = (max(top(q), z + (hole[2] + hole[3] + .35 if hole else .5)) for q in (u, v))
            if not hole: s.slab(tag, a, d, [(u, z), (v, z), (v, tv), (u, tu)], -T, T); continue
            m, w, sill, hh, kind = hole; r = w / 2; spring = z + sill + hh - r
            if sill > 0: s.slab(tag, a, d, [(u, z), (v, z), (v, z + sill), (u, z + sill)], -T, T); s.slab("trim", a, d, [(u - .08, z + sill), (v + .08, z + sill), (v + .08, z + sill + .07), (u - .08, z + sill + .07)], -T - .06, T + .06)
            n = 6 if kind == "door" else 4; arc = [(m - r * math.cos(math.pi * i / n), spring + r * math.sin(math.pi * i / n)) for i in range(n + 1)]; zt = lambda q: tu + (tv - tu) * (q - u) / (v - u)
            for (u0, z0), (u1, z1) in zip(arc, arc[1:]): s.slab(tag, a, d, [(u0, z0), (u1, z1), (u1, zt(u1)), (u0, zt(u0))], -T, T)
            q = lambda i, rr: (m - rr * math.cos(math.pi * i / n), spring + rr * math.sin(math.pi * i / n))           # ring of arch stones, proud of the wall
            for i in range(n): s.slab("trim", a, d, [q(i, r - IN), q(i + 1, r - IN), q(i + 1, r + .17), q(i, r + .17)], -T - .05, T + .05)
            for e, g in ((u - .17, u + IN), (v - IN, v + .17)): s.slab("trim", a, d, [(e, z + sill - (0 if sill else IN)), (g, z + sill - (0 if sill else IN)), (g, spring), (e, spring)], -T - .05, T + .05)   # frames stand IN proud of the opening, or wall and frame flicker
        gap = lambda u, w: any(m - ww / 2 < u + w and u < m + ww / 2 for m, ww, sill, *_ in holes if sill < .6)
        for u, v in zip(cut, cut[1:]):                                          # battered foot, then a course line two thirds up
            if gap(u, v - u) or v - u < .1: continue
            o = T * outer; s.slab(tag, a, d, [(u, z - .3), (v, z - .3), (v, z + .75), (u, z + .75)], *sorted((o * .9, o + .28 * outer)), lean=-.2 * outer)
        if merlons:
            u = .1
            while u + .5 < L:
                if R.random() > .12 + ruin: s.slab("wall", a, d, [(u, top(u + .25) - .15), (u + .5, top(u + .25) - .15), (u + .5, top(u + .25) + .42), (u, top(u + .25) + .42)], *sorted(((T + IN) * outer, (T - .3) * outer)))
                u += .85
        if buttress:
            u = buttress / 2
            while u < L:
                if not any(abs(u - m) < w / 2 + .45 for m, w, *_ in holes):
                    o = T * outer; x, y = a[0] + d[0] * u, a[1] + d[1] * u; nx, ny = -d[1] * outer, d[0] * outer; w, e, H = .32, .75, (top(u) - z) * .8
                    P = lambda q, n, zz: (x + d[0] * q + nx * n, y + d[1] * q + ny * n, zz)
                    s.solid("wall", [P(-w, T - .1, z - .5), P(w, T - .1, z - .5), P(w, T + e, z - .5), P(-w, T + e, z - .5), P(-w, T - .1, z + H), P(w, T - .1, z + H), P(w, T + .12, z + H - .2), P(-w, T + .12, z + H - .2)],
                            [[0, 1, 2, 3], [4, 5, 6, 7], [0, 1, 5, 4], [1, 2, 6, 5], [2, 3, 7, 6], [3, 0, 4, 7]])
                u += buttress

    def tower(s, x, y, r, z, h, roof=0., n=12, broken=0):
        s.ngon("wall", x, y, r * 1.22, n, z - 5, z + .6, r * 1.02); s.ngon("wall", x, y, r, n, z + .6, z + h - .55, r * .95)
        s.ngon("trim", x, y, r * .95, n, z + h - .55, z + h - .2, r * 1.16); s.ngon("wall", x, y, r * 1.16, n, z + h - .2, z + h)
        for i in range(n):
            t = 2 * math.pi * (i + .5) / n
            if s.R.random() > .1 + broken * .5: s.box("wall", x + r * 1.0 * math.cos(t), y + r * 1.0 * math.sin(t), z + h, z + h + .45, .24, r * .34, t)
        for k in range(3):                                                       # blind slit windows up the shaft
            t = 2 * math.pi * (k * .37 + .1); s.box("dark", x + r * .985 * math.cos(t), y + r * .985 * math.sin(t), z + h * (.3 + .17 * k), z + h * (.3 + .17 * k) + .7, .1, .16, t)
        if roof: s.ngon("roof", x, y, r * .86, n, z + h, z + h + roof, r * .06)

    def stairs(s, a, b, width, z0, z1, tag="trim"):
        L = math.dist(a, b); n = max(1, math.ceil(abs(z1 - z0) / .07)); d = ((b[0] - a[0]) / L, (b[1] - a[1]) / L); yaw = math.atan2(d[1], d[0])
        for i in range(n):
            u = (i + .5) * L / n; s.box(tag, a[0] + d[0] * u, a[1] + d[1] * u, min(z0, z1) - .6, z0 + (z1 - z0) * (i + 1) / n, L / n, width, yaw)
        e = (z1 - z0) / n - math.copysign(.03, z1 - z0)                          # slope just under the step edges: Halo stops at a .14 step (seen in game)
        s.ramp(tag, (*a, z0 + e), (*b, z1 + e), width - .06, .3)

    def rock(s, x, y, r, z0, z1):
        """Jagged sea cliff: a leaning main shard with smaller shards round its foot, each the hull of scattered points."""
        R = s.R
        for k in range(5):
            t = R.random() * 6.3; q = 0 if k == 0 else r * R.uniform(.55, 1.05); w = r * (1 if k == 0 else R.uniform(.45, .75)); h = z1 if k == 0 else z0 + (z1 - z0) * R.uniform(.35, .85)
            cx, cy = x + q * math.cos(t), y + q * math.sin(t); lx, ly = R.uniform(-.35, .35) * r, R.uniform(-.35, .35) * r; pts = []
            for f, m in ((0, 1.35), (.3, 1.2), (.62, .95), (.86, .7), (1, .38)):
                a0 = R.random() * 6.3
                for i in range(7):
                    a = a0 + i * 2 * math.pi / 7 + R.uniform(-.3, .3); d = w * m * R.uniform(.72, 1.12)
                    pts.append((cx + lx * f + d * math.cos(a), cy + ly * f + d * math.sin(a), z0 + (h - z0) * f - R.uniform(0, .1) * (h - z0)))
            s.solid("rock", *hull(pts))

    def torch(s, x, y, z, nx, ny):
        """Bracket and bowl on a wall whose face looks along (nx, ny), with a warm light just in front."""
        s.box("beam", x + nx * .13, y + ny * .13, z - .05, z, .26 if nx else .07, .26 if ny else .07); s.ngon("dark", x + nx * .24, y + ny * .24, .05, 6, z, z + .14, .1)
        s.lights.append((x + nx * .34, y + ny * .34, z + .3))

    def rubble(s, x, y, z, r, n):
        for _ in range(n):
            t, q, w = s.R.random() * 6.3, r * math.sqrt(s.R.random()), s.R.uniform(.12, .42); h = w * s.R.uniform(.4, .9)
            s.box(s.R.choice(("wall", "trim")), x + q * math.cos(t), y + q * math.sin(t), z - .05, z + h, w, w * s.R.uniform(.6, 1.3), s.R.random() * 3)
