import os
from head import *
from body import clip, wsum, ARM, bound as rim, ring, hat as old_hat
from carve import mirror_of

CREAM = np.array([.84, .77, .62])
CREW = {'red': np.array([.60, .235, .165]), 'blue': np.array([.20, .315, .45])}
OTHER = {'ochre': np.array([.70, .50, .22]), 'green': np.array([.40, .45, .34]), 'cream': CREAM, 'brown': np.array([.45, .33, .24])}
REF = 'man'


def along(J, a, b, V):
    A, B = J[a][0], J[b][0]
    u = nrm(B - A)
    t = (V - A) @ u
    return t / np.linalg.norm(B - A), (V - A) - t[:, None] * u, u


def shirt_field(d):
    V, W, J = d['V'], mh.W0, d['J']
    nk = J['neck_01'][0]
    hem = J['thigh_l'][0][2] - .075
    f = np.minimum(V[:, 2] - hem, (nk[2] - .004 + .55 * np.clip(V[:, 1] - nk[1], -.10, .05)) - V[:, 2] + 1.25 * np.maximum(0, np.abs(V[:, 0]) - .050))
    for s in 'lr':
        t, _, _ = along(J, 'upperarm_' + s, 'lowerarm_' + s, V)
        aw = wsum(W, ARM(s))
        f = np.where(aw > .35, np.minimum(f, (.68 - t) * np.linalg.norm(J['lowerarm_' + s][0] - J['upperarm_' + s][0])), f)
    legs = wsum(W, ['calf_l', 'calf_r', 'foot_l', 'foot_r', 'ball_l', 'ball_r'])
    return np.where((legs > .2) | (W[:, BI['head']] > .5) | (sum(wsum(W, [f'{q}_{s}']) for s in 'lr' for q in ('hand', 'lowerarm')) > .75), -1, f)


def shorts_field(d):
    V, W, J = d['V'], mh.W0, d['J']
    f = J['pelvis'][0][2] + .05 - V[:, 2]
    for s in 'lr':
        t, _, _ = along(J, 'thigh_' + s, 'calf_' + s, V)
        own = (V[:, 0] > 0) == (s == 'l')
        f = np.where(own, np.minimum(f, (.80 - t) * .42), f)
    return np.where(sum(wsum(W, ARM(s)) for s in 'lr') > .2, -1, f)


def lerps(field):
    d = folk.shaped(folk.P[REF])
    f = field(d).copy()
    f[13380:] = -1
    F, cuts, faces = BODY, {}, []
    rows = []
    index = {}

    def at(a, b, t):
        key = (min(a, b), max(a, b))
        if key not in index:
            index[key] = len(rows)
            rows.append((a, b, t))
        return index[key]
    for q in F:
        s = f[list(q)] > 0
        if not s.any():
            continue
        g = []
        for i, a in enumerate(q):
            b = q[(i + 1) % len(q)]
            if f[a] > 0:
                g.append(at(a, a, 0.))
            if (f[a] > 0) != (f[b] > 0):
                g.append(at(a, b, f[a] / (f[a] - f[b])))
        if len(g) >= 3:
            faces.append(tuple(g))
    A = np.array([r[0] for r in rows])
    B = np.array([r[1] for r in rows])
    t = np.array([r[2] for r in rows])[:, None]
    return A, B, t, faces


def radius_grid(P, zs, n=36, wide=.020, centre=None):
    th = np.linspace(-np.pi, np.pi, n, endpoint=False)
    R, C = [], []
    for z in zs:
        s = P[np.abs(P[:, 2] - z) < wide][:, :2]
        c, r = ring(s, th, 0)
        C.append(c)
        R.append(r)
    C = np.array(C)
    return th, np.array(R), C


