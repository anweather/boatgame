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
    fair = float(smooth(.60, .80, s.mean()))
    C = mix(C, fair * flushed(d), s * [1.0, .66, .58])
    C = mix(C, np.clip(CHEEK * (.30 + .26 * fair) + NOSE * (.22 + .22 * fair), 0, 1), s * [1.10, .84, .78])
    if p.get('burnt'):
        C = mix(C, np.clip(CHEEK * .62 + NOSE * .55, 0, 1) * p['burnt'], s * [1.0, .62, .50])
    C = mix(C, smooth(.15, .5, LIPS) * (.62 - .3 * old), s * [.98, .62, .60])
    C = C * (1 - (.16 + .26 * old + .06 * min(p['weather'], 1)) * np.clip(hollows(V), 0, 1) * (FACE > .4))[:, None]
    light = float(np.clip((s.mean() - .16) / .66, 0, 1))
    C = weathered(p, d, C)
    f = C[F].mean(1)
    mid = V[F].mean(1)
    for c, r in fr['eyes']:
        e = mid - c
        k = np.linalg.norm(e, axis=1)
        lid = (k < r * 1.13) & (e[:, 2] > .12 * r)
        f[lid] = s * (.30 + .22 * light)
        low = (k < r * 1.10) & (e[:, 2] < -.12 * r)
        f[low] = s * .72
    f[hidden(d)[F].sum(1) >= 2] = (.20, .075, .07)
    palm = s + (np.array([.80, .60, .49]) - s) * (.58 - .43 * light)
    J = d['J']
    n = nrm(np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]]))
    from body import handframe
    for q in 'lr':
        m = mh.W0[:, [BI[b] for b in mh.BN if b.endswith('_' + q) and b.startswith(('hand', 'index', 'middle', 'ring', 'pinky', 'thumb'))]].sum(1)[F].mean(1) > .6
        f[m & (n @ handframe(J, q)[1] > .45)] = palm
    return f


def flushed(d):
    V, J, m = d['V'], d['J'], np.zeros(len(d['V']))
    k = np.linalg.norm(J['thigh_l'][0] - J['calf_l'][0]) / .42
    spots = [(J[f'{g}_0{i}_{q}'][0], .013, .55 if i == 1 else .4) for q in 'lr' for g in ('index', 'middle', 'ring', 'pinky') for i in (1, 2)]
    spots += [(J['calf_' + q][0] + [0, -.05 * k, 0], .055, .5) for q in 'lr'] + [(J['lowerarm_' + q][0] + [0, .04 * k, 0], .04, .4) for q in 'lr'] + [(V[EAR][V[EAR][:, 0] * w > 0].mean(0), .03, .5) for w in (1, -1)]
    for c, r, w in spots:
        m = np.maximum(m, w * np.exp(-((V - c) ** 2).sum(1) / (r * k) ** 2))
    return m


def scalp_of(p, d):
    line = LINE.copy()
    if p['sex'] == 'female' or p['age'] < 0:
        line[:4, 1] += .05
    line[:4, 1] += p.get('hairline', 0)
    return scalp(d['V'], d['fr'], line)


def weathered(p, d, C):
    V, fr, s = d['V'], d['fr'], np.array(p['skin'])
    e, hh = fr['e'], fr['top'] - fr['e'][2]
    if p.get('tan'):
        J = d['J']
        sun = np.zeros(len(V))
        for q in 'lr':
            A, B_ = J['upperarm_' + q][0], J['lowerarm_' + q][0]
            t = (V - A) @ (B_ - A) / ((B_ - A) @ (B_ - A))
            arm = mh.W0[:, [BI[b] for b in mh.BN if b.endswith('_' + q) and b.startswith(('upperarm', 'lowerarm', 'hand', 'index', 'middle', 'ring', 'pinky', 'thumb'))]].sum(1)
            sun = np.maximum(sun, arm * smooth(.72, .80, t))
        face = FACE * (1 - smooth(.44, .52, (V[:, 2] - e[2]) / hh))
        sun = np.maximum(sun, face)[:, None] * p['tan']
        C = C * (1 - sun) + C * [.93, .80, .72] * sun
    c = np.array(folk.HAIR[p['hair']])
    if p['style'] in ('shaved', 'rows'):
        m = smooth(-.01, .03, scalp_of(p, d))[:, None] * (.62 if p['style'] == 'shaved' else .5)
        C = C * (1 - m) + c * m
    if p.get('beard') == 'stubble':
        x, y, z = V.T
        lp = LIPS > .3
        mz, my = V[lp, 2].mean(), V[lp, 1].min()
        ey = V[EAR][:, 1].mean()
        low = smooth(0, .02, mz + .014 + .035 * np.clip((y - my) / (ey - my), 0, 1) - z) * smooth(0, .02, ey - y) * smooth(.4, .6, FACE)
        m = (low * (1 - np.clip(LIPS * 3, 0, 1)) * .34)[:, None]
        C = C * (1 - m) + c * m
    return C


