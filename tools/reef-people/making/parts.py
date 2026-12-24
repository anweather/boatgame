# What a person of the reef has beside the skin: webs, crest and fins, eyes, and what is worn: sea silk cut from the body's own shape, kelp in ribbons, shells, cords, and the things in their hands. Every piece is a Piece (points, how they hang on the bones, what they are), laid by sums from the body it is for.
import numpy as np
from mathutils.bvhtree import BVHTree
import body as B
from geo import smooth

SKIN, FIN, EYE, MOUTH, SILK, KELP, SHELL, THING, GLOW, OURS = range(10)
NONE, CREST, LEFT, RIGHT, OPEN, BROW, RAY = range(7)
BONE = {b: i for i, b in enumerate(B.BONES)}


class Piece:
    def __init__(s, V, T, W, part, tint=0, loose=0., chan=0, morph=None, uv=None):
        n = len(V)
        s.V, s.T = np.asarray(V, float).reshape(-1, 3), np.asarray(T, int).reshape(-1, 3)
        s.W = np.asarray(W, float) if np.ndim(W) == 2 else np.tile(np.eye(len(B.BONES))[W], (n, 1))
        full = lambda v, t: np.full(n, v, t) if np.ndim(v) == 0 else np.asarray(v, t)
        s.part, s.tint, s.loose, s.chan = full(part, int), full(tint, int), full(loose, float), full(chan, int)
        s.morph = np.zeros((n, 3)) if morph is None else np.asarray(morph, float)
        s.uv = np.zeros((n, 2)) if uv is None else np.asarray(uv, float)

    KEYS = ('V', 'W', 'part', 'tint', 'loose', 'chan', 'morph', 'uv')

    def kept(s, on):
        s.T = s.T[on]
        used = np.unique(s.T)
        at = np.full(len(s.V), -1)
        at[used] = np.arange(len(used))
        for k in s.KEYS:
            setattr(s, k, getattr(s, k)[used])
        s.T = at[s.T]
        return s

    def cut(s, field):
        T, f = s.T, np.asarray(field, float)
        inside = f[T] > 0
        many = inside.sum(1)
        out = [T[many == 3]]
        new, cache, n = [], {}, len(s.V)

        def between(a, b):
            key = (min(a, b), max(a, b))
            if key not in cache:
                cache[key] = n + len(new)
                a, b = key
                new.append((a, b, f[a] / (f[a] - f[b])))
            return cache[key]
        more = []
        for t, ins in zip(T[(many == 1) | (many == 2)], inside[(many == 1) | (many == 2)]):
            k = int(np.argmax(ins if ins.sum() == 1 else ~ins))
            a, b, c = t[k], t[(k + 1) % 3], t[(k + 2) % 3]
            p, q = between(a, b), between(a, c)
            if ins.sum() == 1:
                more.append((a, p, q))
            else:
                more += [(p, b, c), (p, c, q)]
        if more:
            out.append(np.array(more))
        if new:
            a, b = np.array([(i, j) for i, j, _ in new]).T
            u = np.array([k for *_, k in new])
            for key in s.KEYS:
                v = getattr(s, key)
                x = v[a] if v.dtype.kind == 'i' else v[a] + (v[b] - v[a]) * (u if v.ndim == 1 else u[:, None])
                setattr(s, key, np.concatenate([v, x]))
        s.T = np.concatenate(out)
        return s.kept(np.ones(len(s.T), bool))


def joined(pieces):
    pieces = [p for p in pieces if p is not None and len(p.T)]
    o, T = 0, []
    for p in pieces:
        T.append(p.T + o)
        o += len(p.V)
    out = Piece(np.concatenate([p.V for p in pieces]), np.concatenate(T), np.concatenate([p.W for p in pieces]), 0)
    for k in Piece.KEYS:
        setattr(out, k, np.concatenate([getattr(p, k) for p in pieces]))
    return out


def grid(rows, cols, round_=False):
    T = []
    for i in range(rows - 1):
        for j in range(cols - (0 if round_ else 1)):
            a, b = i * cols + j, i * cols + (j + 1) % cols
            T += [(a, b, a + cols), (b, b + cols, a + cols)]
    return np.array(T)


