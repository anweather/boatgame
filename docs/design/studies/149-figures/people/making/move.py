# How a move is made: key poses on the 53 bones, eased from one to the next, with the hand and head trailing behind; and how one body's move is played by another.
import numpy as np
from pose import *
from models import t_pose

RATE = 20
SIDES = ('l', 'r')
sign = lambda q: 1 if q == 'l' else -1
FIN = [f'{g}_0{i}' for g in ('thumb', *FINGERS) for i in (1, 2, 3)]
ARMS = ['clavicle', 'upperarm', 'lowerarm', 'hand'] + FIN


def quats(R_):
    R_ = np.asarray(R_, float)
    m = R_.reshape(-1, 3, 3)
    d = np.stack([m[:, 0, 0], m[:, 1, 1], m[:, 2, 2], m[:, 0, 0] + m[:, 1, 1] + m[:, 2, 2]], 1)
    c = d.argmax(1)
    q = np.empty((len(m), 4))
    for i in range(3):
        w = c == i
        j, k = (i + 1) % 3, (i + 2) % 3
        a = m[w]
        q[w, i] = 1 - d[w, 3] + 2 * a[:, i, i]
        q[w, j] = a[:, j, i] + a[:, i, j]
        q[w, k] = a[:, k, i] + a[:, i, k]
        q[w, 3] = a[:, k, j] - a[:, j, k]
    w = c == 3
    a = m[w]
    q[w] = np.c_[a[:, 2, 1] - a[:, 1, 2], a[:, 0, 2] - a[:, 2, 0], a[:, 1, 0] - a[:, 0, 1], 1 + d[w, 3]]
    return (q / np.linalg.norm(q, axis=1, keepdims=True)).reshape(*R_.shape[:-2], 4)


def mats(q):
    q = q / np.linalg.norm(q, axis=-1, keepdims=True)
    x, y, z, w = np.moveaxis(q, -1, 0)
    return np.stack([1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w),
                     2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)], -1).reshape(*q.shape[:-1], 3, 3)


def steady(q):
    q = q.copy()
    for i in range(1, len(q)):
        q[i] *= np.where((q[i] * q[i - 1]).sum(-1, keepdims=True) < 0, -1, 1)
    return q


def eased(ts, vs, t):
    ts, vs, t = np.asarray(ts, float), np.asarray(vs, float), np.asarray(t, float)
    if len(ts) == 1:
        return np.repeat(vs[:1], len(t), 0)
    h = np.diff(ts).reshape(-1, *[1] * (vs.ndim - 1))
    d = np.diff(vs, axis=0) / h
    m = np.zeros_like(vs)
    if len(ts) > 2:
        a, b = d[:-1], d[1:]
        w1, w2 = 2 * h[1:] + h[:-1], h[1:] + 2 * h[:-1]
        with np.errstate(divide='ignore', invalid='ignore'):
            m[1:-1] = np.where(a * b > 0, (w1 + w2) / (w1 / a + w2 / b), 0)
    i = np.clip(np.searchsorted(ts, t, 'right') - 1, 0, len(ts) - 2)
    s = [1] * (vs.ndim - 1)
    u = np.clip((t - ts[i]) / (ts[i + 1] - ts[i]), 0, 1).reshape(-1, *s)
    H_ = (ts[i + 1] - ts[i]).reshape(-1, *s)
    return vs[i] * (1 + 2 * u) * (1 - u) ** 2 + vs[i + 1] * u * u * (3 - 2 * u) + H_ * (m[i] * u * (1 - u) ** 2 - m[i + 1] * u * u * (1 - u))


def trailing(x, dt, speed, damp, loop):
    y = np.empty_like(x)
    p, v = x[0].copy(), np.zeros_like(x[0])
    n = 4
    for turn in range(3 if loop else 1):
        for i in range(len(x)):
            for _ in range(n if i or turn else 0):
                v = v + (speed * speed * (x[i] - p) - 2 * damp * speed * v) * dt / n
                p = p + v * dt / n
            y[i] = p
    return y


HANDS_ = {
    'rest': ((.44, .56, .36), -.45, .50), 'restl': ((.56, .70, .42), -.55, .62), 'flat': ((.06, .06, .04), 0, 0), 'spread': ((.05, .08, .06), 1, -.1), 'cup': ((.42, .42, .28), .1, .35), 'soft': ((.16, .26, .2), .25, .05),
    'fist': ((1.35, 1.45, .8), 0, .75), 'curl': ((.75, .85, .45), 0, .4), 'claw': ((.4, .75, .5), .5, .2), 'thumb': ((1.35, 1.45, .8), 0, -.25),
}


