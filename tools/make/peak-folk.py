# The people of hold the rope (-hold-the-rope, brief 389), written to unity/Assets/Resources/PeakFolk from People/Cities (far: the kite maker, the child) and a folder of the same two made near (`city_game.py near <folder> peak`, docs/design/studies/149-figures/people/making; pip install bpy, then second/making/fetch.py): `python3 tools/make/peak-folk.py <near folder>`.
import hashlib, os, re, sys

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
CITIES, OUT = os.path.join(ROOT, 'unity/Assets/Boat/People/Cities'), os.path.join(ROOT, 'unity/Assets/Resources/PeakFolk')
MODELS = ('peak-kite-maker', 'peak-child')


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
    write(n + '.bytes', open(os.path.join(CITIES, n + '.bytes'), 'rb').read())
    write('near-' + n + '.bytes', open(os.path.join(sys.argv[1], n + '.bytes'), 'rb').read())
