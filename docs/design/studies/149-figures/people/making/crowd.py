# The crowd of thirty by numbers, how children come from their parents, and how a place draws its people from a seed.
import numpy as np
from folk import HAIR, FACE_NUMBERS, tone

CURL = {'straight': 0., 'wavy': 1., 'loose': 2., 'tight': 3., 'coiled': 4.}
WAYS = {'male': {0: ['short', 'topknot', 'swept', 'crop', 'tail'], 1: ['short', 'swept', 'waves', 'tail'], 2: ['curls', 'swept', 'mop'], 3: ['curls', 'crop', 'tight'], 4: ['tight', 'crop', 'shaved', 'locs']},
        'female': {0: ['bob', 'plaits', 'long', 'braid', 'tail', 'bun'], 1: ['waves', 'braid', 'bun', 'tail', 'plaits'], 2: ['curls', 'waves', 'bun', 'puffs'], 3: ['curls', 'puffs', 'bun', 'tight'], 4: ['rows', 'tight', 'locs', 'puffs', 'curls']}}
DARKER = ['black', 'dark', 'brown', 'chestnut', 'auburn', 'light brown', 'red', 'ash', 'sandy', 'fair', 'pale']
DEEPER = ['black', 'brown', 'amber', 'hazel', 'green', 'grey', 'blue']


def one(trade, sex, age, height, lat, skin, base, hair, style, curl, iris, face, muscle=.7, fat=.5, body=None, warm=0., beard=None, crew='red', **k):
    male = sex == 'male'
    p = dict(trade=trade, sex=sex, age=age, height=height, lat=lat, tone=skin, warm=warm, skin=tone(skin, warm), base=base, hair=hair, style=style, curl=curl, iris=iris, face=face,
             muscle=muscle, fat=fat, body=body or {}, beard=beard, crew=crew, hand=1.20 if male else 1.13, wear='shorts' if male else 'wrap', cloth=('crew', 'cream'),
             weather=2 if age > .75 else min(1, max(0, age * 1.6)), cinch=.45 if male else .75, loose=1. if male else .62, gentle=1, soft=0. if male or age < 0 else .9 if age < .75 else .5)
    if age < 0:
        p.update(browk=.8, hand=1.09, weather=0, cinch=.5, loose=.8)
    p.update(k)
    return p


def f(jaw=0, length=0, full=0, nose=0, nostrils=0, bridge=0, brow=0, lips=0, root=0, tip=0, cheek=0, set=0, open=0, tilt=0, fold=0, ears=0):
    return dict(zip(FACE_NUMBERS, (jaw, length, full, nose, nostrils, bridge, brow, lips, root, tip, cheek, set, open, tilt, fold, ears)))


def b(shoulders=0, chest=0, waist=0, hips=0):
    return dict(shoulders=shoulders, chest=chest, waist=waist, hips=hips)