class Body:
    def __init__(s, f):
        s.f, s.d, s.p = f, f['d'], f['p']
        J = s.J = s.d['J']
        s.k = s.p['height'] / 1.76
        s.T = t_pose(J).R
        s.stoop = s.p.get('stoop', 0)
        A, rel = B.relaxed(J)
        rig = B.Rig(J).solve(A, rel)
        s.local = {b: (rig.R[mh.PAR[b]].T if mh.PAR[b] else np.eye(3)) @ rig.R[b] for b in B.ORD}
        s.foot = {q: rig.P['foot_' + q].copy() for q in SIDES}
        s.footR = {q: rig.R['foot_' + q].copy() for q in SIDES}
        s.hipz = (J['thigh_l'][0][2] + J['thigh_r'][0][2]) / 2
        s.len = {q: (np.linalg.norm(dirs(J, 'upperarm_' + q, 'lowerarm_' + q)), np.linalg.norm(dirs(J, 'lowerarm_' + q, 'hand_' + q))) for q in SIDES}
        V, fr = s.d['V'], s.d['fr']
        e, r = fr['e'], fr['eyes'][0][1]
        lip = V[LIPS > .3].mean(0)
        ear = V[EAR][V[EAR][:, 0] > 0].mean(0)
        body = V[:13380]
        near = body[(np.abs(body[:, 2] - J['spine_03'][0][2] - .06 * s.k) < .03) & (np.abs(body[:, 0]) < .10 * s.k)]
        belly = body[(np.abs(body[:, 2] - J['spine_01'][0][2] - .06 * s.k) < .03) & (np.abs(body[:, 0]) < .10 * s.k)]
        s.marks = dict(eye=('head', e + [0, -r, 0]), mouth=('head', np.array([0, V[LIPS > .3][:, 1].min(), lip[2]])), ear=('head', ear), brow=('head', e + [0, -r * 1.2, r * 2.2]), chest=('spine_03', np.array([0, near[:, 1].min(), J['spine_03'][0][2] + .06 * s.k])),
                       belly=('spine_01', np.array([0, belly[:, 1].min(), J['spine_01'][0][2] + .06 * s.k])), crown=('head', np.array([0, e[1] + .09, fr['top']])))
        s.grips = {}

    def shape(s, name, q):
        key = (str(name), q)
        if key in s.grips:
            return s.grips[key]
        J = s.J
        f0, n0 = handframe(J, q)
        ax = np.cross(f0, n0)
        out = {}
        if isinstance(name, tuple) and name[0] == 'grip':
            c = Pose(s.d)
            c.hold(q, np.array([sign(q) * .15, -.35, 1.0]) * s.k, (1, 0, 0), (0, -1, 0), (0, 0, -1), name[1] * s.k)
            R_ = c.solve().R
            for b in FIN:
                out[b] = R_[mh.PAR[f'{b}_{q}']].T @ R_[f'{b}_{q}']
        else:
            how = 'restl' if name == 'rest' and q == 'l' else name
            base = {'point': 'fist', 'two': 'fist', 'chin': 'curl'}.get(how, how)
            c, spread, thumb = HANDS_[base]
            for i, g in enumerate(FINGERS):
                cc = c
                if (how == 'point' and i == 0) or (how == 'two' and i < 2):
                    cc = (.03, .04, .03)
                more = 1 + (.13 * i if base in ('rest', 'restl', 'soft') else 0)
                for j in (1, 2, 3):
                    out[f'{g}_0{j}'] = rot(ax, cc[j - 1] * more)
                out[f'{g}_01'] = rot(n0, (.14, .04, -.06, -.17)[i] * -spread * sign(q) * -1) @ out[f'{g}_01'] if spread else out[f'{g}_01']
            side = nrm(J[f'index_01_{q}'][0] - J[f'pinky_01_{q}'][0])
            out['thumb_01'] = rot(ax, thumb * .35) @ rot(np.cross(side, f0), thumb * (.95 if base in ('rest', 'restl', 'fist') else .55))
            out['thumb_02'] = rot(ax, .10 + thumb * .55)
            out['thumb_03'] = rot(ax, .05 + thumb * .75)
        s.grips[key] = out
        return out


def A(at=(0, 0, 0), f=None, n=None, hand='rest', of='shoulder', touch='wrist', pole=(.75, -.7, -.55), lift=0., gap=.0):
    return dict(at=at, f=f, n=n, hand=hand, of=of, touch=touch, pole=pole, lift=lift, gap=gap)


REST = 'rest'


