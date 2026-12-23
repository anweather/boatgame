# The sheet of what a villager can be seen doing (the game's PersonActs, laid by core/PeoplePosed): each act on one of the models near to, from the front and from the side. `python3 acts_shown.py <near shapes> <out.jpg> <act:person:second:seat> ...`; the near shapes are crowd_shapes.py's.
import os, struct, subprocess, sys
import numpy as np
from PIL import Image
import folk, quick as Q
from film import write

HERE = os.path.dirname(os.path.abspath(__file__))
HOME = os.path.join(HERE, '../../../../../..')
SIZE = 300


def read(path):
    d, at, out = open(path, 'rb').read(), 0, []
    while at < len(d):
        n, = struct.unpack_from('<i', d, at)
        v = np.frombuffer(d, '<f4', n * 6, at + 4).reshape(2, n, 3)
        c = np.frombuffer(d, 'u1', n * 3, at + 4 + n * 24).reshape(n, 3)
        at += 4 + n * 27
        turn = lambda a: np.stack([-a[:, 0], -a[:, 2], a[:, 1]], 1)
        out.append((turn(v[0]).reshape(-1, 3, 3), turn(v[1]).reshape(-1, 3, 3), c[::3] / 255.))
    return out


def shot(T, N, C, side):
    s = Q.Scene('sand')
    s.p.append(T)
    s.n.append(N)
    s.c.append(Q.srgb(C))
    hi = T.reshape(-1, 3)[:, 2].max()
    eye = np.array([-2.7, -2.9, 0]) if not side else np.array([3.7, -1.2, 0])
    eye = eye * (.75 + .25 * hi) + [0, 0, .75 + .35 * hi]
    return s.shot(tuple(eye), (0, -.1, hi * .48), (SIZE, SIZE), fov=max(20, 13 + 11 * hi), centre=(0, 0, .8), radius=1.5)


if __name__ == '__main__':
    near, out, wanted = sys.argv[1], sys.argv[2], sys.argv[3:]
    dll = os.path.join(HOME, 'core/PeoplePosed/bin/Release/net8.0/peopleposed.dll')
    print(subprocess.run(['dotnet', dll, 'acts', os.path.join(HOME, 'unity/Assets/Boat/People/bodies.txt'), near, '/tmp/acts.bin', *wanted], check=True, capture_output=True, text=True).stdout)
    across = 6
    rows = -(-len(wanted) // (across // 2))
    im = Image.new('RGB', (across * SIZE, rows * SIZE))
    for i, (w, (T, N, C)) in enumerate(zip(wanted, read('/tmp/acts.bin'))):
        for s in (0, 1):
            p = shot(T, N, C, s)
            if not s:
                p = write(p, w.split(':')[0], (5, 4), 13)
            im.paste(p, ((i % (across // 2)) * 2 * SIZE + s * SIZE, i // (across // 2) * SIZE))
    im.save(out, quality=90)