GROWN = {
    'ice cutter': one('Ice cutter', 'male', .34, 1.84, .99, 1.6, (0, .1, .9), 'red', 'swept', 1, 'blue', f(.9, .2, .1, .6, 0, -.3, .9, -.4, .7, .5, -.2, -.1, -.3, -.3, -.6, .5), .95, .74, b(.6), -.1, 'full', 'red', freckles=26, tan=.5, seed=2),
    'net mender': one('Net mender', 'female', 1., 1.50, .97, 2.6, (0, .8, .2), 'white', 'bun', 0, 'brown', f(.3, -.7, .4, -.1, .3, -.5, -.3, -.3, -.7, .5, 1., .3, -.6, .2, .6, .3), .5, .72, b(-.3, .5, .8, .3), .3, None, 'blue', stoop=.9, cloth=('moss', 'crew'), long=.9),
    'sled maker': one('Sled maker', 'female', .24, 1.62, .95, 3.3, (0, 1., 0), 'black', 'plaits', 0, 'black', f(.2, -.5, .5, -.4, .1, -.5, -.6, .3, -.9, .2, 1.1, .4, -.7, .7, 1., -.3), .8, .66, b(.3, 0, .1, .1), .4, None, 'red', cloth=('cream', 'crew')),
    'pilot': one('Pilot', 'female', .30, 1.80, .92, 1.6, (0, 0, 1.), 'sandy', 'braid', 0, 'grey', f(-.1, .8, -.7, .4, -.7, .4, -.3, -.5, .9, -.5, -.3, -.3, 0, -.4, -.8, .1), .72, .30, b(.2, -.7, -.5, -.3), -.2, None, 'blue', wear='shorts', cloth=('ochre', 'crew'), freckles=14, tan=.45),
    'herder': one('Herder', 'male', .52, 1.70, .88, 3.0, (0, .5, .5), 'ash', 'waves', 1, 'green', f(.3, .1, -.4, .2, .2, .2, .2, -.5, -.2, -.3, .9, .2, -.9, .6, .5, .4), .72, .42, b(.1), .5, 'moustache', 'blue', cloth=('ochre', 'crew'), scar=('brow', -1), tan=.4),
    'cooper': one('Cooper', 'male', 1., 1.74, .84, 2.0, (0, 0, 1.), 'white', 'fringe', 0, 'blue', f(.6, .4, .3, 1., .5, .3, .8, -.6, .5, .6, -.4, -.2, -.3, -.7, -.7, .9), .66, .66, b(.2, 0, .7), -.4, 'long', 'red', stoop=.5, wear='wrap', long=.85, cloth=('cream', 'crew')),
    'baker': one('Baker', 'female', .20, 1.60, .78, 2.3, (0, .05, .95), 'chestnut', 'waves', 1, 'hazel', f(-.3, -.8, 1., -.1, .2, -.8, -.6, .3, 0, 1., .2, .1, .6, 0, -.4, -.4), .55, .95, b(.1, .9, .7, .9), .1, None, 'blue', freckles=30, seed=7, cloth=('cream', 'crew'), cinch=.6, loose=.8),
    'carpenter': one('Carpenter', 'male', .16, 1.78, .70, 3.4, (.05, .05, .9), 'dark', 'short', 1, 'green', f(.6, .3, -.3, .5, -.2, .6, .8, 0, .9, -.3, .2, -.6, 0, .2, -.8, 0), .85, .42, b(.5, .2, -.4), .5, 'stubble', 'red', browk=1.25, cloth=('cream', 'crew')),
    'cook': one('Cook', 'male', .32, 1.66, .60, 4.1, (0, .95, .05), 'black', 'crop', 0, 'black', f(.5, -.9, 1., .1, .7, -.4, 0, .4, -.8, .7, .4, .3, -.5, .2, .9, .1), .66, 1., b(0, .3, 1.), .7, 'chin', 'red', wear='wrap', long=.55, cloth=('cream', 'crew')),
    'weaver': one('Weaver', 'female', .34, 1.68, .64, 4.0, (.1, 0, .9), 'dark', 'curls', 2, 'hazel', f(-.3, .3, -.4, .5, -.1, .7, -.2, .6, 1., -.6, .1, -.3, .5, .1, -.7, .1), .6, .52, b(-.2, .6, -.6, .8), .8, None, 'blue', volume=1.5, browk=1.15, cloth=('crew', 'cream'), long=.85),
    'lamp keeper': one('Lamp keeper', 'female', .94, 1.52, .57, 4.6, (.05, .95, 0), 'grey', 'bob', 0, 'black', f(-.4, -.2, -.4, -.4, .4, -.5, -.6, .1, -.8, .3, .6, .2, -.4, .3, .8, 0), .5, .34, b(-.5, -.5, 0, -.2), .8, None, 'red', stoop=.4, bangs=True, cloth=('plum', 'crew'), long=.95),
    'sailmaker': one('Sailmaker', 'female', .42, 1.64, .53, 5.3, (0, .7, .3), 'black', 'long', 0, 'brown', f(.2, .1, .2, .6, .4, .8, 0, .1, .5, -.3, 1., .1, -.5, .1, .3, .3), .78, .66, b(.4, .4, .4, .1), .5, None, 'blue', cloth=('ochre', 'crew')),
    'boatwright': one('Boatwright', 'male', .30, 1.82, .48, 5.8, (.35, .6, .05), 'black', 'waves', 1.5, 'brown', f(1., -.2, .7, .6, 1., -.1, .6, .8, -.4, .7, .5, .4, .1, 0, 0, .1), 1., .78, b(.6, .3, .3), .4, 'short', 'blue', loose=.85, cloth=('crew', 'cream')),
    'trader': one('Trader', 'male', .56, 1.73, .42, 5.1, (.15, 0, .85), 'pepper', 'swept', 2, 'amber', f(.2, .5, -.2, 1., 0, 1.1, .7, .2, .8, -.9, 0, -.5, .1, -.3, -.6, .5), .62, .64, b(0, 0, .5), .9, 'full', 'red', browk=1.4, wear='wrap', long=.8, cloth=('cream', 'crew')),
    'diver': one('Diver', 'male', .10, 1.67, .38, 6.2, (.25, .75, 0), 'black', 'topknot', .5, 'brown', f(-.1, 0, -.5, -.1, .7, -.4, 0, .7, -.7, .4, .7, .3, .1, .5, .5, -.2), .85, .26, b(.5, .2, -.8), .5, None, 'blue', cloth=('crew', 'cream')),
    'healer': one('Healer', 'female', .27, 1.63, .33, 6.7, (.25, 0, .75), 'black', 'braid', .7, 'black', f(-.5, .2, .1, .3, .1, .3, -.2, .6, .5, -.2, -.2, -.1, .9, .2, -.3, -.3), .5, .56, b(-.4, .5, -.3, .5), .3, None, 'red', browk=1.25, cloth=('crew', 'cream'), long=.95),
    'rope maker': one('Rope maker', 'male', .92, 1.65, .30, 7.3, (.3, 0, .7), 'white', 'short', .5, 'black', f(0, .3, -.6, .6, .5, .5, .4, 0, .3, 0, .1, -.2, .2, -.3, -.5, .8), .56, .34, b(-.3), .4, 'moustache', 'blue', stoop=.5, wear='wrap', long=.9, cloth=('cream', 'crew')),
    'fisher': one('Fisher', 'female', .22, 1.70, .27, 7.9, (.8, .2, 0), 'dark', 'curls', 3.4, 'brown', f(.5, -.4, .3, .5, 1.1, -.4, .5, .7, -.7, .7, .3, .3, 0, -.1, -.2, 0), .95, .60, b(.8, .2, .1, 0), .3, None, 'red', volume=2., wear='shorts', cloth=('crew', 'cream')),
    'salt maker': one('Salt maker', 'male', .58, 1.77, .13, 6.9, (.3, 0, .7), 'black', 'curls', 2.4, 'amber', f(.1, .8, -1., .5, -.3, .8, .6, -.1, .8, -.5, .7, -.3, -.5, -.2, -.5, .3), .66, .18, b(-.1, -.2, -.6), .8, 'short', 'blue', cloth=('cream', 'crew'), scar=('cheek', 1)),
    'smith': one('Smith', 'male', .36, 1.79, .22, 9.2, (1., 0, 0), 'black', 'tight', 4, 'black', f(.8, -.1, .3, .4, 1., -.2, .5, .9, -.7, .6, .2, .2, .1, -.1, -.2, -.3), 1., .72, b(.9, .4, .2), .1, 'short', 'red', cloth=('crew', 'cream')),
    'ferry hand': one('Ferry hand', 'female', .14, 1.72, .20, 8.3, (1., 0, 0), 'black', 'rows', 4, 'brown', f(-.2, .1, 0, 0, .7, -.5, -.6, 1., -.6, .5, .6, .3, .6, .3, -.1, -.5), .80, .44, b(.2, .1, -.6, .7), .5, None, 'blue', cloth=('ochre', 'crew')),
    'grower': one('Grower', 'female', .30, 1.76, .09, 8.9, (.75, 0, .25), 'brown', 'locs', 4, 'black', f(-.5, .7, -.7, .1, .1, .1, -.7, .7, .3, 0, .8, 0, .5, .4, -.3, -.1), .6, .28, b(-.2, -.4, -.7, .2), .2, None, 'red', cloth=('cream', 'crew'), long=.9),
    'singer': one('Singer', 'male', .18, 1.92, .05, 9.8, (.8, 0, .2), 'black', 'shaved', 4, 'black', f(-.3, .8, -.8, .2, .3, .1, -.2, .6, .1, .1, .7, .1, .1, 0, -.4, .3), .66, .16, b(.2, -.3, -.8), 0, None, 'blue', wear='shorts', cloth=('ochre', 'crew')),
    'old singer': one('Lore keeper', 'female', .98, 1.60, .03, 9.4, (.9, 0, .1), 'white', 'tight', 4, 'brown', f(-.1, .4, -.4, .4, .7, 0, 0, .5, -.3, .2, .8, .1, 0, -.2, -.3, .7), .5, .42, b(-.3, .2, .2, .2), .1, None, 'red', stoop=.6, cloth=('green', 'crew'), long=1.),
}