def outward(v, q):
    return np.array([sign(q) * v[0], -v[1], v[2]], float)


def reach(b, s, q, a):
    J = s.J
    s.rel['clavicle_' + q] = rot((0, 1, 0), -sign(q) * a['lift'])
    rig = s.solve()
    of = a['of']
    if of == 'world':
        anchor, Q = np.zeros(3), np.eye(3)
    elif of == 'shoulder':
        anchor, Q = rig.P['upperarm_' + q], rig.R['spine_03']
    elif of == 'other':
        o = 'r' if q == 'l' else 'l'
        anchor, Q = rig.P['upperarm_' + o] + np.array([0, 0, .045 * b.k]), rig.R['spine_03']
    elif of == 'hip':
        anchor, Q = rig.P['thigh_' + q], rig.R['pelvis']
    elif of == 'knee':
        anchor, Q = rig.P['calf_' + q], np.eye(3)
    else:
        bone, p = b.marks[of]
        if of == 'ear':
            p = p * [sign(q), 1, 1]
        anchor, Q = rig.at(bone, p), rig.R[bone]
    goal = anchor + Q @ (outward(a['at'], q) * b.k)
    f0, n0 = handframe(J, q)
    turn = None
    hd = J['hand_' + q][0]
    if a['f'] is not None:
        turn = Q @ fr3(outward(a['f'], q), outward(a['n'], q)) @ fr3(f0, n0).T
        if a['touch'] != 'wrist':
            kn = np.mean([J[f'{g}_01_{q}'][0] for g in FINGERS], 0)
            p = {'palm': kn - f0 * .025 * b.k + n0 * .022 * b.k, 'tips': J['middle_03_' + q][1] + n0 * .004, 'index': J['index_03_' + q][1], 'knuckle': kn}[a['touch']]
            if isinstance(a['hand'], tuple):
                r = a['hand'][1] * b.k
                fat = .0118 * s.k * (.9 if s.k < .8 else 1)
                dev = max((J[f'{g}_01_{q}'][0] - kn) @ n0 for g in FINGERS)
                p = kn + n0 * (r + fat * 1.6 + dev * .85)
            goal = goal - turn @ (p - hd)
    pole = outward(a['pole'], q)
    for w in ('upperarm_', 'lowerarm_', 'hand_'):
        s.A.pop(w + q, None)
    s.arm(q, goal, turn, (sign(q) * pole[0], pole[1], pole[2]), 0)
    s.rel['clavicle_' + q] = rot((0, 1, 0), -sign(q) * a['lift'])
    rig = s.solve()
    R_ = rig.R
    s.over = (rig.P['hand_' + q][2] - rig.P['upperarm_' + q][2]) / b.k
    return {w: R_[mh.PAR[f'{w}_{q}']].T @ R_[f'{w}_{q}'] for w in ('clavicle', 'upperarm', 'lowerarm', 'hand')}


PLAIN = dict(x=0., y=0., z=0., yaw=0., tip=0., roll=0., bend=0., side=0., twist=0., look=0., nod=0., tilt=0., breath=0.,
             lx=0., ly=0., lz=0., lt=0., lp=0., rx=0., ry=0., rz=0., rt=0., rp=0., kl=.1, kr=.1)
EASE = dict(x=-.022, roll=.035, side=-.050, ly=.055, lx=.035, lt=.14, rt=.05, tilt=.012, twist=.03, kl=.25)
BETWEEN = A((.09, .24, -.15), (-.1, 1, .30), (-.75, .1, -.65), 'soft', pole=(.6, -.7, -1))
SLOW = dict(look=(22, .75), nod=(24, .7), tilt=(16, .75), twist=(16, .85), side=(14, .85), bend=(16, .85))
TRAIL = dict(clavicle=(26, .9), upperarm=(30, .85), lowerarm=(26, .75), hand=(20, .62))


def torso(b, s, v):
    k = b.k
    s.root = np.array([v['x'], -v['y'], v['z'] - .010]) * k
    o = b.stoop * .8
    hips = rot((0, 0, 1), v['yaw']) @ rot((0, 1, 0), v['roll']) @ rot((1, 0, 0), v['tip'])
    s.rel['pelvis'] = hips
    for i, (w, h) in enumerate(((.30, .10), (.35, .14), (.35, .16))):
        s.rel[f'spine_0{i + 1}'] = rot((0, 0, 1), v['twist'] * w) @ rot((0, 1, 0), v['side'] * w) @ rot((1, 0, 0), v['bend'] * w + h * o + (-.022 * v['breath'] if i == 1 else .008 * v['breath'] if i == 2 else 0))
    s.rel['neck_01'] = rot((0, 0, 1), v['look'] * .4) @ rot((0, 1, 0), v['tilt'] * .35) @ rot((1, 0, 0), v['nod'] * .40 + .06 * o)
    s.rel['head'] = rot((0, 0, 1), v['look'] * .6) @ rot((0, 1, 0), v['tilt'] * .65) @ rot((1, 0, 0), v['nod'] * .60 - .34 * o)


