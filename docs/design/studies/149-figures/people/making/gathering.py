# The pictures of the crowd of thirty: in home's clothes and their own, face by face, by household, the home village, the looks, and on the raft.
import sys
from pictures import *
import crowd as K

HATTED = {'cooper', 'cook', 'rope maker', 'singer', 'carpenter'}


def height_order(people):
    pairs = []
    for i in range(0, len(people), 2):
        a, c = people[i], people[i + 1]
        pairs += [(i, a, 1), (i + 1, c, 0)] if a['height'] >= c['height'] else [(i, a, 0), (i + 1, c, 1)]
    return pairs


def step(x0, x1, high, y=.55, deep=1.6):
    X = np.array([[x0, y, 0], [x1, y, 0], [x1, y, high], [x0, y, high], [x0, y + deep, high], [x1, y + deep, high]], float)
    put(Piece(X, np.array([(0, 1, 2), (0, 2, 3), (3, 2, 5), (3, 5, 4)]), (.70, .70, .66)))


def rank(clothes):
    c = K.crowd()
    studio()
    step(-.65, 11.10, .78)
    order = height_order(c)
    place = {i: n * .725 + (0 if side else .3625) for side in (0, 1) for n, (i, _, _) in enumerate(q for q in order if q[2] == side)}
    for i, p, back in order:
        q = dict(p, dress=K.abroad(p, i)) if clothes == 'own' else p
        f = person('man', p=q)
        hat = clothes == 'own' or p['trade'].lower() in HATTED
        lay(standing(f).dress(f, .3, hat), (place[i], 1.0 if back else 0, 0), .10 if i < 15 else -.02)
        if back:
            for o in list(bpy.context.scene.collection.objects)[-len(f['parts']) + (0 if hat else 1):]:
                o.location.z += .78
    shot(f'crowd_{clothes}', (5.22 + .6, -16, 2.6), (5.22, .4, 1.375), (3200, 860), ortho=3.0)


def home(_):
    rank('home')


def own(_):
    rank('own')


def rest(part):
    c = K.crowd()
    k = int(part)
    studio()
    for i in range(k, 30, 3):
        f = person('man', p=c[i])
        z = f['d']['fr']['e'][2]
        lay(Pose(f['d']).dress(f, .12, False), (i * .9, 0, 4 - z), 0, False)
        shot(f'rest_{i}', (i * .9 + .62, -2.3, 4.10), (i * .9, 0, 3.965), (400, 430), ortho=.40)


def households(part):
    k = int(part)
    people = list(K.homes().values())[k]
    studio()
    x = 0
    for p in people:
        w = .30 if p['age'] < 0 else .36
        x += w
        f = person('man', p=p)
        lay(standing(f).dress(f, .4, False), (x, 0, 0), .10)
        x += w
    shot(f'home_{k}', (x / 2 + 1.4, -14, 1.9), (x / 2, 0, .97), (900, 520), ortho=2.10)
    studio()
    for i, p in enumerate(people):
        f = person('man', p=p)
        z = f['d']['fr']['e'][2]
        lay(Pose(f['d']).dress(f, .3, False), (i * .9, 0, 4 - z), 0, False)
        shot(f'home_{k}_{i}', (i * .9 + .42, -2.3, 4.10), (i * .9, 0, 3.965), (400, 430), ortho=.40)


def village(part):
    k = int(part)
    studio()
    x = 0
    for name, people in K.village()[k * 4:k * 4 + 4]:
        for p in people:
            w = .30 if p['age'] < 0 else .37
            x += w
            f = person('man', p=p)
            lay(standing(f).dress(f, .35, False), (x, 0, 0), .10)
            x += w
        x += .30
    x -= .30
    shot(f'village_{k}', (x / 2 + 1.2, -14, 1.9), (x / 2, 0, .98), (2400, 520), ortho=2.24)


LOOK = [('At rest', dict(Smile=.1)), ('Smiling', dict(Smile=1.)), ('Laughing', dict(Laugh=1.)), ('Eyes shut', dict(Blink=1.)), ('Worried', dict(Worry=1.)), ('Surprised', dict(Surprise=1.)), ('Straining', dict(Effort=1.))]
FOUR = ['baker', 'boatwright', 'lamp keeper', 'grower']


