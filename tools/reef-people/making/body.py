# The body of the people of the reef, made from our own figure (MakeHuman's free person, CC0, as docs/design/studies/149-figures makes ours) by sums: the arms laid out as our people's are, hands and feet grown long and spread, a longer neck, eyes for the dusk, a low nose, ears gone to a fin's root. Coordinates are the walk page's: x to the right, y up, z ahead, metres.
import os, sys
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
FIGURES = os.path.join(HERE, '../../../docs/design/studies/149-figures')
sys.path.append(os.path.join(FIGURES, 'second/making'))
sys.path.append(os.path.join(FIGURES, 'people/making'))
import mh
from geo import tris, smooth

N = 13380
BODY = [f for f, g in zip(mh.F0, mh.G0) if g == 'body']
TRIANGLES = tris(BODY)[:, [0, 2, 1]]
U = 'expression/units/african/'
BONES = ['Root', 'Hips', 'LeftUpperLeg', 'LeftLowerLeg', 'LeftFoot', 'LeftToes', 'RightUpperLeg', 'RightLowerLeg', 'RightFoot', 'RightToes', 'Spine', 'Chest', 'UpperChest', 'LeftShoulder', 'RightShoulder',
         'LeftUpperArm', 'LeftLowerArm', 'LeftHand', 'RightUpperArm', 'RightLowerArm', 'RightHand', 'Neck', 'Head', 'LeftFingers', 'LeftTips', 'RightFingers', 'RightTips']
PARENTS = [-1, 0, 1, 2, 3, 4, 1, 6, 7, 8, 1, 10, 11, 12, 12, 13, 15, 16, 14, 18, 19, 12, 21, 17, 23, 20, 25]
FINGERS = ['index', 'middle', 'ring', 'pinky']
OF = {'Root': 1, 'pelvis': 1, 'spine_01': 10, 'spine_02': 11, 'spine_03': 12, 'neck_01': 21, 'head': 22}
for side, first in (('l', 0), ('r', 1)):
    OF.update({f'thigh_{side}': 2 + 4 * first, f'calf_{side}': 3 + 4 * first, f'foot_{side}': 4 + 4 * first, f'ball_{side}': 5 + 4 * first, f'clavicle_{side}': 13 + first,
               f'upperarm_{side}': 15 + 3 * first, f'lowerarm_{side}': 16 + 3 * first, f'hand_{side}': 17 + 3 * first})
    for f in FINGERS:
        OF.update({f'{f}_01_{side}': 23 + 2 * first, f'{f}_02_{side}': 24 + 2 * first, f'{f}_03_{side}': 24 + 2 * first})
    OF.update({f'thumb_0{k}_{side}': 17 + 3 * first for k in (1, 2, 3)})


def unit(v):
    return v / max(np.linalg.norm(v), 1e-12)


def swing(a, b):
    a, b = unit(a), unit(b)
    v, c = np.cross(a, b), a @ b
    K = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]])
    return np.eye(3) + K + K @ K / (1 + c)


def framed(along, across):
    x = unit(along)
    z = unit(across - (across @ x) * x)
    return np.stack([x, np.cross(z, x), z])


def turn(axis, angle):
    a = unit(np.asarray(axis, float))
    K = np.array([[0, -a[2], a[1]], [a[2], 0, -a[0]], [-a[1], a[0], 0]])
    return np.eye(3) + np.sin(angle) * K + (1 - np.cos(angle)) * K @ K


def ours(V):
    return V * [-.1, .1, .1]


def mask(*paths):
    m = np.zeros(len(mh.V0))
    for p in paths:
        i, d = mh.target(p)
        l = np.linalg.norm(d, axis=1)
        m[i] = np.maximum(m[i], l / l.max())
    return m


EARS = np.maximum(mask('ears/l-ear-wing-incr'), mask('ears/r-ear-wing-incr'))[:N] > .06
NOSE = mask('nose/nose-volume-incr')[:N]
LIPS = mask('mouth/mouth-lowerlip-volume-incr', 'mouth/mouth-upperlip-volume-incr')[:N]


def swollen(V, middle, radius, by, share=(1, 1, 1)):
    d = (V - middle) / np.array(share)
    r = np.linalg.norm(d, axis=1)
    k = 1 - smooth(0, radius, r)
    return middle + (V - middle) * (1 + (by - 1) * k)[:, None]


class Body:
    pass


