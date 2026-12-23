from wear import *
import body as B
from body import align, fr3, handframe, dirs, ik

FINGERS = ('index', 'middle', 'ring', 'pinky')


def parent_chain():
    return [(b, mh.PAR[b]) for b in B.ORD]


class Pose:
    def __init__(s, d, stoop=0):
        s.d, s.J = d, d['J']
        s.A, s.rel = B.relaxed(s.J)
        s.root = np.zeros(3)
        s.k = np.linalg.norm(s.J['thigh_l'][0] - s.J['calf_l'][0]) / .42
        if stoop:
            s.rel['spine_01'] = rot((1, 0, 0), .10 * stoop)
            s.rel['spine_02'] = rot((1, 0, 0), .14 * stoop)
            s.rel['spine_03'] = rot((1, 0, 0), .16 * stoop)
            s.rel['neck_01'] = rot((1, 0, 0), .06 * stoop)
            s.rel['head'] = rot((1, 0, 0), -.34 * stoop)

    def solve(s):
        s.rig = B.Rig(s.J).solve(s.A, s.rel, s.root)
        return s.rig

    def turn(s, bone, axis, angle):
        s.rel[bone] = rot(axis, angle) @ s.rel.get(bone, np.eye(3))

    def head(s, side=0, down=0):
        s.rel['neck_01'] = rot((0, 0, 1), side * .4) @ rot((1, 0, 0), down * .4)
        s.rel['head'] = rot((0, 0, 1), side * .6) @ rot((1, 0, 0), down * .6)

    def arm(s, q, hand_at, hand_turn=None, pole=(.75, .7, -.55), clav=.0):
        sg = 1 if q == 'l' else -1
        J = s.J
        if clav:
            s.rel['clavicle_' + q] = rot((0, 1, 0), -sg * clav)
        rig = s.solve()
        S = rig.P['upperarm_' + q]
        l1 = np.linalg.norm(dirs(J, 'upperarm_' + q, 'lowerarm_' + q))
        l2 = np.linalg.norm(dirs(J, 'lowerarm_' + q, 'hand_' + q))
        E, H_ = ik(S, np.asarray(hand_at, float), l1, l2, (sg * pole[0], pole[1], pole[2]))
        chest = rig.R['clavicle_' + q]
        up = align(chest @ dirs(J, 'upperarm_' + q, 'lowerarm_' + q), E - S) @ chest
        fore = align(up @ dirs(J, 'lowerarm_' + q, 'hand_' + q), H_ - E) @ up
        s.A['upperarm_' + q] = up
        if hand_turn is not None:
            ax = nrm(H_ - E)
            D = hand_turn @ fore.T
            v = np.array([D[2, 1] - D[1, 2], D[0, 2] - D[2, 0], D[1, 0] - D[0, 1]])
            w = 1 + np.trace(D)
            tw = 2 * np.arctan2(v @ ax, w)
            tw = (tw + np.pi) % (2 * np.pi) - np.pi
            s.A['upperarm_' + q] = rot(nrm(E - S), tw * .12) @ up
            fore = rot(ax, tw * .55) @ fore
            s.A['hand_' + q] = hand_turn
        s.A['lowerarm_' + q] = fore
        return H_

    def hold(s, q, c, ax, f1, n1, r, ball=False, pole=(.75, .7, -.55), fat=.0118, clav=.0, reach=0.):
        J = s.J
        ax, f1 = nrm(np.asarray(ax, float)), np.asarray(f1, float)
        f1 = nrm(f1 - (f1 @ ax) * ax)
        n1 = np.cross(ax, f1) * np.sign(np.cross(ax, f1) @ np.asarray(n1, float))
        fat = fat * s.k * (.9 if s.k < .8 else 1)
        f0, n0 = handframe(J, q)
        Rh = fr3(f1, n1) @ fr3(f0, n0).T
        hd = J['hand_' + q][0]
        kn = np.mean([J[f'{g}_01_{q}'][0] for g in FINGERS], 0)
        dev = max((J[f'{g}_01_{q}'][0] - kn) @ n0 for g in FINGERS)
        K = c - n1 * (r + fat * 1.6 + dev * .85) + f1 * reach
        s.arm(q, K - Rh @ (kn - hd), Rh, pole, clav)
        P0 = s.solve().P['hand_' + q]
        ca = nrm(np.cross(f1, n1))

        def dist(p):
            v = p - c
            return np.linalg.norm(v if ball else v - (v @ ax) * ax)
        for g in FINGERS:
            fk = fat * (.86 if g == 'pinky' else 1)
            R_, p = Rh, P0 + Rh @ (J[f'{g}_01_{q}'][0] - hd)
            for i in (1, 2, 3):
                b = f'{g}_0{i}_{q}'
                nx = (J[f'{g}_0{i + 1}_{q}'][0] if i < 3 else J[b][1]) - J[b][0]
                best = min((abs(dist(p + rot(ca, t) @ R_ @ nx) - (r + fk)) + .35 * max(0, (r + fk * .9) - dist(p + rot(ca, t) @ R_ @ nx * .5)) + .0004 * t, t) for t in np.linspace(0, 1.75, 64))[1]
                R_ = rot(ca, best) @ R_
                s.A[b] = R_
                p = p + R_ @ nx
        s.thumb(q, Rh, P0, c, ax, f1, n1, r, fat, dist)

    def thumb(s, q, Rh, P0, c, ax, f1, n1, r, fat, dist):
        J = s.J
        b1, b2, b3 = [f'thumb_0{i}_{q}' for i in (1, 2, 3)]
        q0 = P0 + Rh @ (J[b1][0] - J['hand_' + q][0])
        d1, d2, d3 = J[b2][0] - J[b1][0], J[b3][0] - J[b2][0], J[b3][1] - J[b3][0]
        tf = fat * 1.15
        flat = lambda v: v - (v @ ax) * ax

        def th(x):
            R1 = rot(f1, x[0]) @ rot(n1, x[1]) @ rot(ax, x[2]) @ Rh
            a = q0 + R1 @ d1
            hx = nrm(np.cross(R1 @ d2, flat(c - a)) + 1e-9)
            R2 = rot(hx, x[3]) @ R1
            b = a + R2 @ d2
            R3 = rot(hx, x[4]) @ R2
            return R1, R2, R3, a, b, b + R3 @ d3

        def cost(x):
            _, _, _, a, b, t = th(x)
            away = nrm(n1 * .9 - f1 * .25)
            e = 4000 * ((dist(a) - (r + tf * 1.3)) ** 2 + (dist(b) - (r + tf)) ** 2 + (dist(t) - (r + tf * .8)) ** 2)
            e += .25 * (1 - nrm(flat(t - c)) @ away) + .15 * (1 - nrm(flat(b - c)) @ nrm(n1 - f1 * .9))
            e += 60 * ((t - c) @ ax - (q0 - c) @ ax * .55) ** 2 + .02 * (x ** 2).sum()
            return e + .5 * (max(0, x[4] - 1.2) + max(0, x[3] - 1.2) + max(0, -x[3]) + max(0, -x[4]))
        rng = np.random.default_rng(3)
        x, step = np.zeros(5), .5
        best = cost(x)
        for _ in range(1500):
            y = x + rng.normal(size=5) * step
            e = cost(y)
            if e < best:
                best, x = e, y
            step = max(.02, step * .9975)
        s.A[b1], s.A[b2], s.A[b3] = th(x)[:3]

    def leg(s, q, foot_at, knee=(0, -1, 0), foot=None):
        J = s.J
        rig = s.solve()
        S = rig.P['thigh_' + q]
        l1, l2 = np.linalg.norm(dirs(J, 'thigh_' + q, 'calf_' + q)), np.linalg.norm(dirs(J, 'calf_' + q, 'foot_' + q))
        E, H_ = ik(S, np.asarray(foot_at, float), l1, l2, knee)
        s.A['thigh_' + q] = align(dirs(J, 'thigh_' + q, 'calf_' + q), E - S)
        s.A['calf_' + q] = align(dirs(J, 'calf_' + q, 'foot_' + q), H_ - E)
        toe = J['ball_' + q][0] - J['foot_' + q][0]
        s.A['foot_' + q] = np.eye(3) if foot is None else align(toe, foot)

    def dress(s, f, smile=.15, hat=True):
        rig = s.solve()
        out = []
        looks = dict(smile) if isinstance(smile, dict) else {}
        smile = looks.pop('Smile', 0) if isinstance(smile, dict) else smile
        R_ = np.stack([rig.R[b] for b in mh.BN])
        O = np.stack([rig.P[b] - rig.R[b] @ s.J[b][0] for b in mh.BN])
        for a, q in f['parts'].items():
            if a == 'hat' and not hat:
                continue
            V = q.V + q.S * smile + sum(q.morphs[n] * w for n, w in looks.items() if n in q.morphs)
            if a == 'hair' and hat and q.tuck is not None:
                V = q.tuck
            M = np.einsum('vb,bij->vij', q.W, R_)
            t = q.W @ O
            X = np.einsum('vij,vj->vi', M, V) + t
            n = group_normals(V, q.F, q.g)
            N = np.einsum('fcij,fj->fci', M[q.F], n)
            out.append((a, q, X, nrm(N)))
        return out


def lay(items, at=(0, 0, 0), turn=0, floor=True):
    Q = rot((0, 0, 1), turn)
    low = min(X[:, 2].min() for a, q, X, N in items if a in ('skin', 'lower', 'feet')) if floor else 0
    move = np.array(at, float) - [0, 0, low]
    for a, q, X, N in items:
        put(q, X @ Q.T + move, N @ Q.T)
    return Q, move


def standing(f, **k):
    s = Pose(f['d'], f['p'].get('stoop', 0))
    return s
