# A city's twelve written out standing, walking, sitting and at work, each as plain painted triangles, for the kit bench to set in that city's own pictures (149-nine-peoples/bench.patch reads them): `cast.py <folder> <city> ...`, never kept.
import struct, sys
from folk_of import *

POSES = dict(stand=['stand'], talk=['talk'], walk=['walk'], sit=['sit'], mend=['mend'], floor=['floor'], squat=['squat'], work=['work'], reach=['reach'], wave=['wave'], give=['give'], run=['run'])
spot = lambda v: np.stack([-v[..., 0], v[..., 2], -v[..., 1]], -1)


def write(folder, city):
    c = BOOK[city]
    out, colours, many = [], {}, 0
    for i, (what, sex, age) in enumerate(c['people']):
        f = made(city, i)
        o = c['outfits'][what]
        k = f['p']['height'] / 1.76
        for name in POSES:
            if name == 'run' and age > 0 or age < 0 and name in ('reach', 'work', 'mend', 'give'):
                continue
            pose = 'headload' if name in ('walk',) and o.get('top load') else name
            load = name in ('stand', 'walk', 'wave', 'talk', 'run')
            looks = [{}, {'Laugh': .5}, {'Listening': .6}][i % 3]
            items, glow, _ = laid(f, pose, i * 5 + len(name), .15 + .3 * (i % 3 == 1), load=load, stool=False)
            down = .42 * k if name in ('sit', 'mend') else 0
            P, N, C = [], [], []
            for a, q, X, n in items:
                P.append(spot(X[q.F] - [0, 0, down]))
                N.append(spot(n))
                for rgb in np.round(np.clip(q.C, 0, 1) * 63).astype(int):
                    C.append(colours.setdefault(tuple(rgb), len(colours)))
            P, N = np.concatenate(P), np.concatenate(N)
            flags = (1 if age < 0 else 0) | (2 if age > .75 else 0) | (4 if o.get('top load') or o.get('back') or o.get('held') == 'yoke' else 0)
            head = f'{i} {name} {flags} {what.replace(" ", "-")}'.encode()
            out.append(struct.pack('<HII', len(head), len(P), len(glow)) + head + P.astype('<f4').tobytes() + N.astype('<f4').tobytes() + np.array(C, '<i4').tobytes() + spot(np.array(glow).reshape(-1, 3)).astype('<f4').tobytes())
            many += 1
    os.makedirs(folder, exist_ok=True)
    with open(os.path.join(folder, city + '.cast'), 'wb') as w:
        w.write(struct.pack('<II', len(colours), many) + (np.array(list(colours)) * 255 // 63).astype('u1').tobytes() + b''.join(out))
    print(city, many, 'figures', len(colours), 'colours', flush=True)


if __name__ == '__main__':
    for city in sys.argv[2:]:
        write(sys.argv[1], city)
