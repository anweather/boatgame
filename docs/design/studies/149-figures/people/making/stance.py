# How the peoples stand, walk, work and carry in their pictures: poses for a dressed person (outfit.dressed), what is held in the hand or over the shoulder, and the wind on their cloth.
from pose import *
from outfit import *

SIDE = dict(l=1, r=-1)
SHOULDERED = ('rake', 'rib', 'plank', 'paddle', 'adze', 'axe')
PLANTED = ('stick', 'crook', 'pole', 'flag', 'cap lantern', 'ladle', 'wind staff')
HUNG = ('bucket', 'lidded lamp', 'bone lamp', 'pearl lamp', 'bailer', 'tongs', 'brazier')


def grip(f, kind):
    k = f['p']['height'] / 1.76
    J = f['d']['J']
    top = J['upperarm_r'][0]
    if kind in SHOULDERED:
        flat = kind in ('rib', 'plank')
        ax = nrm(np.array([.05, .94, .20])) if flat else nrm(np.array([.05, .80, .52]))
        on = np.array([top[0] * .92, top[1] - .01 * k, top[2] + .080 * k])
        c = on - ax * (.33 if flat else .36) * k + np.array([-.02, 0, .03 if flat else 0]) * k
        return dict(c=c, ax=ax, f1=(.2, -.6, .8), n1=(1, 0, .1), r=.017, pole=(.75, .5, -.8))
    if kind in PLANTED:
        ax = nrm(np.array([.04, .06, 1.]))
        return dict(c=np.array([-.30, -.25, 1.02 if kind != 'stick' else .84]) * k, ax=ax, f1=(0, -1, 0), n1=(1, 0, 0), r=.016, pole=(.8, .6, -.5))
    return dict(c=np.array([-.31, -.07, .74]) * k, ax=np.array([0., 1., 0.]), f1=(0, 0, -1), n1=(1, 0, 0), r=.011, pole=(.5, 1, -.2))


