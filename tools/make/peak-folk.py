# The people of hold the rope (-hold-the-rope, brief 389), written to unity/Assets/Resources/PeakFolk from People/Cities (far: the kite maker, the child) and a folder of the same two made near (`city_game.py near <folder> peak`, docs/design/studies/149-figures/people/making; pip install bpy, then second/making/fetch.py): `python3 tools/make/peak-folk.py <near folder>`.
import hashlib, os, re, struct, sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
CITIES, OUT = os.path.join(ROOT, 'unity/Assets/Boat/People/Cities'), os.path.join(ROOT, 'unity/Assets/Resources/PeakFolk')
MODELS, UPPER_CHEST, GRAIN = ('peak-kite-maker', 'peak-child'), 12, 8192


def without_the_kite(d):
    points, faces, _ = struct.unpack_from('<HHB', d, 4)
    at = 9
    z = [struct.unpack_from('<h', d, at + i * 6 + 4)[0] / GRAIN for i in range(points)]
    bones = at + points * 6
    corners = bones + points * 8
    colours, parts = corners + faces * 6, corners + faces * 9
    planes, rest = parts + faces, parts + faces * 3
    kept = []
    for f in range(faces):
        of = struct.unpack_from('<3H', d, corners + f * 6)
        r, g, _ = d[colours + f * 3:colours + f * 3 + 3]
        if not (d[parts + f] == 0 and r <= 1.4 * g and any(d[bones + v * 4] == UPPER_CHEST and z[v] < -.095 for v in of)):
            kept.append(f)
    pick = lambda start, size: b''.join(d[start + f * size:start + (f + 1) * size] for f in kept)
    return d[:6] + struct.pack('<H', len(kept)) + d[8:corners] + pick(corners, 6) + pick(colours, 3) + pick(parts, 1) + pick(planes, 2) + d[rest:], faces - len(kept)


def meta(path, folder=False):
    guid = hashlib.md5(('boat peak folk ' + os.path.basename(path)).encode()).hexdigest()
    kind = 'folderAsset: yes\nDefaultImporter' if folder else 'TextScriptImporter'
    open(path + '.meta', 'w', newline='\n').write(f'fileFormatVersion: 2\nguid: {guid}\n{kind}:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


def write(name, data):
    path = os.path.join(OUT, name)
    open(path, 'wb').write(data)
    meta(path)


if len(sys.argv) != 2:
    sys.exit(open(__file__).readline()[2:])
os.makedirs(OUT, exist_ok=True)
meta(OUT, True)
rows = open(os.path.join(CITIES, 'people.txt')).read().split('\n')
write('people.txt', '\n'.join([rows[0], *(r for r in rows[1:] if len(r.split('\t')) > 2 and r.split('\t')[2] in MODELS), '']).encode())
write('bodies.txt', ''.join(b for b in re.split(r'(?m)^(?=body )', open(os.path.join(CITIES, 'bodies.txt')).read()) if b.split('\n')[0].split(' ')[1:2] and b.split('\n')[0].split(' ')[1] in MODELS).encode())
for n in MODELS:
    for folder, before in ((CITIES, ''), (sys.argv[1], 'near-')):
        data = open(os.path.join(folder, n + '.bytes'), 'rb').read()
        if n == 'peak-kite-maker':
            data, gone = without_the_kite(data)
            print(f'{before}{n}: {gone} faces of the kite on her back taken off')
        write(before + n + '.bytes', data)