def child_of(m, w, sex, age, height, seed, **k):
    g = np.random.default_rng(seed)
    t = lambda x, y, own=0.: float(x + (y - x) * g.uniform(.25, .75) + g.normal(0, own))
    face = {n: float(np.clip(t(m['face'].get(n, 0), w['face'].get(n, 0), .15) * .75, -1.1, 1.1)) for n in FACE_NUMBERS}
    face['full'] = max(face['full'], -.3)
    face['brow'] = min(face['brow'], 0)
    young = lambda p: p.get('was', p['hair'])
    ha, hb = sorted((DARKER.index(young(m)), DARKER.index(young(w))))
    hair = DARKER[int(round(ha + (hb - ha) * g.uniform(.05, .55)))]
    ia, ib = sorted((DEEPER.index(m['iris']), DEEPER.index(w['iris'])))
    iris = DEEPER[int(round(ia + (ib - ia) * g.uniform(0, .6)))]
    curl = float(np.clip(t(m['curl'], w['curl'], .3), 0, 4))
    ways = [q for q in WAYS[sex][int(round(curl))] if q not in ('shaved', 'topknot', 'bun', 'tail', 'braid')] or ['mop']
    base = tuple(t(x, y) for x, y in zip(m['base'], w['base']))
    base = tuple(x / sum(base) for x in base)
    skin = float(np.clip(t(m['tone'], w['tone'], .25), 1, 10))
    p = one('Child', sex, age, height, t(m['lat'], w['lat']), skin, base, hair, str(g.choice(ways)), curl, iris, face, t(m['muscle'], w['muscle']) * .7, float(np.clip(t(m['fat'], w['fat']) * .85, .3, .75)), None,
            t(m['warm'], w['warm']), None, w['crew'], wear='shorts', cloth=[('cream', 'crew'), ('ochre', 'crew'), ('crew', 'cream')][g.integers(3)], seed=seed)
    if skin < 4 and (m.get('freckles') or w.get('freckles')):
        p['freckles'] = 18
    p.update(k)
    return p


