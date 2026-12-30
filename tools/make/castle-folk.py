# The people of the castle town (-castle-town, #1824), written to unity/Assets/Resources/CastleFolk from People/Cities (the chalk city's eight builds and five of its neighbours', far) and a folder of the same made near (`city_game.py near <folder> chalk hulks salt`, docs/design/studies/149-figures/people/making; pip install bpy, then second/making/fetch.py): `python3 tools/make/castle-folk.py <near folder>`. A row is a role, a build, a skin and this town's wools and linens; each garment of a build is painted one colour here, so that a person's wool stays the wool it is told. A load that is part of a build's head (the fleece carrier's fleece) is taken off, for here nobody carries it; and the far figures' hair is laid under their hats, as the near ones' is.
import hashlib, os, re, struct, sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
CITIES, OUT = os.path.join(ROOT, 'unity/Assets/Boat/People/Cities'), os.path.join(ROOT, 'unity/Assets/Resources/CastleFolk')
WOOLS = '8a5242 5c6876 6c7052 9c845e 766252 aea28a 685456 545a56 7c3a34 3f5a78 8f7a3c 5a6b48'.split()
LINENS = 'c6baa0 786048 584e42 968262'.split()
RICH = '7a2430 2c4470 3e5c3a 5c3a68 9a7430'.split()
SKINS = 'd9a987 c89674 e2b795 b3835c 9a6a48 d0a07c 7c543c ecc4a6'.split()
HAIRS = '3a2a1e 6e4a2a 1d1612 9a7040 54341e 8a5430 2a2018 b08a52'.split()
ROLES = {'Woman': (['wool-seller', 'hulks-net-seller', 'farmer', 'salt-dyer', 'fleece-carrier'], 24), 'Man': (['framer', 'salt-salt-carrier', 'shepherd', 'hulks-breaker', 'knapper'], 24), 'Old': (['elder', 'hulks-elder'], 8), 'Child': (['child'], 10), 'Guard': (['framer', 'knapper'], 6), 'Archer': (['framer', 'knapper'], 4), 'Groom': (['shepherd', 'framer'], 6), 'Smith': (['knapper', 'framer'], 6), 'Noble': (['wool-seller', 'knapper', 'fleece-carrier'], 9)}


