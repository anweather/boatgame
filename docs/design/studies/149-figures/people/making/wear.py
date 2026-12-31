import os
from head import *
from body import clip, wsum, ARM, bound as rim, ring, hat as old_hat
from carve import mirror_of

CREAM = np.array([.84, .77, .62])
CREW = {'red': np.array([.60, .235, .165]), 'blue': np.array([.20, .315, .45])}
OTHER = {'ochre': np.array([.70, .50, .22]), 'green': np.array([.40, .45, .34]), 'cream': CREAM, 'brown': np.array([.45, .33, .24]),
         'wool': np.array([.86, .82, .72]), 'oat': np.array([.68, .58, .44]), 'moss': np.array([.36, .39, .27]), 'slate': np.array([.34, .40, .44]), 'hide': np.array([.40, .27, .18]), 'dark hide': np.array([.27, .20, .16]), 'white': np.array([.91, .88, .80]), 'sand': np.array([.80, .67, .47]), 'rust': np.array([.62, .36, .20]), 'plum': np.array([.44, .29, .33]), 'grey wool': np.array([.55, .54, .50])}
REF = 'man'


def along(J, a, b, V):
    A, B = J[a][0], J[b][0]
    u = nrm(B - A)
    t = (V - A) @ u
    return t / np.linalg.norm(B - A), (V - A) - t[:, None] * u, u


def shirt_field(d, neck=0., sleeve=.68, fore=0.):
    V, W, J = d['V'], mh.W0, d['J']
    nk = J['neck_01'][0]
    hem = J['thigh_l'][0][2] - .075
    f = np.minimum(V[:, 2] - hem, (nk[2] - .004 + neck + .55 * np.clip(V[:, 1] - nk[1], -.10, .05)) - V[:, 2] + 1.25 * np.maximum(0, np.abs(V[:, 0]) - .050))
    for s in 'lr':
        t, _, _ = along(J, 'upperarm_' + s, 'lowerarm_' + s, V)
        aw = wsum(W, ARM(s))
        f = np.where(aw > .35, np.minimum(f, (sleeve - t) * np.linalg.norm(J['lowerarm_' + s][0] - J['upperarm_' + s][0])), f)
        if fore:
            t, _, _ = along(J, 'lowerarm_' + s, 'hand_' + s, V)
            low = wsum(W, ['lowerarm_' + s, 'hand_' + s]) > .5
            f = np.where(low, (fore - t) * np.linalg.norm(J['hand_' + s][0] - J['lowerarm_' + s][0]), f)
    legs = wsum(W, ['calf_l', 'calf_r', 'foot_l', 'foot_r', 'ball_l', 'ball_r'])
    bare = np.zeros(len(V), bool) if fore else sum(wsum(W, [f'{q}_{s}']) for s in 'lr' for q in ('hand', 'lowerarm')) > .75
    return np.where((legs > .2) | (W[:, BI['head']] > .5) | bare, -1, f)


def shorts_field(d, down=0.):
    V, W, J = d['V'], mh.W0, d['J']
    f = J['pelvis'][0][2] + .05 - V[:, 2]
    for s in 'lr':
        t, _, _ = along(J, 'thigh_' + s, 'calf_' + s, V)
        own = (V[:, 0] > 0) == (s == 'l')
        if down:
            t, _, _ = along(J, 'calf_' + s, 'foot_' + s, V)
            f = np.where(own, np.minimum(f, (down - t) * .42), f)
        else:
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
        out.append(np.maximum(Rg[i], out[-1] - .0045 * d['k'] / d['loose'] ** 2))
    H_ = np.array(out)
    wz = d['wz']
    u = (pit - zs) / (pit - hem)
    ease = .014 + .020 * smooth(0, .5, u) + .010 * u
    cinch = np.exp(-((zs - wz) / .05) ** 2) * d['cinch']
    front = th + np.pi / 2
    folds = np.cos(front * 8) * .0085 + np.cos(front * 5) * .005
    ease = ease * (d['loose'] + (1.08 - d['loose']) * smooth(.62, .88, u))
    H_ = H_ + ease[:, None] * d['k'] + folds[None] * (smooth(.15, 1, u) * d['k'])[:, None]
    H_ = H_ * (1 - cinch[:, None]) + (Rg + .016) * cinch[:, None] + d['more']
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