def hang(d, X, W, arm):
    V, J = d['V'][:13380], d['J']
    free = sum(wsum(mh.W0[:13380], ARM(s)) for s in 'lr') < .12
    P = V[free]
    hem = J['thigh_l'][0][2] - .075 * d['k']
    pit = J['upperarm_l'][0][2] - .085 * d['k']
    zs = np.linspace(pit, hem - .01, 14)
    th, Rg, C = radius_grid(P, zs)
    cy = C[:, 1].mean()
    out = [Rg[0]]
    for i in range(1, len(zs)):
        out.append(np.maximum(Rg[i], out[-1] - .0045 * d['k']))
    H_ = np.array(out)
    wz = d['wz']
    u = (pit - zs) / (pit - hem)
    ease = .014 + .020 * smooth(0, .5, u) + .010 * u
    cinch = np.exp(-((zs - wz) / .05) ** 2) * d['cinch']
    front = th + np.pi / 2
    folds = np.cos(front * 8) * .0085 + np.cos(front * 5) * .005
    H_ = H_ + ease[:, None] * d['k'] + folds[None] * (smooth(.15, 1, u) * d['k'])[:, None]
    H_ = H_ * (1 - cinch[:, None]) + (Rg + .016) * cinch[:, None]
    ang = np.arctan2(X[:, 1] - C[:, 1].mean(), X[:, 0])
    fi = (ang + np.pi) / (2 * np.pi) * len(th)
    zi = np.clip(np.interp(-X[:, 2], -zs, np.arange(len(zs))), 0, len(zs) - 1.001)
    a, b = np.floor(fi).astype(int) % len(th), np.floor(zi).astype(int)
    fu, zu = fi - np.floor(fi), zi - b
    g = lambda M: (M[b, a] * (1 - fu) + M[b, (a + 1) % len(th)] * fu) * (1 - zu) + (M[b + 1, a] * (1 - fu) + M[b + 1, (a + 1) % len(th)] * fu) * zu
    r = g(H_)
    cc = np.c_[np.interp(-X[:, 2], -zs, C[:, 0]), np.interp(-X[:, 2], -zs, C[:, 1])]
    Y = np.c_[cc[:, 0] + np.cos(ang) * r, cc[:, 1] + np.sin(ang) * r, X[:, 2]]
    k = 1 - smooth(pit - .05 * d['k'], pit + .035 * d['k'], X[:, 2])
    k = k * (1 - np.clip(arm * 1.6, 0, 1))
    return X * (1 - k[:, None]) + Y * k[:, None]


def shirt_on(p, d, L):
    A, B, t, G = L
    V, J = d['V'], d['J']
    d['k'] = p['height'] / 1.76
    d['wz'] = (J['spine_01'][0][2] + J['thigh_l'][0][2]) / 2 + .030 * d['k']
    d['cinch'] = p.get('cinch', .45)
    X = V[A] * (1 - t) + V[B] * t
    W = mh.W0[A] * (1 - t) + mh.W0[B] * t
    k = d['k']
    N = nrm(lap(vnormals(X, G), edges_of(G), np.ones(len(X)), 14))
    arm = sum(wsum(W, ARM(s)) for s in 'lr')
    neck = np.clip((X[:, 2] - J['upperarm_l'][0][2]) / (.06 * k), 0, 1)
    Y = X + N * (.013 * k)
    for s in 'lr':
        aw = wsum(W, ARM(s))
        a, rad, u = along(J, 'upperarm_' + s, 'lowerarm_' + s, X)
        r = np.linalg.norm(rad, axis=1)
        full_ = r[(aw > .9) & (a > .15) & (a < .45)]
        want = np.maximum(r + .014 * k, (full_.max() + .010 * k) * (1 + .30 * np.clip(a, 0, .7)))
        c = nrm(rad)
        side = np.arctan2(c @ nrm(np.cross(u, [0, 1, 0])), c @ np.array([0, 1., 0]))
        want = want + np.cos(side * 5) * .005 * k * np.clip(a / .6, 0, 1)
        z = X + c * (want - r)[:, None]
        m = (smooth(.55, .98, aw) * smooth(.02, .30, a))[:, None]
        Y = Y * (1 - m) + z * m
    Y = hang(d, Y, W, arm)
    E = edges_of(G)
    bd = rim(G, len(X))
    Y = lap(Y, E, np.where(bd, 0, .8), 6, .5)
    sk = d['skin'] if 'skin' in d else full(d) and d['skin']
    for i, q in enumerate(Y):
        c, n, _, _ = sk.near(q)
        g = (q - c) @ n
        if g < .009 * k:
            Y[i] = c + n * .009 * k
    low = bd & (arm < .3) & (X[:, 2] < J['spine_01'][0][2])
    Y[low, 2] = J['thigh_l'][0][2] - .078 * k
    return Y, smoothed(W, E)


