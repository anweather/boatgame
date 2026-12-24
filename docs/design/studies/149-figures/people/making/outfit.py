# What the peoples of the cities wear and carry beyond the makers in wear.py: hats, capes, shingled mantles, quilts, coats, aprons, leg wraps, rope coils, what hangs at the belt and what rides on back, head or shoulder; and `dressed`, which puts one outfit of wardrobes.json on one person.
import json, os
import wear
from wear import *

UPPER, LOWER, REST_, DYE_ = 3, 4, 0, 6
HERE = folk.HERE
BOOK = json.load(open(os.path.join(HERE, 'wardrobes.json')))
FRONT = -np.pi / 2
onto = lambda b: np.eye(len(mh.BN))[BI[b]]


def outward_(X, F, mid):
    F = np.array(F)
    n = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]])
    back = (n * (X[F].mean(1) - mid)).sum(1) < 0
    F[back] = F[back][:, ::-1]
    return F


def bars(rows, n, shut=True):
    F = []
    for i in range(rows - 1):
        for j in range(n if shut else n - 1):
            a, b = i * n + j, i * n + (j + 1) % n
            F += [(a, a + n, b + n), (a, b + n, b)]
    return F


def crowned(d, rows, colours, n, gap, turn, low=.52, start=0., shut=True, centre=0.):
    fr, V = d['fr'], d['V']
    e, top = fr['e'], fr['top']
    k = (top - e[2]) / .125
    zb = e[2] + low * (top - e[2])
    wide = V[fr['wide']]
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + start
    c, r = ring(wide[np.abs(wide[:, 2] - zb) < .022][:, :2], th, gap * k)
    high = top + .012 * k - zb
    X, C = [], []
    for a, h, o in rows:
        h, o = np.broadcast_to(h, n), np.broadcast_to(o, n)
        X.append(np.c_[c[0] + np.cos(th) * (r * a + o * k), c[1] + np.sin(th) * (r * a + o * k), zb + h * high])
    F = [f[::-1] for f in bars(len(rows), n)]
    for i in range(len(rows) - 1):
        for j in range(n):
            q = np.asarray(colours[i], float)
            C += [q * (1 + .035 * (-1) ** j)] * 2 if q.ndim == 1 else [q[j]] * 2
    m = len(rows) * n
    if shut:
        X.append([[c[0], c[1], X[-1][:, 2].mean() + .003 + centre * k]])
        F += [((len(rows) - 1) * n + j, (len(rows) - 1) * n + (j + 1) % n, m) for j in range(n)]
        C += [np.asarray(colours[-1], float) * (1 + .03 * (-1) ** j) for j in range(n)]
    X = np.concatenate(X)
    tilt, pv = rot((1, 0, 0), turn), np.array([c[0], c[1], zb])
    X = pv + (X - pv) @ tilt.T
    d['hat'] = dict(c=c, r=r.min(), zb=zb, H=high * .98, tilt=tilt, pv=pv)
    F = np.array(F)
    return X, F, np.array(C), dict(th=th, c=c, r=r, zb=zb, high=high, k=k, pv=pv, tilt=tilt, top=top)


def on_head(X, F, C):
    return Piece(X, np.array(F), np.array(C), np.tile(HEAD, (len(X), 1)), mat='cloth')


def lathe(rows, n, colours, by=np.eye(3), at=(0, 0, 0), squash=(1, 1)):
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    X = np.concatenate([np.c_[np.cos(a) * r * squash[0], np.sin(a) * r * squash[1], np.full(n, z)] for z, r in rows] + [np.array([[0, 0, rows[0][0]], [0, 0, rows[-1][0]]])])
    F, C, m = bars(len(rows), n), [], len(rows) * n
    for i in range(len(rows) - 1):
        for j in range(n):
            C += [np.asarray(colours[i]) * (1 + .04 * (-1) ** j)] * 2
    F = [f[::-1] for f in F] if rows[-1][0] > rows[0][0] else F
    up = rows[-1][0] > rows[0][0]
    F += [((j + 1) % n, j, m) if up else (j, (j + 1) % n, m) for j in range(n)]
    o = (len(rows) - 1) * n
    F += [(o + j, o + (j + 1) % n, m + 1) if up else (o + (j + 1) % n, o + j, m + 1) for j in range(n)]
    C += [np.asarray(colours[0])] * n + [np.asarray(colours[-1])] * n
    return Piece(X @ np.asarray(by).T + np.array(at, float), np.array(F), np.array(C))


def stick(a, b, r, colour, n=6, r1=None):
    a, b = np.array(a, float), np.array(b, float)
    z = nrm(b - a)
    x = nrm(np.cross(z, [0, 0, 1.]) if abs(z[2]) < .9 else np.cross(z, [0, 1., 0]))
    return lathe([(0, r), (np.linalg.norm(b - a), r if r1 is None else r1)], n, [colour], np.c_[x, np.cross(z, x), z], a)


def line(P, r, colour, n=5, shut=False):
    P = np.array(P, float)
    m = len(P)
    T = nrm(np.roll(P, -1, 0) - np.roll(P, 1, 0)) if shut else nrm(np.gradient(P, axis=0))
    up = nrm(np.cross(T, nrm(P - P.mean(0)) + 1e-6))
    side = nrm(np.cross(up, T))
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    X = (P[:, None] + r * (np.cos(a)[None, :, None] * up[:, None] + np.sin(a)[None, :, None] * side[:, None])).reshape(-1, 3)
    F = []
    for i in range(m if shut else m - 1):
        i2 = (i + 1) % m
        for j in range(n):
            j2 = (j + 1) % n
            F += [(i * n + j, i2 * n + j, i2 * n + j2), (i * n + j, i2 * n + j2, i * n + j2)]
    F = outward_(X, F, 0) if False else np.array(F)
    mid = np.repeat(P[np.arange(m if shut else m - 1)], 2 * n, 0)
    nn = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]])
    back = (nn * (X[F].mean(1) - mid)).sum(1) < 0
    F[back] = F[back][:, ::-1]
    C = np.repeat(np.array([np.asarray(colour) * (1 + .10 * (-1) ** i) for i in range(m if shut else m - 1)]), 2 * n, 0)
    return Piece(X, F, C)


def lump(c, r, colour, squash=(1, 1, 1), n=3, m=7, seed=1, rough=.06):
    rng = np.random.default_rng(seed)
    v, f = blob(np.array(c, float), r, rng, squash, n=n, m=m, rough=rough)
    return Piece(v, np.array(f), shaded(np.asarray(colour), rng, len(f), .05))


def slab(c, size, colour, by=np.eye(3)):
    x, y, z = np.array(size) / 2
    V = np.array([(a * x, b_ * y, q * z) for a in (-1, 1) for b_ in (-1, 1) for q in (-1, 1)])
    F = tris([(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)])
    return Piece(V @ np.asarray(by).T + np.array(c, float), F, np.asarray(colour, float))


def moved(ps, at, by=np.eye(3), size=1.):
    ps = ps if isinstance(ps, list) else [ps]
    q = join(ps)
    q.V = q.V * size @ np.asarray(by).T + np.array(at, float)
    return q


def rigid(q, bone):
    q.W = np.tile(onto(bone) if isinstance(bone, str) else bone, (len(q.V), 1))
    q.S = np.zeros_like(q.V)
    return q


def tone_of(p, name, default):
    return np.asarray(OTHER[p[name]]) if p.get(name) else np.asarray(default)


def square(p, d, band, rng, far=False):
    top, under = tone_of(p, 'hat colour', (.9, .88, .82)), tone_of(p, 'hat under', (.60, .64, .56))
    n = 8 if far else 16
    th = np.linspace(0, 2 * np.pi, n, endpoint=False)
    far_ = 1 / np.maximum(np.abs(np.cos(th)), np.abs(np.sin(th)))
    half = p.get('brim', .20)
    corner = (far_ - 1) / .4143
    out = half * far_ - .085
    rows = [(1, -.02, 0), (1, .10 - .34 * corner, out), (1, .16 - .30 * corner, out * .99), (1, .16, .012), (1, .52, .006), (.98, 1.12, .006), (.60, 1.22, 0)]
    X, F, C, q = crowned(d, rows, [under, under * .9, top, band, top, top * 1.03, top], n, .012, -.10)
    return on_head(X, F, C)


def block(p, d, band, rng, far=False):
    top = tone_of(p, 'hat colour', (.93, .91, .87))
    n = 8 if far else 16
    th = np.linspace(0, 2 * np.pi, n, endpoint=False)
    sq = (1 / np.maximum(np.abs(np.cos(th)), np.abs(np.sin(th))) - 1) * .085
    rows = [(1, -.12, .004), (1, -.10, .010 + sq * .6), (1, .28, .012 + sq * .8), (1, .30, .006 + sq * .8), (1, 1.35, .010 + sq), (.55, 1.40, 0)]
    X, F, C, q = crowned(d, rows, [band, band, band, top, top * 1.03, top * 1.03], n, .013, -.12)
    return on_head(X, F, C)


def comb(p, d, band, rng, far=False):
    q = hood(dict(p, wool=p.get('hat colour', 'hide')), d, band, rng, far)
    fr = d['fr']
    e, top, back = fr['e'], fr['top'], fr['back']
    k = (top - e[2]) / .125
    slat, ps, high = tone_of(p, 'slat', (.14, .13, .12)), [], p.get('crest', .12)
    m = 3 if far else 2 * p.get('slats', 6) + 1
    ax = np.abs(d['V'][fr['wide'], 0]).max() + .016 * k
    mid = np.array([0, e[1] + .100 * k, e[2] + .035 * k])
    up = top + .020 * k - mid[2]
    lean = rot((1, 0, 0), -.16)
    wide = p.get('span', .30 + .055 * p.get('slats', 6))
    at = lambda a, o: mid + lean @ np.array([np.sin(a) * (ax + o), 0, np.cos(a) * (up + o)])
    for i in range(m):
        a = -wide + 2 * wide * i / (m - 1)
        long = high * k * (1 - .28 * (a / wide) ** 2)
        h = wide / (m - 1) * (.95 if far else .66)
        A0, A1, B0, B1 = at(a - h, -.012 * k), at(a + h, -.012 * k), at(a - h, long), at(a + h, long)
        y = lean @ np.array([0, .005 * k, 0])
        V = np.array([A0 - y, A1 - y, B1 - y, B0 - y, A0 + y, A1 + y, B1 + y, B0 + y])
        f = [(0, 1, 2), (0, 2, 3), (5, 4, 7), (5, 7, 6), (3, 2, 6), (3, 6, 7), (1, 5, 6), (1, 6, 2), (4, 0, 3), (4, 3, 7)]
        ps.append(on_head(V, f, shaded(slat, rng, 10, .16)))
    if not far:
        ps.append(rigid(line([at(a, .030 * k) for a in np.linspace(-wide * 1.08, wide * 1.08, 7)], .008 * k, slat * 1.6, 4), 'head'))
    return join([q] + ps)