def held_piece(f, kind, g):
    k = f['p']['height'] / 1.76
    city = f['city']
    t = lambda n, d=(.5, .4, .3): np.asarray(OTHER.get(f'{city}:{n}', d), float)
    c, ax = g['c'], g['ax']
    wood = np.array([.56, .43, .28])
    side = nrm(np.cross(ax, [0, 0, 1.]) if abs(ax[2]) < .95 else np.array([1., 0, 0]))
    up = np.cross(side, ax)
    P = lambda a, s=0, u=0: c + (ax * a + side * s + up * u) * k
    B = np.c_[side, up, ax]
    out, glow = [], []
    if kind == 'rake':
        out = [stick(P(-.34), P(1.42), .015 * k, wood), slab(P(1.42, 0, -.02), (.52 * k, .11 * k, .025 * k), wood * 1.15, B)]
        out += [stick(P(1.42, x, -.07), P(1.42, x, -.13), .009 * k, wood * .9, 4) for x in (-.22, -.13, -.04, .05, .14, .23)]
    elif kind == 'rib':
        out = [line([P(a, 0, .20 * np.sin((a + .5) * 1.25) - .125) for a in np.linspace(-.5, 1.75, 11)], .034 * k, t('bone'), 6)]
    elif kind == 'plank':
        out = [slab(P(.42), (.20 * k, .032 * k, 2.1 * k), t('dun') * .8, B), slab(P(.35, .02, .034), (.17 * k, .028 * k, 1.8 * k), t('brown') * 1.2, B)]
    elif kind == 'paddle':
        out = [stick(P(-.35), P(.80), .015 * k, wood), Piece(np.array([P(.75, -.02), P(.75, .02), P(.95, .085), P(1.28, .075), P(1.42, 0), P(1.28, -.075), P(.95, -.085), P(1.05, 0, .022), P(1.05, 0, -.022)]), np.array([(i, (i + 1) % 7, 7) for i in range(7)] + [((i + 1) % 7, i, 8) for i in range(7)]), np.array([t('red') * (1.1 if i % 2 else .95) for i in range(14)]))]
    elif kind == 'adze':
        out = [stick(P(-.28), P(.52), .015 * k, wood), slab(P(.52, 0, -.07), (.075 * k, .20 * k, .040 * k), (.42, .43, .44), B)]
    elif kind == 'axe':
        out = [stick(P(-.30), P(.56), .016 * k, wood), slab(P(.50, 0, .02), (.030 * k, .10 * k, .10 * k), (.40, .41, .42), B), Piece(np.array([P(.46, 0, .06), P(.54, 0, .06), P(.62, 0, .16), P(.38, 0, .16)]), np.array([(0, 1, 2), (0, 2, 3)]), np.array([.62, .63, .64]))]
    elif kind in PLANTED:
        foot = np.array([c[0], c[1], 0]) - np.array([ax[0], ax[1], 0]) * c[2]
        high = dict(stick=c[2] / k + .06, crook=1.62, pole=2.25, flag=1.85, ladle=1.15).get(kind, 1.95) * k
        Q = lambda z: foot + ax * z / ax[2]
        out = [stick(Q(.0), Q(high), .015 * k, wood if kind != 'pole' else t('wood') * 1.3, 6)]
        e = Q(high)
        if kind == 'stick':
            out.append(lump(e, .026 * k, wood * .9, n=2, m=6))
        if kind == 'crook':
            out.append(line([e + np.array([.075 * (1 - np.cos(a)), 0, .085 * np.sin(a)]) * k for a in np.linspace(0, 4.4, 9)], .014 * k, wood * 1.1, 5))
        if kind == 'pole':
            out = [stick(Q(.0), Q(high), .030 * k, t('red') * .9, 7)]
        if kind == 'ladle':
            out.append(lathe([(-.05 * k, .035 * k), (.0, .075 * k), (.03 * k, .080 * k)], 8, [(.25, .24, .23), (.30, .29, .27)], at=e))
        if kind == 'flag':
            V = np.array([e, e + np.array([-.02, .20, .02]) * k, e + np.array([.03, .44, -.04]) * k, e + np.array([.0, .46, -.30]) * k, e + np.array([-.03, .22, -.26]) * k, e + np.array([0, 0, -.30]) * k])
            out.append(Piece(V, np.array([(0, 1, 4), (0, 4, 5), (1, 2, 3), (1, 3, 4)]), np.array([t('yellow') * v for v in (1, .92, 1.06, .97)])))
        if kind == 'wind staff':
            S = e + np.array([[0, 0, -.02], [.03, .10, .02], [.05, .22, .00], [.08, .34, -.06], [.09, .44, -.15]]) * k
            up = np.array([0, 0, .035]) * k
            V = np.concatenate([S + up, S - up])
            out.append(Piece(V, np.array([q for i in range(4) for q in ((i, i + 1, 6 + i), (i, 6 + i, 5 + i))]), np.repeat([t('blue') * v for v in (1.1, .92, 1.1, .92)], 2, 0)))
            out += [line([e + np.array([np.cos(a) * .05, np.sin(a) * .05, -.10]) * k for a in np.linspace(0, 2 * np.pi, 7, endpoint=False)], .008 * k, t('rope'), 3, True)]
        if kind == 'cap lantern':
            h = e + np.array([.02, -.20, .03]) * k
            out += [line([e, e + np.array([0, -.08, .07]) * k, h], .010 * k, wood, 5), stick(h, h - [0, 0, .07 * k], .004 * k, wood * .6, 4)]
            m = h - np.array([0, 0, .15]) * k
            lamp = lathe([(-.055 * k, .045 * k), (-.020 * k, .100 * k), (.030 * k, .085 * k), (.075 * k, .035 * k)], 10, [(1., .80, .42), (1., .72, .34), (.86, .50, .22)], at=m)
            out.append(lamp)
            glow.append(m)
    elif kind == 'bucket':
        m = c - np.array([0, 0, .30]) * k
        out = [line([c + np.array([0, np.sin(a) * .13, -.22 + .21 * np.cos(a)]) * k for a in np.linspace(-1.4, 1.4, 7)], .007 * k, (.25, .24, .23), 4), lathe([(-.13 * k, .095 * k), (.10 * k, .130 * k), (.11 * k, .115 * k)], 9, [t('brown') * 1.1, (.10, .09, .085)], at=m), lathe([(-.03 * k, .118 * k), (.0, .122 * k)], 9, [(.30, .29, .28)], at=m)]
    elif kind == 'lidded lamp':
        m = c - np.array([0, 0, .24]) * k
        out = [line([c + np.array([0, np.sin(a) * .07, -.09 + .085 * np.cos(a)]) * k for a in np.linspace(-1.9, 1.9, 7)], .006 * k, t('tin') * .8, 4), *lidded(m, k, t('tin'), False, 1.9)]
        glow.append(m)
    elif kind in ('bone lamp', 'pearl lamp', 'brazier'):
        m = c - np.array([0, 0, .23]) * k
        cup = {'bone lamp': t('bone'), 'pearl lamp': t('pearl'), 'brazier': np.array([.20, .18, .18])}[kind]
        fire = {'bone lamp': (1., .78, .42), 'pearl lamp': (1., .92, .76), 'brazier': (1., .46, .16)}[kind]
        out = [stick(c + np.array([0, y, 0]) * k, m + np.array([0, y * 2.2, .02]) * k, .005 * k, (.35, .30, .24), 4) for y in (-.035, .035)]
        out += [lathe([(-.075 * k, .035 * k), (-.045 * k, .072 * k), (.010 * k, .088 * k)], 9, [cup, cup * 1.04], at=m)]
        out += [lathe([(.005 * k, .058 * k), (.050 * k, .050 * k), (.085 * k, .012 * k)], 7, [fire, np.minimum(1, np.array(fire) * 1.1)], at=m)]
        glow.append(m + [0, 0, .06 * k])
    elif kind == 'bailer':
        out = [stick(c + np.array([0, .06, 0]) * k, c - np.array([0, .16, .02]) * k, .013 * k, wood, 6), lathe([(-.09 * k, .055 * k), (.05 * k, .085 * k), (.055 * k, .070 * k)], 8, [t('straw'), t('wood')], at=c - np.array([0, .23, .02]) * k)]
    elif kind == 'tongs':
        out = [stick(c + np.array([sg * .010, .22, .02]) * k, c + np.array([-sg * .028, -.40, -.16]) * k, .009 * k, (.28, .28, .29), 5) for sg in (-1, 1)]
        out.append(lump(c + np.array([0, -.44, -.17]) * k, .040 * k, (1., .42, .12), n=2, m=5))
        glow.append(c + np.array([0, -.44, -.17]) * k)
    for q in out:
        q.mat = 'flat'
    return out, glow


