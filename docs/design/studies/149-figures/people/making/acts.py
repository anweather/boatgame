from pose import *
from geo import lock

WOOD, ROPE, HUSK = np.array([.66, .47, .28]), np.array([.72, .60, .40]), np.array([.36, .25, .16])


def rod(a, b, r, colour, sides=8, rng=None):
    a, b = np.array(a, float), np.array(b, float)
    t = nrm(b - a)
    up = nrm(np.cross(t, [0, 0, 1.]) + 1e-9)
    v, f = lock(np.array([a, b]), r, r, np.tile(np.cross(up, t), (2, 1)), sides=sides, prof=lambda _: np.ones(2))
    f = tris(f)
    c = shaded(colour, np.random.default_rng(1), len(f), .03)
    return Piece(v, f, c)


def oar_piece(c, ax, inside=.42, out=2.3):
    ax = nrm(np.array(ax, float))
    ps = [rod(c + ax * inside, c - ax * out, .0275, WOOD)]
    s = nrm(np.cross(ax, [0, 1, 0]))
    e = c - ax * out
    o = [e + ax * .05 + s * .03, e - ax * .12 + s * .085, e - ax * .6 + s * .085, e - ax * .6 - s * .085, e - ax * .12 - s * .085, e + ax * .05 - s * .03]
    y = np.array([0, .017, 0])
    v = np.array([q - y for q in o] + [q + y for q in o])
    g = [tuple(range(6)), tuple(range(11, 5, -1))] + [(i, i + 6, (i + 1) % 6 + 6, (i + 1) % 6) for i in range(6)]
    ps.append(Piece(v, tris(g), WOOD))
    return ps


def oar(f):
    d, k = f['d'], f['p']['height'] / 1.76
    s = Pose(d, f['p'].get('stoop', 0) * .5)
    s.head(0, .10)
    ax = nrm(np.array([1, 0, .14]))
    c = np.array([0, -.295 * k, d['wz'] + .10 * k])
    for q, sg in (('l', 1), ('r', -1)):
        s.hold(q, c + ax * sg * .23 * k, ax, (0, -.86, -.5), (0, 0, -1), .0275)
    return s, oar_piece(c, ax), None


def haul(f):
    d, k = f['d'], f['p']['height'] / 1.76
    s = Pose(d)
    J = d['J']
    for b, a in (('spine_01', -.10), ('spine_02', -.07), ('spine_03', -.03)):
        s.turn(b, (1, 0, 0), a)
    s.root = np.array([0, .10, -.07]) * k
    s.head(-.05, -.12)
    foot = J['foot_l'][0][2]
    s.leg('l', (.15 * k, -.30 * k, foot), (.1, -1, 0), (.15, -1, -.12))
    s.leg('r', (-.17 * k, .26 * k, foot), (-.25, -1, 0), (-.5, -1, -.12))
    ax = nrm(np.array([.02, -.50, .86]))
    c0 = np.array([.0, -.34, 1.18]) * k
    f1 = np.array([0, -.86, -.50])
    s.hold('r', c0, ax, f1 + np.array([.35, 0, 0]), (1, .3, 0), .016, pole=(.8, .5, -.6))
    s.hold('l', c0 + ax * .20 * k, ax, f1 + np.array([-.35, 0, 0]), (-1, .3, 0), .016, pole=(.8, .4, -.8), clav=.10)
    end = c0 - ax * .28 * k
    ps = [rod(c0 + ax * 1.5, end, .016, ROPE, 6), rod(end, np.array([end[0] + .03, end[1] + .02, .10 * k]), .016, ROPE, 6)]
    return s, ps, None


def sit(f):
    d, k = f['d'], f['p']['height'] / 1.76
    J = d['J']
    s = Pose(d, f['p'].get('stoop', 0))
    seat = .40 * k
    low = d['V'][:13380][(mh.W0[:13380, BI['pelvis']] > .5)][:, 2].min()
    s.root = np.array([0, 0, seat - low - .02 * k])
    foot = J['foot_l'][0][2]
    y = J['thigh_l'][0][1]
    s.turn('spine_01', (1, 0, 0), .10)
    for q, sg in (('l', 1), ('r', -1)):
        s.leg(q, (sg * .17 * k, y - (.42 if q == 'l' else .50) * k, foot), (sg * .12, -1, .5), (sg * .25, -1, -.12))
    rig = s.solve()
    for q, sg in (('l', 1), ('r', -1)):
        knee, hip = rig.P['calf_' + q].copy(), rig.P['thigh_' + q].copy()
        t = nrm(knee - hip)
        up = nrm(np.cross(np.cross(t, [0, 0, 1.]), t))
        at = hip + (knee - hip) * .72 + up * .115 * k + np.array([sg * .02 * k, 0, 0])
        f0, n0 = handframe(J, q)
        s.arm(q, at + up * .012 * k, fr3(t * .95 - up * .25 + np.array([-sg * .25, 0, 0]), -up) @ fr3(f0, n0).T, (.9, .5, -.3))
    log = rod((-.62, y + .07 * k, seat - .20), (.62, y + .07 * k, seat - .20), .20, np.array([.45, .34, .25]), 9)
    return s, [log], None