def shirt_on(p, d, L, puff=.013, over=.014, flare=.30, forearm=None, more=0.):
    A, B, t, G = L
    V, J = d['V'], d['J']
    d['k'] = p['height'] / 1.76
    d['wz'] = (J['spine_01'][0][2] + J['thigh_l'][0][2]) / 2 + .030 * d['k']
    d['cinch'] = p.get('cinch', .45)
    d['loose'] = p.get('loose', 1.)
    d['more'] = more * d['k']
    X = V[A] * (1 - t) + V[B] * t
    W = mh.W0[A] * (1 - t) + mh.W0[B] * t
    k = d['k']
    N = nrm(lap(vnormals(X, G), edges_of(G), np.ones(len(X)), 14))
    arm = sum(wsum(W, ARM(s)) for s in 'lr')
    neck = np.clip((X[:, 2] - J['upperarm_l'][0][2]) / (.06 * k), 0, 1)
    Y = X + N * (puff * k)
    for s in 'lr':
        aw = wsum(W, ARM(s))
        a, rad, u = along(J, 'upperarm_' + s, 'lowerarm_' + s, X)
        r = np.linalg.norm(rad, axis=1)
        full_ = r[(aw > .9) & (a > .15) & (a < .45)]
        if not len(full_):
            continue
        want = np.maximum(r + over * k, (full_.max() + (over - .004) * k) * (1 + flare * np.clip(a, 0, .7)))
        if forearm:
            want = np.where(a < .8, np.maximum(r + over * k, full_.max() * (1 - .12 * np.clip(a, 0, 1)) + (over - .004) * k), r + over * k)
        c = nrm(rad)
        side = np.arctan2(c @ nrm(np.cross(u, [0, 1, 0])), c @ np.array([0, 1., 0]))
        want = want + np.cos(side * 5) * .005 * k * np.clip(a / .6, 0, 1)
        z = X + c * (want - r)[:, None]
        m = (smooth(.55, .98, aw) * smooth(.02, .30, a))[:, None]
        Y = Y * (1 - m) + z * m
        if forearm:
            a, rad, u = along(J, 'lowerarm_' + s, 'hand_' + s, X)
            r = np.linalg.norm(rad, axis=1)
            own = wsum(W, ['lowerarm_' + s, 'hand_' + s])
            top = r[(own > .6) & (a > .1) & (a < .35)].max()
            want = np.maximum(r + forearm[1] * k, (top + over * k) * (1 + (forearm[0] - 1) * np.clip(a, 0, 1)))
            z = X + nrm(rad) * (want - r)[:, None]
            m = (smooth(.3, .8, own) * smooth(-.05, .15, a))[:, None]
            Y = Y * (1 - m) + z * m
    Y = hang(d, Y, W, arm)
    E = edges_of(G)
    bd = rim(G, len(X))
    Y = lap(Y, E, np.where(bd, 0, .8), 6, .5)
    sk = d['skin'] if 'skin' in d else full(d) and d['skin']
    for i, q in enumerate(Y):
        c, n, _, _ = sk.near(q)
        g = (q - c) @ n
        if g < (puff - .004) * k:
            Y[i] = c + n * (puff - .004) * k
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


def shorts_on(p, d, L, calf=None):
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
        if calf:
            a, rad, u = along(J, 'calf_' + s, 'foot_' + s, X)
            r = np.linalg.norm(rad, axis=1)
            knee = r[own & (a > .02) & (a < .14)].mean()
            c = nrm(rad)
            want = np.maximum(r + .012 * k, (knee + .016 * k) * (1 + (calf - 1) * np.clip(a, 0, 1)))
            z = X + c * (want - r)[:, None]
            m = (own * smooth(-.06, .10, a))[:, None]
            Y = Y * (1 - m) + z * m
            low = own & (a > 0)
            Y[low, 0] = sg * np.maximum(sg * Y[low, 0], .006 * k)
    E = edges_of(G)
    bd = rim(G, len(X))
    Y = lap(Y, E, np.where(bd, 0, .7), 5, .5)
    if not calf:
        d['seated'] = seated(d, X, Y, k)
    return Y, smoothed(W, E)


def seated(d, X, Y, k):
    J, M = d['J'], np.zeros_like(Y)
    for s in 'lr':
        own = (X[:, 0] > 0) == (s == 'l')
        a, rad, u = along(J, 'thigh_' + s, 'calf_' + s, X)
        _, now, _ = along(J, 'thigh_' + s, 'calf_' + s, Y)
        r, n = np.linalg.norm(rad, axis=1), np.linalg.norm(now, axis=1)
        c = nrm(now)
        under = smooth(-.1, .8, c[:, 1])
        want = (r + .007 * k) * (1 + .05 * under)
        M += c * ((want - n) * own * smooth(.10, .45, a))[:, None]
    return M