def stepping(b, s, v):
    for q in SIDES:
        at = b.foot[q] + outward((v[q + 'x'], v[q + 'y'], v[q + 'z']), q) * b.k
        s.leg(q, at, (sign(q) * v['k' + q], -1, 0))
        s.A['foot_' + q] = rot((0, 0, 1), sign(q) * v[q + 't']) @ rot((1, 0, 0), v[q + 'p']) @ b.footR[q]


class Move:
    def __init__(s, name, seconds, keys=(), loop=False, each=None, hands=None, face=None, props=None, doc='', stand=None, child=False):
        s.name, s.seconds, s.keys, s.loop, s.each, s.hands, s.face, s.props, s.doc, s.child = name, seconds, keys, loop, each, hands, face, props, doc, child
        s.stand = each is None if stand is None else stand

    def solve(s, b, rate=RATE):
        n = int(round(s.seconds * rate)) + 1
        t = np.arange(n) / rate
        tracks, arms, looks = {}, {q: [] for q in SIDES}, {}
        for at, key in s.keys:
            for c, v in key.items():
                if c in ('l', 'r'):
                    arms[c].append((at, v))
                elif c == 'both':
                    for q in SIDES:
                        arms[q].append((at, v))
                elif c in PLAIN:
                    tracks.setdefault(c, []).append((at, v))
                else:
                    looks.setdefault(c, []).append((at, v))
        val = {c: np.full(n, v) for c, v in PLAIN.items()}
        val['breath'] = .5 - .5 * np.cos(2 * np.pi * t / (s.seconds / max(1, round(s.seconds / 3.2))))
        for c, ks in tracks.items():
            val[c] = eased(*zip(*ks), t)
            if c in SLOW:
                val[c] = trailing(val[c][:, None], 1 / rate, *SLOW[c], s.loop)[:, 0]
        free = lambda q: arms[q] and any(a != REST for _, a in arms[q])
        up = {q: trailing(eased([a for a, _ in arms[q]], [0. if a == REST else 1. for _, a in arms[q]], t)[:, None], 1 / rate, 14, .8, s.loop)[:, 0] if free(q) else np.zeros(n) for q in SIDES}
        if s.stand:
            for c, v in EASE.items():
                val[c] = val[c] + v
            val['x'] = val['x'] + .020 * (up['r'] - up['l'])
            val['roll'] = val['roll'] - .020 * (up['r'] - up['l'])
            val['twist'] = val['twist'] + .06 * (up['r'] - up['l'])
        if s.each:
            for i in range(n):
                for c, v in s.each(t[i], {c: val[c][i] for c in val}).items():
                    val[c][i] = v
        pose = Pose(b.d)
        arm = {q: {} for q in SIDES}
        at_ = lambda i: {c: val[c][i] for c in val}
        for q in SIDES:
            ks = arms[q] or [(0, REST)]
            L = {w: [] for w in ARMS}
            times = []
            for i, (at, a) in enumerate(ks):
                pose.A = {}
                torso(b, pose, at_(min(n - 1, int(round(at * rate)))))
                stepping(b, pose, at_(min(n - 1, int(round(at * rate)))))
                got = {w: b.local[f'{w}_{q}'] for w in ('clavicle', 'upperarm', 'lowerarm', 'hand')} if a == REST else reach(b, pose, q, a)
                got.update(b.shape('rest' if a == REST else a['hand'], q))
                high = a != REST and pose.over > -.12
                if i and (high and ks[i - 1][1] == REST or a == REST and was):
                    mid = {**reach(b, pose, q, BETWEEN), **b.shape('soft', q)}
                    times.append(ks[i - 1][0] + (at - ks[i - 1][0]) * (.45 if high else .55))
                    for w in ARMS:
                        L[w].append(mid[w])
                was = high
                times.append(at)
                for w in ARMS:
                    L[w].append(got[w])
            for w in ARMS:
                x = eased(times, steady(quats(np.array(L[w]))), t)
                arm[q][w] = trailing(x, 1 / rate, *TRAIL.get(w, (24, .7)), s.loop)
        R_ = np.zeros((n, len(B.ORD), 3, 3))
        P = np.zeros((n, 3))
        at_bones = []
        for i in range(n):
            v = at_(i)
            pose.A = {}
            torso(b, pose, v)
            stepping(b, pose, v)
            for q in SIDES:
                for w in ARMS:
                    pose.rel[f'{w}_{q}'] = mats(arm[q][w][i])
            if s.hands:
                for q, a in s.hands(t[i], v).items():
                    own = {w: pose.rel[f'{w}_{q}'] for w in ARMS}
                    share = a.get('share', 1.)
                    for w, m in {**reach(b, pose, q, a), **b.shape(a['hand'], q)}.items():
                        pose.A.pop(f'{w}_{q}', None)
                        pose.rel[f'{w}_{q}'] = m if share >= 1 else mats(steady(np.stack([quats(own[w]), quats(m)]))[0] * (1 - share) + steady(np.stack([quats(own[w]), quats(m)]))[1] * share)
            rig = pose.solve()
            R_[i] = [rig.R[c] for c in B.ORD]
            P[i] = rig.P['pelvis'] - b.J['pelvis'][0]
            at_bones.append(rig.P)
        face = {c: eased(*zip(*ks), t) for c, ks in looks.items()}
        if s.face:
            for i in range(n):
                for c, v in s.face(t[i]).items():
                    face.setdefault(c, np.zeros(n))[i] = v
        T = np.array([b.T[c] for c in B.ORD])
        return Clip(s, t, quats(R_ @ np.swapaxes(T, -1, -2)[None]), P / b.hipz, face, at_bones)


