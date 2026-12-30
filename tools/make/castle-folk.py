# The people of the castle town (-castle-town, #1824), written to unity/Assets/Resources/CastleFolk from People/Cities (the chalk city's eight builds, far) and a folder of the same eight made near (`city_game.py near <folder> chalk`, docs/design/studies/149-figures/people/making; pip install bpy, then second/making/fetch.py): `python3 tools/make/castle-folk.py <near folder>`. A row is a role, a build, a skin and this town's wools and linens; each garment of a build is painted one colour here, so that a person's wool stays the wool it is told.
import hashlib, os, re, struct, sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
CITIES, OUT = os.path.join(ROOT, 'unity/Assets/Boat/People/Cities'), os.path.join(ROOT, 'unity/Assets/Resources/CastleFolk')
WOOLS = '8a5242 5c6876 6c7052 9c845e 766252 aea28a 685456 545a56 7c3a34 3f5a78 8f7a3c 5a6b48'.split()
LINENS = 'c6baa0 786048 584e42 968262'.split()
RICH = '7a2430 2c4470 3e5c3a 5c3a68 9a7430'.split()
SKINS = 'd9a987 c89674 e2b795 b3835c 9a6a48 d0a07c 7c543c ecc4a6'.split()
HAIRS = '3a2a1e 6e4a2a 1d1612 9a7040 54341e 8a5430 2a2018 b08a52'.split()
ROLES = {'Woman': (['wool-seller', 'farmer', 'fleece-carrier'], 24), 'Man': (['framer', 'shepherd', 'knapper'], 24), 'Old': (['elder'], 8), 'Child': (['child'], 10), 'Guard': (['framer', 'knapper'], 6), 'Archer': (['framer', 'knapper'], 4), 'Groom': (['shepherd', 'framer'], 6), 'Smith': (['knapper', 'framer'], 6), 'Noble': (['wool-seller', 'knapper', 'fleece-carrier'], 9)}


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
models = {r.split('\t')[2]: r.split('\t') for r in rows if r.startswith('model\tchalk-')}


DYED = ((3, 'upper'), (4, 'lower'), (6, 'crew'))
light = lambda c: .3 * c[0] + .59 * c[1] + .11 * c[2]


def dyed(name):
    """The build's bytes, far and near, so painted that one garment is one colour lit and shaded, and undyed linen no garment's; and each garment's colour."""
    means, made = {}, {}
    for folder, where in (('Near', sys.argv[1]), ('Far', CITIES)):
        d = bytearray(open(os.path.join(where, name + '.bytes'), 'rb').read())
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
        r = list(models['chalk-' + builds[k % len(builds)]])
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
for n in models:
    for folder, data in made[n].items():
        write(f'{folder}/{n}.bytes', data)
print(f'{len(out) - 1 - len(models)} rows of {len(models)} builds')