def vest_field(d):
    V, J = d['V'], d['J']
    f = shirt_field(d, .004, .10)
    z = J['spine_01'][0][2] + .02
    f = np.minimum(f, V[:, 2] - z)
    front = V[:, 1] < J['neck_01'][0][1] - .01
    return np.where(front, np.minimum(f, np.abs(V[:, 0]) - .042), f)


def boots_field(d):
    V, J = d['V'], d['J']
    f = np.full(len(V), -1.)
    for s in 'lr':
        t, _, _ = along(J, 'calf_' + s, 'foot_' + s, V)
        own = ((V[:, 0] > 0) == (s == 'l')) & (sum(wsum(mh.W0, ARM(q)) for q in 'lr') < .05) & (V[:, 2] < J['calf_l'][0][2])
        f = np.where(own, (t - .52) * .40, f)
    return f


def boots_on(p, d, L):
    A, B, t, G = L
    V, J, k = d['V'], d['J'], p['height'] / 1.76
    X = V[A] * (1 - t) + V[B] * t
    W = smoothed(mh.W0[A] * (1 - t) + mh.W0[B] * t, edges_of(G))
    E, bd = edges_of(G), rim(G, len(X))
    ankle = J['foot_l'][0][2]
    toe = (X[:, 2] < ankle * .72) & (X[:, 1] < J['ball_l'][0][1] + .02 * k)
    Y = lap(X, E, np.where(bd, 0, np.where(toe, 1., .5)), 44, .5)
    N = nrm(lap(vnormals(Y, G), E, np.ones(len(X)), 10))
    Y = Y + N * (.013 + .010 * toe + .006 * smooth(ankle * 1.4, ankle * 2.6, X[:, 2]))[:, None] * k
    for s in 'lr':
        a, rad, u = along(J, 'calf_' + s, 'foot_' + s, Y)
        own = ((X[:, 0] > 0) == (s == 'l')) & (a < .86)
        r = np.linalg.norm(rad, axis=1)
        _, body, _ = along(J, 'calf_' + s, 'foot_' + s, X)
        want = np.maximum(r, np.maximum(np.linalg.norm(body, axis=1) + .026 * k, .070 * k))
        Y[own] += (nrm(rad) * (want - r)[:, None])[own]
    Y[:, 2] = np.where(X[:, 2] < ankle * .42, -.012 * k + V[:13380, 2].min(), Y[:, 2])
    return Y, W


def jersey_field(d):
    return shirt_field(d, .030, 1.3, .93)


def robe_field(d):
    return shirt_field(d, .004, 1.3, .84)


GARMENT = {'jersey': (jersey_field, lambda p, d, L: shirt_on(p, d, L, .017, .014, .1, (.80, .010)), dict(third=1000, half=500, two=300, far=230)),
           'robe': (robe_field, lambda p, d, L: shirt_on(p, d, L, .014, .018, .2, (1.30, .020)), dict(third=1000, half=470, two=300, far=230)),
           'vest': (vest_field, lambda p, d, L: shirt_on(p, d, L, .038, .046, .1, None, .026), dict(third=600, half=300, two=200, far=120)),
           'trousers': (lambda d: shorts_field(d, .62), lambda p, d, L: shorts_on(p, d, L, .74), dict(third=500, half=260, two=180, far=130)),
           'slops': (lambda d: shorts_field(d, .40), lambda p, d, L: shorts_on(p, d, L, 1.42), dict(third=500, half=240, two=180, far=120)),
           'boots': (boots_field, boots_on, dict(third=500, half=300, two=200, far=110)),
           'shirt': (shirt_field, shirt_on, dict(third=900, half=400, two=240, far=190)), 'shorts': (shorts_field, shorts_on, dict(third=360, half=170, two=110, far=90))}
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
    if kind == 'shorts':
        q.morphs = {'Seated': d['seated'][u]}
    return q


