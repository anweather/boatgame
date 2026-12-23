from draw import *
from geo import Part, nrm, tris, vnormals, lap, smooth, rot, lock, merge, compact
from fig import Skin, sphere, scalp, roots, EAR, LINE, BODY, BE
from carve import carve
from styles import Mapped, LIPS, CHEEK, NOSE, FACE
import hair as H, mh

HEAD = np.eye(len(mh.BN))[mh.BN.index('head')]
BI = {b: i for i, b in enumerate(mh.BN)}
CUT = {'third': 7, 'half': 14, 'two': 19}


def hidden(d):
    if 'inner' not in d:
        d['inner'] = folk.inside_mouth(d['V'], d['fr'])
    return d['inner']


def hollows(V):
    N = vnormals(V, BODY)
    s = ((lap(V, BE, np.ones(len(V)), 3, .6) - V) * N).sum(1)
    s = lap(np.c_[s, s, s], BE, np.ones(len(V)), 2, .5)[:, 0]
    return np.clip(s / .0022, -1, 1)


def skin_colours(p, d, F):
    V, fr, s = d['V'], d['fr'], np.array(p['skin'])
    old = max(0, p['age'] - .45) / .55
    mix = lambda C, m, c: C * (1 - m[:, None]) + np.asarray(c) * m[:, None]
    C = np.tile(s, (len(V), 1))
    C = mix(C, np.clip(CHEEK * .30 + NOSE * .22, 0, 1), s * [1.10, .84, .78])
    C = mix(C, smooth(.15, .5, LIPS) * (.62 - .3 * old), s * [.98, .62, .60])
    C = C * (1 - (.16 + .26 * old + .06 * min(p['weather'], 1)) * np.clip(hollows(V), 0, 1) * (FACE > .4))[:, None]
    f = C[F].mean(1)
    mid = V[F].mean(1)
    for c, r in fr['eyes']:
        e = mid - c
        k = np.linalg.norm(e, axis=1)
        lid = (k < r * 1.13) & (e[:, 2] > .12 * r)
        f[lid] = s * .30
        low = (k < r * 1.10) & (e[:, 2] < -.12 * r)
        f[low] = s * .72
    f[hidden(d)[F].sum(1) >= 2] = (.20, .075, .07)
    palm = p['skin'] + (np.array([.72, .52, .42]) - p['skin']) * .35
    J = d['J']
    n = nrm(np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]]))
    from body import handframe
    for q in 'lr':
        m = mh.W0[:, [BI[b] for b in mh.BN if b.endswith('_' + q) and b.startswith(('hand', 'index', 'middle', 'ring', 'pinky', 'thumb'))]].sum(1)[F].mean(1) > .6
        f[m & (n @ handframe(J, q)[1] > .45)] = palm
    return f


def full(d):
    if 'full' not in d:
        d['full'] = Mapped(d['V'], BODY, mh.W0, d['S'] - d['V'])
        d['skin'] = Skin(d['V'], BODY)
    return d['full']


def bound(d, V, F, C, follows=True, neck=None, **k):
    F = tris(F) if not isinstance(F, np.ndarray) else F
    p = Piece(V, F, C, np.tile(HEAD, (len(V), 1)), **k)
    p.bind = None
    if follows:
        f = full(d)
        at = [f.bary(v) for v in p.V]
        p.bind = (np.array([a for a, _ in at]), np.array([w for _, w in at]))
        p.S = ride(p.bind, d['S'] - d['V'])
    return p


def ride(bind, D):
    return (D[bind[0]] * bind[1][:, :, None]).sum(1)