def marks(p, d):
    out, s = [], np.array(p['skin'])
    fr, V = d['fr'], d['V']
    e, r = fr['e'], fr['eyes'][0][1]
    ax = abs(fr['eyes'][0][0][0])
    rng = np.random.default_rng(int(p.get('seed', 4)))
    for _ in range(int(p.get('freckles', 0))):
        x, z = rng.normal(0, ax * .85), -r * rng.uniform(1.25, 3.1)
        if abs(x) > ax * 1.75:
            continue
        q, n = surface(d, x, e[2] + z)
        if q is None or NOSE[np.argmin(((V[:13380] - q) ** 2).sum(1))] > .9:
            continue
        a, b = nrm(np.cross(n, [0, 0, 1.])), None
        b = np.cross(n, a)
        k = rng.uniform(.0011, .0019)
        X = q + n * .0006 + np.array([a, b * .9 - a * .6, -b * .9 - a * .6]) * k * 1.3
        f = np.array([(0, 1, 2)])
        if np.cross(X[1] - X[0], X[2] - X[0]) @ n < 0:
            f = f[:, ::-1]
        out.append(bound(d, X, f, s * [.80, .66, .56]))
    scar = p.get('scar')
    if scar:
        sg = scar[1]
        paths = {'cheek': [(sg * ax * 1.35, e[2] - r * 1.9), (sg * ax * 1.12, e[2] - r * 2.6), (sg * ax * 1.02, e[2] - r * 3.4)],
                 'brow': [(sg * ax * 1.12, e[2] + r * 2.5), (sg * ax * 1.02, e[2] + r * 1.7), (sg * ax * .98, e[2] + r * 1.25)],
                 'chin': [(sg * .006, e[2] - r * 6.4), (sg * .010, e[2] - r * 6.9), (sg * .015, e[2] - r * 7.3)]}[scar[0]]
        light = s.mean() > .5
        out.append(ribbon(d, paths, np.array([.0008, .0018, .0008]), .0022, s * [1., .84, .80] if light else np.clip(s * 1.22 + .03, 0, 1)))
    return join(out) if out else None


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


def eyes(d, iris=folk.IRIS['brown']):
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
    hits = [surface(d, *p) for p in pts]
    hits = [h if h[0] is not None else d['skin'].near((x, d['fr']['e'][1] + .02, z))[:2] for h, (x, z) in zip(hits, pts)]
    P, N = zip(*hits)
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
        pts = [(c[0] + sg * r * x, c[2] + r * y) for x, y in ((-1.12, 1.36 + .22 * p.get('gentle', 0)), (-.35, 1.60 + .07 * p.get('gentle', 0)), (.65, 1.76 - .12 * old), (1.48, 1.44 - .30 * old))]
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