def wrap(p, d, over, colour, rng, far=False, long=.62, robe=False):
    V, J = d['V'][:13380], d['J']
    k = p['height'] / 1.76
    n, rows = (10, 3) if far else (22, 6)
    keep = sum(wsum(mh.W0[:13380], ARM(s)) for s in 'lr') < .1
    P = V[keep]
    top = d['wz'] + .02 * k
    knee, foot = J['calf_l'][0][2], J['foot_l'][0][2]
    hem = knee + (foot - knee) * (long - .5)
    zs = np.linspace(top, hem, rows)
    if far and p.get('hemmed'):
        zs[1] = top + .80 * (hem - top)
    shut = far or robe
    span = 2 * np.pi * (1.0 if shut else 1.13)
    th = np.linspace(0, span, n, endpoint=not shut) - np.pi / 2 + .5
    prev, C0, R_ = None, None, []
    for i, z in enumerate(np.linspace(top, hem, 24)):
        near = np.abs(P[:, 2] - z)
        c, r = ring(P[near < max(.022, np.partition(near, 6)[6])][:, :2], th, (.009 + .019 * smooth(.25, 1, i / 23)) * k)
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
        fold = fold + .055 * k * t * robe
        lay = (not robe) * .010 * k * smooth(.15, .5, t) * smooth(2 * np.pi * .97, 2 * np.pi, th + np.pi / 2 - .5)
        rr = r + fold + lay
        drop = .030 * k * t * smooth(5.4, span, th + np.pi / 2 - .5) * (not shut)
        ring_.append(np.c_[c[0] + np.cos(th) * rr, c[1] + np.sin(th) * rr, np.full(n, z) - drop])
    X = np.concatenate(ring_)
    F = []
    for i in range(rows - 1):
        for j in range(n if shut else n - 1):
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
    brim = .092 * k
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
        C += [STRAW * 1.05] * 2
    tilt = rot((1, 0, 0), -.20)
    pv = np.array([c[0], c[1], zb])
    X = pv + (X - pv) @ tilt.T + [0, .004, 0]
    q = Piece(X, np.array(F), np.array(C), np.tile(HEAD, (len(X), 1)), mat='straw')
    d['hat'] = dict(c=c, r=r.min(), zb=zb, H=high, tilt=tilt, pv=pv)
    return q


def tucked(piece, d):
    h = d['hat']
    L = (piece.V - h['pv']) @ h['tilt']
    up = L[:, 2] > h.get('low', -.010)
    rr = np.hypot(L[:, 0], L[:, 1])
    k = np.where(up, np.minimum(1, h['r'] * .93 / np.maximum(rr, 1e-6)), 1)
    L[:, :2] *= k[:, None]
    L[:, 2] = np.where(up, np.minimum(L[:, 2], h['H'] * .80), L[:, 2])
    return L @ h['tilt'].T + h['pv']


LEGS = ('shorts', 'trousers', 'slops')
TOPS = {'shirt': shirt_field, 'jersey': jersey_field, 'robe': robe_field}


def covered(p):
    r = folk.shaped(folk.P[REF])
    J, V = r['J'], r['V']
    s = TOPS[p.get('top', 'shirt')](r)
    collar = (np.abs(V[:, 0]) < .17) & (V[:, 2] > J['upperarm_l'][0][2] - .06)
    deep = s / np.where(collar, .012, .065)
    if p.get('feet') == 'boots':
        deep = np.maximum(deep, boots_field(r) / .05)
    if p['wear'] in LEGS:
        return np.maximum(deep, GARMENT[p['wear']][0](r) / (.10 if p['wear'] == 'shorts' else .05))
    legs = sum(wsum(mh.W0, ['thigh_' + q, 'calf_' + q, 'pelvis']) for q in 'lr') > .9
    knee, foot = J['calf_l'][0][2], J['foot_l'][0][2]
    hem = knee + (foot - knee) * (p.get('long', .62) - .5)
    w = np.where(legs & (V[:, 2] < J['pelvis'][0][2] + .05), np.minimum((V[:, 2] - hem) / .17, (V[:, 2] - knee + .10) / .06 if p.get('hemmed') is not None else 9), -1)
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
    lump = {'bun': [(0, back + .018, e[2] + hh * .3, .036)], 'topknot': [(0, back - .025, top + .012, .031)], 'swept': [(0, back + .010, e[2] - .03, .030)],
            'puffs': [(sg * (np.abs(V[fr['wide'], 0]).max() * .8 + .010), back - .030, e[2] + hh * .15, .040) for sg in (-1, 1)]}.get(p['style'], [])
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
        pts = np.array([[0, back + .018, e[2] - .012], [.03, back + .02, e[2] - .07 * k], [sh[0] * .56, nk[1] - .055, nk[2] + .045], [sh[0] * .60, nk[1] - .125, nk[2] - .06], [sh[0] * .55, nk[1] - .195, nk[2] - .26]])
        v, f = lock(pts, .030 * k, .024 * k, np.tile([0, -1., .2], (5, 1)), sides=5, root=.8, tip=.35)
        q = bound(d, v, tris(f), c, False)
        low = smooth(nk[2], e[2] - .03, v[:, 2])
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