def yoke(f):
    k, J = f['p']['height'] / 1.76, f['d']['J']
    t = lambda n: np.asarray(OTHER[f'{f["city"]}:{n}'])
    s = np.array([J['upperarm_r'][0][0] * .80, J['upperarm_r'][0][1], J['upperarm_r'][0][2] + .085 * k])
    out = [line([s + np.array([0, y, -.10 * (y / .85) ** 2]) * k for y in np.linspace(-.85, .85, 9)], .019 * k, t('palm'), 6)]
    for y in (-.80, .80):
        e = s + np.array([0, y, -.09]) * k
        b = e - np.array([0, 0, .74]) * k
        out += [stick(e, b + np.array([x, y2, .11]) * k, .005 * k, t('rope'), 3) for x, y2 in ((-.15, 0), (.10, .12), (.10, -.12))]
        out += [lathe([(-.08 * k, .10 * k), (.10 * k, .175 * k), (.11 * k, .16 * k)], 10, [t('mat'), t('palm')], at=b), lathe([(.07 * k, .155 * k), (.17 * k, .075 * k), (.20 * k, .012 * k)], 9, [t('salt'), t('salt')], at=b)]
    return out, dict(c=s + np.array([0, -.40, -.035]) * k, ax=np.array([0, 1., .08]), f1=(.3, 0, 1), n1=(1, 0, -.5), r=.019, pole=(.7, .5, -1))


def swung(s, q, a, bend=.0):
    for b in ('upperarm_', 'lowerarm_', 'hand_'):
        s.A[b + q] = rot((1, 0, 0), a - (bend if b != 'upperarm_' else 0)) @ s.A[b + q]


def feet(s, l, r, k, foot):
    s.leg('l', (.10 * k, -l[0] * k, foot + l[1] * k), (.08, -1, 0), (.10, -1, -.1 - l[2]))
    s.leg('r', (-.10 * k, -r[0] * k, foot + r[1] * k), (-.08, -1, 0), (-.10, -1, -.1 - r[2]))


