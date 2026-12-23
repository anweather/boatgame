# A person's body written small for the crowd and for pictures (Boat.People's PersonShape reads it): <people>/Crowd/<name>.bytes the far figure, which the crowd is baked from; or, with a folder named, the near figure with every shape of its face for the pictures made without Unity, never kept. Points in the arms-out stance in Unity's axes, each with up to four bones; each face its own colour, the part of a person it is a colour of, and the flat plane it lies in. `python3 crowd_shapes.py [near <folder>] [names]`.
import os, struct, sys
import numpy as np
import folk, mh, wear
from chosen import MODELS, who
from ingame import MANY, PEOPLE, spot
from models import t_pose

MOVED = ['Seated', 'UnderHat', 'Smile', *folk.LOOKS, *folk.EYES, *folk.FACE_NUMBERS]
KIND = dict(rest=0, skin=1, hair=2, upper=3, lower=4, iris=5, dye=6, hat=7, band=8)
OF = {1: 'skin', 2: 'hair', 3: 'upper', 4: 'lower', 5: 'iris', 0: 'rest'}


def kinds(a, q):
    if a == 'hat':
        band = np.array([any(np.abs(c - x).max() < 1e-6 for x in wear.CREW.values()) for c in q.C])
        return np.where(band, KIND['band'], KIND['hat'])
    if a == 'sash':
        return np.full(len(q.F), KIND['dye'])
    return np.array([KIND[OF[int(x)]] for x in q.part])


def points(f):
    d = f['d']
    T, bones = t_pose(d['J']), mh.BN
    O, R = np.stack([T.P[b] - T.R[b] @ d['J'][b][0] for b in bones]), np.stack([T.R[b] for b in bones])
    V, F, C, W, L, G, M, at, plane = [], [], [], [], [], [], {}, 0, 0
    for a, q in f['parts'].items():
        turned = np.einsum('vb,bij->vij', q.W, R)
        moves = dict(q.morphs, Smile=q.S)
        if q.tuck is not None:
            moves['UnderHat'] = q.tuck - q.V
        for n, D in moves.items():
            if n in MOVED and np.abs(D).max() > 1.5e-4:
                M.setdefault(n, []).append((at, np.einsum('vij,vj->vi', turned, D)))
        V.append(np.einsum('vij,vj->vi', turned, q.V) + q.W @ O)
        F.append(q.F + at)
        C.append(q.C)
        W.append(q.W)
        L.append(kinds(a, q))
        G.append(q.g + plane)
        at += len(q.V)
        plane += q.g.max() + 1
    return (*map(np.concatenate, (V, F, C, W, L, G)), M)


def written(name, path, far=True):
    p = who(name)
    V, F, C, W, L, G, M = points(wear.person(name, p=p, far=far, morphs=not far))
    v = np.round(spot(V) * 8192).astype(int)
    assert np.abs(v).max() < 32768 and len(V) < 65536
    order = np.argsort(-W, 1)[:, :4]
    w = np.take_along_axis(W, order, 1)
    b = np.round(w / w.sum(1, keepdims=True) * 255).astype(int)
    b[:, 0] += 255 - b.sum(1)
    named = [n for n in MOVED if n in M]
    out = [b'BPS1', struct.pack('<HHB', len(V), len(F), len(named)), v.astype('<i2').tobytes(), np.array([MANY[x] for x in mh.BN])[order].astype('u1').tobytes(), b.astype('u1').tobytes(),
           F[:, ::-1].astype('<u2').tobytes(), np.round(np.clip(C, 0, 1) * 255).astype('u1').tobytes(), L.astype('u1').tobytes(), G.astype('<u2').tobytes()]
    for n in named:
        D = np.zeros((len(V), 3))
        for s, x in M[n]:
            D[s:s + len(x)] = x
        on = np.nonzero(np.abs(D).max(1) > 1.5e-4)[0]
        title = (n if n in ('Seated', 'UnderHat', 'Smile', *folk.LOOKS, *folk.EYES) else n.capitalize()).encode()
        out.append(bytes([len(title)]) + title + struct.pack('<H', len(on)) + on.astype('<u2').tobytes() + np.round(np.clip(spot(D[on]) * 32768, -32767, 32767)).astype('<i2').tobytes())
    whole = b''.join(out)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(whole)
    return len(V), len(F), len(whole)


if __name__ == '__main__':
    near = sys.argv[1:2] == ['near']
    folder, names = (sys.argv[2], sys.argv[3:]) if near else (os.path.join(PEOPLE, 'Crowd'), sys.argv[1:])
    for name in names or MODELS:
        print(name, *written(name, os.path.join(folder, name + '.bytes'), not near), flush=True)