def fleece(q, rng, p):
    N = np.zeros_like(q.V)
    n = np.cross(q.V[q.F[:, 1]] - q.V[q.F[:, 0]], q.V[q.F[:, 2]] - q.V[q.F[:, 0]])
    for j in range(3):
        np.add.at(N, q.F[:, j], n)
    q.V = q.V + nrm(N) * rng.uniform(-.002, .011, len(q.V))[:, None] * p['height'] / 1.76
    q.C = np.clip(q.C * (1 + rng.uniform(-.07, .05, len(q.C)))[:, None], 0, 1)
    return q


def sandals(p, d, far=False):
    V, J, k = d['V'][:13380], d['J'], p['height'] / 1.76
    hide, out = OTHER['hide'], []
    for s in 'lr':
        own = (mh.W0[:13380, BI['foot_' + s]] + mh.W0[:13380, BI['ball_' + s]] > .6) & (V[:, 2] < J['foot_' + s][0][2] * .6)
        P = V[own]
        low = P[:, 2].min()
        th = np.linspace(0, 2 * np.pi, 8 if far else 12, endpoint=False)
        c = np.array([(P[:, 0].min() + P[:, 0].max()) / 2, (P[:, 1].min() + P[:, 1].max()) / 2])
        axis = nrm((J['ball_' + s][0] - J['foot_' + s][0])[:2])
        side = np.array([-axis[1], axis[0]])
        u, v = (P[:, :2] - c) @ axis, (P[:, :2] - c) @ side
        edge = []
        for a in th:
            q = np.array([np.cos(a), np.sin(a)])
            near = np.abs(u / np.ptp(u) - np.cos(a) * .47) < .14
            w = (v[near] * np.sign(np.sin(a))).max() if abs(np.sin(a)) > .1 and near.any() else 0
            edge.append(c + axis * (np.cos(a) * (np.ptp(u) / 2 + .008 * k) + (u.max() + u.min()) / 2) + side * np.sign(np.sin(a)) * (abs(np.sin(a)) ** .5) * (w + .006 * k))
        edge = np.array(edge)
        n = len(edge)
        X = np.r_[np.c_[edge, np.full(n, low + .003)], np.c_[edge, np.full(n, low - .016 * k)]]
        F = [(0, i, i + 1) for i in range(1, n - 1)] + [(n, n + i + 1, n + i) for i in range(1, n - 1)] + [t for i in range(n) for t in ((i, i + n, (i + 1) % n + n), (i, (i + 1) % n + n, (i + 1) % n))]
        F = np.array(F)
        if np.cross(X[F[0][1]] - X[F[0][0]], X[F[0][2]] - X[F[0][0]])[2] < 0:
            F = F[:, ::-1]
        along_ = (X[:, :2] - J['foot_' + s][0][:2]) @ axis / np.linalg.norm((J['ball_' + s][0] - J['foot_' + s][0])[:2])
        W = np.zeros((len(X), len(mh.BN)))
        W[:, BI['ball_' + s]] = smooth(.7, 1.2, along_)
        W[:, BI['foot_' + s]] = 1 - W[:, BI['ball_' + s]]
        out.append(Piece(X, F, shaded(hide, np.random.default_rng(1), len(F), .04), W, mat='cloth'))
        if far:
            continue
        for t, wide in ((.92, .012), (.34, .010)):
            at = J['foot_' + s][0] + (J['ball_' + s][0] - J['foot_' + s][0]) * t
            mid = np.array([at[0], at[1], low + .012])
            R1 = []
            for a in np.linspace(-.05, np.pi + .05, 7):
                dv = np.r_[side * np.cos(a), np.sin(a)]
                q, nn = d['skin'].ray(mid + dv * .14, -dv)
                R1.append((mid + dv * .04, dv) if q is None or np.linalg.norm(q - mid) > .10 * k else (q, dv))
            A_ = np.r_[axis, 0] * wide * k
            X = np.array([q + dv * .005 * k + e * A_ for e in (-1, 1) for q, dv in R1])
            F = np.array([t_ for i in range(6) for t_ in ((i, i + 1, i + 8), (i, i + 8, i + 7))])
            f = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]])
            if (f * (X[F].mean(1) - mid)).sum() < 0:
                F = F[:, ::-1]
            W = np.zeros((len(X), len(mh.BN)))
            W[:, BI['foot_' + s]] = 1.
            out.append(Piece(X, F, hide * .85, W, mat='cloth'))
    return join(out)