def lie(f):
    d, k = f['d'], f['p']['height'] / 1.76
    J = d['J']
    s = Pose(d)
    foot = J['foot_l'][0]
    hip = J['thigh_l'][0]
    s.leg('l', (.13 * k, hip[1] + .06 * k, foot[2] + .20 * k), (.15, -1, 0), (.05, -.75, -.65))
    s.leg('r', (-.12 * k, hip[1] + .02 * k, foot[2]), (-.2, -1, 0), (-.35, -1, -.5))
    s.head(-.25, .10)
    f0, n0 = handframe(J, 'l')
    s.arm('l', np.array([.12, -.185, 1.10]) * k, fr3((-.9, -.12, .1), (0, 1, 0)) @ fr3(f0, n0).T, (.9, .35, -.4))
    return s, [], rot((1, 0, 0), -np.pi / 2)


def wave(f):
    d, k = f['d'], f['p']['height'] / 1.76
    J = d['J']
    s = Pose(d, f['p'].get('stoop', 0) * .6)
    s.head(-.10, -.05)
    f0, n0 = handframe(J, 'r')
    S = J['upperarm_r'][0]
    s.arm('r', S + np.array([-.27, -.10, .42]) * k, fr3((-.22, -.05, 1), (.05, -1, 0)) @ fr3(f0, n0).T, (.95, .15, -.6), clav=.32)
    ax = np.cross(f0, n0)
    side = n0
    for q, g in enumerate(FINGERS):
        for i in (1, 2, 3):
            s.rel[f'{g}_0{i}_r'] = rot(ax, (.10, .12, .08)[i - 1])
        spread = (.11, .03, -.05, -.14)[q]
        s.rel[f'{g}_01_r'] = rot(side, spread * -1) @ s.rel[f'{g}_01_r']
    s.rel['thumb_02_r'] = np.eye(3)
    return s, [], None


def coconut(f):
    d, k = f['d'], f['p']['height'] / 1.76
    s = Pose(d, f['p'].get('stoop', 0) * .8)
    s.head(.12, .12)
    c = np.array([.22, -.36, 1.17]) * k
    r = .078
    s.hold('l', c, (1, 0, 0), (-.15, -1, .10), (0, 0, 1), r, ball=True, pole=(.55, .55, -.9))
    rng = np.random.default_rng(4)
    v, g = blob(c, r, rng, (1, 1, 1.08), n=4, m=8, rough=.03)
    return s, [Piece(v, g, shaded(HUSK, rng, len(g), .08))], None


def stand(f):
    return Pose(f['d'], f['p'].get('stoop', 0)), [], None


ACTS = dict(oar=oar, haul=haul, sit=sit, lie=lie, wave=wave, coconut=coconut, stand=stand)


def act(f, what, at=(0, 0, 0), turn=0., smile=.2, hat=True, ground=True):
    s, props, Q3 = ACTS[what](f)
    if what == 'sit':
        smile = {**(smile if isinstance(smile, dict) else {'Smile': smile}), 'Seated': 1.}
    items = s.dress(f, smile, hat)
    if Q3 is not None:
        items = [(a, q, X @ Q3.T, N @ Q3.T) for a, q, X, N in items]
        low = min(X[:, 2].min() for a, q, X, N in items if a in ('skin', 'shirt'))
    else:
        low = 0 if what == 'sit' else min(X[:, 2].min() for a, q, X, N in items if a in ('skin', 'feet'))
    Q = rot((0, 0, 1), turn)
    move = np.array(at, float) - [0, 0, low if ground else 0]
    for a, q, X, N in items:
        put(q, X @ Q.T + move, N @ Q.T)
    for q in props:
        put(q, q.V @ Q.T + move)
    return s, Q, move