def beak(p, d, band, rng, far=False):
    wool = tone_of(p, 'hat colour', (.36, .36, .38))
    bill = tone_of(p, 'bill', (.75, .58, .22))
    n = 8 if far else 16
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    front, back = np.clip(np.cos(th - FRONT), 0, 1), np.clip(-np.cos(th - FRONT), 0, 1)
    side = np.abs(np.sin(th - FRONT))
    flap = -1.5 * np.clip(side * 1.5 - .55, 0, 1) * (np.cos(th - FRONT) < .5) - 1.0 * back ** 2
    rows = [(1, flap, .004), (1, flap + .03, .014), (1, np.maximum(flap + .20, .06), .013), (1, .10, .010), (.98, .60, .012), (.74, .98, .006), (.34, 1.14, 0)]
    X, F, C, q = crowned(d, rows, [band, wool * .94, band, wool, wool * 1.05, wool, wool * 1.05], n, .014, -.14, start=FRONT)
    k, c, r, zb = q['k'], q['c'], q['r'], q['zb']
    m = 3 if far else 5
    a = np.linspace(-.62, .62, m)
    ro = np.interp(a % (2 * np.pi), np.linspace(0, 2 * np.pi, n + 1), np.r_[r, r[0]]) + .012 * k
    out = (.022 + .125 * np.cos(a / .62 * np.pi / 2) ** .9) * k
    at = lambda rr, z: np.c_[c[0] + np.sin(a) * rr, c[1] - np.cos(a) * rr, z]
    V = np.r_[at(ro, np.full(m, zb + .012 * k)), at(ro + out, zb - .022 * k - .020 * np.cos(a) ** 4 * k), at(ro, np.full(m, zb + .002 * k))]
    V = q['pv'] + (V - q['pv']) @ q['tilt'].T
    f = []
    for j in range(m - 1):
        f += [(j, m + j, m + j + 1), (j, m + j + 1, j + 1), (2 * m + j, m + j + 1, m + j), (2 * m + j, 2 * m + j + 1, m + j + 1)]
    return join([on_head(X, F, C), on_head(V, f, shaded(bill, rng, len(f), .03))])


def wester(p, d, band, rng, far=False):
    tar = tone_of(p, 'hat colour', (.13, .12, .115))
    n = 8 if far else 14
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    back = .5 - .5 * np.cos(th - FRONT)
    out = .030 + .140 * back ** 1.6
    dip = .42 - 2.35 * back ** 1.1
    rows = [(1, .02, 0), (1, dip, out), (1, dip + .06, out), (1, .10, .010), (1, .30, .012), (1, .72, .010), (.72, 1.24, .004), (.26, 1.46, 0)]
    X, F, C, q = crowned(d, rows, [tar * 1.5, tar * 1.1, tar * 1.5, tar * 1.2, tar * 1.1, tar * 1.35, tar * 1.15, tar * 1.4], n, .013, -.16, start=FRONT)
    return on_head(X, F, C)


def kerchief(p, d, band, rng, far=False):
    cloth = tone_of(p, 'hat colour', (.6, .3, .2))
    n = 8 if far else 14
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    back = .5 - .5 * np.cos(th - FRONT)
    rows = [(1, -.06 - .75 * back, .003), (1, -.02 - .70 * back, .009), (1, .16 - .3 * back, .009), (.95, .52, .008), (.76, .86, .006), (.40, 1.08, .002)]
    X, F, C, q = crowned(d, rows, [cloth * .9, cloth, cloth * 1.04, cloth, cloth * 1.05, cloth], n, .010, -.12, start=FRONT)
    out = [on_head(X, F, C)]
    if not far:
        k = q['k']
        kn = np.array([q['c'][0], q['c'][1] + q['r'].max() + .010 * k, q['zb'] - .050 * k])
        out.append(rigid(lump(kn, .017 * k, cloth * .95, (1.5, .8, 1), 2, 5), 'head'))
        for sg in (-1, 1):
            V = np.array([kn, kn + np.array([sg * .012, .010, -.012]) * k, kn + np.array([sg * .062, .040, -.120]) * k, kn + np.array([sg * .012, .030, -.105]) * k])
            out.append(on_head(V, [(0, 1, 2), (0, 2, 3)], shaded(cloth, rng, 2, .05)))
    return join(out)


def felt(p, d, band, rng, far=False):
    wool = tone_of(p, 'hat colour', (.42, .36, .27))
    n = 8 if far else 14
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    brim, droop = p.get('brim', .080), p.get('droop', .25)
    front, side = np.clip(np.cos(th - FRONT), 0, 1), np.abs(np.sin(th - FRONT))
    edge = -droop + .55 * front ** 2 - .20 * side
    rows = [(1, -.02, 0), (1, edge, brim), (1, edge + .06, brim), (1, .08, .008), (1, .34, .006), (.96, .95, .010), (.80, 1.45, .004), (.36, 1.62, 0)]
    X, F, C, q = crowned(d, rows, [wool * .82, wool * .9, wool, band, wool * 1.03, wool, wool * 1.05, wool], n, .013, -.16, start=FRONT)
    return on_head(X, F, C)


def plume(p, d, band, rng, far=False):
    hide = tone_of(p, 'hat colour', (.17, .15, .15))
    n = 8 if far else 14
    tall = p.get('tall', 2.0)
    rows = [(1, -.14, .004), (1, -.12, .010), (1, .26, .010), (1, .28, .006), (.80, tall * .60, .004), (.56, tall, .002), (.42, tall * .95, 0)]
    X, F, C, q = crowned(d, rows, [band * .9, band, band, hide, hide * 1.12, hide * 1.4, hide * .8], n, .014, -.12, centre=-.01)
    out = [on_head(X, F, C)]
    if p.get('feather'):
        k, c = q['k'], q['c']
        ash = tone_of(p, 'feather', (.80, .77, .72))
        foot = q['pv'] + np.array([0, 0, q['high'] * tall * .8])
        P = foot + np.array([[0, .01, 0], [0, .018, .075], [0, .045, .150], [0, .10, .205], [0, .175, .225], [0, .245, .205]]) * k * p.get('plume size', 1.)
        fat = np.array([.012, .026, .040, .048, .038, .008]) * k * p.get('plume size', 1.)
        m = 4 if far else 6
        a = np.linspace(0, 2 * np.pi, m, endpoint=False)
        T = nrm(np.gradient(P, axis=0))
        V = np.concatenate([P[i] + fat[i] * (np.cos(a)[:, None] * np.array([1., 0, 0]) + np.sin(a)[:, None] * np.cross(T[i], [1., 0, 0])) for i in range(6)])
        f = np.array(bars(6, m))
        nn = np.cross(V[f[:, 1]] - V[f[:, 0]], V[f[:, 2]] - V[f[:, 0]])
        bad = (nn * (V[f].mean(1) - np.repeat((P[:-1] + P[1:]) / 2, 2 * m, 0))).sum(1) < 0
        f[bad] = f[bad][:, ::-1]
        w = np.linspace(0, 1, 6)[:, None]
        C = np.repeat(ash * (1 - .10 * w[:-1]) + np.array([.10, .02, -.02]) * (1 - w[:-1]) ** 3, 2 * m, 0) * rng.uniform(.93, 1.05, (len(f), 1))
        q2 = on_head(V, f, C)
        q2.blow = np.repeat(np.linspace(0, 1, 6) ** 1.3 * .16 * k, m)
        out.append(q2)
    return join_blown(out)


def join_blown(ps):
    q = join(ps)
    q.blow = np.concatenate([getattr(p, 'blow', np.zeros(len(p.V))) for p in ps])
    return q


def bandhead(p, d, band, rng, far=False):
    n = 8 if far else 14
    rows = [(1, -.18, .003), (1, -.14, .012), (1, .16, .012), (1, .20, .003)]
    X, F, C, q = crowned(d, rows, [band * .9, band, band * .95, band], n, .012, -.16, shut=False)
    d['hat'].update(H=9., r=9., low=9.)
    out = [on_head(X, F, C)]
    if p.get('blossom'):
        k = q['k']
        at = q['pv'] + np.array([.055 * k, -q['r'].mean() * .86, .012 * k])
        red = tone_of(p, 'blossom', (.72, .14, .10))
        for i in range(3 if far else 7):
            a = i * 2 * np.pi / (3 if far else 7)
            v = np.array([np.cos(a) * .030, -.016, np.sin(a) * .030]) * k
            out.append(on_head(np.array([at, at + v + np.cross(v, [0, .35, 0]), at + v * 1.25, at + v - np.cross(v, [0, .35, 0])]), [(0, 1, 2), (0, 2, 3)], shaded(red, rng, 2, .10)))
    return join(out)


def scale(p, d, band, rng, far=False):
    glint, dark = tone_of(p, 'hat colour', (.62, .68, .65)), tone_of(p, 'hat under', (.42, .47, .45))
    fr = d['fr']
    e, top = fr['e'], fr['top']
    k = (top - e[2]) / .125
    X, F, C, q = crowned(d, [(1, -.05, .002), (1, .1, .006), (.97, .6, .006), (.7, .98, .002)], [band, dark, dark, dark], 8 if far else 12, .010, -.16)
    long = p.get('long scale', .36)
    m, rows = (5, 4) if far else (7, 7)
    u = np.linspace(0, 1, rows)
    mid = np.interp(u, [0, .18, .42, .70, 1], [-.185, -.090, .045, .165, .175 + long * .50]) * k
    up = np.interp(u, [0, .18, .42, .70, 1], [.060, .108, .122, .045, .120 - long * .72]) * k
    half = np.interp(u, [0, .12, .4, .75, 1], [.050, .125, .172, .165, .060]) * k
    V = []
    for i in range(rows):
        for j in range(m):
            s = -1 + 2 * j / (m - 1)
            V.append([q['c'][0] + s * half[i], q['c'][1] + mid[i], e[2] + .055 * k + up[i] - .062 * k * s * s * (half[i] / (.172 * k)) + .007 * k * (i % 2)])
    V = np.array(V)
    f, c = [], []
    for i in range(rows - 1):
        for j in range(m - 1):
            a = i * m + j
            f += [(a, a + 1, a + m + 1), (a, a + m + 1, a + m)]
            c += [glint * (1.10 if i % 2 else .82) * (1.03 if j % 2 else .97)] * 2
    f, c = np.array(f), np.array(c)
    if np.cross(V[f[0][1]] - V[f[0][0]], V[f[0][2]] - V[f[0][0]])[2] < 0:
        f = f[:, ::-1]
    low = V - [0, 0, .009 * k]
    V, f, c = np.r_[V, low], np.r_[f, f[:, ::-1] + len(low)], np.r_[c, np.tile(dark, (len(f), 1))]
    return join([on_head(X, F, C), on_head(V, f, c)])


def netcap(p, d, band, rng, far=False):
    cord = tone_of(p, 'hat colour', (.60, .52, .38))
    n = 8 if far else 16
    dark = cord * .55
    chk = lambda a, b: np.array([a if j % 2 else b for j in range(n)])
    rows = [(1, -.34, .004), (1, -.10, .015), (1, .16, .015), (1, .52, .013), (.86, .86, .010), (.44, 1.14, .004)]
    X, F, C, q = crowned(d, rows, [band, chk(cord, dark), chk(dark, cord), chk(cord, dark), chk(dark, cord), cord], n, .013, -.18)
    out = [on_head(X, F, C)]
    if p.get('pearls') and not far:
        for a in (-.9, -.45, 0, .45, .9):
            r = np.interp(FRONT % (2 * np.pi), np.linspace(0, 2 * np.pi, n + 1), np.r_[q['r'], q['r'][0]]) + .018 * q['k']
            at = np.array([q['c'][0] + np.sin(a) * r, q['c'][1] - np.cos(a) * r, q['zb'] + .002])
            at = q['pv'] + (at - q['pv']) @ q['tilt'].T
            out.append(rigid(lump(at, .011 * q['k'], (.93, .91, .87), n=2, m=5, rough=0), 'head'))
    return join(out)