def crown_rings(d, n, gap, low=.52):
    fr, V = d['fr'], d['V']
    e, top = fr['e'], fr['top']
    k = (top - e[2]) / .125
    zb = e[2] + low * (top - e[2])
    wide = V[fr['wide']]
    th = np.linspace(0, 2 * np.pi, n, endpoint=False) + np.pi / n
    c, r = ring(wide[np.abs(wide[:, 2] - zb) < .022][:, :2], th, gap * k)
    return th, c, r, zb, top + .012 * k - zb, k


def topped(d, prof, colours, n, gap, turn, band, rng, thin=.03):
    th, c, r, zb, high, k = crown_rings(d, n, gap)
    X, F, C = [], [], []
    for a, h, o in prof:
        X.append(np.c_[c[0] + np.cos(th) * (r * a + o * k), c[1] + np.sin(th) * (r * a + o * k), np.full(n, zb + h * high)])
    for i in range(len(prof) - 1):
        for j in range(n):
            a, b = i * n + j, i * n + (j + 1) % n
            F += [(a, b, b + n), (a, b + n, a + n)]
            s = band if colours[i] is None else np.asarray(colours[i]) * (1 + thin * (-1) ** j)
            C += [s, s]
    m = len(prof) * n
    X.append([[c[0], c[1], zb + prof[-1][1] * high + .003]])
    for j in range(n):
        F.append(((len(prof) - 1) * n + j, (len(prof) - 1) * n + (j + 1) % n, m))
        C.append(np.asarray(colours[-1]))
    X = np.concatenate(X)
    tilt = rot((1, 0, 0), turn)
    pv = np.array([c[0], c[1], zb])
    X = pv + (X - pv) @ tilt.T
    d['hat'] = dict(c=c, r=r.min(), zb=zb, H=high * .98, tilt=tilt, pv=pv)
    return X, F, C, th, c, r, zb, high, k


def cap(p, d, band, rng, far=False):
    wool = OTHER[p.get('wool', 'slate')]
    prof = [(1, -.20, .004), (1, -.18, .010), (1, .16, .010), (1, .18, .002), (.98, .52, .002), (.76, .88, 0), (.34, 1.10, 0)]
    colours = [band * .9, None, None, wool, wool * 1.04, wool, wool * 1.03]
    if far:
        prof, colours = [prof[i] for i in (0, 2, 4, 6)], [None, wool, wool, wool]
    X, F, C, *_ = topped(d, prof, colours, 8 if far else 14, .017, -.22, band, rng)
    return Piece(X, np.array(F), np.array(C), np.tile(HEAD, (len(X), 1)), mat='cloth')


def headcloth(p, d, band, rng, far=False):
    cloth = OTHER[p.get('linen', 'white')]
    prof = [(1, -.24, .003), (1, -.10, .008), (1, .14, .006), (.985, .50, .003), (.80, .84, 0), (.36, 1.05, 0)]
    colours = [cloth * .92, cloth * .96, cloth, cloth * 1.03, cloth, cloth * 1.03]
    if far:
        prof, colours = [prof[i] for i in (0, 2, 3, 5)], [None, cloth, cloth, cloth]
    X, F, C, th, c, r, zb, high, k = topped(d, prof, colours, 8 if far else 14, .015, -.24, band, rng)
    J = d['J']
    nk = J['neck_01'][0]
    m, rows = (4, 2) if far else (9, 4)
    a = np.linspace(.12, np.pi - .12, m)
    Q = []
    for i in range(rows):
        t = (0, .45, .86, 1)[i] if rows == 4 else i
        z = zb - .02 * k + (nk[2] + .020 - zb + .02 * k) * t
        rad = np.interp((a % (2 * np.pi)), np.r_[th, th[0] + 2 * np.pi], np.r_[r, r[0]]) + (.010 + .022 * t + .006 * (np.arange(m) % 2) * t) * k
        Q.append(np.c_[c[0] + np.cos(a) * rad, c[1] + np.sin(a) * rad * (1 - .10 * t), np.full(m, z)])
    Q = np.concatenate(Q)
    for i, q in enumerate(Q):
        s, n, _, _ = d['skin'].near(q)
        if (q - s) @ n < .024 * k:
            Q[i] = s + n * .024 * k
    o = len(X)
    for i in range(rows - 1):
        for j in range(m - 1):
            u = o + i * m + j
            F += [(u, u + m, u + m + 1), (u, u + m + 1, u + 1)]
            C += [band if i == rows - 2 else cloth * (.94 + .05 * (j % 2))] * 2
    W = np.tile(HEAD, (len(X) + len(Q), 1))
    t = np.repeat([0, .45, .86, 1] if rows == 4 else [0, 1], m)
    W[o:] = HEAD * (1 - .55 * t)[:, None]
    W[o:, BI['neck_01']] += .55 * t
    q = Piece(np.r_[X, Q], np.array(F), np.array(C), W, mat='cloth')
    if far:
        return q
    kn = np.array([c[0], c[1] + r.max() + .012 * k, zb - .012 * k])
    v, f = blob(kn, .017 * k, rng, (1.3, .8, 1), n=2, m=5, rough=.08)
    return join([q, Piece(v, f, band, np.tile(HEAD, (len(v), 1)), mat='cloth')])