def smoothed(W, E):
    d = np.zeros(len(W))
    np.add.at(d, E[:, 0], 1)
    np.add.at(d, E[:, 1], 1)
    for _ in range(5):
        s = np.zeros_like(W)
        np.add.at(s, E[:, 0], W[E[:, 1]])
        np.add.at(s, E[:, 1], W[E[:, 0]])
        W = W * .5 + .5 * s / d[:, None]
    return W


_edges = {}


def edges_of(G):
    from geo import edges
    return _edges.setdefault(id(G), edges(G))


def shorts_on(p, d, L):
    A, B, t, G = L
    V, J = d['V'], d['J']
    k = p['height'] / 1.76
    X = V[A] * (1 - t) + V[B] * t
    W = mh.W0[A] * (1 - t) + mh.W0[B] * t
    N = nrm(lap(vnormals(X, G), edges_of(G), np.ones(len(X)), 14))
    Y = X + N * .012 * k
    for s in 'lr':
        own = (X[:, 0] > 0) == (s == 'l')
        a, rad, u = along(J, 'thigh_' + s, 'calf_' + s, X)
        r = np.linalg.norm(rad, axis=1)
        top = r[own & (a > .22) & (a < .34)].mean()
        c = nrm(rad)
        side = np.arctan2(c[:, 0], -c[:, 1])
        want = np.maximum(r + .014 * k, top * 1.02 + .018 * k * np.clip(a / .8, 0, 1) + .006 * k * np.cos(side * 6) * np.clip(a / .8, 0, 1))
        z = X + c * (want - r)[:, None]
        m = (own * smooth(.16, .42, a))[:, None]
        Y = Y * (1 - m) + z * m
        inner = own & (a > .05)
        sg = 1 if s == 'l' else -1
        Y[inner, 0] = sg * np.maximum(sg * Y[inner, 0], .006 * k)
    E = edges_of(G)
    bd = rim(G, len(X))
    Y = lap(Y, E, np.where(bd, 0, .7), 5, .5)
    return Y, smoothed(W, E)


GARMENT = {'shirt': (shirt_field, shirt_on, dict(third=900, half=400, two=240, far=190)), 'shorts': (shorts_field, shorts_on, dict(third=360, half=170, two=110, far=90))}
_cloth = {}


def garment_points(kind):
    if kind in _cloth:
        return _cloth[kind]
    field, on, sizes = GARMENT[kind]
    L = lerps(field)
    path = os.path.join(folk.OUT, f'points_{kind}.npz')
    if os.path.exists(path):
        z = np.load(path)
        _cloth[kind] = (L, dict(z))
        return _cloth[kind]
    who = ['man', 'woman', 'cook', 'old woman', 'boy']
    shapes, first = [], None
    for w in who:
        p = folk.P[w]
        d = folk.shaped(p)
        full(d)
        shapes.append(on(p, d, L)[0] * 1.76 / p['height'])
    d = folk.shaped(folk.P[REF])
    A, B, t, G = L
    flat = mh.conv(mh.V0)
    m = mirror_of(flat[A] * (1 - t) + flat[B] * t, 6e-4)
    cuts = dict(zip(sizes, carve(shapes, tris(G), np.ones(len(A)), sizes.values(), m, border=6.)))
    np.savez(path, **cuts)
    _cloth[kind] = (L, cuts)
    return _cloth[kind]