def looks(part):
    k = int(part)
    studio()
    f = person('man', p=K.GROWN[FOUR[k]], looks=list(folk.LOOKS))
    z = f['d']['fr']['e'][2]
    for i, (_, look) in enumerate(LOOK):
        lay(Pose(f['d']).dress(f, look, False), (i * .9, 0, 4 - z), 0, False)
        shot(f'look_{k}_{i}', (i * .9 + .45, -2.3, 4.08), (i * .9, 0, 3.965), (330, 355), ortho=.40)


def deck(when):
    low = when == 'low'
    at_sea(low)
    Z = .28
    raft((0, 0, 0), Z, low)
    g = K.GROWN
    kid = K.homes()['two far shores'][2]
    act(person('man', p=g['ice cutter']), 'oar', (-.98, .05, Z), -.05, .6, hat=True)
    act(person('man', p=g['smith']), 'stand', (-.26, .42, Z), .05, .7, hat=False)
    act(person('man', p=g['sled maker']), 'wave', (.44, .72, Z), .0, .8, hat=True)
    act(person('man', p=kid), 'stand', (.10, -.50, Z), .10, .8, hat=True)
    act(person('man', p=g['trader']), 'sit', (1.16, .06, Z), -.25, .4, hat=True)
    eye = Z + 1.55
    shot(f'deck_{when}', (0, -4.3, eye), (0, 0, eye - .55), (1200, 840), fov=33)


def by_the_hut(_):
    R.reset()
    R.world((.66, .74, .82), 1.0, (.62, .74, .84))
    R.sun((.50, .62, -.62), 3.4, (1, .95, .87), .03)
    g = np.random.default_rng(3)
    X, Y = np.meshgrid(np.linspace(-14, 14, 36), np.linspace(-9, 19, 36))
    v = np.c_[X.ravel() + g.uniform(-.2, .2, X.size), Y.ravel() + g.uniform(-.2, .2, X.size), g.uniform(-.03, .03, X.size)]
    t = [q for r in range(35) for c in range(35) for q in ((r * 36 + c, r * 36 + c + 1, r * 36 + c + 37), (r * 36 + c, r * 36 + c + 37, r * 36 + c + 36))]
    put(Piece(v, np.array(t), shaded((.72, .64, .47), g, len(t), .03)))
    hut(HUT, 0, (-1.7, 4.0, .02), .35)
    rock(0, (3.05, 1.5, .0), .4, 1.0)
    p = K.GROWN
    kid = K.homes()['two far shores'][2]
    act(person('man', p=p['smith']), 'coconut', (-.95, .1, 0), .25, .7, hat=False)
    act(person('man', p=p['ice cutter']), 'stand', (-.10, .35, 0), .05, .5)
    act(person('man', p=p['sled maker']), 'wave', (.72, .25, 0), .0, .8, hat=False)
    act(person('man', p=kid), 'stand', (.32, -.35, 0), .10, .8, hat=False)
    act(person('man', p=p['trader']), 'stand', (1.50, .15, 0), -.15, .4)
    shot('by_the_hut', (.6, -5.0, 1.62), (.35, 0, 1.12), (1500, 840), fov=36)


PLACES = [('A far northern village', .95, .05), ('A far southern village', .08, .05), ('A small island near home', .47, .05), ('The home village', .45, .85), ('A great port', .45, 1.)]


def places(part):
    k = int(part)
    _, lat, mixture = PLACES[k]
    studio()
    for i in range(10):
        g = np.random.default_rng([7, k, i])
        p = K.born(lat, mixture, ('female', 'male')[i % 2], [.2, .35, .3, .5, .25, .4, .95, .15, .3, .6][i], g)
        f = person('man', p=p)
        z = f['d']['fr']['e'][2]
        lay(Pose(f['d']).dress(f, .25, False), (i * .9, 0, 4 - z), 0, False)
        shot(f'place_{k}_{i}', (i * .9 + .5, -2.3, 4.10), (i * .9, 0, 3.965), (240, 258), ortho=.40)


if __name__ == '__main__':
    for a in sys.argv[1:]:
        name, _, part = a.partition(':')
        globals()[name](part)