def meta(path, folder=False):
    guid = hashlib.md5(('boat castle folk ' + os.path.relpath(path, OUT)).encode()).hexdigest()
    kind = 'folderAsset: yes\nDefaultImporter' if folder else 'TextScriptImporter'
    open(path + '.meta', 'w', newline='\n').write(f'fileFormatVersion: 2\nguid: {guid}\n{kind}:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


def write(name, data):
    path = os.path.join(OUT, name)
    open(path, 'wb').write(data)
    meta(path)


if len(sys.argv) != 2:
    sys.exit(open(__file__).readline()[2:])
for folder in ('', 'Far', 'Near'):
    os.makedirs(os.path.join(OUT, folder), exist_ok=True)
    meta(os.path.join(OUT, folder).rstrip('/'), True)
head, *rows = open(os.path.join(CITIES, 'people.txt')).read().rstrip('\n').split('\n')
at = {n: i for i, n in enumerate(head.split('\t'))}
NEIGHBOURS = [b for builds, _ in ROLES.values() for b in builds if '-' in b and b.split('-')[0] in ('hulks', 'salt')]
build = lambda b: b if b in NEIGHBOURS else 'chalk-' + b
models = {r.split('\t')[2]: r.split('\t') for r in rows if r.startswith('model\tchalk-') or r.startswith('model\t') and r.split('\t')[2] in NEIGHBOURS}


DYED = ((3, 'upper'), (4, 'lower'), (6, 'crew'))
light = lambda c: .3 * c[0] + .59 * c[1] + .11 * c[2]


def bareheaded(d):
    """The same body without the load on its head, if it wears no hat."""
    points, faces = struct.unpack_from('<HH', d, 4)
    at_ = 9 + points * 14
    parts = d[at_ + faces * 9:at_ + faces * 10]
    if 7 in parts:
        return d
    high = lambda f: sum(struct.unpack_from('<h', d, 9 + i * 6 + 2)[0] for i in struct.unpack_from('<HHH', d, at_ + f * 6)) / 3 / 8192
    crown = max(high(f) for f in range(faces) if parts[f] == 1) - .03
    kept = [f for f in range(faces) if not (parts[f] == 0 and high(f) > crown)]
    out, start = bytearray(d[:at_]), at_
    struct.pack_into('<H', out, 6, len(kept))
    for size in (6, 3, 1, 2):
        out += b''.join(d[start + f * size:start + (f + 1) * size] for f in kept)
        start += faces * size
    return out + d[start:]


def under_the_hat(d):
    """The same body with its hair as it lies under the hat."""
    points, faces, moved = struct.unpack_from('<HHB', d, 4)
    at_ = 9 + points * 14 + faces * 12
    for _ in range(moved):
        title = bytes(d[at_ + 1:at_ + 1 + d[at_]])
        at_ += 1 + d[at_]
        n, = struct.unpack_from('<H', d, at_)
        at_ += 2
        if title == b'UnderHat':
            for k in range(n):
                i, = struct.unpack_from('<H', d, at_ + k * 2)
                by = struct.unpack_from('<hhh', d, at_ + n * 2 + k * 6)
                was = struct.unpack_from('<hhh', d, 9 + i * 6)
                struct.pack_into('<hhh', d, 9 + i * 6, *(round(w + b / 4) for w, b in zip(was, by)))
        at_ += n * 8
    return d


def unpinked(d):
    """The salt dyer's own pink made this town's: the apron's wool the skirt's, the kerchief's the belt's."""
    points, faces = struct.unpack_from('<HH', d, 4)
    colours = 9 + points * 14 + faces * 6
    parts = colours + faces * 3
    for f in range(faces):
        r, g, b = d[colours + f * 3:colours + f * 3 + 3]
        if r > 1.3 * g and b > 1.05 * g:
            d[parts + f] = {7: 8, 0: 4}.get(d[parts + f], d[parts + f])
    return d


def dyed(name):
    """The build's bytes, far and near, so painted that one garment is one colour lit and shaded, and undyed linen no garment's; and each garment's colour."""
    means, made = {}, {}
    for folder, where in (('Near', sys.argv[1]), ('Far', CITIES)):
        d = bareheaded(bytearray(open(os.path.join(where, name + '.bytes'), 'rb').read()))
        if name == 'salt-dyer':
            d = unpinked(d)
        if folder == 'Far':
            d = under_the_hat(d)
        points, faces = struct.unpack_from('<HH', d, 4)
        colours = 9 + points * 14 + faces * 6
        parts = colours + faces * 3
        for part, _ in DYED:
            mine = [f for f in range(faces) if d[parts + f] == part]
            all_ = [tuple(d[colours + f * 3:colours + f * 3 + 3]) for f in mine]
            if not all_:
                continue
            linen = [c for c in all_ if min(c) > 150]
            wool = [c for c in all_ if min(c) <= 150]
            if wool and linen:
                for f, c in zip(mine, all_):
                    if min(c) > 150:
                        d[parts + f] = 0
                mine = [f for f in mine if d[parts + f] == part]
            kept = wool or linen
            if part not in means:
                means[part] = tuple(max(24, round(sum(c[k] for c in kept) / len(kept))) for k in range(3))
            mean = means[part]
            for f in mine:
                c = d[colours + f * 3:colours + f * 3 + 3]
                by = max(.7, min(1.35, light(c) / light(mean)))
                d[colours + f * 3:colours + f * 3 + 3] = bytes(min(255, round(v * by)) for v in mean)
        made[folder] = bytes(d)
    return means, made


made = {}
for name, r in models.items():
    means, made[name] = dyed(name)
    for part, column in DYED:
        if part in means:
            r[at[column]] = '%02x%02x%02x' % means[part]
out = [head, *('\t'.join(r) for r in models.values())]
for n, (role, (builds, many)) in enumerate(ROLES.items()):
    for k in range(many):
        r = list(models[build(builds[k % len(builds)])])
        r[0], r[1] = 'castle', f'{role} {k + 1}'
        wool = lambda i: WOOLS[(k * 5 + n * 3 + i) % len(WOOLS)]
        upper, lower, dye = wool(0), LINENS[(k + n) % 4] if k % 3 else wool(4), wool(7)
        if role in ('Guard', 'Archer'):
            upper, lower, dye = ('842824' if role == 'Guard' else '4c5e34'), '544840', '6e6e74'
        if role == 'Noble':
            upper, lower, dye = RICH[k % 5], RICH[(k + 2) % 5], '9a7430'
        if role == 'Smith':
            upper, lower, dye = 'b8a888', '4a3a2e', '5a4030'
        r[at['skin']], r[at['iris']] = SKINS[(k * 3 + n) % 8], ('452613', '4c6e45', '547591', '734517')[(k + n) % 4]
        r[at['hairs']] = ('ccc7bd', 'a8a49c')[k % 2] if role == 'Old' else HAIRS[(k * 5 + n) % 8]
        r[at['upper']], r[at['lower']], r[at['crew']] = upper, lower, dye
        out.append('\t'.join(r))
write('people.txt', ('\n'.join(out) + '\n').encode())
write('bodies.txt', ''.join(b for b in re.split(r'(?m)^(?=body )', open(os.path.join(CITIES, 'bodies.txt')).read()) if b.split('\n')[0].split(' ')[1:2] and b.split(' ')[1].split('\n')[0] in models).encode())
for folder in ('Near', 'Far'):
    for f in os.listdir(os.path.join(OUT, folder)):
        if f.split('.')[0] not in models:
            os.remove(os.path.join(OUT, folder, f))
for n in models:
    for folder, data in made[n].items():
        write(f'{folder}/{n}.bytes', data)
print(f'{len(out) - 1 - len(models)} rows of {len(models)} builds')