def worn(kind, p, d, colour, rng, cut='half'):
    full(d)
    L, cuts = garment_points(kind)
    Y, W = GARMENT[kind][1](p, d, L)
    T = cuts[cut]
    u = np.unique(T)
    m = -np.ones(len(Y), int)
    m[u] = np.arange(len(u))
    q = Piece(Y[u], m[T], shaded(colour, rng, len(T), .025), W[u], mat='cloth')
    q.dense = Y
    return q


def wrap(p, d, over, colour, rng, far=False, long=.62):
    V, J = d['V'][:13380], d['J']
    k = p['height'] / 1.76
    n, rows = (10, 3) if far else (22, 6)
    keep = sum(wsum(mh.W0[:13380], ARM(s)) for s in 'lr') < .1
    P = V[keep]
    top = d['wz'] + .02 * k
    knee, foot = J['calf_l'][0][2], J['foot_l'][0][2]
    hem = knee + (foot - knee) * (long - .5)
    zs = np.linspace(top, hem, rows)
    span = 2 * np.pi * (1.0 if far else 1.13)
    th = np.linspace(0, span, n, endpoint=not far) - np.pi / 2 + .5
    prev, C0, R_ = None, None, []
    for i, z in enumerate(np.linspace(top, hem, 24)):
        c, r = ring(P[np.abs(P[:, 2] - z) < .022][:, :2], th, (.009 + .019 * smooth(.25, 1, i / 23)) * k)
        if prev is not None:
            r = np.maximum(r, prev * (.992 if z > J['thigh_l'][0][2] - .12 * k else 1.001))
            c = c * .25 + C0 * .75
        prev, C0 = r, c
        R_.append((z, c, r))
    ring_ = []
    for j, z in enumerate(zs):
        zz, c, r = min(R_, key=lambda a: abs(a[0] - z))
        t = j / (rows - 1)
        fold = t * k * (.012 * np.where(np.arange(n) % 2, 1, -1) if not far else 0)
        lay = .010 * k * smooth(.15, .5, t) * smooth(2 * np.pi * .97, 2 * np.pi, th + np.pi / 2 - .5)
        rr = r + fold + lay
        drop = .030 * k * t * smooth(5.4, span, th + np.pi / 2 - .5) * (not far)
        ring_.append(np.c_[c[0] + np.cos(th) * rr, c[1] + np.sin(th) * rr, np.full(n, z) - drop])
    X = np.concatenate(ring_)
    F = []
    for i in range(rows - 1):
        for j in range(n if far else n - 1):
            a, b = i * n + j, i * n + (j + 1) % n
            F += [(a, a + n, b + n), (a, b + n, b)] if (i + j) % 2 else [(a, a + n, b), (b, a + n, b + n)]
    F = np.array(F)[:, ::-1]
    if ((np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]]))[:, :2] * X[F].mean(1)[:, :2]).sum() < 0:
        F = F[:, ::-1]
    W = np.zeros((len(X), len(mh.BN)))
    hip = J['thigh_l'][0][2]
    left = smooth(-.09 * k, .09 * k, X[:, 0])
    leg = 1 - smooth(hip - .12 * k, hip + .05 * k, X[:, 2])
    calf = 1 - smooth(knee - .05 * k, knee + .06 * k, X[:, 2])
    W[:, BI['pelvis']] = 1 - leg
    for s, side in (('l', left), ('r', 1 - left)):
        W[:, BI['thigh_' + s]] = leg * side * (1 - calf)
        W[:, BI['calf_' + s]] = leg * side * calf
    return Piece(X, F, shaded(colour, rng, len(F), .03), W, mat='cloth')