def eyes(d, iris=(.27, .15, .075)):
    out = []
    size = .56
    rings = [(0, .0), (np.arcsin(size * .50), .10), (np.arcsin(size), .02), (1.02, 0), (1.62, 0)]
    for c, r in d['fr']['eyes']:
        m = 10
        V, F, C = [(0, -1.05, 0)], [], []
        for t, lift in rings[1:]:
            for j in range(m):
                a = 2 * np.pi * (j + .5) / m
                V.append((np.sin(t) * np.cos(a), -np.cos(t) * (1 + lift * .3), np.sin(t) * np.sin(a)))
        for j in range(m):
            F.append((0, 1 + j, 1 + (j + 1) % m))
            C.append((.03, .022, .02))
        shades = [np.array(iris), np.array([.93, .90, .85]), np.array([.80, .75, .70])]
        for i in range(3):
            for j in range(m):
                a, b = 1 + i * m + j, 1 + i * m + (j + 1) % m
                F += [(a, a + m, b + m), (a, b + m, b)]
                up = np.sin(2 * np.pi * (j + 1) / m)
                k = shades[i] * (1.25 - .45 * up if i == 0 else 1 - .12 * max(up, 0))
                C += [k, k]
        V = np.array(V)
        n0 = len(V)
        g = np.array([-.20, -1.10, .24])
        V = np.r_[V, [g + [-.10, 0, 0], g + [0, .01, -.10], g + [.10, .01, 0], g + [0, .01, .10]]]
        F += [(n0, n0 + 1, n0 + 2), (n0, n0 + 2, n0 + 3)]
        C += [(1, 1, .98)] * 2
        out.append(bound(d, V * r * .995 + c, np.array(F), np.array(C), follows=False, mat='eye'))
    return join(out)


def teeth(d):
    V, D = d['V'], d['S'] - d['V']
    g = mh.GV['helper-upper-teeth']
    X = V[g]
    move = D[g].mean(0)
    half = min(np.abs(X[:, 0]).max() * .92, np.abs(V[LIPS > .3][:, 0]).max() * .92)
    xs = np.linspace(-half, half, 8)
    lip = (LIPS > .3)
    z0 = V[lip][:, 2].mean() + .006
    P = []
    for x in xs:
        near = X[np.abs(X[:, 0] - x) < half * .22]
        P.append((x, near[:, 1].min() + .0015 + .004 * (abs(x) / half) ** 2, z0))
    P = np.array(P)
    n = len(P)
    A = np.r_[P, P - [0, 0, .0105]]
    F = [(i, i + n, i + n + 1) for i in range(n - 1)] + [(i, i + n + 1, i + 1) for i in range(n - 1)]
    p = bound(d, A, np.array(F), (.97, .94, .88), follows=False)
    p.S = np.tile(move, (len(A), 1))
    return p


def surface(d, x, z):
    c = d['fr']['e']
    q, n = d['skin'].ray((x, c[1] - .16, z), (0, 1, 0))
    return q, n


def ribbon(d, pts, wide, high, colour, follows=True):
    P, N = zip(*[surface(d, *p) for p in pts])
    P, N = np.array(P), np.array(N)
    n = len(P)
    T = nrm(np.gradient(P, axis=0))
    B = nrm(np.cross(T, N))
    w = np.broadcast_to(np.asarray(wide, float), (n,))[:, None]
    h = np.broadcast_to(np.asarray(high, float), (n,))[:, None]
    V = np.concatenate([P + B * w - N * .001, P + N * h, P - B * w - N * .001])
    F = []
    for i in range(n - 1):
        for a, b in ((0, n), (n, 2 * n)):
            F += [(a + i, a + i + 1, b + i + 1), (a + i, b + i + 1, b + i)]
    F = np.array(F)
    nn = np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]])
    if (nn @ N.mean(0)).mean() < 0:
        F = F[:, ::-1]
    return bound(d, V, F, colour, follows)


def brows(p, d, colour):
    out = []
    k = p['height'] / 1.7 if p['age'] >= 0 else .82
    thick = {'male': .0074, 'female': .0050}[p['sex']] * (1 if p['age'] >= 0 else .75) * p.get('browk', 1)
    old = max(0, p['age'] - .45) / .55
    for c, r in d['fr']['eyes']:
        sg = np.sign(c[0])
        pts = [(c[0] + sg * r * x, c[2] + r * y) for x, y in ((-1.12, 1.36), (-.35, 1.60), (.65, 1.76 - .12 * old), (1.48, 1.44 - .30 * old))]
        out.append(ribbon(d, pts, np.array([.75, 1, .85, .25]) * thick, np.array([.004, .0055, .0045, .002]) * (1.25 if old else 1), colour))
    return join(out)