def posed(f, what='stand', seed=0, load=True):
    p, d = f['p'], f['d']
    k, J = p['height'] / 1.76, d['J']
    rng = np.random.default_rng(seed)
    s = Pose(d, p.get('stoop', 0))
    foot = J['foot_l'][0][2]
    y = J['thigh_l'][0][1]
    props, glow, seat = [], [], None
    o = f['outfit']
    kind = o.get('held') if load else None
    side = rng.uniform(-1, 1)
    look = lambda a, b: s.head(a, b)
    free = {'l', 'r'}
    if what in ('stand', 'talk', 'wave', 'reach', 'give'):
        s.root = np.array([.022 * np.sign(side) * k, 0, -.012 * k])
        s.turn('pelvis', (0, 1, 0), .035 * np.sign(side))
        s.turn('spine_01', (0, 1, 0), -.045 * np.sign(side))
        out = .02 * abs(side)
        s.leg('l', ((.105 + (side < 0) * .035) * k, y - (.04 + (side < 0) * .09) * k, foot), (.12, -1, 0), (.22, -1, -.12))
        s.leg('r', (-(.105 + (side > 0) * .035) * k, y - (.04 + (side > 0) * .09) * k, foot), (-.12, -1, 0), (-.22, -1, -.12))
        look(side * .30, .02)
    if what in ('walk', 'headload', 'windwalk'):
        s.root = np.array([0, 0, -.035 * k])
        feet(s, (.27, .012, -.18), (-.30, .070, .55), k, foot)
        s.turn('spine_01', (1, 0, 0), .05 if what != 'windwalk' else .20)
        look(side * .12, -.02 if what != 'windwalk' else .02)
        swung(s, 'l', .34)
        swung(s, 'r', -.34, .15)
    if what in ('headload',) or what in ('stand', 'walk') and o.get('top load') and load:
        h = d['fr']['top'] + .10 * k
        f0, n0 = handframe(J, 'l')
        s.arm('l', np.array([.175 * k, J['head'][0][1] - .01 * k, h - .075 * k]), fr3((-.15, -.1, 1), (-1, .1, 0)) @ fr3(f0, n0).T, (1, .1, .1), clav=.30)
        free -= {'l'}
        s.rel['neck_01'] = s.rel['head'] = np.eye(3)
    if what == 'run':
        s.root = np.array([0, 0, -.05 * k])
        feet(s, (.36, .06, -.2), (-.42, .24, .9), k, foot)
        s.turn('spine_01', (1, 0, 0), .20)
        swung(s, 'l', .55, .9)
        swung(s, 'r', -.60, .9)
        kind = None if kind != 'flag' else kind
    if what in ('sit', 'mend'):
        seat = .42 * k
        low = d['V'][:13380][(mh.W0[:13380, BI['pelvis']] > .5)][:, 2].min()
        s.root = np.array([0, 0, seat - low - .02 * k])
        s.turn('spine_01', (1, 0, 0), .10 if what == 'sit' else .22)
        for q, sg in (('l', 1), ('r', -1)):
            s.leg(q, (sg * .16 * k, y - (.42 if q == 'l' else .50) * k, foot), (sg * .12, -1, .5), (sg * .25, -1, -.12))
        look(side * .3, .06 if what == 'sit' else .35)
        rig = s.solve()
        for q, sg in (('l', 1), ('r', -1)):
            knee, hip = rig.P['calf_' + q].copy(), rig.P['thigh_' + q].copy()
            t = nrm(knee - hip)
            up = nrm(np.cross(np.cross(t, [0, 0, 1.]), t))
            f0, n0 = handframe(J, q)
            if what == 'sit':
                at = hip + (knee - hip) * .70 + up * .135 * k + np.array([sg * .02 * k, 0, 0])
                s.arm(q, at, fr3(t * .95 - up * .25 + np.array([-sg * .25, 0, 0]), -up) @ fr3(f0, n0).T, (.9, .5, -.3))
            else:
                at = (rig.P['calf_l'] + rig.P['calf_r']) / 2 + np.array([sg * .10, .10, .24 if q == 'l' else .19]) * k
                s.arm(q, at, fr3((-sg * .7, -.7, -.1), (-sg * .3, .1, -1)) @ fr3(f0, n0).T, (.9, .5, -.5))
        free, kind = set(), None
    if what == 'kneel':
        s.root = np.array([0, 0, -.44 * k])
        s.turn('spine_01', (1, 0, 0), .22)
        s.leg('l', (.13 * k, y - .30 * k, foot), (.10, -1, .5), (.15, -1, -.12))
        s.leg('r', (-.12 * k, y + .36 * k, foot + .035 * k), (-.12, -1, -.6), (0, -.35, -1))
        look(0, .22)
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .12, y - .40, .52]) * k, fr3((-sg * .3, -.8, -.45), (-sg * .3, .2, -1)) @ fr3(f0, n0).T, (.8, .5, -.6))
        free, kind = set(), None
    if what == 'squat':
        s.root = np.array([0, .06, -.60]) * k
        s.turn('spine_01', (1, 0, 0), .42)
        s.leg('l', (.17 * k, y - .10 * k, foot + .02 * k), (.45, -1, .3), (.35, -1, -.3))
        s.leg('r', (-.17 * k, y - .10 * k, foot + .02 * k), (-.45, -1, .3), (-.35, -1, -.3))
        look(0, .10)
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .10, y - .52, .26]) * k, fr3((-sg * .2, -.6, -.8), (-sg * .5, .6, -.5)) @ fr3(f0, n0).T, (.8, .5, -.2))
        free, kind = set(), None
    if what == 'work':
        s.root = np.array([0, .08, -.05]) * k
        s.turn('pelvis', (1, 0, 0), .16)
        s.turn('spine_01', (1, 0, 0), .20)
        s.turn('spine_02', (1, 0, 0), .16)
        s.leg('l', (.14 * k, y - .14 * k, foot), (.1, -1, 0), (.2, -1, -.12))
        s.leg('r', (-.14 * k, y + .14 * k, foot), (-.1, -1, 0), (-.3, -1, -.12))
        look(0, .12)
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .13, y - .50, .94 if q == 'l' else .90]) * k, fr3((-sg * .3, -.95, -.15), (0, .1, -1)) @ fr3(f0, n0).T, (.8, .4, -.4))
        free, kind = set(), None
    if what == 'climb':
        s.root = np.array([0, -.05, .30]) * k
        s.leg('l', (.13 * k, y - .22 * k, foot + .62 * k), (.35, -1, .3), (.2, -1, .1))
        s.leg('r', (-.12 * k, y - .20 * k, foot + .12 * k), (-.2, -1, .1), (-.2, -1, .1))
        look(.15, -.42)
        s.hold('r', np.array([-.14, -.34, 2.02]) * k, (0, .1, 1), (.0, -1, .2), (1, 0, 0), .016, pole=(.8, .2, -.7), clav=.25)
        s.hold('l', np.array([-.10, -.33, 1.66]) * k, (0, .1, 1), (.0, -1, .2), (-1, 0, 0), .016, pole=(.8, .3, -.7), clav=.10)
        props = [line([np.array([-.13, -.335 - .02 * (z > 2), z]) * k for z in np.linspace(.1, 3.2, 9)], .016 * k, OTHER[f'{f["city"]}:rope'], 5)]
        free, kind = set(), None
    if what == 'haul':
        for b, a in (('spine_01', -.10), ('spine_02', -.07), ('spine_03', -.03)):
            s.turn(b, (1, 0, 0), a)
        s.root = np.array([0, .10, -.09]) * k
        look(-.05, -.12)
        s.leg('l', (.15 * k, -.30 * k, foot), (.1, -1, 0), (.15, -1, -.12))
        s.leg('r', (-.17 * k, .26 * k, foot), (-.25, -1, 0), (-.5, -1, -.12))
        ax = nrm(np.array([.02, -.50, .86]))
        c0 = np.array([.0, -.34, 1.18]) * k
        f1 = np.array([0, -.86, -.50])
        s.hold('r', c0, ax, f1 + np.array([.35, 0, 0]), (1, .3, 0), .016, pole=(.8, .5, -.6))
        s.hold('l', c0 + ax * .20 * k, ax, f1 + np.array([-.35, 0, 0]), (-1, .3, 0), .016, pole=(.8, .4, -.8), clav=.10)
        rope = OTHER[f'{f["city"]}:rope']
        props = [line([c0 + ax * 1.6 * k, c0 + ax * .5 * k, c0 - ax * .28 * k, np.array([.03, -.12, .45]) * k, np.array([.05, -.10, .03]) * k], .016 * k, rope, 5)]
        free, kind = set(), None
    if what == 'floor':
        s.root = np.array([0, 0, .10 * k - J['thigh_l'][0][2]])
        s.turn('spine_01', (1, 0, 0), .12)
        s.leg('l', (-.14 * k, y - .34 * k, foot * .8), (1., -.55, .55), (-.8, -.5, -.3))
        s.leg('r', (.14 * k, y - .24 * k, foot * .8), (-1., -.55, .55), (.8, -.5, -.3))
        look(side * .3, .05)
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .22, y - .24, .22]) * k, fr3((-sg * .4, -.8, -.2), (0, .1, -1)) @ fr3(f0, n0).T, (.9, .5, -.4))
        free, kind = set(), None
    if kind == 'yoke':
        more, g = yoke(f)
        s.hold('r', g['c'], g['ax'], g['f1'], g['n1'], g['r'] * k, pole=g['pole'])
        props += more
        free -= {'r'}
    elif kind and what in ('stand', 'walk', 'talk', 'windwalk', 'wave', 'run'):
        g = grip(f, kind)
        s.hold('r', g['c'], g['ax'], g['f1'], g['n1'], g['r'] * k, pole=g['pole'])
        more, glow = held_piece(f, kind, g)
        props += more
        free -= {'r'}
    if what == 'wave':
        f0, n0 = handframe(J, 'l')
        S = J['upperarm_l'][0]
        s.arm('l', S + np.array([.24, -.10, .44]) * k, fr3((.2, -.05, 1), (-.05, -1, 0)) @ fr3(f0, n0).T, (.95, .15, -.6), clav=.32)
    if what == 'talk':
        f0, n0 = handframe(J, 'l')
        s.arm('l', np.array([.25, -.36, 1.12]) * k, fr3((.1, -1, .25), (-.5, 0, 1)) @ fr3(f0, n0).T, (.8, .6, -.9))
    if what == 'reach':
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .14, -.30, 1.86]) * k, fr3((0, -.2, 1), (-sg * .4, -1, 0)) @ fr3(f0, n0).T, (.9, .2, -.4), clav=.3)
        look(0, -.25)
    if what == 'give':
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .11, -.42, 1.04]) * k, fr3((-sg * .3, -.9, .1), (-sg * .5, .1, .9)) @ fr3(f0, n0).T, (.8, .6, -.8))
    return s, props, glow, seat


