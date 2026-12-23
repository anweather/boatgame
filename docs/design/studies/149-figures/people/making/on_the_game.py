# The sheet of the game's own poses on the new people, drawn from the game's C# (core/PeoplePosed, GamePoses): each with what it holds, and how far the palms, soles and elbows are from where they should be.
import subprocess, sys
from ingame import *
from beside import back_turn, back_spot, FACES, SIZE, TO
from chosen import MODELS, who
import film
from PIL import Image

POSED = os.environ.get('PEOPLE_POSED') or os.path.join(HOME, 'core/PeoplePosed/bin/Release/net8.0/peopleposed.dll')
SHOWN = sys.argv[1:] or ['man', 'grower']


def spun(x, w):
    return mats(back_turn(np.array([x, 0., 0., w])))


def cell(name, pose, v, bars, tip, told):
    b = someone_of(name)
    D, P, face = mats(back_turn(v[:212].reshape(53, 4))), back_spot(v[212:215]), dict(zip(FACES, map(float, v[215:])))
    p = played(b, D, P / b.hipz)
    rig = p.solve()
    if b.p['wear'] == 'shorts':
        up = np.mean([nrm(rig.P['calf_' + q] - rig.P['thigh_' + q])[2] for q in 'lr'])
        face['Seated'] = float(np.clip((up + .85) / .6, 0, 1))
    lies, swims = pose == 'lying', pose == 'swimming'
    items = p.dress(b.f, {c: x for c, x in face.items() if abs(x) > .003}, not lies)
    Q3, sc = spun(*tip), Q.Scene('sand')
    low = min((X @ Q3.T)[:, 2].min() for a, q, X, N in items) if lies else 0.
    for a, q, X, N in items:
        sc.mesh(X @ Q3.T - [0, 0, low], q.F, q.C, N @ Q3.T)
    for a, c, r in bars:
        sc.piece(rod(back_spot(a), back_spot(c), r, HEMP if r < .02 else WOOD, 7))
    if lies:
        im = sc.shot((-3.2, 1.0, 1.9), (0, .85, .15), (300, 300), fov=34, centre=(0, .8, .4), radius=1.5)
    elif swims:
        im = sc.shot((-3.9, -1.2, 1.7), (0, -.1, .95), (300, 300), fov=30, centre=(0, 0, 1), radius=1.5, floorz=-.4)
    else:
        kneels = pose in ('at the helm', 'hauling the sheet', 'rowing the raft', 'sitting')
        im = sc.shot((-2.9, -2.6, 1.35), (0, -.1, .52 if kneels else .9), (300, 300), fov=23 if kneels else 31, centre=(0, 0, .8), radius=1.4)
    palm, sole, elbow = told
    film.write(im, f'{name}: {pose}', (6, 5), 13)
    return film.write(im, (f'palm {palm:.1f}, ' if palm >= 0 else '') + ('' if swims or lies else f'soles {round(sole, 1) + 0:.1f}, ') + f'elbow {elbow:.0f} cm out', (6, 280), 11)


if __name__ == '__main__':
    out = os.path.join(folk.OUT, 'game.out')
    subprocess.run(['dotnet', POSED, 'game', os.path.join(PEOPLE, 'bodies.txt'), out], check=True)
    V, cells, bars = np.fromfile(out, '<f4').reshape(-1, SIZE), {}, []
    n = -1
    for l in open(out + '.txt'):
        w = l.split()
        if w[0] == 'pose':
            n += 1
            bars = []
            cells[w[1], w[2].replace('_', ' ')] = (V[n], bars, (float(w[3]), float(w[4])), tuple(map(float, w[5:8])))
        else:
            x = list(map(float, w[1:]))
            bars.append((np.array(x[:3]), np.array(x[3:6]), x[6]))
    poses = [p for m, p in cells if m == SHOWN[0]]
    im = Image.new('RGB', (5 * 304, 2 * len(SHOWN) * 304), (251, 250, 246))
    for r, m in enumerate(SHOWN):
        for i, p in enumerate(poses):
            v, b, tip, told = cells[m, p]
            im.paste(cell(m, p, v, b, tip, told), (i % 5 * 304, (r * 2 + i // 5) * 304))
    im.save(os.path.join(TO, 'game-poses.jpg'), quality=88)
    worst = np.array([c[3] for c in cells.values()])
    print(len(cells), 'poses; palms at most', worst[:, 0].max(), 'cm off; soles', worst[:, 1].min(), 'to', worst[:, 1].max(), 'cm; elbows at least', worst[:, 2].min(), 'cm from the spine')