def canoe(p, d, band, rng, far=False):
    leaf, under = tone_of(p, 'hat colour', (.70, .60, .36)), tone_of(p, 'hat under', (.45, .36, .20))
    n = 8 if far else 16
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    fore = np.abs(np.cos(th - FRONT))
    long, wide = p.get('hat long', .33) * 1.12, p.get('hat wide', .150)
    half = 1 / (fore / long + np.abs(np.sin(th - FRONT)) / wide)
    out = np.maximum(half - .080, .034)
    lift = -.55 + 1.75 * fore ** 7
    ridge = lambda a, b: np.array([a if j % 2 else b for j in range(n)])
    rows = [(1, -.02, 0), (1, lift, out), (1, lift + .10, out), (1, .42 + .90 * fore ** 5, .012 + out * .40 * fore ** 2), (.94, .98 + .55 * fore ** 4, .006 + out * .12 * fore ** 4), (.42, 1.40, 0)]
    X, F, C, q = crowned(d, rows, [under, band, ridge(leaf, leaf * .88), ridge(leaf * 1.05, leaf * .93), leaf, leaf * 1.05], n, .013, -.08, start=FRONT)
    return on_head(X, F, C)


def mushroom(p, d, band, rng, far=False):
    top, gill = tone_of(p, 'hat colour', (.47, .25, .53)), tone_of(p, 'hat under', (.85, .79, .67))
    n = 8 if far else 16
    w, h = p.get('brim', .150), p.get('dome', 1.0)
    gills = np.array([gill if j % 2 else gill * .78 for j in range(n)])
    lip = np.array([.012 * (1 if j % 2 else -1) for j in range(n)]) * (0 if far else 1)
    rows = [(1, .02, 0), (1, .10, w * .55), (1, -.52, w * .96 + lip), (1, -.32, w + .016 + lip), (1, .20, w * .98), (1, .95 * h, w * .74), (1, 1.62 * h, w * .30), (.55, 1.95 * h, 0)]
    X, F, C, q = crowned(d, rows, [gills, gills * .92, band, top * .92, top, top * 1.06, top * 1.12, top * 1.15], n, .012, -.20)
    return on_head(X, F, C)


def bud(p, d, band, rng, far=False):
    top = tone_of(p, 'hat colour', (.62, .30, .26))
    n = 8 if far else 14
    rows = [(1, -.30, .004), (1, -.26, .020), (1, .05, .030), (1, .55, .026), (.86, 1.15, .010), (.52, 1.75, 0), (.18, 2.05, 0)]
    X, F, C, q = crowned(d, rows, [band, band, top * .95, top, top * 1.06, top * 1.1, top * 1.1], n, .012, -.12)
    return on_head(X, F, C)


def tell(p, d, band, rng, far=False):
    wool, cloth = tone_of(p, 'hat colour', (.66, .56, .42)), tone_of(p, 'tell', (.93, .92, .88))
    n = 8 if far else 14
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    away = .5 - .5 * np.cos(th - FRONT)
    side = np.abs(np.sin(th - FRONT))
    low = -.02 - 1.0 * np.clip(side * 1.7 - .55, 0, 1) * 1.25 - .75 * away ** 2
    patch = np.array([wool * (1.03 if j % 2 else .95) for j in range(n)])
    rows = [(1, low, .002), (1, low + .04, .016), (1, low + .42, .017), (1, .46, .012), (.90, .84, .012), (.66, 1.12, .010), (.38, 1.40, .008), (.10, 1.66, .004)]
    X, F, C, q = crowned(d, rows, [wool * .72, wool * .72, patch, patch[::-1], patch, patch[::-1], wool], n, .013, -.10, start=FRONT)
    k, c = q['k'], q['c']
    slump = np.clip((X[:, 2] - q['zb']) / q['high'] - .55, 0, None)
    X[:, 1] += slump ** 1.5 * .110 * k
    X[:, 2] -= slump ** 2 * .040 * k
    top = X[-1].copy() - [0, 0, .006 * k]
    long = p.get('tell long', 1.) * k
    P = top + np.array([[0, -.004, 0], [.036, .040, .026], [.086, .090, .030], [.138, .140, .006], [.180, .185, -.048], [.202, .215, -.124], [.206, .235, -.205]])[::2 if far else 1] * long
    half = np.array([.010, .022, .028, .031, .034, .038, .042])[::2 if far else 1] * k
    m = len(P)
    lift = np.array([.75, .25, .62])
    V = np.concatenate([P + lift * half[:, None], P - lift * half[:, None], [P[-1] * .55 + P[-2] * .45]])
    f = [t for i in range(m - 2) for t in ((i, i + 1, m + i + 1), (i, m + i + 1, m + i))] + [(m - 2, m - 1, 2 * m), (m - 2, 2 * m, 2 * m - 2), (2 * m - 2, 2 * m, 2 * m - 1)]
    f, o = np.array(f), len(V)
    both = 1 if far else 2
    w = on_head(np.r_[V, V + [.004 * k, 0, 0]][:o * both], np.r_[f, f[:, ::-1] + o][:len(f) * both], [cloth * (1.03 if i % 4 < 2 else .94) for i in range(len(f))] * both)
    w.blow = np.tile(np.r_[np.tile(np.linspace(0, 1, m) ** 1.3 * .13 * k, 2), .13 * k], both)
    return join_blown([on_head(X, F, C), w])


def padded(p, d, band, rng, far=False):
    cloth = tone_of(p, 'hat colour', (.86, .85, .80))
    n = 8 if far else 16
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    away = .5 - .5 * np.cos(th - FRONT)
    low = -.04 - 1.15 * np.clip(away * 1.5 - .3, 0, 1)
    seam = np.where(np.arange(n) % 2, .016, .004)
    ridge = np.array([cloth * (1.02 if j % 2 else .84) for j in range(n)])
    rows = [(1, low, .002), (1, low + .05, .010), (1, low + .22, .010), (1, .50, seam), (.80, 1.02, seam * .8), (.34, 1.22, 0)]
    X, F, C, q = crowned(d, rows, [band, band, ridge, ridge, ridge, cloth], n, .012, -.10, start=FRONT)
    return on_head(X, F, C)


def none(p, d, band, rng, far=False):
    fr = d['fr']
    e, top = fr['e'], fr['top']
    d['hat'] = dict(c=e[:2], r=9., zb=e[2], H=9., low=9., tilt=np.eye(3), pv=e.copy())
    v = np.tile(np.array([[e[0], e[1] + .09, top - .06]]), (3, 1)) + np.eye(3) * 1e-4
    return on_head(v, [(0, 1, 2)], [(.1, .1, .1)])


HATS.update(square=square, block=block, comb=comb, beak=beak, wester=wester, kerchief=kerchief, felt=felt, plume=plume, bandhead=bandhead, scale=scale, netcap=netcap, canoe=canoe, mushroom=mushroom, bud=bud, tell=tell, padded=padded, none=none)


class Eased:
    def __init__(s, d, f):
        from pose import Pose
        s.d, s.k = d, f['p']['height'] / 1.76
        rig = Pose(d, 0).solve()
        s.J = {b: rig.P[b] for b in mh.BN}
        s.R = np.stack([rig.R[b] for b in mh.BN])
        s.O = np.stack([rig.P[b] - rig.R[b] @ d['J'][b][0] for b in mh.BN])
        body = d['V'][:13380]
        own = [(body, mh.W0[:13380])] + [(f['parts'][a].V, f['parts'][a].W) for a in ('shirt', 'over', 'skirt', 'sash', 'quilt', 'apron', 'harness') if a in f['parts']]
        s.P = np.concatenate([s.laid(V, W) for V, W in own])
        s.W = np.concatenate([W for _, W in own])
        hand = s.W[:, [BI[b] for b in mh.BN if b.startswith(('hand', 'thumb', 'index', 'middle', 'ring', 'pinky'))]].sum(1) > .3
        s.P, s.W = s.P[~hand], s.W[~hand]
        s.arm = sum(wsum(s.W, ARM(q)) for q in 'lr')
        s.head = s.W[:, BI['head']] + s.W[:, BI['neck_01']] * .6

    def laid(s, V, W):
        return np.einsum('vb,bij,vj->vi', W, s.R, V, optimize=True) + W @ s.O

    def back(s, X, W):
        M = np.einsum('vb,bij->vij', W, s.R)
        return np.linalg.solve(M, (X - W @ s.O)[:, :, None])[:, :, 0]

    def weights(s, X, m=12):
        W = np.zeros((len(X), s.W.shape[1]))
        for i, x in enumerate(X):
            q = ((s.P - x) ** 2).sum(1)
            j = np.argpartition(q, m)[:m]
            w = 1 / (q[j] + 4e-4)
            W[i] = (s.W[j] * w[:, None]).sum(0) / w.sum()
        return W

    def round(s, z, th, c, gap, arms=True, wide=.022):
        P = s.P[(np.abs(s.P[:, 2] - z) < wide * s.k) & (arms | (s.arm < .25))]
        if len(P) < 4:
            return np.full(len(th), .05)
        v = P[:, :2] - c
        a, r = np.arctan2(v[:, 1], v[:, 0]), np.linalg.norm(v, axis=1)
        step = 2 * np.pi / 28
        out = []
        for t in th:
            off = np.abs((a - t + np.pi) % (2 * np.pi) - np.pi)
            on = off < step
            out.append((r[on] * np.cos(off[on])).max() if on.any() else np.nan)
        out = np.array(out)
        bad = np.isnan(out)
        if bad.any():
            i = np.arange(len(out))
            out[bad] = np.interp(i[bad], i[~bad], out[~bad], period=len(out)) if (~bad).any() else .05
        return out + gap * s.k


def fall(es, th, zs, gap, arms=True, flare=0.):
    J = es.J
    c = np.array([0, J['neck_01'][1] + .012 * es.k])
    R, prev = [], None
    for i, z in enumerate(zs):
        r = es.round(z, th, c, gap + flare * i / max(1, len(zs) - 1), arms)
        prev = r if prev is None else np.maximum(r, prev + .001)
        R.append(prev)
    return c, np.array(R)


def hung(es, X, spine=.35):
    W = es.weights(X)
    J, k = es.J, es.k
    hip = J['thigh_l'][2]
    low = smooth(hip + .10 * k, hip - .02 * k, X[:, 2])
    W[:, BI['spine_03']] += spine * (1 - low)
    W = W / W.sum(1, keepdims=True)
    P = onto('pelvis')
    return W * (1 - low[:, None]) + P * low[:, None]


def over_shoulders(es, X, gap, upto=1.):
    P = es.P[(es.head < .3) & (es.P[:, 2] > es.J['spine_03'][2])]
    k = es.k
    for i, x in enumerate(X[:int(len(X) * upto)]):
        on = P[((P[:, :2] - x[:2]) ** 2).sum(1) < (.045 * k) ** 2]
        if len(on) and on[:, 2].max() - x[2] < .09 * k:
            X[i, 2] = max(x[2], on[:, 2].max() + gap * k * .9)
    return X