def sash(p, d, over, colour, rng, far=False):
    J, k, z = d['J'], p['height'] / 1.76, d['wz']
    P = np.concatenate([o.dense for o in over])
    n = 10 if far else 18
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) - np.pi / 2
    near = lambda q: P[(np.abs(P[:, 2] - q) < .045 * k) & (np.abs(P[:, 0]) < .26 * k)][:, :2]
    c, r = ring(near(z), th, .007 * k)
    rows = [(.036, .002), (.012, .013), (-.014, .012), (-.036, .002)] if not far else [(.036, .020), (-.036, .020)]
    X = np.concatenate([np.c_[c[0] + np.cos(th) * (r + o * k), c[1] + np.sin(th) * (r + o * k), z + h * k + .007 * k * np.sin(th * 2 + 1)] for h, o in rows])
    F = []
    for i in range(len(rows) - 1):
        for j in range(n):
            a, b = i * n + j, i * n + (j + 1) % n
            F += [(a, a + n, b + n), (a, b + n, b)]
    F = np.array(F)
    if ((np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]]))[:, :2] * (X[F].mean(1)[:, :2] - c)).sum() < 0:
        F = F[:, ::-1]
    W = np.zeros((len(X), len(mh.BN)))
    W[:, BI['pelvis']] = .6
    W[:, BI['spine_01']] = .4
    out = [Piece(X, F, shaded(colour, rng, len(F), .04), W, mat='cloth')]
    if far:
        return out[0]
    a = -np.pi / 2 + .55
    c1, r1 = ring(near(z), np.array([a]), .018 * k)
    dv, sv = np.array([np.cos(a), np.sin(a), 0]), np.array([-np.sin(a), np.cos(a), 0])
    kn = np.array([c1[0], c1[1], z]) + dv * r1[0]
    v, f = blob(np.zeros(3), 1, rng, n=3, m=6, rough=.08)
    v = v[:, :1] * .027 * k * sv + v[:, 1:2] * .016 * k * dv + v[:, 2:] * .025 * k * np.array([0, 0, 1])
    out.append(Piece(v + kn, f, colour * 1.05, np.tile(W[0], (len(v), 1)), mat='cloth'))
    for wide, long, o in ((.024, .20, -.014), (.021, .145, .018)):
        Q, WW = [], []
        for t in np.linspace(0, 1, 4):
            zz = z - (.01 + long * t) * k
            s = near(zz)
            r2 = max(ring(s, np.array([a]), .016 * k)[1][0] if len(s) > 5 else r1[0], r1[0] - .006)
            q = np.array([c1[0], c1[1], zz]) + dv * r2 + sv * (o + o * 1.3 * t) * k
            w = wide * k * (.55 + .45 * t)
            Q += [q - sv * w, q + dv * .008 * k, q + sv * w]
            e = np.zeros(len(mh.BN))
            e[BI['pelvis']], e[BI['thigh_l']], e[BI['spine_01']] = .6 - .1 * t, .5 * t, .4 * (1 - t)
            WW += [e / e.sum()] * 3
        Q = np.array(Q)
        f = []
        for i in range(3):
            for j in range(2):
                b = i * 3 + j
                f += [(b, b + 3, b + 4), (b, b + 4, b + 1)]
        f = np.array(f)
        if (np.cross(Q[f[:, 1]] - Q[f[:, 0]], Q[f[:, 2]] - Q[f[:, 0]]) @ dv).sum() < 0:
            f = f[:, ::-1]
        out.append(Piece(Q, f, shaded(colour, rng, len(f), .04), np.array(WW), mat='cloth'))
    return join(out)


STRAW = np.array([.84, .69, .39])