class Clip:
    def __init__(s, move, t, D, P, face, bones):
        s.move, s.t, s.D, s.P, s.face, s.bones = move, t, steady(D), P, face, bones
        s.seconds, s.loop = move.seconds, move.loop

    def at(s, t):
        t = t % s.seconds if s.loop else np.clip(t, 0, s.seconds)
        i = min(int(t * RATE), len(s.t) - 2)
        u = t * RATE - i
        q = s.D[i] * (1 - u) + s.D[i + 1] * u
        return mats(q), s.P[i] * (1 - u) + s.P[i + 1] * u, {c: v[i] * (1 - u) + v[i + 1] * u for c, v in s.face.items()}


def played(b, D, P, extra=None, sway=None):
    s = Pose(b.d)
    s.A, s.rel = {}, {}
    W = {c: D[i] @ b.T[c] for i, c in enumerate(B.ORD)}
    s.rel = {c: (W[mh.PAR[c]].T if mh.PAR[c] else np.eye(3)) @ W[c] for c in B.ORD}
    for c, m in (extra or {}).items():
        s.rel[c] = m @ s.rel[c]
    s.root = P * b.hipz
    if sway is not None and P[2] > -.12:
        rig = s.solve()
        foot = {q: (rig.P['foot_' + q].copy(), rig.R['foot_' + q].copy(), rig.P['calf_' + q] - (rig.P['thigh_' + q] + rig.P['foot_' + q]) / 2) for q in SIDES}
        s.root = s.root + np.array([sway[0], 0, -abs(sway[0]) * .25]) * b.k
        s.rel['pelvis'] = rot((0, 1, 0), sway[1]) @ s.rel['pelvis']
        s.rel['spine_01'] = rot((0, 1, 0), -sway[1] * 1.3) @ s.rel['spine_01']
        for q in SIDES:
            at, turn, knee = foot[q]
            s.leg(q, at, knee + np.array([0, -.02, 0]))
            s.A['foot_' + q] = turn
    return s


UPPER = np.array([c.startswith(('clavicle', 'upperarm', 'lowerarm', 'hand', 'thumb', *FINGERS)) for c in B.ORD])
TRUNK = np.array([c.startswith(('spine', 'neck', 'head')) for c in B.ORD])


def blend(a, c, u):
    if u <= 0:
        return a
    if u >= 1:
        return c
    soft = lambda x: float(np.clip(x, 0, 1) ** 2 * (3 - 2 * np.clip(x, 0, 1)))
    w = soft(u / .72)
    each = np.where(UPPER, soft((u - .30) / .70), np.where(TRUNK, soft((u - .12) / .80), w))[:, None]
    qa, qc = quats(a[0]), quats(c[0])
    qc = qc * np.where((qa * qc).sum(-1, keepdims=True) < 0, -1, 1)
    keys = set(a[2]) | set(c[2])
    return mats(qa * (1 - each) + qc * each), a[1] * (1 - w) + c[1] * w, {k: a[2].get(k, 0) * (1 - w) + c[2].get(k, 0) * w for k in keys}