def cape(es, spec, colour, trim, rng, far=False):
    J, k = es.J, es.k
    n, rows = (10, 3) if far else (spec.get('across', 20), spec.get('rows', 5))
    gap, drop, gape = spec.get('gap', .018), spec.get('drop', .34), spec.get('open', 0.)
    top = J['neck_01'][2] + spec.get('collar', .035) * k
    u = np.linspace(0, 1, rows) ** 1.15
    zs = top - u * drop * k
    shut = not gape
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT if shut else np.linspace(gape, 2 * np.pi - gape, n) + FRONT
    fine = np.linspace(top, zs[-1], 16)
    c, R = fall(es, th, fine, gap, True, spec.get('flare', .02))
    back = .5 - .5 * np.cos(th - FRONT)
    X = []
    for i, z in enumerate(zs):
        j = np.argmin(np.abs(fine - z))
        zz = z - spec.get('tail', 0.) * k * u[i] * back ** 1.5
        jj = np.argmin(np.abs(fine[:, None] - zz[None]), 0)
        r = R[jj, np.arange(n)] + spec.get('fold', .010) * k * u[i] * np.where(np.arange(n) % 2, 1, -1) * (not far)
        rag = spec.get('ragged', 0.) * k * rng.uniform(-1, .4, n) if i == rows - 1 and not far else 0
        X.append(np.c_[c[0] + np.cos(th) * r, c[1] + np.sin(th) * r, zz + rag])
    X = over_shoulders(es, np.concatenate(X), gap, .61)
    F = bars(rows, n, shut)
    m = n if shut else n - 1
    C = []
    for i in range(rows - 1):
        q = trim if trim is not None and i == rows - 2 and spec.get('trim', True) else colour
        C += [np.asarray(q) * (1 + .05 * (-1) ** j) for j in range(m) for _ in (0, 1)]
    W = hung(es, X)
    q = Piece(es.back(X, W), outward_(X, F, np.array([c[0], c[1], X[:, 2].mean()])), np.array(C), W, mat='cloth')
    q.blow = np.repeat(u ** 1.4 * .20 * k * spec.get('drop', .34), n)
    sits(es, q, X)
    return q


def sits(es, q, X):
    J, k = es.J, es.k
    seat = J['thigh_l'][2] - .05 * k
    deep = np.clip(seat - X[:, 2], 0, None)
    if deep.max() < .01:
        return
    behind = X[:, 1] > J['thigh_l'][1]
    M = np.zeros_like(X)
    M[:, 2] = deep * .97
    M[:, 1] = np.where(behind, deep * .55 + .01 * k, -.0 * deep)
    T = np.einsum('vb,bij->vij', q.W, es.R)
    q.morphs = {'Seated': np.einsum('vji,vj->vi', T, M)}


def shingles(es, spec, colours, rng, far=False):
    J, k = es.J, es.k
    rows, n = spec.get('rows', 4), spec.get('across', 14)
    if far:
        rows, n = max(2, rows // 2), max(7, n // 2)
    drop, long, gap = spec.get('drop', .34), spec.get('long', .15) * (1.6 if far else 1), spec.get('gap', .016)
    top = J['neck_01'][2] + .025 * k
    fine = np.linspace(top, top - (drop + long) * k, 20)
    th = np.linspace(0, 2 * np.pi, 48, endpoint=False) + FRONT
    c, R = fall(es, th, fine, gap)
    gape = spec.get('open', 0.)

    def at(a, z, o):
        jj = np.clip(np.interp(-z, -fine, np.arange(len(fine))), 0, len(fine) - 1)
        row = R[int(round(float(jj)))]
        r = np.interp((a - th[0]) % (2 * np.pi), th - th[0], row, period=2 * np.pi) + o * k
        return np.array([c[0] + np.cos(a) * r, c[1] + np.sin(a) * r, z])
    X, F, C = [], [], []
    span = 2 * np.pi - 2 * gape
    for i in range(rows):
        z0 = top - drop * k * i / rows
        w = span / n
        for j in range(n):
            a = FRONT + gape + (j + (.5 if i % 2 else 0) + .5 * (gape > 0)) * w
            if gape and (a - w * .5 < FRONT + gape - w * .6 or a + w * .5 > FRONT + 2 * np.pi - gape + w * .6):
                continue
            L = long * k * rng.uniform(1 - spec.get('ragged', .06), 1 + spec.get('ragged', .06))
            e = spec.get('point', .30)
            wide = spec.get('wide', .56) * w
            o = len(X)
            lift = spec.get('lift', .016)
            X += [at(a - wide, z0, .001 + .003 * i), at(a + wide, z0, .001 + .003 * i), at(a + wide * .92, z0 - L * (1 - e), lift), at(a, z0 - L, lift + .004), at(a - wide * .92, z0 - L * (1 - e), lift), at(a, z0 - L * .45, lift * .9 + .010)]
            f = [(0, 1, 5), (1, 2, 5), (2, 3, 5), (3, 4, 5), (4, 0, 5)]
            F += [(o + p, o + q, o + r) for p, q, r in f]
            t = np.asarray(colours[(i * 3 + j) % len(colours)]) * rng.uniform(.92, 1.06)
            C += [t * s for s in (1.03, .95, .90, 1.0, 1.08)]
    X = over_shoulders(es, np.array(X), gap)
    W = hung(es, X)
    q = Piece(es.back(X, W), outward_(X, F, np.array([c[0], c[1], X[:, 2].mean()])), np.array(C), W, mat='cloth')
    q.blow = np.clip((top - X[:, 2]) / k, 0, 1) * .10 * k
    sits(es, q, X)
    return q


def quilt(p, d, shirt, spec, colour, trim, rng, far=False):
    J, k = d['J'], p['height'] / 1.76
    pit, hem = J['upperarm_l'][0][2] - .075 * k, J['thigh_l'][0][2] - spec.get('low', .07) * k
    n, puffs = (9, 2 if spec.get('upright') else 3) if far else (16, spec.get('puffs', 5))
    step = (0, .18, .50, .82) if not far else (0, .5)
    m_ = len(step)
    zs = pit + (hem - pit) * np.array([(i + v) / puffs for i in range(puffs) for v in step] + [1.])
    rows = len(zs)
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    P = np.r_[shirt.dense, d['V'][:13380][mh.W0[:13380][:, [BI['pelvis'], BI['spine_01'], BI['spine_02'], BI['spine_03'], BI['thigh_l'], BI['thigh_r']]].sum(1) > .7]]
    half = J['upperarm_l'][0][0] + .015 * k
    P = P[np.abs(P[:, 0]) < half]
    fat = spec.get('fat', .040) * .8
    if spec.get('upright'):
        n = 8 if far else 20
        th = np.linspace(0, 2 * np.pi, n, endpoint=False) + FRONT
    X, prev = [], None
    for i, z in enumerate(zs):
        c, r = ring(P[np.abs(P[:, 2] - z) < .045 * k][:, :2], th, .010 * k)
        r = r if prev is None else np.maximum(r, prev * .985)
        prev = r
        if spec.get('upright'):
            r = r + (np.where(np.arange(n) % 2, fat, .30 * fat) if i % m_ or far else np.full(n, .012)) * k + (.014 * k if far else 0)
            X.append(np.c_[c[0] + np.cos(th) * r, c[1] + np.sin(th) * r, np.full(n, z)])
            continue
        X.append(np.c_[c[0] + np.cos(th) * (r + ((.008, fat * .72, fat, fat * .72)[i % m_] if not far else (.008, fat)[i % m_]) * k), c[1] + np.sin(th) * (r + ((.008, fat * .72, fat, fat * .72)[i % m_] if not far else (.008, fat)[i % m_]) * k), np.full(n, z)])
    X = np.concatenate(X)
    C = []
    for i in range(rows - 1):
        C += [(np.asarray(trim) if spec.get('stripe') == i // m_ else np.asarray(colour)) * (1.03, 1.01, .99, .95)[i % m_] * (1 + .025 * (-1) ** j) for j in range(n) for _ in (0, 1)]
    W = np.zeros((len(X), len(mh.BN)))
    z = X[:, 2]
    a = [J[b][0][2] for b in ('pelvis', 'spine_01', 'spine_02', 'spine_03')]
    for i, b in enumerate(('pelvis', 'spine_01', 'spine_02', 'spine_03')):
        W[:, BI[b]] = np.interp(z, a, np.eye(4)[i])
    return Piece(X, outward_(X, bars(rows, n), np.array([0, X[:, 1].mean(), X[:, 2].mean()])), np.array(C), W, mat='cloth')


def apron(p, d, over, spec, colour, trim, rng, far=False):
    import sitting
    V, J, k = d['V'][:13380], d['J'], p['height'] / 1.76
    keep = sum(wsum(mh.W0[:13380], ARM(s)) for s in 'lr') < .1
    P = np.concatenate([V[keep]] + [np.concatenate([o.V, o.V[o.F].mean(1), *[(o.V[o.F[:, i]] + o.V[o.F[:, i - 1]]) / 2 for i in range(3)]]) for o in over])
    P = P[np.abs(P[:, 0]) < .26 * k]
    n, rows = (5, 3) if far else (9, 6)
    wide = spec.get('wide', 1.05)
    th = np.linspace(-wide, wide, n) + FRONT
    top = d['wz'] - .005 * k
    knee, foot = J['calf_l'][0][2], J['foot_l'][0][2]
    hem = knee + (foot - knee) * (spec.get('long', .5) - .5)
    X, prev = [], None
    for i, z in enumerate(np.linspace(top, hem, rows)):
        c, r = ring(P[np.abs(P[:, 2] - z) < .03][:, :2], th, (.020 + .014 * i / rows) * k)
        r = r if prev is None else np.maximum(r, prev * .995)
        prev = r
        t = i / (rows - 1)
        X.append(np.c_[c[0] + np.cos(th) * r, c[1] + np.sin(th) * r, np.full(n, z) + spec.get('round', 0) * k * t * (np.abs(np.arange(n) - (n - 1) / 2) / (n / 2)) ** 2])
    X = np.concatenate(X)
    F = outward_(X, bars(rows, n, False), np.array([0, X[:, 1].mean() + .2, X[:, 2].mean()]))
    C = [(np.asarray(trim) if i == rows - 2 and trim is not None else np.asarray(colour)) * (1 + .03 * (-1) ** (i + j)) for i in range(rows - 1) for j in range(n - 1) for _ in (0, 1)]
    q = Piece(X, F, np.array(C), skirt_weights(X, J, k), mat='cloth')
    q.V = q.V + [0, -.004 * k, 0]
    q.morphs = {'Seated': sitting.shape(p, d, q, 24, .056)[0]}
    q.blow = np.zeros(len(X))
    return q


def skirt_weights(X, J, k):
    W = np.zeros((len(X), len(mh.BN)))
    hip, knee = J['thigh_l'][0][2], J['calf_l'][0][2]
    left = smooth(-.09 * k, .09 * k, X[:, 0])
    leg = 1 - smooth(hip - .12 * k, hip + .05 * k, X[:, 2])
    calf = 1 - smooth(knee - .05 * k, knee + .06 * k, X[:, 2])
    W[:, BI['pelvis']] = 1 - leg
    for s, side in (('l', left), ('r', 1 - left)):
        W[:, BI['thigh_' + s]] = leg * side * (1 - calf)
        W[:, BI['calf_' + s]] = leg * side * calf
    return W


def leg_wraps(p, d, lower, spec, a, b, rng, far=False):
    J, k = d['J'], p['height'] / 1.76
    V = np.concatenate([d['V'][:13380], lower.dense if hasattr(lower, 'dense') else lower.V])
    n, turns = (6, 3) if far else (8, spec.get('turns', 7))
    out = []
    for s in 'lr':
        A_, B_ = J['calf_' + s][0], J['foot_' + s][0]
        u = nrm(B_ - A_)
        long = np.linalg.norm(B_ - A_)
        x = nrm(np.cross(u, [0, 1., 0]))
        y = np.cross(u, x)
        own = V[(V[:, 0] > 0) == (s == 'l')]
        t = (own - A_) @ u / long
        q = (own - A_) - (t * long)[:, None] * u
        ang, r = np.arctan2(q @ y, q @ x), np.linalg.norm(q, axis=1)
        th = np.linspace(0, 2 * np.pi, n, endpoint=False)
        X = []
        us = np.linspace(spec.get('from', .10), .93, turns + 1)
        for i, v in enumerate(us):
            near = np.abs(t - v) < .09
            rr = []
            for a_ in th:
                off = np.abs((ang[near] - a_ + np.pi) % (2 * np.pi) - np.pi)
                on = off < .6
                rr.append((r[near][on]).max() if on.any() and v < .9 else .038 * k)
            rr = np.minimum(np.array(rr), .100 * k) + (.012 + .004 * (i % 2)) * k
            X.append(A_ + u * (v * long + .018 * k * np.sin(th)[:, None]) + (np.cos(th)[:, None] * x + np.sin(th)[:, None] * y) * rr[:, None])
        X = np.concatenate(X)
        F = np.array(bars(turns + 1, n))
        nn = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]])
        mid = A_ + ((X[F].mean(1) - A_) @ u)[:, None] * u
        bad = (nn * (X[F].mean(1) - mid)).sum(1) < 0
        F[bad] = F[bad][:, ::-1]
        C = np.repeat(np.array([np.asarray(a if i % 2 else b) for i in range(turns)]), 2 * n, 0)
        out.append(Piece(X, F, C, np.tile(onto('calf_' + s), (len(X), 1)), mat='cloth'))
    return join(out)