def hat(p, d, band, rng, far=False):
    fr, V = d['fr'], d['V']
    e, top = fr['e'], fr['top']
    k = (top - e[2]) / .125
    zb = e[2] + .52 * (top - e[2])
    wide = V[fr['wide']]
    n = 8 if far else 14
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + np.pi / n
    c, r = ring(wide[np.abs(wide[:, 2] - zb) < .022][:, :2], th, .016 * k)
    r0 = r.mean()
    high = top + .036 * k - zb
    brim = .115 * k
    if far:
        prof = [(1, -.018, brim), (1, .004, 0), (1, .046 * k, 0), (.92, high * .85, 0), (.45, high, 0)]
        kind = [0, 3, 0, 2]
    else:
        prof = [(1, -.022, brim), (1, -.004, brim * .5), (1, .004, .002), (1.0, .046 * k, .001), (.95, high * .76, 0), (.78, high * .95, 0), (.30, high * 1.02, 0)]
        kind = [0, 1, 3, 2, 1, 0]
    X, F, C = [], [], []
    for a, h, o in prof:
        wave = .010 * k * np.sin(th * 2 + .6) * (o / brim)
        X.append(np.c_[c[0] + np.cos(th) * (r * a + o), c[1] + np.sin(th) * (r * a + o), zb + h + wave])
    for i in range(len(prof) - 1):
        for j in range(n):
            a, b = i * n + j, i * n + (j + 1) % n
            F += [(a, b, b + n), (a, b + n, a + n)]
            s = band if kind[i] == 3 else STRAW * [1., .93, 1.05][kind[i]] * (1 + .05 * (-1) ** j)
            C += [s, s]
    m = len(prof) * n
    X.append([[c[0], c[1], zb + prof[-1][1] + .002]])
    for j in range(n):
        F.append(((len(prof) - 1) * n + j, (len(prof) - 1) * n + (j + 1) % n, m))
        C.append(STRAW * 1.04)
    X = np.concatenate(X)
    under = len(X)
    X = np.r_[X, X[:n] - [0, 0, .001], np.c_[c[0] + np.cos(th) * r * .97, c[1] + np.sin(th) * r * .97, np.full(n, zb - .003)]]
    for j in range(n):
        a, b = under + j, under + (j + 1) % n
        F += [(a, b + n, b), (a, a + n, b + n)]
        C += [STRAW * .80] * 2
    tilt = rot((1, 0, 0), -.10)
    pv = np.array([c[0], c[1], zb])
    X = pv + (X - pv) @ tilt.T + [0, .004, 0]
    q = Piece(X, np.array(F), np.array(C), np.tile(HEAD, (len(X), 1)), mat='straw')
    d['hat'] = dict(c=c, r=r.min(), zb=zb, H=high, tilt=tilt, pv=pv)
    return q


def tucked(piece, d):
    h = d['hat']
    L = (piece.V - h['pv']) @ h['tilt']
    up = L[:, 2] > -.010
    rr = np.hypot(L[:, 0], L[:, 1])
    k = np.where(up, np.minimum(1, h['r'] * .93 / np.maximum(rr, 1e-6)), 1)
    L[:, :2] *= k[:, None]
    L[:, 2] = np.where(up, np.minimum(L[:, 2], h['H'] * .80), L[:, 2])
    return L @ h['tilt'].T + h['pv']


def covered(p):
    r = folk.shaped(folk.P[REF])
    J, V = r['J'], r['V']
    s = shirt_field(r)
    collar = (np.abs(V[:, 0]) < .17) & (V[:, 2] > J['upperarm_l'][0][2] - .06)
    deep = s / np.where(collar, .012, .065)
    if p['wear'] == 'shorts':
        return np.maximum(deep, shorts_field(r) / .10)
    legs = sum(wsum(mh.W0, ['thigh_' + q, 'calf_' + q, 'pelvis']) for q in 'lr') > .9
    knee, foot = J['calf_l'][0][2], J['foot_l'][0][2]
    hem = knee + (foot - knee) * (p.get('long', .62) - .5)
    w = np.where(legs & (V[:, 2] < J['pelvis'][0][2] + .05), (V[:, 2] - hem) / .17, -1)
    return np.maximum(deep, w)


