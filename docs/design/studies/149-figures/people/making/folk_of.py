# The twelve of each city on the sheet, as persons: born for where the city lies (crowd.born), its children born to two of them, each put in the outfit wardrobes.json names; kept once made.
import sys
from stance import *
import crowd as K
from stage import kept, stamp

NEAT = {'female': ['bob', 'plaits', 'bun', 'tail', 'braid', 'waves', 'curls', 'rows', 'tight'], 'male': ['short', 'swept', 'crop', 'curls', 'tight', 'waves']}
FILES = ('folk.py', 'wear.py', 'head.py', 'crowd.py', 'outfit.py', 'sitting.py', 'folk_of.py')


def persons(city):
    c = BOOK[city]
    g = np.random.default_rng(c['seed'])
    out = []
    for i, (what, sex, age) in enumerate(c['people']):
        if age > 0:
            p = K.born(c['lat'], c['mixture'], sex, age, g)
            if p['style'] in ('long', 'locs', 'puffs', 'mop'):
                near = [w for w in K.WAYS[sex][int(round(p['curl']))] if w in NEAT[sex]]
                p['style'] = near[i % len(near)] if near else p['style']
            p['stoop'] = p['stoop'] * .7
            if c.get('build'):
                p['height'] *= c['build'].get('height', 1.)
                p['body'] = {n: float(np.clip(v * .6 + c['build'].get(n, 0), -1, 1)) for n, v in p['body'].items()}
        else:
            p = None
        out.append(p)
    grown = [p for p in out if p and p['age'] < .8]
    for p in out:
        if p and c.get('build', {}).get('burnt'):
            p.update(burnt=c['build']['burnt'], weather=max(p.get('weather', 0), .8))
    for i, (what, sex, age) in enumerate(c['people']):
        if age < 0:
            a = [p for p in grown if p['sex'] == 'male'][i % 2]
            b = [p for p in grown if p['sex'] == 'female'][i % 2]
            out[i] = K.child_of(a, b, sex, age, {-.8: 1.28, -1.: 1.10}[age], int(g.integers(1e6)))
            if c.get('build', {}).get('burnt'):
                out[i]['burnt'] = c['build']['burnt']
    return out


def made(city, i, far=False):
    who, _, _ = BOOK[city]['people'][i]
    names(city)

    def make():
        return dressed(persons(city)[i], city, BOOK[city]['outfits'][who], far)
    key = hashed(city, i)
    return kept(f'n-{city}-{i}-{"far" if far else "near"}-{key}', lambda: slim(make()))


def slim(f):
    f['d'] = {k: f['d'][k] for k in ('V', 'J', 'fr', 'wz', 'k') if k in f['d']}
    return f


def hashed(city, i):
    import hashlib
    who = BOOK[city]['people'][i]
    text = json.dumps([who, BOOK[city]['outfits'][who[0]], BOOK[city]['colours'], BOOK[city]['seed'], BOOK[city]['lat'], BOOK[city]['mixture'], BOOK[city]['people'], *([BOOK[city]['build']] if 'build' in BOOK[city] else [])])
    return stamp(*FILES) + hashlib.md5(text.encode()).hexdigest()[:8]


if __name__ == '__main__':
    import time
    t = time.time()
    for a in sys.argv[1:]:
        city, _, part = a.partition(':')
        for i in range(12):
            if not part or i % 2 == int(part):
                made(city, i)
    print(' '.join(sys.argv[1:]), round(time.time() - t), 's')