def boards(p, d, colour, high, grow, far=False):
    V, J, k = d['V'][:13380], d['J'], p['height'] / 1.76
    out = []
    for s in 'lr':
        own = (mh.W0[:13380, BI['foot_' + s]] + mh.W0[:13380, BI['ball_' + s]] > .6)
        P = V[own]
        lo, hi = P.min(0), P.max(0)
        c = (lo + hi) / 2
        ax = nrm((J['ball_' + s][0] - J['foot_' + s][0])[:2])
        by = np.array([[-ax[1], ax[0], 0], [ax[0], ax[1], 0], [0, 0, 1]], float).T
        long = np.ptp(P[:, :2] @ ax)
        q = slab((c[0], c[1], lo[2] - high * k / 2 + .004), (.10 * k * grow, long * (1.04 + .10 * (grow - 1)), high * k), colour, by)
        q.W = np.tile(onto('foot_' + s), (len(q.V), 1))
        out.append(q)
    return join(out)


def coil(es, spec, colour, rng, far=False):
    J, k = es.J, es.k
    way = spec.get('side', 1)
    turns, r = (1, .034) if far else (spec.get('turns', 4), spec.get('fat', .013) * 1.2)
    out = []
    for t in range(turns):
        up = J['neck_01'] + np.array([way * (.088 + .021 * t) * k, .01 * k, (.012 - .010 * t) * k])
        down = J['pelvis'] + np.array([-way * (.165 + .014 * t) * k, 0, (.075 - .036 * t) * k])
        mid, half = (up + down) / 2, (up - down) / 2
        n = 10 if far else 20
        P = []
        for a in np.linspace(0, 2 * np.pi, n, endpoint=False):
            q = mid + half * np.cos(a)
            z = q[2]
            th = np.array([FRONT if np.sin(a) > 0 else -FRONT])
            c = np.array([0, J['neck_01'][1] + .012 * k])
            B = es.P[(np.abs(es.P[:, 2] - z) < .02 * k) & (np.abs(es.P[:, 0] - q[0]) < .03 * k) & (es.arm < .35)]
            y0, y1 = (B[:, 1].min(), B[:, 1].max()) if len(B) else (c[1] - .05, c[1] + .05)
            s = np.sin(a)
            y = y0 - r * .8 if s > 0 else y1 + r * .8
            flat = np.clip(abs(s) * 2.6, 0, 1)
            P.append([q[0], y * flat + (y0 + y1) / 2 * (1 - flat), z + (r * 1.2 + .010 * k) * max(0, np.cos(a)) ** 6])
        P = np.array(P)
        P = P * .7 + .15 * (np.roll(P, 1, 0) + np.roll(P, -1, 0)) if not far else P
        P[:, 1] += np.where(P[:, 1] < c[1], -1, 1) * (.004 * (t % 2)) * k
        L = line(P, r * k, colour, 5, True)
        W = es.weights(P)
        W[:, BI['spine_03']] += .5
        W /= W.sum(1, keepdims=True)
        W = np.repeat(W, 5, 0)
        out.append(Piece(es.back(L.V, W), L.F, L.C, W, mat='cloth'))
    return join(out)


def dense(es, cloth):
    P, A = [es.P], [es.arm]
    for q in cloth:
        X = es.laid(q.V, q.W)[q.F]
        w = q.W[q.F].mean(1)
        arm = sum(wsum(w, ARM(s)) for s in 'lr')
        for u in ((1 / 3, 1 / 3, 1 / 3), (.5, .5, 0), (0, .5, .5), (.5, 0, .5), (.6, .2, .2), (.2, .6, .2), (.2, .2, .6)):
            P.append(np.einsum('i,fij->fj', np.array(u), X))
            A.append(arm)
    es.P2, es.arm2 = np.concatenate(P), np.concatenate(A)


def body_at(es, x, z, front, arm=.35):
    k = es.k
    for wide in (.025, .05, .09):
        B = es.P2[(np.abs(es.P2[:, 2] - z) < wide * k) & (np.abs(es.P2[:, 0] - x) < wide * 1.2 * k) & (es.arm2 < arm)]
        if len(B):
            return B[:, 1].min() if front else B[:, 1].max()
    return es.J['spine_02'][1]


def webbing(es, P, out, wide, colour):
    P, out = np.array(P, float), nrm(np.array(out, float))
    T = nrm(np.gradient(P, axis=0))
    side = nrm(np.cross(T, out)) * wide / 2
    X = np.concatenate([P - side, P + side, P + out * .006 * es.k])
    m = len(P)
    F = [t for i in range(m - 1) for t in ((i, i + 1, 2 * m + i + 1), (i, 2 * m + i + 1, 2 * m + i), (2 * m + i, 2 * m + i + 1, m + i + 1), (2 * m + i, m + i + 1, m + i))]
    F = np.array(F)
    nn = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]])
    bad = (nn * (out[F % m].mean(1))).sum(1) < 0
    F[bad] = F[bad][:, ::-1]
    C = np.repeat([np.asarray(colour) * (1 + .07 * (-1) ** i) for i in range(m - 1)], 4, 0)
    return X, F, C


def harness(es, spec, colour, ring_, rng, far=False):
    J, k = es.J, es.k
    wide, n = spec.get('wide', .046) * k, 5 if far else 9
    waist, neck = J['pelvis'][2] + .10 * k, J['neck_01']
    out = []
    for sg in (-1, 1):
        for front in (True, False):
            rows = []
            for u in np.linspace(0, 1, n):
                x, z = sg * (.088 - .215 * u) * k, neck[2] - .035 * k + (waist - neck[2] + .035 * k) * u
                rows.append((x, body_at(es, x, z, front) + (-1 if front else 1) * .012 * k, z))
            rows = [(sg * .090 * k, neck[1] + .012 * k, over_at(es, sg * .090 * k) + .012 * k)] + rows
            to = np.array([(0, 0, 1)] + [(x * 1.2, (-1 if front else 1) * .16 * k, .02) for x, y, z in rows[1:]], float)
            X, F, C = webbing(es, rows, to, wide, colour)
            W = es.weights(X)
            W[:, BI['spine_03']] += .6
            W /= W.sum(1, keepdims=True)
            out.append(Piece(es.back(X, W), F, C, W, mat='cloth'))
    if not far:
        z = (waist + neck[2]) / 2 + .055 * k
        at = np.array([0, body_at(es, 0, z, True) - .026 * k, z])
        q = line([at + np.array([np.cos(a) * .034, .004, np.sin(a) * .034]) * k for a in np.linspace(0, 2 * np.pi, 8, endpoint=False)], .0085 * k, ring_, 4, True)
        W = np.tile(onto('spine_02') * .5 + onto('spine_03') * .5, (len(q.V), 1))
        out.append(Piece(es.back(q.V, W), q.F, q.C, W, mat='cloth'))
    return join(out)


def over_at(es, x):
    k = es.k
    on = es.P[(np.abs(es.P[:, 0] - x) < .03 * k) & (es.head < .3) & (es.arm < .6)]
    return on[:, 2].max()


def thigh_loops(p, d, lower, colour, far=False):
    J, k = d['J'], p['height'] / 1.76
    V = np.concatenate([d['V'][:13380], lower.dense if hasattr(lower, 'dense') else lower.V])
    n, out = (6, 10)[not far], []
    for s in 'lr':
        A_, B_ = J['thigh_' + s][0], J['calf_' + s][0]
        own = V[(V[:, 0] > 0) == (s == 'l')]
        th = np.linspace(0, 2 * np.pi, n, endpoint=False)
        X = []
        for t in (.30, .41):
            c = A_ + (B_ - A_) * t
            near = own[np.abs(own[:, 2] - c[2]) < .03 * k][:, :2] - c[:2]
            ang, r = np.arctan2(near[:, 1], near[:, 0]), np.linalg.norm(near, axis=1)
            for a in th:
                off = np.abs((ang - a + np.pi) % (2 * np.pi) - np.pi)
                on = off < .5
                rr = min(r[on].max() if on.any() else .08 * k, .13 * k) + .010 * k
                X.append([c[0] + np.cos(a) * rr, c[1] + np.sin(a) * rr, c[2] + (.035 * np.cos(a) * (1 if s == 'l' else -1)) * k])
        X = np.array(X)
        F = outward_(X, bars(2, n), X.mean(0))
        out.append(Piece(X, F, np.repeat([np.asarray(colour) * (1 + .05 * (-1) ** j) for j in range(n)], 2, 0), np.tile(onto('thigh_' + s), (len(X), 1)), mat='cloth'))
    return join(out)


FLAME = np.array([255, 214, 120]) / 255


def lidded(at, k, tin, far=False, big=1.):
    n = 4 if far else 7
    r = .036 * k * big
    out = [lathe([(-1.35 * r, .75 * r), (-1.05 * r, 1.05 * r)], n, [tin], at=at), lathe([(.95 * r, 1.45 * r), (1.65 * r, .85 * r), (2.0 * r, .20 * r)][::2 if far else 1], n, [tin * 1.1, tin * 1.2], at=at)]
    glass = lathe([(-1.05 * r, .85 * r), (.0, 1.05 * r), (.95 * r, .80 * r)][::2 if far else 1], n, [FLAME, FLAME], at=at)
    glass.C = np.tile(FLAME, (len(glass.F), 1))
    return out[far:] + [glass]


def shoulder_lamp(es, spec, tin, horn, rng, far=False):
    J, k = es.J, es.k
    x = spec.get('side', 1) * .150 * k
    foot = np.array([x, J['neck_01'][1] + .010 * k, over_at(es, x) + .002 * k])
    tip = foot + np.array([.022 * spec.get('side', 1), -.052, .155]) * k
    P = [foot, foot + np.array([.018 * spec.get('side', 1), .020, .085]) * k, foot + np.array([.024 * spec.get('side', 1), -.010, .150]) * k, tip]
    out = [line(P[::1 if not far else 3], .0095 * k, horn, 4 if not far else 3)] + lidded(tip - np.array([0, .012, .075]) * k, k, tin, far, spec.get('big', 1.))
    q = join([Piece(o.V, o.F, o.C, mat='flat') for o in out])
    W = np.tile(onto('spine_03') * .75 + onto('clavicle_l' if x > 0 else 'clavicle_r') * .25, (len(q.V), 1))
    return Piece(es.back(q.V, W), q.F, q.C, W, mat='flat')