def far_head(p, d, F, c, rng):
    V, fr = d['V'], d['fr']
    e, back, top = fr['e'], fr['back'], fr['top']
    hh = top - e[2]
    k = hh / .125
    line = LINE.copy()
    m = scalp(V, fr, line)
    thick = {'swept': .018, 'curls': .026, 'mop': .024, 'long': .018, 'crop': .012, 'fringe': .012}.get(p['style'], .014) * k
    if p['style'] == 'fringe':
        m = np.where(V[:, 1] > fr['front'] + .055, np.minimum(m, (.42 - (V[:, 2] - e[2]) / hh) * 1.2), -1)
    L = [shell(d, F, m, thick, c, rng, count=130)]
    lump = {'bun': [(0, back + .034, e[2] + hh * .3, .036)], 'topknot': [(0, back - .025, top + .028, .031)], 'swept': [(0, back + .016, e[2] - .03, .030)],
            'puffs': [(sg * (np.abs(V[fr['wide'], 0]).max() * .8 + .028), back - .008, e[2] - .01, .040) for sg in (-1, 1)]}.get(p['style'], [])
    for x, y, z, r in lump:
        v, f = blob(np.array([x, y, z]), r * k, rng, n=2, m=5, rough=.05)
        L.append(bound(d, v, f, c * 1.05, False))
    if p['style'] == 'long':
        nk = d['J']['neck_01'][0]
        ax = np.abs(V[fr['wide'], 0]).max()
        cy = (fr['front'] + back) / 2 + .015
        a = np.linspace(-1.9, 1.9, 8)
        ring_ = lambda z, o: np.c_[np.sin(a) * (ax + o), cy + np.cos(a) * (back - cy + o), np.full(8, z)]
        X = np.r_[ring_(e[2] + .02, .014), ring_(nk[2] + .02, .026)]
        f = [q for i in range(7) for q in ((i, i + 8, i + 9), (i, i + 9, i + 1))]
        f = np.array(f + [q[::-1] for q in f])
        L.append(bound(d, X, f, c, False))
    if p['style'] == 'braid':
        J = d['J']
        sh, nk = J['upperarm_l'][0], J['neck_01'][0]
        pts = np.array([[0, back + .018, e[2] - .012], [.03, back + .02, e[2] - .07 * k], [sh[0] * .56, nk[1] - .055, nk[2] + .045], [sh[0] * .60, nk[1] - .185, nk[2] - .06], [sh[0] * .55, nk[1] - .215, nk[2] - .26]])
        v, f = lock(pts, .030 * k, .024 * k, np.tile([0, -1., .2], (5, 1)), sides=5, root=.8, tip=.35)
        q = bound(d, v, tris(f), c, False)
        low = smooth(e[2] - .03, nk[2], v[:, 2])
        q.W = q.W * low[:, None]
        q.W[:, BI['spine_03']] += 1 - low
        L.append(q)
    out = dict(hair=join(L))
    out['hair'].tuck = tucked(out['hair'], d)
    if p.get('beard') in ('full', 'long', 'chin'):
        b = beard(p, d, F, 'far')
        out['beard'] = b
    E = []
    for q, r in fr['eyes']:
        s, n = surface(d, q[0], q[2])
        y = q[1] - r * 1.02
        for w, h, o, colour in ((.80, .34, 0, (.80, .76, .70)), (.46, .40, .0012, (.10, .065, .045))):
            X = np.array([[q[0] - r * w, y - o, q[2]], [q[0], y - o - .001, q[2] - r * h], [q[0] + r * w, y - o, q[2]], [q[0], y - o - .001, q[2] + r * h]])
            E.append(bound(d, X, np.array([(0, 1, 2), (0, 2, 3)]), colour, False))
    out['eyes'] = join(E)
    return out