def lines(p, d):
    out = []
    s = np.array(p['skin'])
    c, fr = d['fr']['e'], d['fr']
    top = fr['top'] - c[2]
    k = min(p['weather'], 1)
    r = fr['eyes'][0][1]
    deep = s * (.62 if p['weather'] > 1 else .78)
    rows = [.36, .46, .55] if p['weather'] > 1 else [.42] if p['weather'] >= 1 else []
    for i, z in enumerate(rows):
        w = [.032, .038, .030][i]
        xs = np.linspace(-w, w, 5)
        out.append(ribbon(d, [(x, c[2] + top * z + .003 * np.cos(x / w * 1.5) - .002 * np.cos(x / w * 6)) for x in xs], np.array([.0003, .0012, .0014, .0012, .0003]), .0007, deep))
    if p['weather'] > 1:
        for e, _ in fr['eyes']:
            sg = np.sign(e[0])
            for a in (.45, 0, -.45):
                pts = [(e[0] + sg * (r * 1.42 + t), e[2] - r * .05 + r * a * .6 + t * a * 1.1) for t in (0, .007, .014)]
                out.append(ribbon(d, pts, np.array([.0009, .0011, .0002]), .0006, deep))
    return join(out) if out else None


def chunk(P, wide, thick, N, sides=4, tip=.12, root=.6):
    v, f = lock(P, wide, thick, N, sides=sides, tip=tip, root=root)
    return v, tris([q for q in f])


def shaded(colour, rng, n, spread=.22):
    return np.clip(np.array(colour) * (1 + rng.uniform(-spread, spread, n))[:, None], 0, 1)


def grown(d, R_, flow, long, wide, thick, lift, rng, n=4, sides=4, colour=(.1, .1, .1), jit=.15, follows=False, tip=.12):
    out = []
    for p in R_:
        l = (long(p) if callable(long) else long) * (1 + rng.uniform(-jit, jit))
        w = wide(p) if callable(wide) else wide
        P, N = H.grow(d['skin'], p, flow, l, n, lift, rng)
        v, f = chunk(P, w * rng.uniform(.85, 1.15), thick, N, sides, tip)
        k = np.repeat(shaded(colour, rng, 1), len(f), 0) * (1 + .10 * (rng.random(len(f)) - .5))[:, None]
        out.append(bound(d, v, f, k, follows))
    return join(out)


def shell(d, F, mask, off, colour, rng, follows=False, ridge=0, count=300, volume=None):
    from body import clip
    V = d['V']
    N = vnormals(V, BODY)
    m = np.asarray(mask, float)
    near = m[13380:].copy()
    m = m.copy()
    m[13380:] = -1
    lift = off * np.clip(.30 + smooth(0, .20, m), 0, 1) if volume is None else volume(V, m)
    X = V + N * np.asarray(lift)[:, None]
    A, G, B_ = clip(X, BODY, m + 1e-4, np.c_[V, m, lift])
    T = tris(G)
    e = np.unique(T)
    keep = np.ones(len(A))
    if len(T) > count:
        T = carve([A], T, keep, [count], -np.ones(len(A), int), border=3.)[0]
    u = np.unique(T)
    k = -np.ones(len(A), int)
    k[u] = np.arange(len(u))
    P, root = A[u], B_[u, :3]
    if ridge:
        q = P - root
        P = root + q * (1 + ridge * rng.uniform(-1, 1, len(P)) * (B_[u, 3] > .06))[:, None]
    piece = bound(d, P, k[T], shaded(colour, rng, len(T), .08), follows)
    return piece


def blob(c, r, rng, squash=(1, 1, 1), n=3, m=6, rough=.16):
    v, f = sphere(np.zeros(3), 1, n + 1, m)
    v = v * (1 + rng.uniform(-rough, rough, len(v)))[:, None] * np.array(squash)
    return v * r + c, tris(f)