def shell(es, spec, inner, outer, rng, far=False):
    J, k = es.J, es.k
    n, rows = (5, 2) if far else (11, 4)
    high, flare, gape = spec.get('high', .20) * k, spec.get('flare', .085) * k, spec.get('gape', 1.05)
    c = np.array([0, J['neck_01'][1] - .004 * k])
    a = np.linspace(gape, 2 * np.pi - gape, n) + FRONT
    away = np.clip((np.cos(gape) - np.cos(a - FRONT)) / (1 + np.cos(gape)), 0, 1)
    X = []
    for i in range(rows):
        u = i / (rows - 1)
        r = (.098 + .020 * np.abs(np.sin(a - FRONT))) * k + flare * u ** 1.4 * (.45 + .55 * away)
        z = J['neck_01'][2] - .012 * k + (.035 * k + high * away ** .75) * u + (0 if far else .007 * k * (-1) ** np.arange(n) * u)
        X.append(np.c_[c[0] + np.cos(a) * r, c[1] + np.sin(a) * r, z])
    X = np.concatenate(X)
    F = outward_(X, bars(rows, n, False), np.array([c[0], c[1], X[:, 2].mean()]))
    lap = np.array([np.cos(np.tile(a, rows)), np.sin(np.tile(a, rows)), np.zeros(len(X))]).T
    m = len(X)
    fold = lambda col: [np.asarray(col) * (1 + .05 * (-1) ** j) for i in range(rows - 1) for j in range(n - 1) for _ in (0, 1)]
    edge = lambda C: [np.asarray(spec['trim']) if 'trim' in spec and i >= (rows - 2) * (n - 1) * 2 and not far else q for i, q in enumerate(C)]
    V, F, C = (X, F[:, ::-1], np.array(fold(inner))) if far else (np.r_[X + lap * .006 * k, X], np.r_[F, F[:, ::-1] + m], np.array(edge(fold(outer)) + fold(inner)))
    W = np.tile(onto('spine_03') * .8 + onto('neck_01') * .2, (len(V), 1))
    return Piece(es.back(V, W), F, C, W, mat='cloth')


def brow_band(es, load, d, colour, far=False):
    k, fr = es.k, d['fr']
    e, top = fr['e'], fr['top']
    V = es.laid(d['V'][:13380], mh.W0[:13380])
    head = V[mh.W0[:13380, BI['head']] > .9]
    z = head[:, 2].max() - (top - e[2]) * .42
    band = head[np.abs(head[:, 2] - z) < .012 * k]
    c = band[:, :2].mean(0)
    n = 5 if far else 9
    a = np.linspace(-np.pi * .56, np.pi * .56, n)
    th = a + FRONT
    c2, r = ring(band[:, :2], th, .012 * k)
    P = np.c_[c2[0] + np.cos(th) * r, c2[1] + np.sin(th) * r, z - .012 * k * (1 - np.cos(a))]
    L = es.laid(load.V, load.W)
    high = np.array([0, np.percentile(L[:, 1], 45), np.percentile(L[:, 2], 80)])
    half = np.percentile(np.abs(L[:, 0]), 80) * .75
    ends = [high + [s * half, 0, 0] for s in (np.sign(P[0, 0]), np.sign(P[-1, 0]))]
    P = np.r_[[ends[0], ends[0] * .45 + P[0] * .55], P, [ends[1] * .45 + P[-1] * .55, ends[1]]]
    out = P - np.array([c2[0], c2[1], 0])
    out[:, 2] = 0
    X, F, C = webbing(es, P, out, .042 * k, colour)
    on = np.r_[0, .55, np.ones(n), .55, 0]
    on = np.tile(on, 3)[:, None]
    W = onto('head') * on + onto('spine_03') * (1 - on)
    return Piece(es.back(X, W), F, C, W, mat='cloth')