def hood(p, d, band, rng, far=False):
    fr, V, J = d['fr'], d['V'], d['J']
    wool = OTHER[p.get('wool', 'slate')]
    th, c, r, zb, high, k = crown_rings(d, 14, .02)
    e, top, back, front = fr['e'], fr['top'], fr['back'], fr['front']
    ax = np.abs(V[fr['wide'], 0]).max()
    nk = J['neck_01'][0]
    n = 7 if far else 13
    a = np.linspace(-.88 * np.pi, .88 * np.pi, n) + np.pi / 2
    rise = (top - nk[2]) / 2
    mid = (top + nk[2]) / 2 + .012 * k
    hoops = [(front + .058 * k, 1.00), (front + .050 * k, 1.13), (front + .100 * k, 1.17), (back - .045 * k, 1.13), (back + .018 * k, .80), (back + .036 * k, .30)]
    if far:
        hoops = [hoops[i] for i in (1, 3, 4)]
    X, F, C = [], [], []
    for y, w in hoops:
        X.append(np.c_[np.cos(a) * (ax + .014 * k) * w, np.full(n, y) + .012 * k * (np.sin(a) > .7), mid + np.sin(a) * (rise + .010 * k) * w])
    for i in range(len(hoops) - 1):
        for j in range(n - 1):
            u = i * n + j
            F += [(u, u + n, u + n + 1), (u, u + n + 1, u + 1)]
            C += [band if i == 0 and not far else wool * (1 + .03 * (-1) ** (i + j))] * 2
    X = np.concatenate(X)
    m = len(X)
    X = np.r_[X, [[0, hoops[-1][0] + .004, mid]]]
    for j in range(n - 1):
        F.append(((len(hoops) - 1) * n + j, m, (len(hoops) - 1) * n + j + 1))
        C.append(wool)
    F = np.array(F)
    if (np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]]) * (X[F].mean(1) - [0, front + .08, mid])).sum() < 0:
        F = F[:, ::-1]
    W = np.tile(HEAD, (len(X), 1))
    low = smooth(nk[2] + .07 * k, nk[2], X[:, 2])[:, None] * .6
    W = W * (1 - low)
    W[:, BI['neck_01']] += low[:, 0]
    d['hat'] = dict(c=c, r=ax * 1.08, low=-.10 * k, zb=zb, H=high * 1.05, tilt=np.eye(3), pv=np.array([c[0], c[1], zb]))
    return Piece(X, F, np.array(C), W, mat='cloth')


MOST = dict(third=12500, half=7500, two=6000)
HATS = dict(hat=hat, cap=cap, headcloth=headcloth, hood=hood)


PART = dict(skin=1, hair=2, brows=2, beard=2, tail=2, shirt=3, lower=4, iris=5)