def tail(P, r, colour, rng, tie, d, beads=9):
    s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]
    at = lambda u: np.array([np.interp(u * s[-1], s, P[:, k]) for k in range(3)])
    out = []
    for i in range(beads):
        for sg in (-1, 1):
            u = (i + (.0 if sg < 0 else .5)) / beads * .86
            a, b = at(u), at(min(u + 1.55 / beads * .86, .9))
            t = nrm(b - a)
            side = nrm(np.cross(t, [0, 1, .15]))
            w = r * (1 - .35 * u)
            pts = np.array([a + side * sg * w * .95, (a + b) / 2 + side * sg * w * .55, b - side * sg * w * .35])
            nn = np.tile(nrm(np.cross(side, t)), (3, 1))
            v, f = lock(pts, w * .72, w * .72, nn, sides=5, root=.75, tip=.45, prof=lambda t_: np.array([.55, 1, .45]))
            f = tris(f)
            out.append(Piece(v, f, np.repeat(shaded(colour, rng, 1, .2), len(f), 0)))
    e = at(.9)
    t = nrm(at(1.) - at(.85))
    v, f = lock(np.array([e - t * r * .5, e + t * r * .35]), r * .72, r * .72, np.tile([0, -1., .1], (2, 1)), sides=6, prof=lambda t_: np.ones(2))
    out.append(Piece(v, tris(f), tie))
    v, f = lock(np.array([e + t * r * .2, e + t * r * 1.3, e + t * r * 3.0]), r * .75, r * .6, np.tile([0, -1., .1], (3, 1)), sides=5, prof=lambda t_: np.array([.6, 1, .12]))
    out.append(Piece(v, tris(f), np.array(colour) * 1.1))
    q = join([o for o in out])
    return q