def thing(name, c):
    dark = np.array([.20, .16, .13])
    I = np.eye(3)
    if name == 'flask':
        return [lathe([(-.150, .024), (-.135, .044), (-.075, .048), (-.040, .022), (-.012, .016)], 7, [c, c, c * 1.1, c * 1.15, c]), lathe([(-.014, .019), (.004, .017)], 6, [(.60, .47, .30)])]
    if name == 'pouch':
        return [lump((0, .0, -.070), .058, c, (.95, .62, 1.05), 3, 7, 4), slab((0, .030, -.040), (.085, .018, .050), c * .82)]
    if name == 'knife':
        return [stick((0, 0, -.03), (.02, 0, -.21), .019, c, 5, .008), stick((0, 0, .055), (0, 0, -.03), .012, dark, 5)]
    if name == 'spike':
        return [stick((0, 0, .01), (.015, .01, -.22), .014, c, 5, .003), stick((0, 0, .035), (0, 0, .01), .020, c * .8, 6)]
    if name == 'mallet':
        return [stick((0, 0, .03), (0, .005, -.24), .012, (.62, .48, .32), 5), stick((-.062, .005, -.235), (.062, .005, -.235), .036, c, 7)]
    if name == 'horn':
        return [line([(0, 0, 0), (.02, .02, -.06), (.055, .03, -.11), (.10, .03, -.135)], .022, c, 6), stick((.10, .03, -.135), (.135, .03, -.140), .026, c * 1.05, 6, .034)]
    if name == 'jar':
        return [lathe([(-.150, .036), (-.130, .046), (-.050, .046), (-.036, .030)], 7, [c, c * 1.1, c]), lathe([(-.038, .034), (-.016, .034)], 6, [dark])]
    if name == 'beads':
        return [q for i in range(7) for q in (lump((.012 * (-1) ** i, .006, -.02 - .036 * i), .016, c * (1 if i % 3 else .55), n=2, m=5, rough=0),)] + [stick((0, .004, 0), (0, .004, -.25), .004, dark, 3)]
    if name == 'hank':
        return [line([(np.cos(a) * .050 * (1 + .1 * i), .008 + .016 * i, -.085 + np.sin(a) * .085) for a in np.linspace(0, 2 * np.pi, 11, endpoint=False)], .011, c, 4, True) for i in range(2)]
    if name == 'weights':
        return [slab(((i - 1) * .040, .006, -.060 - .018 * (i % 2)), (.034, .030, .050), c) for i in range(3)] + [stick(((i - 1) * .040, .006, 0), ((i - 1) * .040, .006, -.040), .004, dark, 3) for i in range(3)]
    if name == 'cloth':
        return [Piece(np.array([(-.045, .004, .01), (.045, .004, .01), (.060, .012, -.20), (-.035, .012, -.24), (0, .022, -.11)]), np.array([(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]), np.array([c, c * .94, c * 1.05, c * .9]))]
    if name == 'hook':
        return [stick((0, 0, .02), (0, .004, -.12), .009, (.35, .35, .36), 5), line([(0, .004, -.12), (.012, .004, -.150), (.040, .004, -.155), (.058, .004, -.130), (.055, .004, -.105)], .009, (.35, .35, .36), 4)]
    if name == 'tether':
        return [line([(-.010, .004, .01), (-.030, .016, -.10), (-.012, .024, -.23), (.030, .024, -.25), (.052, .016, -.13), (.030, .004, .0)], .0105, c, 4), stick((.018, .020, -.255), (.060, .026, -.215), .017, (.70, .62, .42), 5)]
    if name == 'cord':
        return [line([(0, .004, .01), (.006, .010, -.14), (-.004, .012, -.34)], .008, c, 4)] + [lump((.003, .011, -.06 - .062 * i), .015, c * 1.1, n=2, m=5, rough=0) for i in range(5)]
    if name == 'spindle':
        return [stick((0, .006, .02), (0, .010, -.24), .008, (.60, .48, .32), 5), lathe([(-.17, .012), (-.12, .040), (-.05, .012)], 7, [c, c * .95], at=(0, .010, 0)), lathe([(-.215, .034), (-.200, .034)], 7, [dark * 1.4], at=(0, .010, 0))]
    if name == 'feathers':
        return [Piece(np.array([(0, .004, 0), (.016 + (i - 1) * .03, .012, -.08), ((i - 1) * .055, .010, -.20), (-.016 + (i - 1) * .03, .006, -.08)]), np.array([(0, 1, 2), (0, 2, 3)]), np.array([c, c * .86])) for i in range(3)]
    raise SystemExit('no belt thing ' + name)


def belted(p, d, over, rows, rng, far=False):
    k, z = p['height'] / 1.76, d['wz']
    P = np.concatenate([o.dense if hasattr(o, 'dense') else o.V for o in over])
    P = P[np.abs(P[:, 0]) < .27 * k]
    out = []
    for name, angle, colour in rows:
        a = FRONT + np.radians(angle)
        c, r = ring(P[np.abs(P[:, 2] - z) < .05 * k][:, :2], np.array([a]), .018 * k)
        low = ring(P[np.abs(P[:, 2] - z + .13 * k) < .05 * k][:, :2], np.array([a]), .018 * k)[1]
        o = np.array([np.cos(a), np.sin(a), 0])
        s = np.array([-np.sin(a), np.cos(a), 0])
        lean = np.clip((low[0] - r[0]) / (.13 * k), 0, .8)
        down = nrm(np.array([0, 0, 1.]) - o * lean)
        by = np.c_[s, nrm(o + np.array([0, 0, lean])), down]
        q = join(thing(name, np.asarray(OTHER[colour])))
        q.V = q.V * k @ by.T + np.array([c[0], c[1], z - .012 * k]) + o * r[0]
        out.append(rigid(q, onto('pelvis') * .75 + onto('spine_01') * .25))
    return join(out)


def bundle(kind, c, c2, rng):
    out = []
    if kind == 'basket':
        out = [lathe([(-.23, .105), (-.05, .145), (.17, .172), (.185, .180), (.19, .160)], 10, [c, c * .92, c2, c2, c * .5], squash=(1, .72)), *[lump((np.cos(a) * .085, np.sin(a) * .055, .185), .060, c2 * (1.0 + .1 * (i % 2)), n=2, m=6, seed=i) for i, a in enumerate(np.arange(5) * 1.257)]]
    if kind == 'eggs':
        out = [lathe([(-.24, .115), (-.02, .155), (.15, .165), (.165, .170), (.17, .15)], 10, [c, c * .9, c, c * 1.1, c * .5], squash=(1, .72))]
        out += [lathe([(-.045, .012), (-.02, .036), (.008, .038), (.035, .020)], 6, [c2, c2 * 1.03, c2 * 1.05], at=(np.cos(a) * r, np.sin(a) * r * .7, .19 + .02 * (i % 2))) for i, (a, r) in enumerate([(0, 0), (.3, .10), (1.35, .10), (2.4, .10), (3.45, .10), (4.5, .10), (5.5, .10)])]
    if kind == 'sack':
        out = [lump((0, 0, 0), .185, c, (1.0, .72, 1.25), 4, 9, 3, .07), lump((0, 0, .235), .050, c * .92, (1, 1, .8), 2, 6), line([(np.cos(a) * .052, np.sin(a) * .045, .195) for a in np.linspace(0, 2 * np.pi, 8, endpoint=False)], .012, c2, 4, True)]
    if kind == 'roll':
        out = [lathe([(-.26, .085), (-.24, .098), (.24, .098), (.26, .085)], 9, [c, c, c], np.c_[[0, 0, 1], [0, 1, 0], [-1, 0, 0]]), *[line([(x, np.cos(a) * .103, np.sin(a) * .103) for a in np.linspace(0, 2 * np.pi, 9, endpoint=False)], .010, c2, 4, True) for x in (-.13, .13)]]
    if kind == 'sheaf':
        out = [stick((x, y, -.30 + .04 * rng.random()), (x * 1.8, y * 1.6, .44 + .10 * rng.random()), .026, c * rng.uniform(.82, 1.12), 5, .010) for x, y in [(np.cos(a) * r, np.sin(a) * r * .7) for r, m in ((.02, 2), (.080, 8)) for a in np.linspace(0, 2 * np.pi, m, endpoint=False)]]
        out += [line([(np.cos(a) * .125, np.sin(a) * .095, 0) for a in np.linspace(0, 2 * np.pi, 9, endpoint=False)], .013, c2, 4, True)]
    if kind == 'strands':
        for i in range(13):
            a = np.linspace(-1.5, 1.5, 13)[i]
            x, r = np.sin(a) * .20, rng.uniform(.030, .045)
            L = rng.uniform(.52, .80)
            y = .05 + .08 * np.cos(a)
            V = np.array([(x * .6 - r, y * .5, .24), (x * .6 + r, y * .5, .24), (x + r * 1.1, y + .04, -.05), (x - r * 1.1, y + .04, -.05), (x * 1.1 + r * .5, y + .02, .22 - L), (x * 1.1 - r * .5, y + .02, .24 - L)])
            out.append(Piece(V, np.array([(0, 1, 2), (0, 2, 3), (3, 2, 4), (3, 4, 5)]), np.array([c, c * .9, c * 1.1, c * .8]) * rng.uniform(.8, 1.15)))
        out.append(stick((-.16, .06, .22), (.16, .06, .22), .030, c2, 6))
    if kind == 'frame':
        out = [stick((sg * .13, -.03, -.30), (sg * .10, -.03, .38), .014, c2, 5) for sg in (-1, 1)] + [stick((-.13, -.03, z), (.13, -.03, z), .011, c2, 5) for z in (-.22, .05, .30)]
        out += [slab((-.05, .07, -.13), (.17, .15, .15), c), slab((.065, .06, -.10), (.11, .13, .12), c * 1.25), slab((.0, .06, .055), (.20, .13, .13), c * .9), lump((.02, .05, .17), .070, c * 1.4, n=2, m=5)]
    if kind == 'plates':
        for i in range(5):
            w, h = .20 - .012 * i, .26 - .015 * i
            V = np.array([(-w * .5, .02 + .032 * i, h), (w * .5, .02 + .032 * i, h), (w, .02 + .032 * i, .05), (w * .6, .025 + .032 * i, -h * .95), (0, .03 + .032 * i, -h * 1.15), (-w * .6, .025 + .032 * i, -h * .95), (-w, .02 + .032 * i, .05), (0, .065 + .032 * i, 0)])
            f = np.array([(j, 7, (j + 1) % 7) for j in range(7)])
            out.append(Piece(V, f, np.array([c * (1.1 if j % 2 else .9) for j in range(7)]) * (1 - .04 * i)))
        out += [line([(-.17, -.02, .1), (0, .23, .1), (.17, -.02, .1)], .010, c2, 4), line([(-.17, -.02, -.1), (0, .22, -.1), (.17, -.02, -.1)], .010, c2, 4)]
    if kind == 'pots':
        for i, (x, z) in enumerate(((-.10, -.10), (.11, -.08), (.0, .14))):
            out.append(lathe([(z - .10, .075), (z - .08, .115), (z + .06, .115), (z + .11, .055)], 8, [c, c * .85, c], squash=(1, .8), at=(x, .06, 0)))
            out.append(lathe([(z - .012, .118), (z + .012, .118)], 8, [c2], squash=(1, .8), at=(x, .06, 0)))
    if kind == 'fleece':
        out = [lump((0, 0, .11), .21, c, (1.25, 1.0, .62), 4, 9, 5, .12), line([(np.cos(a) * .235, 0, .11 + np.sin(a) * .125) for a in np.linspace(0, 2 * np.pi, 10, endpoint=False)], .010, c2, 4, True)]
    if kind == 'saltblock':
        out = [lathe([(0, .09), (.035, .10)], 8, [c2]), slab((0, 0, .125), (.36, .25, .18), c), slab((.04, .02, .245), (.25, .19, .07), c * .97)]
    if kind == 'waterjar':
        out = [lathe([(0, .075), (.035, .085)], 8, [c2]), lathe([(.03, .07), (.09, .150), (.20, .165), (.30, .110), (.35, .060), (.39, .078)], 10, [c, c * 1.05, c, c * 1.1, c * .9])]
    if kind == 'headbasket':
        out = [lathe([(0, .10), (.03, .145), (.11, .205), (.125, .215), (.13, .19)], 11, [c, c * .9, c2, c2, c * .5])] + [lump((np.cos(a) * r, np.sin(a) * r, .145), .062, (c2 * 1.1, c * 1.15, c2 * .8)[i % 3], n=2, m=6, seed=i) for i, (a, r) in enumerate([(0, 0)] + [(j * 1.047, .120) for j in range(6)])]
    if kind == 'bales':
        out = [lathe([(-.20, .115), (-.18, .135), (.18, .135), (.20, .115)], 9, [c, c, c], np.c_[[0, 0, 1], [0, 1, 0], [-1, 0, 0]], (0, 0, .135)), *[line([(x, np.cos(a) * .14, .135 + np.sin(a) * .14) for a in np.linspace(0, 2 * np.pi, 9, endpoint=False)], .010, c2, 4, True) for x in (-.09, .09)]]
    if kind == 'weedhead':
        out = [lathe([(0, .08), (.03, .09)], 8, [c2])] + [stick((-.34 + .05 * rng.random(), y, .06 + z), (.34 - .05 * rng.random(), y * 1.2, .06 + z + .02), .040, c * rng.uniform(.8, 1.15), 5, .030) for y, z in ((-.07, 0), (0, 0), (.07, 0), (-.035, .06), (.035, .06), (0, .11))]
    if kind == 'kite':
        B = np.array([(0, .02, .52), (.36, .05, .12), (.0, .02, -.46), (-.36, .05, .12), (0, .075, .10)])
        out = [Piece(B, np.array([(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]), np.array([c, c2, c * .95, c2 * .92])), Piece(B - [0, .010, 0], np.array([(1, 0, 4), (2, 1, 4), (3, 2, 4), (0, 3, 4)]), np.array([c, c2, c, c2]) * .8)]
        out += [stick((0, .012, .54), (0, .012, -.49), .010, (.70, .62, .42), 4), stick((-.37, .035, .12), (.37, .035, .12), .009, (.70, .62, .42), 4)]
        out += [line([(0, .02, -.47), (.05, .05, -.56), (-.03, .07, -.64), (.04, .06, -.73)], .010, c2, 3)]
    if kind == 'net':
        out = [lathe([(-.30, .070), (-.26, .105), (.0, .118), (.26, .105), (.30, .070)], 9, [c, c * .88, c * 1.06, c], np.c_[[0, 0, 1], [0, 1, 0], [-1, 0, 0]])]
        out += [stick((-.44, .09, .06), (.44, .09, .06), .013, (.70, .62, .42), 5), *[line([(x, np.cos(a) * .125, np.sin(a) * .125) for a in np.linspace(0, 2 * np.pi, 8, endpoint=False)], .010, c2, 3, True) for x in (-.17, .17)]]
    if kind == 'chair':
        wood = c
        out = [stick((sx * .17, .03, -.30), (sx * .17, .03, .36), .015, wood, 5) for sx in (-1, 1)] + [slab((0, .045, z), (.33, .018, .07), wood * 1.12) for z in (.30, .17)]
        out += [slab((0, .075, -.05), (.36, .030, .30), c2), *[stick((sx * .15, .09, -.18), (sx * .15, .30, -.16), .014, wood * .92, 5) for sx in (-1, 1)], *[stick((sx * .15, .09, .07), (sx * .15, .30, .09), .014, wood * .92, 5) for sx in (-1, 1)]]
    if kind == 'crate':
        out = [slab((0, .10, z), (.40, .24, .19), q) for z, q in ((-.16, c), (.05, c * 1.12))] + [lump((0, .10, .20), .105, c2, (1.5, 1.0, .8), 3, 7, 6)]
        out += [line([(x, -.03, -.27), (x, .23, -.27), (x, .24, .15), (x, .10, .30), (x, -.03, .15)], .010, c2 * .6, 3) for x in (-.12, .12)]
    if not out:
        raise SystemExit('no load ' + kind)
    return join(out)


def on_back(es, kind, c, c2, rng, up=0., far=False, straps=True, strap=None):
    J, k = es.J, es.k
    z = J['spine_03'][2] + (.02 + up) * k
    P = es.P[(np.abs(es.P[:, 2] - z) < .20 * k) & (np.abs(es.P[:, 0]) < .13 * k)]
    y = np.percentile(P[:, 1], 99)
    q = bundle(kind, np.asarray(c), np.asarray(c2), rng)
    gap = dict(strands=.0, sheaf=.09, sack=.12, basket=.11, eggs=.11, roll=.10, frame=.045, plates=.0, pots=.03, kite=.03, net=.12, chair=.03, crate=.0).get(kind, .05)
    X = q.V * k + [0, y + gap * k, z + dict(kite=.17, crate=.10).get(kind, 0) * k]
    if kind == 'roll':
        X[:, 2] -= .20 * k
    out = [Piece(X, q.F, q.C, None, mat='cloth')]
    if kind not in ('strands',) and not far and straps:
        for sg in (-1, 1):
            s = J['upperarm_l'][0] * .62 * sg
            top = es.P[(np.abs(es.P[:, 0] - s) < .03 * k) & (es.arm < .5) & (es.head < .3)][:, 2].max()
            front = es.P[(np.abs(es.P[:, 0] - s) < .03 * k) & (np.abs(es.P[:, 2] - top + .16 * k) < .07 * k)][:, 1].min()
            side = es.P[(np.abs(es.P[:, 2] - top + .30 * k) < .03 * k) & (es.arm < .2)]
            x1 = np.abs(side[:, 0]).max()
            rear = lambda z_: es.P[(np.abs(es.P[:, 0] - s) < .04 * k) & (np.abs(es.P[:, 2] - z_) < .05 * k) & (es.arm < .5)][:, 1].max() + .010 * k
            out.append(line([(s, rear(top - .16 * k), top - .16 * k), (s, rear(top - .07 * k), top - .06 * k), (s, es.J['upperarm_l'][1], top + .012 * k), (s, front - .012 * k, top - .15 * k), (s * 1.3, front + .005, top - .24 * k), (sg * (x1 + .012 * k), side[:, 1].mean(), top - .31 * k), (s, rear(top - .34 * k), top - .34 * k)], .012 * k, np.asarray(c2 if strap is None else strap) * .8, 4))
    q = join([Piece(o.V, o.F, o.C, mat='cloth') for o in out])
    W = np.tile(onto('spine_03'), (len(q.V), 1))
    return Piece(es.back(q.V, W), q.F, q.C, W, mat='cloth')


def on_top(p, d, kind, c, c2, rng):
    fr, k = d['fr'], p['height'] / 1.76
    h = d['hat']
    q = bundle(kind, np.asarray(c), np.asarray(c2), rng)
    z = fr['top'] + (.022 if h['H'] > 1 else .015) * k
    q.V = q.V * k + [0, fr['e'][1] + .085 * k, z]
    return rigid(Piece(q.V, q.F, q.C, mat='cloth'), 'head')


def painted(q, by, X):
    q.C = by(X[q.F].mean(1), q.C.copy())
    return q


def names(city):
    c = BOOK[city]
    for n, v in c['colours'].items():
        OTHER[f'{city}:{n}'] = np.array(v, float)
        CREW[f'{city}:{n}'] = np.array(v, float)
    return c


def patched(d, cloth, colours, rng, k):
    from fig import Skin
    out = []
    for g in cloth:
        sk = Skin(g.V, g.F)
        lo, hi = g.V[:, 2].min(), g.V[:, 2].max()
        for c in colours:
            for _ in range(20):
                z = lo + (hi - lo) * rng.uniform(.16, .62)
                a = rng.uniform(0, 2 * np.pi)
                P = g.V[np.abs(g.V[:, 2] - z) < .08 * k]
                mid = np.array([np.sign(np.cos(a)) * .085 * k if g is not cloth[0] else 0, P[:, 1].mean(), z])
                way = np.array([np.cos(a), np.sin(a), 0])
                at, n = sk.ray(mid + way * .6, -way)
                if at is not None and np.abs(at[0]) < .19 * k:
                    break
            else:
                continue
            side = nrm(np.cross([0, 0, 1.], n))
            up = np.cross(n, side)
            w, h, t = rng.uniform(.035, .055) * k, rng.uniform(.040, .065) * k, rng.uniform(-.25, .25)
            X = []
            for v in (-1, 0, 1):
                for u in (-1, 0, 1):
                    p = at + side * (u * w * np.cos(t) - v * h * np.sin(t)) + up * (u * w * np.sin(t) + v * h * np.cos(t))
                    q, m, _, _ = sk.near(p)
                    X.append(q + m * .006 * k)
            X = np.array(X)
            F = [f for i in (0, 1) for j in (0, 1) for f in ((i * 3 + j, i * 3 + j + 1, i * 3 + j + 4), (i * 3 + j, i * 3 + j + 4, i * 3 + j + 3))]
            W = np.array([g.W[((g.V - x) ** 2).sum(1).argmin()] for x in X])
            p = Piece(X, outward_(X, F, mid), shaded(c, rng, 8, .06), W, mat='cloth')
            p.morphs = {'Seated': np.array([g.morphs['Seated'][((g.V - x) ** 2).sum(1).argmin()] if 'Seated' in g.morphs else np.zeros(3) for x in X])}
            out.append(p)
    return join(out)


def righted(q):
    of = np.arange(len(q.V))
    while True:
        low = of[q.F].min(1)
        new = of.copy()
        for j in range(3):
            np.minimum.at(new, q.F[:, j], low)
        if (new == of).all():
            break
        of = new
    lab = of[q.F[:, 0]]
    F = q.F.copy()
    for l in np.unique(lab):
        on = lab == l
        T = q.V[q.F[on]]
        T = T - T.reshape(-1, 3).mean(0)
        if (np.cross(T[:, 0], T[:, 1]) * T[:, 2]).sum() < -1e-9:
            F[on] = F[on][:, ::-1]
    q.F = F
    return q


def dressed(p, city, o, far=False, looks=(), parts=None):
    names(city)
    own = lambda c: c if c is None or ':' in c else f'{city}:{c}'
    tint = lambda c: np.asarray(OTHER[own(c)])
    rng = np.random.default_rng(p.get('seed', 5))
    q = dict(p)
    q.pop('dress', None)
    skirt = o.get('skirt')
    q.update(top=o.get('top', 'shirt'), wear=o.get('legs', 'trousers'), cloth=(own(o['cloth'][0]), own(o['cloth'][1])), crew=own(o.get('band', 'band')), on=o.get('head', 'none'), long=o.get('long', .8))
    q['feet'] = {'boots': 'boots', 'sandals': 'sandals', 'clogs': 'sandals', 'boards': 'sandals'}.get(o.get('feet'))
    q['leather'] = own(o.get('leather', 'leather'))
    q.update({a: o[a] for a in ('loose', 'cinch') if a in o})
    q.pop('over', None)
    q['clear'] = .026
    q['hemmed'] = bool(o.get('hem') or (skirt or {}).get('hem'))
    if o.get('vest'):
        q['over'] = own(o['vest'])
    if o.get('smooth'):
        q['smooth'] = True
    if o.get('hair'):
        q['style'] = o['hair']
    for a, v in o.get('hat', {}).items():
        q[a] = own(v) if isinstance(v, str) else v
    if q['age'] < 0 and 'brim' in q:
        q['brim'] = q['brim'] * .9
    f = person('man', p=q, far=far, looks=looks)
    d, ps = f['d'], f['parts']
    k = q['height'] / 1.76
    shirt, lower = ps['shirt'], ps['lower']
    for a in ('shirt', 'lower'):
        ps[a].dye = 0.
    if q['on'] == 'none':
        ps.pop('hat')
    if q['on'] in ('hood', 'comb'):
        for a in [a for a in ps if a.startswith('tail')]:
            ps.pop(a)
    if o.get('trim'):
        X = shirt.V
        J = d['J']
        cuff = tint(o['trim'])

        def edge(M, C):
            if q['top'] in ('jersey', 'robe'):
                for s in 'lr':
                    t = along(J, 'lowerarm_' + s, 'hand_' + s, M)[0]
                    C[(t > (.66 if q['top'] == 'robe' else .76)) & (np.abs(M[:, 0]) > J['lowerarm_l'][0][0] * .9) & ((M[:, 0] > 0) == (s == 'l'))] = cuff
            return C
        painted(shirt, edge, X)
    if o.get('body'):
        arm = sum(wsum(shirt.W, ARM(s)) for s in 'lr')[shirt.F].mean(1)
        shirt.C[arm < .45] = tint(o['body']) * rng.uniform(.95, 1.03, ((arm < .45).sum(), 1))
    if o.get('bib'):
        J = d['J']
        painted(shirt, lambda M, C: np.where(((M[:, 1] < J['neck_01'][0][1] - .02) & (np.abs(M[:, 0]) < .125 * k) & (M[:, 2] < J['upperarm_l'][0][2] + .0 * k))[:, None], tint(o['bib']) * rng.uniform(.96, 1.04, (len(C), 1)), C), shirt.V)
    if o.get('yoke'):
        J = d['J']
        painted(shirt, lambda M, C: np.where((M[:, 2] > J['upperarm_l'][0][2] - .055 * k)[:, None], tint(o['yoke']) * rng.uniform(.96, 1.04, (len(C), 1)), C), shirt.V)
    if o.get('patches') and not far:
        ps['patches'] = patched(d, [shirt, lower], [tint(c) for c in o['patches']], rng, k)
    if skirt:
        import sitting
        s = wrap(q, d, [shirt], tint(skirt['cloth']), rng, far, skirt.get('long', .55), not skirt.get('open'))
        if far:
            mid = s.V[:, :2].mean(0)
            s.V[:, :2] += nrm(s.V[:, :2] - mid) * .022 * k
        if skirt.get('hem'):
            m = len(s.F) // (2 if far else 5)
            s.C[-m:] = tint(skirt['hem']) * rng.uniform(.96, 1.04, (m, 1))
        sitting.give(q, d, s, .050)
        ps['skirt'] = s
    if o.get('hem') and q['wear'] == 'wrap':
        m = len(lower.F) // (2 if far else 5)
        lower.C[-m:] = tint(o['hem']) * rng.uniform(.96, 1.04, (m, 1))
    if o.get('stripe') and q['wear'] == 'wrap' and not far:
        m = len(lower.F) // 5
        lower.C[2 * m:3 * m] = tint(o['stripe']) * rng.uniform(.96, 1.04, (m, 1))
    if o.get('feet') in ('clogs', 'boards'):
        ps['soles'] = boards(q, d, tint(o.get('leather', 'leather')) * .85, .030, 1.75 if o['feet'] == 'boards' else 1.1, far)
    if o.get('wraps'):
        ps['wraps'] = leg_wraps(q, d, lower, o['wraps'], tint(o['wraps']['cloth'][0]), tint(o['wraps']['cloth'][1]), rng, far)
    over = [shirt] + [ps[a] for a in ('skirt', 'over') if a in ps] + ([lower] if q['wear'] == 'wrap' else [])
    if o.get('quilt'):
        ps['quilt'] = quilt(q, d, shirt, o['quilt'], tint(o['quilt']['cloth']), tint(o['quilt'].get('trim', o['quilt']['cloth'])), rng, far)
        over.append(ps['quilt'])
    if o.get('apron'):
        a = o['apron']
        ps['apron'] = apron(q, d, over, a, tint(a['cloth']), tint(a['trim']) if a.get('trim') else None, rng, far)
        over.append(ps['apron'])
    if o.get('belt'):
        rows = [(n, a, own(c)) for n, a, c in o['belt']]
        if not far:
            ps['belt'] = belted(q, d, over, rows, rng)
    es = Eased(d, f) if any(o.get(a) for a in ('cape', 'shingles', 'coil', 'back', 'harness', 'shell', 'lamp')) else None
    if o.get('harness'):
        h = o['harness']
        dense(es, over)
        ps['harness'] = harness(es, h, tint(h['cloth']), tint(h.get('ring', 'rope')), rng, far)
        if q['wear'] != 'wrap' and not skirt:
            ps['loops'] = thigh_loops(q, d, lower, tint(h['cloth']), far)
    if o.get('cape'):
        c = o['cape']
        ps['cape'] = cape(es, c, tint(c['cloth']), tint(c['edge']) if c.get('edge') else None, rng, far)
        es = Eased(d, dict(f, parts=dict(ps, over=ps['cape'])))
    if o.get('shingles'):
        c = o['shingles']
        ps['shingles'] = shingles(es, c, [tint(x) for x in c['cloth']], rng, far)
        es = Eased(d, dict(f, parts=dict(ps, over=ps['shingles'])))
    if o.get('coil'):
        ps['coil'] = coil(es, o['coil'], tint(o['coil'].get('cloth', 'rope')), rng, far)
    if o.get('back'):
        kind, c, c2 = o['back']
        ps['back'] = on_back(es, kind, tint(c), tint(c2), rng, far=far, straps=not o.get('brow'), strap=tint(o['strap']) if o.get('strap') else None)
        if o.get('brow'):
            ps['brow'] = brow_band(es, ps['back'], d, tint(o['brow']), far)
    if o.get('shell'):
        c = o['shell']
        ps['shell'] = shell(es, dict(c, trim=tint(c['trim'])) if c.get('trim') else c, tint(c['cloth']), tint(c.get('outer', c['cloth'])), rng, far)
    if o.get('lamp'):
        c = o['lamp']
        ps['lamp'] = shoulder_lamp(es, c, tint(c['tin']), tint(c.get('horn', c['tin'])), rng, far)
    if o.get('top load'):
        kind, c, c2 = o['top load']
        ps['load'] = on_top(q, d, kind, tint(c), tint(c2), rng)
    new = {'skirt': LOWER, 'cape': UPPER}
    for a, g in ps.items():
        if a in ('patches', 'skirt', 'soles', 'wraps', 'quilt', 'apron', 'belt', 'cape', 'shingles', 'coil', 'back', 'load', 'harness', 'loops', 'brow', 'shell', 'lamp'):
            if a in ('soles', 'belt', 'coil', 'back', 'load', 'lamp'):
                righted(g)
            g.cut(4)
            g.dye = 0.
            g.part = np.full(len(g.F), new.get(a, REST_))
        blow = getattr(g, 'blow', None)
        if a == 'skirt' or a == 'lower' and q['wear'] == 'wrap':
            z = d['wz']
            deep = np.clip((z - g.V[:, 2]) / (z - g.V[:, 2].min()), 0, 1) ** 1.6
            y = g.V[:, 1] - d['J']['thigh_l'][0][1]
            blow = deep * .17 * k * smooth(-.16 * k, .16 * k, y)
        if blow is not None and np.abs(blow).max() > 0:
            g.morphs = dict(g.morphs, Blown=np.c_[np.zeros(len(blow)), blow, blow * .22])
    f['outfit'], f['city'] = o, city
    return f