def person(name, strength='half', crew=None, far=False, p=None, morphs=False, looks=()):
    p = dict(p or folk.P[name])
    p = dict(p, **(p.get('dress') or {}))
    d = folk.shaped(p)
    full(d)
    rng = np.random.default_rng(3)
    near, low = folk.points(strength)
    F = low if far else near
    crew = CREW[crew or p['crew']]
    cut = 'far' if far else strength
    shirt_c, low_c = p['cloth']
    col = lambda c: crew if c == 'crew' else OTHER[c]
    top = p.get('top', 'shirt')
    shirt = worn(top, p, d, col(shirt_c), rng, cut)
    if top == 'robe':
        low_c = shirt_c
    lower = worn(p['wear'], p, d, col(low_c), rng, cut) if p['wear'] in LEGS else wrap(p, d, [shirt], col(low_c), rng, far, p.get('long', .62), top == 'robe')
    if p['wear'] not in LEGS:
        import sitting
        sitting.give(p, d, lower, p.get('clear', sitting.CLEAR))
    deep = covered(p)
    pull = .016 * p['height'] / 1.76 * smooth(-.05, .4, deep) * (1 - .6 * (FACE > .1))
    V = d['V'] - vnormals(d['V'], BODY) * pull[:, None]
    skin = Piece(V[:13380], F, skin_colours(p, d, F), mh.W0[:13380], (d['S'] - d['V'])[:13380])
    moves = number_moves(p) if morphs else {}
    moves.update({n: folk.look(p, n) for n in ((*folk.LOOKS, *folk.EYES) if morphs else looks)})
    if moves:
        skin.morphs = {n: D[:13380] for n, D in moves.items()}
    skin = skin.only(~(deep > 1)[F].all(1))
    out = dict(skin=skin, shirt=shirt, lower=lower)
    if p.get('over'):
        out['over'] = worn('vest', p, d, OTHER[p['over']], rng, cut)
        if not p.get('smooth'):
            out['over'] = fleece(out['over'], rng, p)
    if p.get('feet') == 'boots':
        out['feet'] = worn('boots', p, d, OTHER[p.get('leather', 'hide')], rng, cut)
    if p.get('feet') == 'sandals':
        out['feet'] = sandals(p, d, far)
    out['sash'] = sash(p, d, [shirt], crew * .74 if 'crew' in p['cloth'] else crew, rng, far)
    out['hat'] = HATS[p.get('on', 'hat')](p, d, crew, rng, far)
    c = np.array(folk.HAIR[p['hair']])
    if far:
        out.update(far_head(p, d, F, c, rng))
    else:
        out['eyes'] = eyes(d, folk.IRIS[p.get('iris', 'brown')])
        out['teeth'] = teeth(d)
        out['brows'] = brows(p, d, c * .95)
        out['lines'] = lines(p, d)
        out['marks'] = marks(p, d)
        out['beard'] = beard(p, d, F, strength)
        spare = MOST[strength] - sum(len(q.F) for q in out.values() if q is not None)
        for less in (1., .85, .72, .6, .5):
            h, more = hair(p, d, F, strength, less)
            if sum(len(q.F) for q in [h, *more] if q) <= spare:
                break
        out['hair'] = h
        for i, q in enumerate(more):
            out[f'tail{i}'] = q
        if h:
            h.tuck = tucked(h, d)
    out = {a: q for a, q in out.items() if q is not None}
    for a, q in out.items():
        q.dye = 1. if a in ('sash',) or (a, 'crew') in (('shirt', shirt_c), ('lower', low_c)) else 0.
        if moves and a in ('eyes', 'teeth', 'brows', 'lines', 'marks', 'beard', 'hair', 'hat'):
            q.morphs = head_moves(d, a, q, moves)
    for a, q in out.items():
        q.cut(CUT[strength] if a not in ('eyes', 'hat', 'lines', 'marks') else 1) if not far else q.cut(16 if a == 'skin' else 4)
    for a, q in out.items():
        q.part = np.full(len(q.F), PART.get(a, PART['tail'] if a.startswith('tail') else 0))
        if a == 'eyes' and len(q.F) == 144:
            i = np.arange(144) % 72
            q.part[(i >= 10) & (i < 30)] = PART['iris']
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
        back = lambda n: np.array([0, d['fr']['eyes'][0][1] * .30, 0]) * (n == 'Blink')
        return {n: glance(d, q.V, n) if n in folk.EYES else np.where(left, D[gs[0]].mean(0), D[gs[1]].mean(0)) + back(n) for n, D in moves.items()}
    at = [full(d).bary(v) for v in q.V]
    at = (np.array([i for i, _ in at]), np.array([w for _, w in at]))
    if a == 'hat':
        return {n: np.tile(ride(at, D).mean(0), (len(q.V), 1)) for n, D in moves.items()}
    return {n: ride(at, D) for n, D in moves.items()}


def glance(d, V, name):
    side, up = folk.EYES[name]
    out = np.zeros_like(V)
    half = len(V) // 2
    for i, (c, r) in enumerate(d['fr']['eyes']):
        Q = rot((0, 0, 1), side * folk.EYE_TURN[0]) @ rot((1, 0, 0), -up * folk.EYE_TURN[1])
        X = V[i * half:(i + 1) * half] - c
        out[i * half:(i + 1) * half] = X @ Q.T - X
    return out


def count(f):
    return sum(len(q.F) for q in f['parts'].values())