def hair(p, d, F, strength='half', less=1.):
    full(d)
    rng = np.random.default_rng(5)
    V, fr = d['V'], d['fr']
    e, top, back, front = fr['e'], fr['top'], fr['back'], fr['front']
    hh = top - e[2]
    k = hh / .125
    c = np.array(folk.HAIR[p['hair']])
    many = less * {'third': 1.5, 'half': 1., 'two': .72, 'far': .4}[strength]
    big = many ** -.5
    st = p['style']
    if st == 'shaved':
        return None, []
    m = scalp_of(p, d)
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
        out.append(grown(d, np.concatenate([pick(29), edge(11)]), flow, .088 * k, .0175 * big * k, .0105 * k, lambda t: .006 + .012 * np.sin(min(t * 2.6, 3)), rng, colour=c * 1.1))
        v, f = blob(np.array([0, back + .016, e[2] - .012]), .030 * k, rng, (1, .85, 1.1))
        out.append(bound(d, v, f, shaded(c, rng, len(f), .12), False))
        v, f = lock(np.array([[0, back + .024, e[2] - .03], [0, back + .035, e[2] - .065], [.004, back + .028, e[2] - .105]]), .018 * k, .013 * k, np.tile([0, 1., .2], (3, 1)), sides=5)
        out.append(bound(d, v, tris(f), c * 1.1, False))
    if st in ('braid', 'bun', 'topknot', 'tail', 'plaits'):
        kn = {'braid': np.array([0, back + .006, e[2] - .012]), 'bun': np.array([0, back + .012, e[2] + hh * .30]), 'topknot': np.array([0, back - .035, top + .010]), 'tail': np.array([0, back + .008, e[2] + hh * .22]), 'plaits': np.array([0, back + .004, e[2] - .03])}[st]
        out.append(shell(d, F, m, .011 * k, c * .85, rng, ridge=.2))
        n_ = 24 if st != 'topknot' else 20
        if st in ('plaits', 'braid'):
            kn = np.array([0, back + .004, e[2] + hh * .25])
        out.append(grown(d, np.concatenate([edge(22), pick(n_ - 8)]), H.toward(kn), lambda q: np.linalg.norm(q - kn) * 1.0, .0165 * big * k, .0095 * k, lambda t: .006 + .007 * np.sin(t * 3), rng, n=5, colour=c * 1.12, jit=.03))
        if st == 'bun':
            v, f = blob(kn + [0, .022, 0], .037 * k, rng, (1.05, .85, 1), n=4, m=8, rough=.10)
            out.append(bound(d, v, f, shaded(c, rng, len(f), .10), False))
        if st == 'topknot':
            v, f = blob(kn + [0, .010, .018], .031 * k, rng, (1, 1, .95), n=4, m=7, rough=.10)
            out.append(bound(d, v, f, shaded(c, rng, len(f), .10), False))
            v, f = lock(np.array([kn + [0, .004, -.010], kn + [0, .008, .004]]), .023 * k, .023 * k, np.tile([0, 1., 0], (2, 1)), sides=7, prof=lambda t: np.ones(2))
            out.append(bound(d, v, tris(f), tie, False))
        if st == 'tail':
            nk = d['J']['neck_01'][0]
            v, f = lock(np.array([kn + [0, -.004, .004], kn + [0, .016, -.002]]), .022 * k, .022 * k, np.tile([1., 0, 0], (2, 1)), sides=6, prof=lambda t: np.ones(2))
            out.append(bound(d, v, tris(f), tie, False))
            for x_, w in ((-.018, .85), (.018, .85), (0, 1.)):
                pts = np.array([kn + [0, .012, 0], kn + [x_ * .6, .046, -.030 * k], kn + [x_, .052, -.085 * k], [x_ * 1.4, back + .040, nk[2] + .02 + .02 * w]])
                v, f = lock(pts, .023 * k * w, .017 * k, np.tile([0, 1., .1], (4, 1)), sides=5, root=.7, tip=.30)
                f = tris(f)
                out.append(bound(d, v, f, np.repeat(shaded(c * 1.1, rng, 1), len(f), 0), False))
        for sg in {'braid': (1,), 'plaits': (-1, 1)}.get(st, ()):
            sh = d['J']['upperarm_l'][0] * [sg, 1, 1]
            nk = d['J']['neck_01'][0]
            pts = [kn + [0, .012, 0], kn + [.022 * sg, .020, -.05 * k], [sh[0] * .42, nk[1] + .030, nk[2] + .035], [sh[0] * .56, nk[1] - .035, nk[2] + .018], [sh[0] * .60, nk[1] - .12, nk[2] - .05], [sh[0] * .58, nk[1] - .17, nk[2] - .14], [sh[0] * .55, nk[1] - .185, nk[2] - .25]]
            if st == 'plaits':
                ax = np.abs(V[fr['wide'], 0]).max()
                pts[0], pts[1] = np.array([sg * ax * .80, back - .045, e[2] - .030]), np.array([sg * ax * .98, back - .055, e[2] - .080 * k])
                pts = pts[:6]
            pts = np.array(pts, float)
            uu = np.linspace(0, len(pts) - 1, 40)
            path = np.c_[[np.interp(uu, np.arange(len(pts)), pts[:, q]) for q in range(3)]].T
            thick = .0235 if st == 'braid' else .0175
            for i in range(4, 40):
                q, nn, _, _ = d['skin'].near(path[i])
                if (path[i] - q) @ nn < thick * 2.13:
                    path[i] = q + nn * thick * 2.13
            path = np.c_[[np.convolve(np.r_[[path[0, q]] * 3, path[:, q], [path[-1, q]] * 3], np.ones(7) / 7, 'valid') for q in range(3)]].T
            t = tail(path, thick * k, c, rng, tie, d, 9 if st == 'braid' else 5)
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
    if st == 'short':
        out.append(shell(d, F, m, .012 * k, c * .88, rng, ridge=.15, count=220))
        side = p.get('part', 1)
        flow = lambda x, n, t: np.array([-side * (.9 if x[1] < back - .06 else .3), -.30 if x[1] < front + .05 else .5, -.15 if x[2] > e[2] + .5 * hh else -1.1])
        out.append(grown(d, np.concatenate([pick(24), edge(12)]), flow, .058 * k, .0180 * big * k, .0085 * k, lambda t: .007 + .009 * np.sin(min(t * 2.8, 3)), rng, colour=c * 1.1, tip=.25))
    if st == 'tight':
        out.append(shell(d, F, m, .010 * k, c * .9, rng, ridge=.2, count=170))
        L = []
        for q in np.concatenate([pick(56), edge(26)]):
            s, nn, _, _ = d['skin'].near(q)
            v, f = blob(s + nn * .009 * k, .0115 * big * k * rng.uniform(.85, 1.15), rng, n=1, m=5, rough=.12)
            L.append(bound(d, v, f, np.repeat(shaded(c * 1.12, rng, 1), len(f), 0), False))
        out.append(join(L))
    if st == 'rows':
        L = []
        mid = np.array([0, (front + back) / 2 + .01, e[2] + .012])
        for phi in np.linspace(-1.38, 1.38, 10):
            path = []
            for th in np.linspace(.5, 2.72, 34):
                dv = np.array([np.sin(phi) * np.sin(th), -np.cos(th), np.cos(phi) * np.sin(th)])
                q, nn = d['skin'].ray(mid + dv * .3, -dv)
                if q is not None and m[np.argmin(((V[:13380] - q) ** 2).sum(1))] > -.01:
                    path.append((q, nn))
            if len(path) < 8:
                continue
            at = np.linspace(0, len(path) - 1, 11).round().astype(int)
            P = np.array([path[i][0] + path[i][1] * .0015 for i in at])
            N = np.array([path[i][1] for i in at])
            P = np.r_[P, [P[-1] + [0, .008, -.022 * k], P[-1] + [0, .010, -.050 * k]]]
            N = np.r_[N, [N[-1], N[-1]]]
            v, f = lock(P, .0098 * k, .0080 * k, N, sides=4, prof=lambda t: np.where(np.arange(13) % 2, 1.15, .80) * np.where(np.arange(13) == 12, .5, 1))
            f = tris(f)
            L.append(bound(d, v, f, np.repeat(shaded(c * 1.1, rng, 1), len(f), 0), False))
        out.append(join(L))
    if st in ('long', 'waves', 'bob', 'locs'):
        out.append(shell(d, F, m, .013 * k, c * .85, rng, ridge=.15))
        nk = d['J']['neck_01'][0]
        ax = np.abs(V[fr['wide'], 0]).max()
        cy = (front + back) / 2 + .015
        L = []
        strands, wide, thick, prof = {'long': (17, .0265, .011, None), 'waves': (19, .0225, .0125, lambda t: np.array([.7, 1, .9, 1, .85, .35])), 'bob': (17, .0275, .013, lambda t: np.array([.7, 1, 1, 1, 1, .8])), 'locs': (21, .0074, .0086, lambda t: np.array([.9, 1.1, .92, 1.12, .95, .8]))}[st]
        ends = {'long': nk[2] + .015, 'waves': nk[2] - .012, 'bob': nk[2] + .058 * k, 'locs': nk[2] + .005}[st] + p.get('longer', 0)
        if st in ('bob', 'locs') and p.get('bangs', st == 'bob'):
            fore = roots(V, BODY, np.where((V[:, 1] < front + .055) & (m < .14), m, -1), 9, 0, rng)
            out.append(grown(d, fore, lambda x, n, t: np.array([x[0] * 2, -.2, -1.]), .046 * k, .0170 * k, .008 * k, lambda t: .010 + .004 * t, rng, n=3, colour=c * 1.08, jit=.06, tip=.7))
        for i, a in enumerate(np.linspace(-2.05, 2.05, int(strands * many) | 1)):
            r = np.array([np.sin(a), np.cos(a), 0])
            part = np.array([.010 * np.sign(a), cy + np.cos(a) * .045, 0])
            q0, n0 = d['skin'].ray((part[0], part[1], e[2] + .01), (0, 0, 1))
            P, N = [q0 + n0 * (.007 * k if st == 'locs' else .010)], [n0]
            for t in np.linspace(.22, 1, 5):
                zz = q0[2] + (ends - (.035 * (i % 2) if st == 'locs' else 0) + (.02 * rng.random() + .02 * (abs(a) > 1.5)) * (st != 'bob') - q0[2]) * t
                if zz > e[2] - .02:
                    q, nn = d['skin'].ray((r[0] * .3, cy + r[1] * .3, zz), (-r[0], -r[1], 0))
                    if q is None or abs(q[0]) > ax * 1.02:
                        q, nn = np.array([r[0] * ax, cy + r[1] * (back - cy), zz]), r
                    q = q + r * (.011 if st == 'waves' else .017)
                else:
                    q = np.array([r[0] * (ax + (.004 if st == 'waves' else .012)), cy + r[1] * (back - cy + .014), zz])
                    s, sn, _, _ = d['skin'].near(q)
                    if (q - s) @ sn < .018:
                        q = s + sn * .018
                    nn = r
                if st == 'waves':
                    q = q + np.array([r[1], -r[0], 0]) * .012 * k * np.sin(t * 11 + i * 1.9) + r * .006 * k * (1 + np.cos(t * 11 + i * 1.9))
                P.append(q)
                N.append(nn)
            v, f = lock(np.array(P), wide * big * k, thick * k, np.array(N), sides=4, root=.7, tip=.35, prof=prof)
            f = tris(f)
            L.append(bound(d, v, f, np.repeat(shaded(c * 1.1, rng, 1, .45 if st == 'locs' else .2), len(f), 0), False))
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
    if not kind or kind == 'stubble':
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
        deep = dict(full=.017, chin=.014, long=.017, short=.010)[kind] * k
        volume = lambda X, q: .003 + deep * smooth(0, .55, q) * (1 + .8 * smooth(mz, chin - .01, X[:, 2]) * (X[:, 1] < my + .06))
        out.append(shell(d, F, m, 0, c * .92, rng, follows=True, ridge=.12, count=int({'full': 230, 'chin': 60, 'long': 230, 'short': 190}[kind] * (.3 if strength == 'far' else 1)), volume=volume))
        n = {'full': 20, 'chin': 7, 'long': 24, 'short': 0}[kind]
        long = {'short': .02, 'full': lambda q: .034 * k + .016 * k * (q[1] < my + .05), 'chin': .034 * k, 'long': lambda q: .045 * k + .060 * k * float(np.clip(1 - abs(q[0]) / .05, 0, 1))}[kind]
        fall = lambda q, nn, t: np.array([-q[0] * 3., -.30, -1])
        low = np.where(z < mz - (.020 if kind == 'full' else .006) + .5 * np.clip(y - my - .02, 0, .1), m, -1)
        R_ = roots(V, BODY, low, int(n * many), 0, rng) if n else []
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
        if L:
            out.append(join(L))
    if kind in ('full', 'long', 'moustache', 'short') and strength != 'far':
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
