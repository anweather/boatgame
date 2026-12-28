# The three levels of the reef people's skin, whole, near and plain: one set of triangles for everybody, folded together by the making of our own people (carve.py) with the face, the hands and the joints kept longest. Made once, kept in out/.
import os
import numpy as np
import body as B
from carve import carve, mirror_of

WHOLE, NEAR, PLAIN = 13500, 5600, 1250
OUT = os.path.join(B.HERE, 'out')
SAMPLES = [dict(sex='male', height=1.76, muscle=.6, weight=.35), dict(sex='female', height=1.6, muscle=.4, weight=.95), dict(sex='female', height=1.52, age={'old': 1.}, weight=.4), dict(sex='male', height=1.25, age={'child': 1.})]


def made():
    path = os.path.join(OUT, 'levels.npz')
    if os.path.exists(path):
        z = np.load(path)
        return [z[k] for k in ('whole', 'near', 'plain')]
    os.makedirs(OUT, exist_ok=True)
    bodies = [B.person(p) for p in SAMPLES]
    b = bodies[0]
    keep = np.ones(B.N)
    head = b.W[:, 22] > .5
    front = head & (b.V[:, 2] > b.joints[22][2] + .02) & (b.V[:, 1] < b.eyes[0][0][1] + .05)
    keep[front] = 10
    keep[B.NOSE > .35] = 14
    keep[B.LIPS > .25] = 34
    for c, r in b.eyes:
        d = np.linalg.norm(b.V - c, axis=1)
        keep[d < r * 1.7] = 50
        keep[d < r * 1.25] = 160
    keep[B.EARS] = .3
    keep[(b.W[:, [17, 20, 23, 24, 25, 26]].sum(1) > .5)] = 7
    keep[(b.W[:, [5, 9]].sum(1) > .5)] = 3
    inner = np.zeros(B.N, bool)
    lips = b.V[B.LIPS > .3]
    lo, hi = lips.min(0), lips.max(0)
    N = B.normals(b.V, B.TRIANGLES)
    inner = (np.abs(b.V[:, 0]) < hi[0] * 1.2) & (b.V[:, 1] > lo[1] - .02) & (b.V[:, 1] < hi[1] + .02) & (b.V[:, 2] < lo[2] - .004) & (b.V[:, 2] > lo[2] - .09) & head & (N[:, 2] < .6)
    keep[inner] = .25
    top = b.W.max(1)
    keep = np.maximum(keep, 1 + 8 * np.clip((1 - top) * 2, 0, 1))
    shapes = [x.V * 1.75 / x.height for x in bodies] + [(b.V + b.open) * 1.75 / b.height]
    out = carve(shapes, B.TRIANGLES, keep, [WHOLE, NEAR, PLAIN], mirror_of(b.V, 4e-4))
    np.savez(path, whole=out[0], near=out[1], plain=out[2])
    return out


if __name__ == '__main__':
    import time
    t = time.time()
    print([len(x) for x in made()], round(time.time() - t), 's')
