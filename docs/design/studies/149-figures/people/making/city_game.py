# The cities' peoples written for the game: unity/Assets/Boat/People/Cities/<city>-<outfit>.bytes, one far figure an outfit (crowd_shapes.py's form, which the crowd is baked from), bodies.txt, how each is built, and people.txt, a row a build and a row for each of the twelve on the sheet, in the form of the first people.txt. `city_game.py far <cities>`, then `city_game.py rows`; `city_game.py near <folder> <cities>` the near figures, never kept.
import hashlib, sys
import crowd_shapes as S
from folk_of import *
import ingame as I
from ingame import PEOPLE, body_lines, hexed, NUMBERS
from move import Body

S.MOVED = [*S.MOVED, 'Blown']
CITIES = os.path.join(PEOPLE, 'Cities')
plain = lambda n: n.replace(' ', '-')
LETTERS = {'cloth': 'rest'}


def who_wears(city):
    first = {}
    for i, (what, sex, age) in enumerate(BOOK[city]['people']):
        first.setdefault(what, i)
    return first


def build(city, what, far=True):
    p = persons(city)[who_wears(city)[what]]
    names(city)
    return dressed(p, city, BOOK[city]['outfits'][what], far, looks=() if far else (*folk.LOOKS, *folk.EYES))


def write(city, what, path, far):
    f = build(city, what, far)
    kept_ = S.wear.person
    S.wear.person = lambda *a, **k: f
    S.who, old = (lambda n: None), S.who
    try:
        return S.written(what, path, far)
    finally:
        S.wear.person, S.who = kept_, old


def meta(path, folder=False):
    guid = hashlib.md5(('boat people ' + os.path.basename(path)).encode()).hexdigest()
    kind = 'folderAsset: yes\nDefaultImporter' if folder else 'TextScriptImporter'
    open(path + '.meta', 'w').write(f'fileFormatVersion: 2\nguid: {guid}\n{kind}:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


def row(kind, name, model, p, city, o):
    c = lambda n: hexed(OTHER[n if ':' in n else f'{city}:{n}'])
    face = [float(p['face'].get(n, 0)) for n in NUMBERS]
    shape = [float(p.get('body', {}).get(n, 0)) for n in folk.BODY_NUMBERS]
    low = o['cloth'][0] if o.get('top') == 'robe' else o['cloth'][1]
    if o.get('skirt'):
        low = o['skirt']['cloth']
    return '\t'.join([kind, name, model, p['sex'], *(f'{x:.3g}' for x in (p['age'], p['height'], p['muscle'], p['fat'], p.get('stoop', 0), p['lat'], p['tone'], p['curl'], *shape)), hexed(p['skin']), hexed(folk.HAIR[p['hair']]), hexed(folk.IRIS[p['iris']]), c(o['cloth'][0]), c(low), c(o.get('band', 'band')), p['style'], p.get('beard') or 'none', *(f'{x:.3g}' for x in face)]) + '\n'


def rows():
    out = '\t'.join(['kind', 'name', 'model', 'sex', 'age', 'height', 'muscle', 'fat', 'stoop', 'lat', 'tone', 'curl', *folk.BODY_NUMBERS, 'skin', 'hairs', 'iris', 'upper', 'lower', 'crew', 'way', 'beard', *NUMBERS]) + '\n'
    lines, some = '', ''
    bodies = []
    for city in BOOK:
        names(city)
        people = persons(city)
        for what, i in who_wears(city).items():
            model = f'{city}-{plain(what)}'
            out += row('model', model, model, people[i], city, BOOK[city]['outfits'][what])
            d = kept(f'b-{model}-{hashed(city, i)}', lambda: slim(build(city, what)))
            bodies.append(body_lines(model, Body(d)))
        for i, (what, sex, age) in enumerate(BOOK[city]['people']):
            some += row('city', f'{city} {i + 1} {what}', f'{city}-{plain(what)}', people[i], city, BOOK[city]['outfits'][what])
    open(os.path.join(CITIES, 'people.txt'), 'w').write(out + some)
    open(os.path.join(CITIES, 'bodies.txt'), 'w').write(''.join(bodies))
    for n in ('people.txt', 'bodies.txt'):
        meta(os.path.join(CITIES, n))
    meta(CITIES, True)


if __name__ == '__main__':
    what, *rest = sys.argv[1:]
    os.makedirs(CITIES, exist_ok=True)
    if what == 'rows':
        rows()
        raise SystemExit
    far = what == 'far'
    folder = CITIES if far else rest.pop(0)
    os.makedirs(folder, exist_ok=True)
    for city in rest:
        for o in BOOK[city]['outfits']:
            path = os.path.join(folder, f'{city}-{plain(o)}.bytes')
            print(city, o, *write(city, o, path, far), flush=True)
            if far:
                meta(path)