def hair(p, d, F, strength='half'):
    full(d)
    rng = np.random.default_rng(5)
    V, fr = d['V'], d['fr']
    e, top, back, front = fr['e'], fr['top'], fr['back'], fr['front']
    hh = top - e[2]
    k = hh / .125
    c = np.array(folk.HAIR[p['hair']])
    many = {'third': 1.5, 'half': 1., 'two': .72, 'far': .4}[strength]
    big = many ** -.5
    st = p['style']
    line = LINE.copy()
    if p['sex'] == 'female' or p['age'] < 0:
        line[:4, 1] += .05
    m = scalp(V, fr, line)
    m = m + .045 * np.cos(np.clip(np.abs(V[:, 0]) / (.045 * k), 0, 1) * np.pi) * (V[:, 1] < front + .07) * (m > -.5)
    burn = (V[:, 1] < V[EAR][:, 1].mean() + .005) & (V[:, 2] < e[2] + .030 * k)
    pick = lambda n, mm=m: roots(V, BODY, np.where(burn, -1, mm), max(3, int(n * many)), 0, rng)
    edge = lambda n: roots(V, BODY, np.where((m < .12) & ~burn, m, -1), max(3, int(n * many)), 0, rng)
    out = []
    after = []
    tie = (.70, .54, .26)
    if st == 'swept':
        out.append(shell(d, F, m, .013 * k, c * .85, rng, ridge=.25))
        flow = lambda x, n, t: np.array([np.sin(x[0] * 40) * .2, 1, .35 if x[1] < front + .06 else -.65])
        out.append(grown(d, np.concatenate([pick(30), edge(12)]), flow, .088 * k, .0175 * big * k, .0105 * k, lambda t: .006 + .012 * np.sin(min(t * 2.6, 3)), rng, colour=c * 1.1))
        v, f = blob(np.array([0, back + .016, e[2] - .012]), .030 * k, rng, (1, .85, 1.1))
        out.append(bound(d, v, f, shaded(c, rng, len(f), .12), False))
        v, f = lock(np.array([[0, back + .024, e[2] - .03], [0, back + .035, e[2] - .065], [.004, back + .028, e[2] - .105]]), .018 * k, .013 * k, np.tile([0, 1., .2], (3, 1)), sides=5)
        out.append(bound(d, v, tris(f), c * 1.1, False))
    if st in ('braid', 'bun', 'topknot'):
        kn = {'braid': np.array([0, back + .006, e[2] - .012]), 'bun': np.array([0, back + .012, e[2] + hh * .30]), 'topknot': np.array([0, back - .035, top + .010])}[st]
        out.append(shell(d, F, m, .011 * k, c * .85, rng, ridge=.2))
        n_ = 24 if st != 'topknot' else 20
        out.append(grown(d, np.concatenate([edge(22), pick(n_ - 8)]), H.toward(kn), lambda q: np.linalg.norm(q - kn) * 1.0, .0165 * big * k, .0095 * k, lambda t: .006 + .007 * np.sin(t * 3), rng, n=5, colour=c * 1.12, jit=.03))
        if st == 'bun':
            v, f = blob(kn + [0, .022, 0], .037 * k, rng, (1.05, .85, 1), n=4, m=8, rough=.10)
            out.append(bound(d, v, f, shaded(c, rng, len(f), .10), False))
        if st == 'topknot':
            v, f = blob(kn + [0, .010, .018], .031 * k, rng, (1, 1, .95), n=4, m=7, rough=.10)
            out.append(bound(d, v, f, shaded(c, rng, len(f), .10), False))
            v, f = lock(np.array([kn + [0, .004, -.010], kn + [0, .008, .004]]), .023 * k, .023 * k, np.tile([0, 1., 0], (2, 1)), sides=7, prof=lambda t: np.ones(2))
            out.append(bound(d, v, tris(f), tie, False))
        if st == 'braid':
            sh = d['J']['upperarm_l'][0]
            nk = d['J']['neck_01'][0]
            pts = [kn + [0, .012, 0], kn + [.022, .020, -.05 * k], [sh[0] * .42, nk[1] + .030, nk[2] + .035], [sh[0] * .56, nk[1] - .035, nk[2] + .018], [sh[0] * .60, nk[1] - .12, nk[2] - .05], [sh[0] * .58, nk[1] - .17, nk[2] - .14], [sh[0] * .55, nk[1] - .185, nk[2] - .25]]
            pts = np.array(pts, float)
            uu = np.linspace(0, len(pts) - 1, 40)
            path = np.c_[[np.interp(uu, np.arange(len(pts)), pts[:, q]) for q in range(3)]].T
            for i in range(4, 40):
                q, nn, _, _ = d['skin'].near(path[i])
                if (path[i] - q) @ nn < .050:
                    path[i] = q + nn * .050
            path = np.c_[[np.convolve(np.r_[[path[0, q]] * 3, path[:, q], [path[-1, q]] * 3], np.ones(7) / 7, 'valid') for q in range(3)]].T
            t = tail(path, .0235 * k, c, rng, tie, d)
            low = smooth(kn[2] - .02, nk[2] + .0, t.V[:, 2])
            W = np.tile(HEAD, (len(t.V), 1)) * low[:, None]
            W[:, BI['spine_03']] += 1 - low
            t.W = W
            t.tuck = None
            after.append(t)
    if st == 'curls':
        vol = p.get('volume', 1.)
        out.append(shell(d, F, m, .014 * k * vol ** 1.8, c * .85, rng, ridge=.2))
        L = []
        for q in np.concatenate([pick(60), edge(16)]):
            s, nn, _, _ = d['skin'].near(q)
            v, f = blob(s + nn * .014 * k * vol ** 1.8 * float(np.clip(.45 + (q[2] - e[2]) / hh, .35, 1)), .0165 * big * k * vol ** .6 * rng.uniform(.85, 1.2), rng, n=2, m=5, rough=.18)
            L.append(bound(d, v, f, np.repeat(shaded(c * 1.1, rng, 1), len(f), 0), False))
        out.append(join(L))
    if st == 'crop':
        out.append(shell(d, F, m, .011 * k, c * 1.05, rng, ridge=.16, count=210))
    if st == 'mop':
        out.append(shell(d, F, m, .016 * k, c * .85, rng, ridge=.2))
        out.append(grown(d, np.concatenate([pick(32), edge(14)]), H.swirl(fr, .3, .8, noise=.35), .062 * k, .0185 * big * k, .010 * k, lambda t: .008 + .012 * np.sin(t * 2.7), rng, n=4, colour=c * 1.12))
    if st == 'puffs':
        out.append(shell(d, F, m, .010 * k, c * .85, rng, ridge=.2))
        ax = np.abs(V[fr['wide'], 0]).max()
        L = []
        for sg in (-1, 1):
            kn = np.array([sg * ax * .80, back - .030, e[2] + hh * .02])
            own = np.where(V[:, 0] * sg > -.002, m, -1)
            R_ = np.concatenate([roots(V, BODY, own, int(12 * many), 0, rng), roots(V, BODY, np.where(own < .12, own, -1), int(8 * many), 0, rng)])
            L.append(grown(d, R_, H.toward(kn), lambda q: np.linalg.norm(q - kn) * .98, .0155 * big * k, .008 * k, lambda t: .005 + .006 * np.sin(t * 3), rng, colour=c * 1.12, jit=.03))
            v, f = blob(kn + [sg * .028, .022, -.012], .040 * k, rng, n=4, m=7, rough=.14)
            L.append(bound(d, v, f, shaded(c * 1.1, rng, len(f), .14), False))
            v, f = lock(np.array([kn + [sg * .002, .002, 0], kn + [sg * .010, .008, -.004]]), .019 * k, .019 * k, np.tile([0, 0, 1.], (2, 1)), sides=6, prof=lambda t: np.ones(2))
            L.append(bound(d, v, tris(f), p.get('tie', tie), False))
        out.append(join(L))
    if st == 'long':
        out.append(shell(d, F, m, .013 * k, c * .85, rng, ridge=.15))
        nk = d['J']['neck_01'][0]
        ax = np.abs(V[fr['wide'], 0]).max()
        cy = (front + back) / 2 + .015
        L = []
        for i, a in enumerate(np.linspace(-2.05, 2.05, int(17 * many) | 1)):
            r = np.array([np.sin(a), np.cos(a), 0])
            part = np.array([.010 * np.sign(a), cy + np.cos(a) * .045, 0])
            q0, n0 = d['skin'].ray((part[0], part[1], e[2] + .01), (0, 0, 1))
            P, N = [q0 + n0 * .010], [n0]
            for t in np.linspace(.22, 1, 5):
                zz = q0[2] + (nk[2] + .015 + .02 * rng.random() + .02 * (abs(a) > 1.5) - q0[2]) * t
                if zz > e[2] - .02:
                    q, nn = d['skin'].ray((r[0] * .3, cy + r[1] * .3, zz), (-r[0], -r[1], 0))
                    if q is None or abs(q[0]) > ax * 1.02:
                        q, nn = np.array([r[0] * ax, cy + r[1] * (back - cy), zz]), r
                    q = q + r * .017
                else:
                    q = np.array([r[0] * (ax + .012), cy + r[1] * (back - cy + .014), zz])
                    s, sn, _, _ = d['skin'].near(q)
                    if (q - s) @ sn < .018:
                        q = s + sn * .018
                    nn = r
                P.append(q)
                N.append(nn)
            v, f = lock(np.array(P), .0265 * big * k, .011 * k, np.array(N), sides=4, root=.7, tip=.35)
            f = tris(f)
            L.append(bound(d, v, f, np.repeat(shaded(c * 1.1, rng, 1, .2), len(f), 0), False))
        q = join(L)
        low = smooth(nk[2] - .02, e[2] - .05, q.V[:, 2])
        q.W = q.W * low[:, None]
        q.W[:, BI['neck_01']] += (1 - low) * .7
        q.W[:, BI['spine_03']] += (1 - low) * .3
        out.append(q)
    if st == 'fringe':
        band = np.minimum(m, (.42 - (V[:, 2] - e[2]) / hh) * 1.2)
        band = np.where(V[:, 1] > front + .055, band, -1)
        out.append(shell(d, F, band, .010 * k, c * .92, rng, ridge=.2))
        out.append(grown(d, roots(V, BODY, band, int(30 * many), 0, rng), lambda x, n, t: np.array([0, .45, -1.]), .055 * k, .0155 * big * k, .009 * k, lambda t: .006 + .010 * t, rng, colour=c, tip=.2))
    q = join(out)
    return q, after