def person(name, strength='half', crew=None, far=False, p=None, morphs=False):
    p = dict(p or folk.P[name])
    d = folk.shaped(p)
    full(d)
    rng = np.random.default_rng(3)
    near, low = folk.points(strength)
    F = low if far else near
    crew = CREW[crew or p['crew']]
    cut = 'far' if far else strength
    shirt_c, low_c = p['cloth']
    col = lambda c: crew if c == 'crew' else OTHER[c]
    shirt = worn('shirt', p, d, col(shirt_c), rng, cut)
    lower = worn('shorts', p, d, col(low_c), rng, cut) if p['wear'] == 'shorts' else wrap(p, d, [shirt], col(low_c), rng, far, p.get('long', .62))
    deep = covered(p)
    pull = .016 * p['height'] / 1.76 * smooth(-.05, .4, deep) * (1 - .6 * (FACE > .1))
    V = d['V'] - vnormals(d['V'], BODY) * pull[:, None]
    skin = Piece(V[:13380], F, skin_colours(p, d, F), mh.W0[:13380], (d['S'] - d['V'])[:13380])
    if morphs:
        skin.morphs = {n: D[:13380] for n, D in number_moves(p).items()}
    skin = skin.only(~(deep > 1)[F].all(1))
    out = dict(skin=skin, shirt=shirt, lower=lower)
    out['sash'] = sash(p, d, [shirt], crew * .74 if 'crew' in p['cloth'] else crew, rng, far)
    out['hat'] = hat(p, d, crew, rng, far)
    c = np.array(folk.HAIR[p['hair']])
    if far:
        out.update(far_head(p, d, F, c, rng))
    else:
        out['eyes'] = eyes(d, p.get('iris', (.27, .15, .075)))
        out['teeth'] = teeth(d)
        out['brows'] = brows(p, d, c * .95)
        out['lines'] = lines(p, d)
        out['beard'] = beard(p, d, F, strength)
        h, more = hair(p, d, F, strength)
        out['hair'] = h
        for i, q in enumerate(more):
            out[f'tail{i}'] = q
        for a in ('hair',):
            out[a].tuck = tucked(out[a], d)
    out = {a: q for a, q in out.items() if q is not None}
    for a, q in out.items():
        q.dye = 1. if a in ('sash',) or (a, 'crew') in (('shirt', shirt_c), ('lower', low_c)) else 0.
        if morphs and a in ('eyes', 'teeth', 'brows', 'lines', 'beard', 'hair', 'hat'):
            q.morphs = head_moves(d, a, q, number_moves(p))
    for a, q in out.items():
        q.cut(CUT[strength] if a not in ('eyes', 'hat', 'lines') else 1) if not far else q.cut(16 if a == 'skin' else 4)
    return dict(p=p, d=d, parts=out, name=name)


def number_moves(p):
    a = folk.shaped(p)['V']
    out = {}
    for n in folk.FACE_NUMBERS:
        k = p['face'].get(n, 0)
        step = 1. if k < 0 else -1.
        out[n] = (folk.shaped(dict(p, face=dict(p['face'], **{n: k + step})))['V'] - a) / step
    return out


def head_moves(d, a, q, moves):
    if a == 'teeth':
        g = mh.GV['helper-upper-teeth']
        return {n: np.tile(D[g].mean(0), (len(q.V), 1)) for n, D in moves.items()}
    if a == 'eyes':
        gs = [mh.GV[f'helper-{s}-eye'] for s in 'lr']
        left = (q.V[:, 0] > 0)[:, None]
        return {n: np.where(left, D[gs[0]].mean(0), D[gs[1]].mean(0)) for n, D in moves.items()}
    at = [full(d).bary(v) for v in q.V]
    at = (np.array([i for i, _ in at]), np.array([w for _, w in at]))
    if a == 'hat':
        return {n: np.tile(ride(at, D).mean(0), (len(q.V), 1)) for n, D in moves.items()}
    return {n: ride(at, D) for n, D in moves.items()}


def count(f):
    return sum(len(q.F) for q in f['parts'].values())