HOMES = {
    'one shore': ('ice cutter', 'sled maker', None, [('female', -.75, 1.38, 11, dict(style='plaits')), ('male', -1., 1.12, 5, dict(style='short'))]),
    'two far shores': ('smith', 'baker', None, [('male', -.7, 1.42, 3, dict(style='curls', volume=1.3)), ('female', -1., 1.16, 21, dict(style='puffs'))]),
    'the south': ('salt maker', 'grower', 'old singer', [('female', -.8, 1.33, 9, dict(style='rows')), ('male', -1., 1.06, 17, dict(style='tight'))]),
}


def homes():
    out = {}
    for name, (m, w, elder, kids) in HOMES.items():
        out[name] = [GROWN[m], GROWN[w]] + ([GROWN[elder]] if elder else []) + [child_of(GROWN[m], GROWN[w], *k[:4], **k[4]) for k in kids]
    return out


def crowd():
    kids = [p for h in homes().values() for p in h if p['age'] < 0]
    names = {'one shore': .9, 'two far shores': .5, 'the south': .12}
    for i, p in enumerate(kids):
        p['lat'] = list(names.values())[i // 2] + (.035 if i % 2 else -.03)
    return sorted(list(GROWN.values()) + kids, key=lambda p: -p['lat'])


def abroad(p, i):
    pick = lambda L: L[i % len(L)]
    lat, old, child, crew = p['lat'], p['age'] > .75, p['age'] < 0, 'crew'
    if lat > .68:
        d = dict(top='jersey', wear='trousers', feet='boots', cloth=pick([('slate', 'oat'), ('rust', 'brown'), ('moss', 'oat'), ('crew', 'brown'), ('oat', 'slate')]), on=pick(['cap', 'hood', 'cap']), wool=pick(['oat', 'slate', 'moss', 'rust', 'wool']), leather=pick(['hide', 'dark hide']))
        if p['wear'] == 'wrap':
            d.update(wear='wrap', long=1.12, cloth=(d['cloth'][0], 'crew') if d['cloth'][0] != 'crew' else d['cloth'])
        if lat > .80 and not child and i % 3 != 1:
            d['over'] = pick(['wool', 'oat', 'grey wool'])
        return d
    if lat < .28:
        d = dict(top='robe', wear='wrap', long=1.30, feet='sandals', cloth=(pick(['sand', 'rust', 'cream', 'moss', 'crew', 'ochre', 'plum', 'slate']), 'crew'), on='headcloth', linen=pick(['cream', 'ochre', 'sand', 'rust', 'slate']))
        if child:
            d.update(long=1.0)
        return d
    if lat > .56:
        return dict(top='jersey', feet='sandals')
    return dict(feet='sandals') if lat < .4 else {}


SHORES = [
    (.95, (0, .05, .95), 1.6, .7, ['fair', 'red', 'pale', 'light brown', 'sandy'], ['blue', 'grey', 'green'], f(.2, .2, 0, .2, -.3, -.1, .3, -.3, .6, .1, -.2, -.1, 0, -.2, -.5)),
    (.95, (0, .95, .05), 3.2, 0, ['black', 'dark'], ['black', 'brown'], f(.2, -.4, .4, -.3, .1, -.4, -.4, 0, -.8, .2, 1., .3, -.6, .5, .9)),
    (.76, (0, .15, .85), 2.4, .8, ['ash', 'brown', 'chestnut', 'sandy', 'auburn'], ['grey', 'green', 'hazel', 'blue'], f(.3, -.1, .1, .1, 0, -.3, .1, -.1, .2, .4, .5, 0, -.2, .1, -.2)),
    (.62, (.1, .02, .88), 3.9, 1.9, ['dark', 'brown', 'black', 'chestnut'], ['hazel', 'brown', 'green'], f(.1, .3, -.2, .6, -.1, .6, .3, .2, .8, -.4, 0, -.3, .1, 0, -.6)),
    (.60, (0, 1., 0), 3.8, .1, ['black', 'dark'], ['black', 'brown'], f(-.1, -.2, .1, -.3, .2, -.3, -.4, .2, -.8, .3, .4, .2, -.4, .3, .9)),
    (.47, (.1, .85, .05), 5.1, .3, ['black', 'dark'], ['black', 'brown'], f(-.2, -.3, .1, -.2, .6, -.4, -.3, .5, -.7, .4, .5, .3, 0, .4, .5)),
    (.50, (.35, .6, .05), 5.9, 1.5, ['black', 'dark'], ['brown', 'black'], f(.7, -.2, .5, .4, .9, -.1, .4, .6, -.4, .6, .4, .3, .1, 0, 0)),
    (.52, (0, .72, .28), 5.4, .1, ['black'], ['brown', 'black'], f(.4, .1, .1, .6, .3, .7, .2, 0, .4, -.2, .9, .1, -.4, .1, .3)),
    (.36, (.25, .02, .73), 6.7, 1., ['black', 'dark'], ['black', 'brown', 'amber'], f(-.2, .2, 0, .4, .2, .4, .1, .4, .4, -.2, -.1, -.1, .5, .1, -.4)),
    (.18, (.3, 0, .7), 6.5, 2.4, ['black', 'dark'], ['amber', 'brown', 'hazel'], f(0, .5, -.6, .6, -.1, .7, .4, .1, .7, -.5, .4, -.2, -.2, -.1, -.5)),
    (.28, (1., 0, 0), 8.8, 4, ['black'], ['black', 'brown'], f(.3, -.1, .1, .2, .9, -.2, .1, .8, -.6, .5, .3, .2, .2, 0, -.1)),
    (.08, (.78, 0, .22), 9., 3.8, ['black'], ['black', 'brown'], f(-.3, .6, -.6, .2, .3, .1, -.3, .6, .1, .1, .7, .1, .3, .2, -.3)),
]


def born(lat, mixture, sex, age, g):
    wide = .10 + .60 * mixture
    if g.random() < .12 + .28 * mixture:
        wide = 2.
    share = np.exp(-(np.array([(s[0] - lat) / wide for s in SHORES]) ** 2))
    share = share / share.sum()
    a, c = (SHORES[g.choice(len(SHORES), p=share)] for _ in range(2))
    k = g.uniform(.25, .75) if g.random() < .25 + .45 * mixture else 0.
    mix = lambda x, y: x * (1 - k) + y * k
    main = a if g.random() > k else c
    face = {n: float(np.clip(mix(a[6][n], c[6][n]) + g.normal(0, .38), -1.1, 1.1)) for n in FACE_NUMBERS}
    skin = float(np.clip(mix(a[2], c[2]) + g.normal(0, .6), 1, 10))
    curl = float(np.clip(mix(a[3], c[3]) + g.normal(0, .3), 0, 4))
    male, old = sex == 'male', age > .75
    dark = a if a[2] > c[2] else c
    was = str(g.choice((dark if k else a)[4]))
    height = float(np.clip(g.normal(1.75 if male else 1.63, .065), 1.5, 1.95)) - .05 * old
    way = str(g.choice(WAYS[sex][int(round(curl))]))
    if male and old and g.random() < .5:
        way = 'fringe'
    hair = str(g.choice(['grey', 'white'])) if old else 'pepper' if age > .5 and g.random() < .6 else was
    beard = str(g.choice(['full', 'short', 'moustache', 'chin', 'stubble', 'long' if old else 'short', 'none', 'none', 'none'])) if male else None
    p = one('', sex, age, height, lat, skin, tuple(mix(x, y) for x, y in zip(a[1], c[1])), hair, way, curl, str(g.choice(main[5])), face, float(g.uniform(.45, .95)), float(np.clip(g.normal(.58, .22), .15, 1)),
            {n: float(np.clip(g.normal(0, .5), -1, 1)) for n in ('shoulders', 'chest', 'waist', 'hips')}, float(g.uniform(-.2, .8)), None if beard == 'none' else beard, ('red', 'blue')[g.integers(2)], was=was, seed=int(g.integers(1e6)))
    p['cloth'] = [('crew', 'cream'), ('cream', 'crew'), ('ochre', 'crew'), ('green', 'crew')][g.integers(4)]
    p['long'] = float(g.uniform(.6, .95))
    p['stoop'] = float(g.uniform(.3, .9)) if old else 0
    if skin < 3.2 and g.random() < .5:
        p['freckles'] = 22
    if g.random() < .3:
        p['volume'] = 1.7
    return p


VILLAGE = [('A grower\'s family and a grandmother', 2, 1, 2), ('A weaver and her mother', 1, 1, 0), ('An old net-mender alone', 0, 1, 0), ('A fisher\'s family', 2, 0, 3), ('Two young fishers', 2, 0, 0),
           ('The boatwright\'s family', 2, 0, 1), ('An old couple', 0, 2, 0), ('A family who fish the reef on foot', 2, 0, 2)]


def village(seed=30, lat=.45, mixture=.85):
    out = []
    for i, (name, grown, old, kids) in enumerate(VILLAGE):
        g = np.random.default_rng([seed, i])
        crew = ('red', 'blue')[i % 2]
        L = []
        for j in range(grown):
            sex = 'female' if 'her mother' in name else ('male', 'female')[(j + (grown == 2 and i % 3 == 0)) % 2]
            L.append(born(lat, mixture, sex, float(g.uniform(.10, .22) if 'young' in name else g.uniform(.2, .55)), g))
        for j in range(old):
            sex = 'female' if old == 1 and grown else ('male', 'female')[j % 2]
            e = born(lat, mixture, sex, float(g.uniform(.88, 1.)), g)
            if grown:
                own = next(p for p in L if p['sex'] == 'female')
                own.update({n: v for n, v in like(own, e, g).items()})
            L.append(e)
        parents = [p for p in L if .0 < p['age'] < .75]
        for j in range(kids):
            age = [-.55, -.8, -1.][j if kids > 1 else 1]
            L.append(child_of(parents[0], parents[1], ('female', 'male')[int(g.integers(2)) if j else i % 2], age, {-.55: 1.44, -.8: 1.28, -1.: 1.08}[age] + float(g.normal(0, .02)), int(g.integers(1e6))))
        for p in L:
            p['crew'] = crew
        out.append((name, L))
    return out


def like(own, parent, g):
    k = g.uniform(.45, .65)
    skin = float(own['tone'] * (1 - k) + parent['tone'] * k)
    return dict(face={n: own['face'][n] * (1 - k) + parent['face'][n] * k for n in FACE_NUMBERS}, base=tuple(x * (1 - k) + y * k for x, y in zip(own['base'], parent['base'])), tone=skin, skin=tone(skin, own['warm']))


def spread(people):
    t = np.array([p['tone'] for p in people])
    return int((t < 3.7).sum()), int(((t >= 3.7) & (t < 6.85)).sum()), int((t >= 6.85).sum())


if __name__ == '__main__':
    c = crowd()
    print(len(c), 'fair, middle, dark', spread(c), 'women', sum(p['sex'] == 'female' for p in c if p['age'] > 0), 'men', sum(p['sex'] == 'male' for p in c if p['age'] > 0), 'children', sum(p['age'] < 0 for p in c))
    for p in c:
        print(p['trade'], p['sex'], round(p['lat'], 2), round(p['tone'], 1), p['hair'], p['style'], p['iris'])
    v = [p for _, h in village() for p in h]
    print('village', len(v), spread(v), [round(p['tone'], 1) for p in v])
    for lat, mix in ((.95, 0), (.45, 0), (.45, 1), (.1, 0)):
        print('lat', lat, 'mixture', mix, spread([born(lat, mix, 'male', .3, np.random.default_rng(i)) for i in range(300)]))