class Worn:
    def __init__(s, b, near, fine=0):
        s.b, s.near, s.fine = b, near, fine
        s.T = near
        s.N = B.normals(b.V, B.TRIANGLES)
        s.drape = s.draped()
        s.tree = BVHTree.FromPolygons([tuple(v) for v in b.V], [tuple(map(int, t)) for t in B.TRIANGLES])
        j = b.joints
        s.hip, s.knee, s.ankle = j[2][1], j[3][1], j[4][1]
        s.neck, s.shoulder, s.waist = j[21][1], j[15], j[10][1]
        s.leg = s.hip - s.knee
        s.arm = abs(j[16][0] - j[15][0])
        s.k = b.height / 1.76
        x, y, z = b.V.T
        s.along_arm = np.where(np.abs(x) > abs(s.shoulder[0]), (np.abs(x) - abs(s.shoulder[0])) / s.arm, 0) * (b.W[:, [15, 16, 17, 18, 19, 20, 23, 24, 25, 26]].sum(1) > .02)
        s.armed = b.W[:, 15:21].sum(1) + b.W[:, 23:27].sum(1)
        s.legged = b.W[:, 2:10].sum(1)

    def draped(s, rounds=420):
        V = s.b.V.copy()
        E = np.unique(np.sort(np.concatenate([B.TRIANGLES[:, [0, 1]], B.TRIANGLES[:, [1, 2]], B.TRIANGLES[:, [2, 0]]]), 1), axis=0)
        many = np.maximum(np.bincount(E.ravel(), minlength=len(V)), 1)[:, None]
        calm = np.clip(1 - s.b.W[:, [15, 16, 17, 18, 19, 20, 22, 23, 24, 25, 26]].sum(1) * 1.2, 0, 1)[:, None]
        for _ in range(rounds):
            t = np.zeros_like(V)
            np.add.at(t, E[:, 0], V[E[:, 1]])
            np.add.at(t, E[:, 1], V[E[:, 0]])
            V += calm * .7 * (t / many - V)
            V += np.clip(((s.b.V - V) * s.N).sum(1), 0, None)[:, None] * s.N
        return np.clip(((V - s.b.V) * s.N).sum(1), 0, .08) + .006 * calm[:, 0]

    def surface(s, point, way):
        q, n, i, d = s.tree.ray_cast(tuple(point), tuple(way))
        return (None, None) if q is None else (np.array(q), np.array(n))

    def outside(s, point, way, far=.6):
        way = B.unit(np.asarray(way, float))
        return s.surface(np.asarray(point) + way * far, -way)

    def hung(s, P):
        d = ((np.asarray(P)[:, None] - s.b.V[None, ::3]) ** 2).sum(-1)
        return s.b.W[::3][d.argmin(1)]

    def shell(s, field, off, part=SILK, tint=0, loose=0., uv=None, T=None):
        V = s.b.V + s.N * (np.asarray(off) + s.drape)[:, None]
        ang = np.arctan2(s.b.V[:, 0], s.b.V[:, 2])
        uv = np.c_[(ang / (2 * np.pi) + .5), (s.b.V[:, 1] - s.hip) / (s.neck - s.hip) * .5 + .25] if uv is None else uv
        return Piece(V, s.near if T is None else T, s.b.W, part, tint, loose, uv=np.clip(uv, 0, 1)).cut(field)

    def tunic(s, top=0., slant=0., low=0., sleeve=.35, off=.007, neck=.098, **k):
        x, y, z = s.b.V.T
        o = s.b.joints[21] + np.array([0, .035, .012]) * s.k
        over = np.sqrt(x ** 2 + ((y - o[1]) * .85) ** 2 + (z - o[2]) ** 2) - (neck - top) * s.k + slant * x - np.where(s.b.W[:, 22] > .3, 1., 0.)
        under = y - (s.hip + low)
        field = np.minimum(np.minimum(over, under), np.where(s.armed > .05, (sleeve - s.along_arm) * s.arm, 1.) if sleeve > 0 else np.where(y > s.shoulder[1] - .13 * s.k, abs(s.shoulder[0]) * .90 - np.abs(x), np.where(s.armed > .5, -1., 1.)))
        return s.shell(field, off * s.k + .004 * smooth(.6, 0, (y - s.hip) / (s.neck - s.hip)), **k)

    def trunks(s, low=.35, high=.10, off=.006, **k):
        x, y, z = s.b.V.T
        field = np.minimum(s.hip + high - y, y - (s.hip - low * s.leg))
        return s.shell(np.where(s.armed > .3, -1, field), off * s.k, **k)

    def band(s, bone, low, high, off=.006, **k):
        a, c = s.b.joints[bone], s.b.joints[bone + 1]
        t = ((s.b.V - a) @ (c - a)) / ((c - a) @ (c - a))
        on = s.b.W[:, bone] + s.b.W[:, bone + 1] > .5
        return s.shell(np.where(on, np.minimum(t - low, high - t), -1.), off * s.k, **k)

    def cape(s, reach=.20, off=.020, flare=.05, back=1.25, tint=1, part=SILK, scallops=0, T=None, neck=.06):
        x, y, z = s.b.V.T
        o = s.b.joints[21] + [0, -.0 * s.k, 0]
        d = np.sqrt((x * .78) ** 2 + ((y - o[1]) * 1.05) ** 2 + (z - o[2]) ** 2) / s.k
        ang = np.arctan2(x, z - o[2])
        r = reach * (1 + (back - 1) * (.5 - .5 * np.cos(ang)))
        if scallops:
            r = r * (1 + .07 * np.abs(np.sin(ang * scallops)))
        field = np.minimum(np.minimum(r - d, d - neck), (o[1] + .035 * s.k - y) / s.k)
        u = np.clip((d - neck) / (r - neck), 0, 1)
        return s.shell(field, (off + flare * u ** 2) * s.k, part, tint, loose=u ** 2 * .55, uv=np.c_[ang / (2 * np.pi) + .5, u], T=T)

    def round(s, y, fan, ease=0.):
        on = (np.abs(s.b.V[:, 1] - y) < .028 * s.k) & (s.armed < .3)
        P = (s.b.V + s.N * (s.drape + .006)[:, None])[on][:, [0, 2]]
        middle = np.array([0, np.mean([P[:, 1].min(), P[:, 1].max()])])
        a = np.linspace(-np.pi, np.pi, 72, endpoint=False)
        D = np.c_[np.sin(a), np.cos(a)]
        h = ((P - middle) @ D.T).max(0)
        c = np.cos(fan[:, None] - a[None])
        r = np.where(c > .15, h[None] / np.maximum(c, .15), 9).min(1) + ease
        return np.c_[middle[0] + np.sin(fan) * r, np.full(len(fan), y), middle[1] + np.cos(fan) * r]

    def legs(s, P, hips=.10):
        W = np.zeros((len(P), len(B.BONES)))
        d = smooth(0, hips, (s.hip + .03 - P[:, 1]) / s.k)
        r = smooth(-.07, .07, P[:, 0] / s.k)
        low = smooth(.1, .5, (s.knee + .06 - P[:, 1]) / s.k)
        W[:, 1] = 1 - d
        W[:, 6], W[:, 2] = d * r * (1 - low), d * (1 - r) * (1 - low)
        W[:, 7], W[:, 3] = d * r * low, d * (1 - r) * low
        return W

    def skirt(s, high=.09, low=.5, flare=.045, folds=9, deep=.018, tint=1, slit=0., ease=.024, cols=40, rows=7, part=SILK, front=0., wave=0.):
        n = cols
        fan = np.linspace(-np.pi, np.pi, n, endpoint=False) if not slit else np.linspace(-np.pi + slit, np.pi - slit, n)
        fan = fan + front
        P, uv, loose = [], [], []
        for i, t in enumerate(np.linspace(0, 1, rows)):
            y = s.hip + high * s.k - t * (high * s.k + low * s.leg)
            ring = s.round(y, fan, (ease + flare * t + deep * t * np.sin(fan * folds)) * s.k)
            ring[:, 1] += .012 * s.k * t ** 2 * np.sin(fan * folds * .5 + 1.3)
            ring[:, 1] += wave * t * np.sin(fan * 3 + 1) * s.k
            if P:
                m = np.array([0, 0, 1.]) * 0
                last = P[-1]
                r0, r1 = np.hypot(last[:, 0], last[:, 2]), np.hypot(ring[:, 0], ring[:, 2])
                k = np.maximum(1, (r0 * .985) / np.maximum(r1, 1e-6))
                ring[:, [0, 2]] *= k[:, None]
            P.append(ring)
            uv.append(np.c_[np.linspace(0, 1, n), np.full(n, t)])
            loose.append(np.full(n, t ** 1.5))
        P = np.concatenate(P)
        return Piece(P, grid(rows, n, not slit)[:, [0, 2, 1]], s.legs(P), part, tint, np.concatenate(loose), uv=np.concatenate(uv))

    def belt(s, at=.09, high=.035, thick=.010, tint=2, part=KELP, cols=36, ease=.012):
        fan = np.linspace(-np.pi, np.pi, cols, endpoint=False)
        rows, uv = [], []
        for t, o in ((0, 0), (.12, 1), (.5, 1.25), (.88, 1), (1, 0)):
            rows.append(s.round(s.hip + (at + high * (1 - t)) * s.k, fan, (ease + thick * o) * s.k))
            uv.append(np.c_[np.linspace(0, 1, cols), np.full(cols, t)])
        P = np.concatenate(rows)
        return Piece(P, grid(5, cols, True)[:, [0, 2, 1]], s.legs(P), part, tint, uv=np.concatenate(uv))

    def ribbons(s, many=16, high=.08, low=(.5, .9), wide=.05, tint=2, seed=1, rows=7, part=KELP, ease=.02, over=(-np.pi, np.pi), ruffle=.006):
        rng = np.random.default_rng(seed)
        out = []
        for i in range(many):
            a = over[0] + (over[1] - over[0]) * (i + .5 + rng.uniform(-.25, .25)) / many
            long, w = rng.uniform(*low), wide * rng.uniform(.75, 1.2) * s.k
            P, uv, loose = [], [], []
            for t in np.linspace(0, 1, rows):
                y = s.hip + high * s.k - t * (high * s.k + long * s.leg)
                c = s.round(y, np.array([a]), (ease + .03 * t + .006 * (i % 2)) * s.k)[0]
                side = np.array([np.cos(a), 0, -np.sin(a)])
                half = w * .5 * (.75 + .6 * np.sin(np.pi * min(1, t * 1.05 + .12))) * (1 if t < .99 else .2)
                r = ruffle * s.k * np.sin(t * 17 + i)
                out_ = np.array([np.sin(a), 0, np.cos(a)])
                P += [c - side * half + out_ * r, c + out_ * .004 * s.k, c + side * half - out_ * r]
                uv += [(0, t), (.5, t), (1, t)]
                loose += [t ** 1.4] * 3
            P = np.array(P)
            m = np.tile(P[len(P) // 2], (len(P), 1))
            m[:, 1] = P[:, 1]
            out.append(Piece(P, grid(rows, 3)[:, [0, 2, 1]], s.legs(m), part, tint, loose, uv=uv))
        return joined(out)

    def necklace(s, at=.075, drop=.05, size=.011, many=22, tint=3, part=SHELL, shapes=None):
        out, fine = [], s.fine
        if fine == 2:
            return None
        for i in range(many):
            a = 2 * np.pi * i / many
            o = s.b.joints[21] + np.array([0, (.028 - drop * (.5 + .5 * np.cos(a))) * s.k, 0])
            way = np.array([np.sin(a), -.12 + .45 * (.5 + .5 * np.cos(a)), np.cos(a)])
            q, n = s.outside(o, way * [1, 0, 1], .3)
            if q is None or abs(q[0]) > .16 * s.k:
                continue
            q = q + n * (size * .7 * s.k + .009 * s.k)
            out.append(ball(q, size * s.k * (1 + .25 * (.5 + .5 * np.cos(a))), s.hung([q])[0], part, tint, *((4, 6), (3, 4))[fine]))
        return joined(out)

    def scallop(s, bone, at, out_way, up, size, tint=3, ribs=7, bend=.35, part=SHELL):
        way, up = B.unit(np.asarray(out_way, float)), np.asarray(up, float)
        q, n = s.outside(at, way, .4)
        q = np.asarray(at) if q is None else q + way * .012 * s.k
        side = B.unit(np.cross(up, way))
        up = np.cross(way, side)
        P, uv = [q - up * size * .45 * s.k], [(.5, 0)]
        cols = ribs * 2 + 1
        rows = 4
        for t in np.linspace(1 / rows, 1, rows):
            for j, a in enumerate(np.linspace(-1.12, 1.12, cols)):
                r = size * s.k * t * (1 + (.05 if j % 2 else 0) * t)
                puff = np.sin(np.pi * min(1, t * .8 + .1)) * bend * size * s.k + (.045 if j % 2 else 0) * size * s.k * t
                P.append(P[0] + (np.sin(a) * side + np.cos(a) * up) * r + way * (puff - bend * .9 * size * s.k * t ** 2 * abs(np.sin(a)) ** 2))
                uv.append((j / (cols - 1), t))
        T = [(0, 1 + j, 2 + j) for j in range(cols - 1)] + [tuple(1 + v for v in t) for t in grid(rows, cols)[:, [0, 2, 1]]]
        return Piece(P, T, bone if isinstance(bone, (int, np.integer)) else BONE[bone], part, tint, uv=uv)


def ball(c, r, W, part, tint, n=4, m=6, share=(1, 1, 1)):
    P, uv = [], []
    for i in range(n + 1):
        t = np.pi * i / n
        for j in range(m):
            a = 2 * np.pi * j / m
            P.append(np.asarray(c) + r * np.array(share) * [np.sin(t) * np.sin(a), np.cos(t), np.sin(t) * np.cos(a)])
            uv.append((j / m, i / n))
    return Piece(P, grid(n + 1, m, True)[:, [0, 2, 1]], np.tile(W, (len(P), 1)) if np.ndim(W) else W, part, tint, uv=uv)


def tube(line, radius, W, part, tint, m=6, loose=0.):
    L = np.asarray(line, float)
    way = np.gradient(L, axis=0)
    way /= np.linalg.norm(way, axis=1, keepdims=True)
    r = np.full(len(L), radius) if np.ndim(radius) == 0 else np.asarray(radius)
    side = B.unit(np.cross(way[0], [.3, .2, 1.]))
    P, uv = [], []
    for i in range(len(L)):
        side = B.unit(side - way[i] * (side @ way[i]))
        up = np.cross(way[i], side)
        for j in range(m):
            a = 2 * np.pi * j / m
            P.append(L[i] + r[i] * (np.cos(a) * side + np.sin(a) * up))
            uv.append((j / m, i / (len(L) - 1)))
    lo = np.repeat(loose, m) if np.ndim(loose) else loose
    return Piece(P, grid(len(L), m, True), np.repeat(W, m, 0) if np.ndim(W) == 2 else W, part, tint, lo, uv=uv)


def fan(roots, tips, W, chan=NONE, folded=None, between=2, dip=.28, rows=4, thick=.35, tint=0, loose=.25, part=FIN):
    roots, tips = np.asarray(roots), np.asarray(tips)
    folded = tips if folded is None else np.asarray(folded)
    n = len(roots)
    P, M, uv, lo, w = [], [], [], [], []
    cols = (n - 1) * between + 1
    for t in np.linspace(0, 1, rows):
        for c in range(cols):
            u = c / between
            i = min(int(u), n - 2)
            f = u - i
            a, b, g = (roots[i] * (1 - f) + roots[i + 1] * f, tips[i] * (1 - f) + tips[i + 1] * f, folded[i] * (1 - f) + folded[i + 1] * f)
            s = t * (1 - dip * 4 * f * (1 - f))
            q = a + (b - a) * s
            P.append(q)
            M.append((a + (g - a) * s) - q)
            uv.append((abs(f - round(f)) * 2, t))
            lo.append(loose * t ** 2)
            w.append(W if np.ndim(W) == 1 else W[i] * (1 - f) + W[i + 1] * f)
    return Piece(P, grid(rows, cols), np.array(w), part, tint, lo, chan, M, uv)


def webs(b, hand=.86, cols=3, rows=4, thumb=True):
    out = []
    for first, s in enumerate('lr'):
        x = 1 if s == 'r' else -1
        axis = b.joints[17 + 3 * first]
        names = ['thumb'] * thumb + B.FINGERS
        chain = {f: np.array([b.joint[f'{f}_0{k}_{s}'] for k in (1, 2, 3, 4)]) for f in names}

        def at(f, t):
            u = np.clip(t * 3, 0, 3)
            i = min(int(u), 2)
            return chain[f][i] * (1 - u + i) + chain[f][i + 1] * (u - i)
        for f, g in zip(names, names[1:]):
            reach = hand if f != 'thumb' else hand * .62
            P, W, uv = [], [], []
            for t in np.linspace(-.28, 1, rows + 1):
                for c in np.linspace(0, 1, cols + 2):
                    k = max(t, 0) * reach * (1 - .30 * 4 * c * (1 - c) * max(t, 0))
                    q = at(f, k) * (1 - c) + at(g, k) * c
                    if t < 0:
                        q = q + (axis - q) * .3
                    P.append(q + [0, -.0015, 0])
                    w = np.zeros(len(B.BONES))
                    lean = c if f == 'thumb' else 1
                    u = smooth(.08, .30, k) * lean
                    a = smooth(-.12, .10, k if t >= 0 else -.12) * lean
                    w[17 + 3 * first], w[23 + 2 * first], w[24 + 2 * first] = 1 - a, a * (1 - u), a * u
                    W.append(w)
                    uv.append((min(c, 1 - c) * 2, max(t, 0)))
            out.append(Piece(P, grid(rows + 1, cols + 2), W, FIN, 0, uv=uv))
    return joined(out)


def closing(p, b):
    for first, chan in ((0, LEFT), (1, RIGHT)):
        o, k = b.joints[17 + 3 * first], b.joints[23 + 2 * first]
        x = (p.V[:, 0] - k[0]) * (1 if first else -1)
        on = (p.W[:, 23 + 2 * first] + p.W[:, 24 + 2 * first]) > .3
        on &= (p.chan == NONE) & np.isin(p.part, (SKIN, FIN))
        far = np.clip(x / (.17 * b.height / 1.76), 0, 1.4)
        p.chan[on] = chan
        p.morph[on] = np.c_[np.zeros(on.sum()), np.zeros(on.sum()), -(p.V[on, 2] - o[2]) * .62 * far[on]]
    return p


def feet(b, reach=1.02, cols=13):
    out = []
    for first in (0, 1):
        at = b.joints[4 + 4 * first]
        on = b.W[:, 5 + 4 * first] + b.W[:, 4 + 4 * first] > .5
        P = b.V[on]
        d = P[:, [0, 2]] - at[[0, 2]]
        ang, far = np.arctan2(d[:, 0], d[:, 1]), np.hypot(*d.T)
        front = far > far.max() * .62
        lo, hi = np.percentile(ang[front], 2), np.percentile(ang[front], 98)
        fans = np.linspace(lo, hi, cols)
        edge = np.array([far[np.abs(ang - a) < (hi - lo) / 9].max() for a in fans])
        edge = np.convolve(np.pad(edge, 2, 'edge'), np.ones(5) / 5, 'valid') * reach
        Q, uv = [], []
        for t in (.62, .82, 1.):
            for j, a in enumerate(fans):
                r = edge[j] * t * (1 - (.05 if j % 3 == 1 else 0) * (t == 1))
                Q.append([at[0] + np.sin(a) * r, .011 * b.height / 1.76 * (1.25 - .5 * t), at[2] + np.cos(a) * r])
                uv.append((.6 if j % 3 else 0, t))
        W = np.zeros((len(Q), len(B.BONES)))
        W[:, 5 + 4 * first] = 1
        out.append(Piece(Q, grid(3, cols), W, FIN, 0, uv=uv))
    return joined(out)


def eyes(b, n=7, m=16):
    out = []
    for c, r in b.eyes:
        P, D, uv = [], [], []
        for i, t in enumerate(np.linspace(0, 1.75, n)):
            for j in range(m):
                a = 2 * np.pi * j / m
                d = np.array([np.sin(t) * np.sin(a), np.sin(t) * np.cos(a), np.cos(t)])
                P.append(c + d * r * .985)
                D.append(d * .12)
                uv.append((0, 0))
        out.append(Piece(P, grid(n, m, True)[:, [0, 2, 1]], 22, EYE, 0, chan=RAY, morph=D, uv=uv))
    return joined(out)


def crest(worn, rays=9, high=.085, first=-.35, last=2.25, lean=.55, rows=4, between=2, tint=0, peak=.42, aside=0., apart=0.):
    b = worn.b
    o = b.joints[22] + np.array([0, .075, .01]) * worn.k
    if apart:
        return joined([crest(worn, rays, high, first, last, lean, rows, between, tint, peak, side) for side in (-apart, apart)])
    roots, tips, folds, W = [], [], [], []
    for i, a in enumerate(np.linspace(first, last, rays)):
        way = np.array([0, np.cos(a), -np.sin(a)])
        q, n = worn.outside(o, way, .3)
        t = i / (rays - 1)
        h = high * worn.k * (np.sin(np.pi * np.clip((t / peak) * .5 if t < peak else .5 + (t - peak) / (1 - peak) * .5, .04, .97)) * .85 + .15)
        back = np.array([0, -np.sin(a), -np.cos(a)])
        roots.append(q - way * .006 * worn.k + [np.sign(aside) * .004 * worn.k, 0, 0])
        out = np.array([aside * (.55 + .45 * np.sin(np.pi * t)), 0, 0])
        up = B.unit(way + back * lean + out)
        flat = B.unit(way * .18 + back + out * .3)
        tips.append(q + up * h)
        folds.append(q + flat * h * .95 + way * .004)
        W.append(worn.hung([q])[0])
    return fan(roots, tips, np.array(W), CREST, folds, between, .30, rows, tint=tint)


def cheekfins(worn, rays=7, long=.115, tint=0, rows=3, spread=1.5, out_=.75):
    b, out = worn.b, []
    head = b.joints[22]
    for x in (-1, 1):
        ear = b.V[B.EARS & (b.V[:, 0] * x > 0)]
        c = np.array([x * np.percentile(np.abs(ear[:, 0]), 50), ear[:, 1].mean(), ear[:, 2].mean()])
        roots, tips, folds = [], [], []
        for a in np.linspace(-.5 * spread, .5 * spread, rays):
            up, back = np.sin(a + .15), -np.cos(a + .15)
            root = c + np.array([0, up * .016, back * .004 + .004]) * worn.k
            l = long * worn.k * (1 - .28 * abs(a + .1) / spread)
            roots.append(root)
            tips.append(root + B.unit(np.array([x * out_, up, back])) * l)
            folds.append(root + B.unit(np.array([x * .13, up * .8, back])) * l * .95)
        out.append(fan(roots, tips, np.eye(len(B.BONES))[22], CREST, folds, 2, .25, rows, tint=tint))
    return joined(out)


def limbfin(worn, bone, long=.05, rays=5, low=.12, high=.8, way=(0, 0, -1), rows=3):
    b = worn.b
    a, c = b.joints[bone], b.joints[bone + 1]
    roots, tips, W = [], [], []
    for i, t in enumerate(np.linspace(low, high, rays)):
        o = a + (c - a) * t
        q, n = worn.outside(o, way, .2)
        if q is None:
            continue
        h = long * worn.k * (.35 + .65 * np.sin(np.pi * min(1, .25 + .7 * t)))
        roots.append(q - np.array(way) * .004)
        tips.append(q + B.unit(np.array(way) + B.unit(c - a) * .8) * h)
        W.append(worn.hung([q])[0])
    return fan(roots, tips, np.array(W), between=2, dip=.3, rows=rows)