def person(p):
    ages = p.get('age', {'young': 1.})
    child = ages.get('child', 0) + ages.get('baby', 0) > .4
    details = {'eyes/*-eye-scale-incr': 1., 'eyes/*-eye-height2-incr': 1., 'eyes/*-eye-height1-incr': .8, 'eyes/*-eye-height3-incr': .8, U + 'eye-#-opened-up': .8, 'eyebrows/eyebrows-trans-up': .8, 'nose/nose-volume-decr': 1., 'eyes/*-eye-trans-out': 1., 'mouth/mouth-scale-horiz-incr': .7, 'head/head-fat-decr': .2, 'cheek/*-cheek-bones-incr': .5, 'nose/nose-scale-depth-decr': 1., 'nose/nose-width1-decr': .4, 'nose/nose-hump-decr': .8, 'nose/nose-point-width-decr': .8,
               'forehead/forehead-trans-backward': .5, 'head/head-back-scale-depth-incr': .25, 'ears/*-ear-scale-decr': 1.}
    for k, w in p.get('details', {}).items():
        details[k] = details.get(k, 0) + w
    V = mh.person(p['sex'], race=p.get('race', (.35, .4, .25)), age=ages, muscle=p.get('muscle', .55), weight=p.get('weight', .4), details=details)
    shapes = {'': V}
    for name, targets in {'open': {U + 'mouth-open': .9, U + 'mouth-part-later': .3}, 'brow': {U + 'eyebrows-#-inner-up': 1.8, U + 'eyebrows-#-up': 1.5, U + 'eye-#-opened-up': .5, U + 'mouth-corner-puller': 1.1, U + 'mouth-elevation': .5, 'mouth/mouth-angles-up': .8, 'cheek/*-cheek-trans-up': .8},
                          'smile': {U + 'mouth-corner-puller': .8, U + 'mouth-elevation': .3, 'cheek/*-cheek-trans-up': .5}}.items():
        X = V.copy()
        mh.apply(X, targets)
        shapes[name] = X
    J = {b: (ours(h), ours(t)) for b, (h, t) in mh.joints(V).items()}
    eyes = []
    for s in 'lr':
        e = ours(V[mh.GV[f'helper-{s}-eye']])
        eyes.append(((e.min(0) + e.max(0)) / 2, (e.max(0) - e.min(0)).max() / 2))
    X = {k: ours(v[:N]) for k, v in shapes.items()}
    W = mh.W0[:N]
    lifts = p.get('smile', .5)
    X[''] = X[''] + (X['smile'] - X['']) * lifts
    for k in ('open', 'brow'):
        X[k] = X[k] + (X['smile'] - ours(shapes[''][:N])) * lifts
    base = X['']

    def head(P):
        P = P.copy()
        for (c, r), x in zip(eyes, (1, -1)):
            P = swollen(P, c, r * 3.1, p.get('eyes', 1.7), (1, .95, 1))
        side = np.abs(P[:, 0]) > .02
        skull = np.array([0, eyes[0][0][1] + .045, J['head'][0][2] + .012])
        for x in (1, -1):
            at = EARS & (P[:, 0] * x > 0) & side
            foot = P[at]
            m = np.median(foot, 0)
            inner = np.array([x * np.percentile(np.abs(foot[:, 0]), 12), m[1], m[2]])
            P[at] = inner + (foot - inner) * [.12, .55, .5]
        flat = p.get('nose', .72)
        front = base[NOSE > .5][:, 2]
        back = np.percentile(front, 15)
        P[:, 2] -= np.clip(P[:, 2] - back, 0, None) * smooth(.02, .5, NOSE) * flat
        far = np.clip((skull[2] - P[:, 2]) / .1, 0, 1) * np.clip((P[:, 1] - skull[1] + .06) / .08, 0, 1) * W[:, mh.BN.index('head')]
        P[:, 2] -= far * p.get('skull', .012)
        P[:, 1] += far * p.get('skull', .012) * .3
        return P

    moved = {k: head(X[k]) for k in ('', 'open', 'brow')}
    A = {b: np.eye(3) for b in mh.BN}
    at = {b: J[b][0].copy() for b in mh.BN}
    stretch, tips = {b: np.eye(3) for b in mh.BN}, {}
    long, wide = p.get('hand', 1.5), p.get('palm', 1.18)
    foot, toes = p.get('foot', 1.35), p.get('toes', 2.5)
    limbs = p.get('limb', 1.)
    for s, x in (('l', -1), ('r', 1)):
        out = np.array([x, 0, 0.])
        up, low, hand = J[f'upperarm_{s}'][0], J[f'lowerarm_{s}'][0], J[f'hand_{s}'][0]
        knuckle = {f: J[f'{f}_01_{s}'][0] for f in FINGERS}
        across = knuckle['index'] - knuckle['pinky']
        F = framed(np.mean(list(knuckle.values()), 0) - hand, across)
        T = framed(out, np.array([0, 0, 1.]))
        A[f'upperarm_{s}'] = swing(low - up, out)
        A[f'hand_{s}'] = T.T @ F
        bent = swing(hand - low, out)
        rest = A[f'hand_{s}'] @ bent.T
        twist = np.arctan2(rest[2, 1] - rest[1, 2], rest[1, 1] + rest[2, 2])
        A[f'lowerarm_{s}'] = turn([1, 0, 0], twist * .45) @ bent
        stretch[f'upperarm_{s}'] = np.eye(3) + (limbs - 1) * np.outer(unit(low - up), unit(low - up))
        stretch[f'lowerarm_{s}'] = np.eye(3) + (limbs * 1.03 - 1) * np.outer(unit(hand - low), unit(hand - low))
        stretch[f'hand_{s}'] = np.linalg.inv(F) @ np.diag([1.12, 1.0, wide]) @ F
        at[f'lowerarm_{s}'] = at[f'upperarm_{s}'] + A[f'upperarm_{s}'] @ stretch[f'upperarm_{s}'] @ (low - up)
        at[f'hand_{s}'] = at[f'lowerarm_{s}'] + A[f'lowerarm_{s}'] @ stretch[f'lowerarm_{s}'] @ (hand - low)
        fans = {'index': 13, 'middle': 2, 'ring': -10, 'pinky': -24}
        shares = {'index': 1., 'middle': 1.04, 'ring': 1.04, 'pinky': 1.12}
        for f in FINGERS:
            a = np.radians(fans[f] * p.get('fan', 1.))
            way = np.array([x * np.cos(a), 0, np.sin(a)])
            here = at[f'hand_{s}'] + A[f'hand_{s}'] @ stretch[f'hand_{s}'] @ (knuckle[f] - hand)
            for k in (1, 2, 3):
                b = f'{f}_0{k}_{s}'
                h, t = J[b]
                d = unit((J[f'{f}_0{k + 1}_{s}'][0] if k < 3 else t) - h)
                A[b] = swing(A[f'hand_{s}'] @ d, way) @ A[f'hand_{s}']
                stretch[b] = np.eye(3) + (long * shares[f] - 1) * np.outer(d, d)
                at[b] = here
                here = here + A[b] @ stretch[b] @ ((J[f'{f}_0{k + 1}_{s}'][0] if k < 3 else t) - h)
            tips[f'{f}_04_{s}'] = here
        here = at[f'hand_{s}'] + A[f'hand_{s}'] @ stretch[f'hand_{s}'] @ (J[f'thumb_01_{s}'][0] - hand)
        for k in (1, 2, 3):
            b = f'thumb_0{k}_{s}'
            h, t = J[b]
            e = J[f'thumb_0{k + 1}_{s}'][0] if k < 3 else t
            d = unit(e - h)
            a = np.radians(56 - 6 * k)
            A[b] = swing(A[f'hand_{s}'] @ d, np.array([x * np.cos(a), -.18, np.sin(a)])) @ A[f'hand_{s}']
            stretch[b] = np.eye(3) + (long * .92 - 1) * np.outer(d, d)
            at[b] = here
            here = here + A[b] @ stretch[b] @ (e - h)
        tips[f'thumb_04_{s}'] = here
        thigh, calf, ankle, ball = (J[f'{b}_{s}'][0] for b in ('thigh', 'calf', 'foot', 'ball'))
        A[f'thigh_{s}'] = swing(calf - thigh, np.array([-x * .008 - x * .0, -.404, .02]))
        A[f'calf_{s}'] = swing(ankle - calf, np.array([-x * .014, -.454, -.03]))
        stretch[f'thigh_{s}'] = np.eye(3) + (limbs - 1) * np.outer(unit(calf - thigh), unit(calf - thigh))
        stretch[f'calf_{s}'] = np.eye(3) + (limbs * 1.03 - 1) * np.outer(unit(ankle - calf), unit(ankle - calf))
        at[f'calf_{s}'] = at[f'thigh_{s}'] + A[f'thigh_{s}'] @ stretch[f'thigh_{s}'] @ (calf - thigh)
        at[f'foot_{s}'] = at[f'calf_{s}'] + A[f'calf_{s}'] @ stretch[f'calf_{s}'] @ (ankle - calf)
        way = J[f'ball_{s}'][1] - ankle
        A[f'foot_{s}'] = A[f'ball_{s}'] = turn([0, 1, 0], np.arctan2(x * .06, 1) - np.arctan2(way[0], way[2]))
        stretch[f'foot_{s}'] = np.diag([1.06, 1, foot])
        stretch[f'ball_{s}'] = np.diag([1.06, .92, toes])
        at[f'ball_{s}'] = at[f'foot_{s}'] + A[f'foot_{s}'] @ stretch[f'foot_{s}'] @ (ball - ankle)
    w = W / W.sum(1, keepdims=True)

    def laid(P):
        out = np.zeros_like(P)
        for j, b in enumerate(mh.BN):
            k = w[:, j]
            on = k > 0
            out[on] += k[on, None] * ((P[on] - J[b][0]) @ (A[b] @ stretch[b]).T + at[b])
        return out

    V = {k: laid(v) for k, v in moved.items()}
    for s, x in (('l', -1), ('r', 1)):
        ankle, ball = at[f'foot_{s}'], at[f'ball_{s}']
        on = W[:, [mh.BN.index(f'foot_{s}'), mh.BN.index(f'ball_{s}')]].sum(1)
        for P in V.values():
            t = np.clip((P[:, 2] - ankle[2]) / max(P[on > .5][:, 2].max() - ankle[2], .01), 0, 1)
            P[:, 0] = np.where(on > 0, P[:, 0] + (P[:, 0] - ankle[0]) * smooth(.25, 1, t) * (p.get('spread', 1.85) - 1) * on, P[:, 0])
            P[:, 1] = np.where(on > 0, P[:, 1] - (P[:, 1] - ball[1] + .01) * smooth(.55, 1, t) * .35 * on, P[:, 1])
    neck, nape = at['neck_01'].copy(), at['head'].copy()
    grows = p.get('neck', 1.16) - 1
    tall = nape[1] - neck[1]
    for P in V.values():
        k = np.clip((P[:, 1] - neck[1]) / tall, 0, 1) * (W[:, mh.BN.index('neck_01')] + W[:, mh.BN.index('head')])
        P[:, 1] += k * tall * grows
    at['head'][1] += tall * grows
    at.update(tips)
    size = p.get('head', 1.05)
    onhead = W[:, mh.BN.index('head')]
    for P in V.values():
        P += (P - at['head']) * (size - 1) * onhead[:, None]
    eyes = [((c + np.array([0, tall * grows, 0]) - at['head']) * size + at['head'], r * p.get('eyes', 1.7) * size) for c, r in eyes]
    floor, top = V[''][:, 1].min(), V[''][:, 1].max()
    k = p['height'] / (top - floor)
    out = Body()
    lay = lambda P: (P - [0, floor, 0]) * k
    out.V = lay(V[''])
    out.open, out.brow = (lay(V[n]) - out.V for n in ('open', 'brow'))
    out.eyes = [(lay(c), r * k) for c, r in eyes]
    out.joint = {b: lay(v) for b, v in at.items()}
    out.scale, out.child, out.height = k, child, p['height']
    j = np.zeros((len(BONES), 3))
    for b, v in out.joint.items():
        if b not in ('Root',) and not b.startswith(('index', 'ring', 'pinky', 'thumb', 'middle')):
            j[OF[b]] = v
    for first, s in enumerate('lr'):
        j[23 + 2 * first] = np.mean([out.joint[f'{f}_01_{s}'] for f in FINGERS], 0)
        j[24 + 2 * first] = np.mean([out.joint[f'{f}_02_{s}'] for f in FINGERS], 0)
    j[0] = [0, .008, .002]
    out.joints = j
    S = np.zeros((N, len(BONES)))
    for i, b in enumerate(mh.BN):
        S[:, OF[b]] += w[:, i]
    out.W = S
    out.fine = w
    out.p = p
    return out


def two(W):
    i = np.argsort(-W, axis=1)[:, :2]
    a = np.take_along_axis(W, i, 1)
    return i[:, 0], i[:, 1], a[:, 0] / np.maximum(a.sum(1), 1e-9)


def normals(V, T):
    n = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]])
    out = np.zeros_like(V)
    for k in range(3):
        np.add.at(out, T[:, k], n)
    return out / np.maximum(np.linalg.norm(out, axis=1, keepdims=True), 1e-12)