def beard(p, d, F, strength='half'):
    kind = p.get('beard')
    if not kind:
        return None
    full(d)
    rng = np.random.default_rng(9)
    many = {'third': 1.5, 'half': 1., 'two': .72, 'far': .4}[strength]
    big = many ** -.5
    V, fr, e = d['V'], d['fr'], d['fr']['e']
    c = np.array(folk.HAIR[p['hair']]) * (1.08 if p['hair'] != 'white' else .97)
    k = (fr['top'] - e[2]) / .125
    ey = V[EAR][:, 1].mean()
    lp = np.where(LIPS > .3)[0]
    mz, my, mw = V[lp, 2].mean(), V[lp, 1].min(), np.abs(V[lp, 0]).max()
    chin = V[(FACE > .6) & (np.abs(V[:, 0]) < .02) & (V[:, 1] < my + .045)][:, 2].min()
    x, y, z = V.T
    u = np.clip((y - my) / (ey - my), 0, 1)
    line = mz - .010 + (e[2] - .008 - mz) * smooth(.35, 1., u)
    m = np.minimum(np.minimum((line - z) / .03, 1), np.minimum((ey - y) / .03, np.minimum((z - chin + .018) / .02, (FACE - .35) * 5)))
    if kind == 'chin':
        m = np.minimum(m, (mw * .85 - np.abs(x)) / .02)
    m = np.minimum(m, (.20 - LIPS) * 4)
    m[EAR] = -1
    m[hidden(d)] = -1
    out = []
    if kind != 'moustache':
        deep = dict(full=.017, chin=.014, long=.017)[kind] * k
        volume = lambda X, q: .003 + deep * smooth(0, .55, q) * (1 + .8 * smooth(mz, chin - .01, X[:, 2]) * (X[:, 1] < my + .06))
        out.append(shell(d, F, m, 0, c * .92, rng, follows=True, ridge=.12, count=int({'full': 230, 'chin': 60, 'long': 230}[kind] * (.3 if strength == 'far' else 1)), volume=volume))
        n = {'full': 20, 'chin': 7, 'long': 24}[kind]
        long = {'full': lambda q: .034 * k + .016 * k * (q[1] < my + .05), 'chin': .034 * k, 'long': lambda q: .045 * k + .060 * k * float(np.clip(1 - abs(q[0]) / .05, 0, 1))}[kind]
        fall = lambda q, nn, t: np.array([-q[0] * 3., -.30, -1])
        low = np.where(z < mz - (.020 if kind == 'full' else .006) + .5 * np.clip(y - my - .02, 0, .1), m, -1)
        R_ = roots(V, BODY, low, int(n * many), 0, rng)
        L = []
        for q in R_:
            l = (long(q) if callable(long) else long) * rng.uniform(.88, 1.12)
            s, nn, _, _ = d['skin'].near(q)
            a = s + nn * .010 * k
            dirn = nrm(np.array([-q[0] * 2.5, -.12 if q[1] < my + .04 else -.25, -1.]) + nn * .45)
            b = a + dirn * l * .5 + nn * .007
            t = b + nrm(np.array([-q[0] * 4., .10, -1.])) * l * .55
            v, f = chunk(np.array([a, b, t]), .0170 * big * k, .0100 * k, np.array([nn, nn, nn]), tip=.30, root=.8)
            L.append(bound(d, v, f, np.repeat(shaded(c, rng, 1, .18), len(f), 0)))
        out.append(join(L))
    if kind in ('full', 'long', 'moustache') and strength != 'far':
        stout = 1.35 if p['age'] > .7 else 1.
        for sg in (-1, 1):
            up = V[(LIPS > .5) & (np.abs(x) < .006)][:, 2].max() + .0045
            pts = [(sg * a, up + b) for a, b in ((.0015, .0015), (mw * .50, .0005), (mw * 1.0, -.0045), (mw * 1.34, -.0085))]
            u, at = np.linspace(0, 3, 7), np.arange(4)
            pts = [(np.interp(t, at, [q[0] for q in pts]), np.interp(t, at, [q[1] for q in pts])) for t in u]
            wide = np.interp(u, at, [.0054, .0068, .0052, .0014]) * k * stout
            high = np.interp(u, at, [.0095, .0110, .0085, .002]) * k * stout
            out.append(ribbon(d, pts, wide, high, np.repeat(shaded(c * 1.05, rng, 1, .1), 24, 0)))
    return join(out)
