# The seated shape of a wrap or a robe's skirt: how its points must move, before the bones move them, for the cloth to lie over the thighs and fall between the knees and never let a knee through, on a log, wide by a fire, cross-legged on the ground and down on a knee; found by laying it on the body in all of these at once and pushing it out of the leg until it is clear.
import numpy as np
from geo import nrm, vnormals, edges
import mh

CLEAR = .018
LEGS = ('pelvis', 'thigh_l', 'thigh_r', 'calf_l', 'calf_r')


def poses(d, p):
    from pose import Pose
    J, k = d['J'], p['height'] / 1.76
    foot, y = J['foot_l'][0][2], J['thigh_l'][0][1]
    hip = J['thigh_l'][0][2]

    def one(seat, feet, knees, lean=.1):
        s = Pose(d, 0)
        s.root = np.array([0, 0, seat * k - hip])
        s.turn('spine_01', (1, 0, 0), lean)
        for q, sg in (('l', 1), ('r', -1)):
            x, ahead, up = feet if not isinstance(feet, dict) else feet[q]
            kx, ky, kz = knees if not isinstance(knees, dict) else knees[q]
            s.leg(q, (sg * x * k, y - ahead * k, foot + up * k), (sg * kx, ky, kz))
        return s.solve()
    return [one(.49, (.15, .44, 0), (.12, -1, .5)), one(.42, (.36, .42, 0), (.62, -1, .5)), one(.47, (.10, .30, 0), (.10, -1, .5)),
            one(.11, dict(l=(-.14, .34, .0), r=(-.14, .24, .0)), (1., -.55, .55)),
            one(.30, dict(l=(.12, -.30, .06), r=(.12, -.30, .06)), (.12, -1, -.5), .1),
            one(.40, dict(l=(.13, .30, .0), r=(.12, -.34, .03)), dict(l=(.1, -1, .5), r=(.1, -1, -.6)), .05)]


def sampled(F, n):
    e = np.unique(np.sort(np.concatenate([F[:, [0, 1]], F[:, [1, 2]], F[:, [2, 0]]]), 1), axis=0)
    rows = [np.eye(n), .5 * (np.eye(n)[e[:, 0]] + np.eye(n)[e[:, 1]]), np.eye(n)[F].mean(1)]
    return np.concatenate(rows)


def shape(p, d, q, rounds=40, clear=CLEAR):
    from fig import BODY
    V = d['V'][:13380]
    k, n = p['height'] / 1.76, len(q.V)
    leg = sum(mh.W0[:13380, mh.BN.index(b)] for b in LEGS) > .9
    N0 = vnormals(d['V'], BODY)[:13380]
    M, E = np.zeros_like(q.V), edges(q.F)
    S = sampled(q.F, n)
    rest = np.linalg.norm(q.V[E[:, 1]] - q.V[E[:, 0]], axis=1)
    rigs = []
    for rig in poses(d, p):
        R = np.stack([rig.R[b] for b in mh.BN])
        O = np.stack([rig.P[b] - rig.R[b] @ d['J'][b][0] for b in mh.BN])
        skin = lambda X, W: np.einsum('vb,bij,vj->vi', W, R, X, optimize=True) + W @ O
        body = skin(V[leg], mh.W0[:13380][leg])
        normal = nrm(np.einsum('vb,bij,vj->vi', mh.W0[:13380][leg], R, N0[leg], optimize=True))
        rigs.append((skin, body, normal, np.einsum('vb,bij->vij', q.W, R)))
    share = S / S.sum(0, keepdims=True).clip(1e-9)
    down = np.clip((d['wz'] - q.V[:, 2]) / (.10 * k), 0, 1)[:, None]
    worst = 0
    for i in range(rounds):
        worst = 0
        for skin, body, normal, T in rigs:
            X = S @ skin(q.V + M, q.W)
            near = ((X[:, None] - body[None]) ** 2).sum(-1).argmin(1)
            deep = clear * k - ((X - body[near]) * normal[near]).sum(1)
            worst = max(worst, deep.max())
            push = normal[near] * np.clip(deep, 0, .12 * k)[:, None]
            push[:, 2] += np.clip(.012 * k - X[:, 2], 0, .1)
            at = np.zeros((n, 3))
            most = np.zeros(n)
            size = np.linalg.norm(push, axis=1)
            Y = X[:n]
            way = Y[E[:, 1]] - Y[E[:, 0]]
            now = np.linalg.norm(way, axis=1)
            pull = way / now.clip(1e-6)[:, None] * (now - np.clip(now, rest * .55, rest * 1.2))[:, None]
            for j in range(n):
                on = S[:, j] > 0
                if size[on].max() > 0:
                    w = size[on] * S[on, j]
                    at[j] = (push[on] * w[:, None]).sum(0) / w.sum()
            np.add.at(at, E[:, 0], pull * .22)
            np.add.at(at, E[:, 1], -pull * .22)
            back = np.linalg.solve(np.einsum('nji,njk->nik', T, T) + np.eye(3) * .25, np.einsum('nji,nj->ni', T, at)[:, :, None])[:, :, 0] * 1.25
            size = np.linalg.norm(back, axis=1, keepdims=True)
            M += .6 * back * np.minimum(1, .06 * k / np.maximum(size, 1e-9)) * down
        M *= np.minimum(1, .16 * k / np.maximum(np.linalg.norm(M, axis=1, keepdims=True), 1e-9))
        if i < rounds - 3:
            count = np.zeros(n)
            mean = np.zeros_like(M)
            for a, b in ((0, 1), (1, 0)):
                np.add.at(count, E[:, a], 1)
                np.add.at(mean, E[:, a], M[E[:, b]])
            M = M * .65 + .35 * mean / count[:, None] * down
    return M, worst / k


def give(p, d, q, clear=CLEAR):
    q.morphs = {'Seated': shape(p, d, q, clear=clear)[0]}
    return q