def seated_share(rig):
    up = max(nrm(rig.P['calf_' + q] - rig.P['thigh_' + q])[2] for q in 'lr')
    return float(np.clip((up + .85) / .6, 0, 1))


def laid(f, what='stand', seed=0, smile=.25, wind=0., load=True, stool=True, looks=None):
    s, props, glow, seat = posed(f, what, seed, load)
    rig = s.solve()
    look = dict(looks or {}, Smile=smile, Seated=seated_share(rig), Blown=wind)
    if load or 'load' not in f['parts']:
        g = f
    else:
        g = dict(f, parts={a: q for a, q in f['parts'].items() if a != 'load'})
    items = s.dress(g, look, 'hat' in f['parts'])
    low = min(X[:, 2].min() for a, q, X, N in items if a in ('skin', 'feet', 'soles')) if what not in ('climb', 'floor') else 0
    items = [(a, q, X - [0, 0, low], N) for a, q, X, N in items]
    for a, q, X, N in items:
        if a == 'lamp':
            on = np.abs(q.C - FLAME).max(1) < 1e-6
            glow = [*glow, X[q.F[on]].reshape(-1, 3).mean(0) + [0, 0, low]]
    for q in props:
        righted(q)
        items.append(('held', q, q.V - [0, 0, low], np.repeat(group_normals(q.V, q.F, np.arange(len(q.F)))[:, None], 3, 1)))
    if seat and stool:
        y = f['d']['J']['thigh_l'][0][1]
        q = lathe([(0, .15), (seat - .03, .17), (seat, .19)], 9, [(.45, .35, .25), (.55, .43, .30)], at=(0, y + .05, 0))
        items.append(('stool', q, q.V, np.repeat(group_normals(q.V, q.F, np.arange(len(q.F)))[:, None], 3, 1)))
    return items, [g_ - [0, 0, low] for g_ in glow], s


def placed(items, at=(0, 0, 0), turn=0.):
    Q3 = rot((0, 0, 1), turn)
    return [(a, q, X @ Q3.T + np.array(at, float), N @ Q3.T) for a, q, X, N in items]
