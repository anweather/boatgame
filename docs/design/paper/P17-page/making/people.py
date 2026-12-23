# The people of P17's page, drawn in Blender by the figure makers of feature/149-nine-peoples: the village round its fire from where the crew sits, with any of the four guests in their places, singing, silent, and one of them looking up; the same faces close to; and each guest on the quay, over that city's own dusk. The fire's flames are left out: the page draws them moving. `PEOPLE=<its making folder> python people.py <out folder> <samples> <shot> ...`; `sheet` lists the shots.
import os, sys
sys.path.insert(0, os.environ['PEOPLE'])
HERE_OUT = os.path.abspath(sys.argv[1])
from folk_of import *
import crowd as K
import folk
import render as R
import bpy
from draw import put
from dusk import light, wear_srgb

WIDE = (1600, 900)
GLOW = (1., .50, .19)
LOOKING = [*folk.LOOKS, *folk.EYES]


def person_of(city, outfit, sex, age, seed, **more):
    g = np.random.default_rng(seed)
    if age < 0:
        a, b = K.born(BOOK[city]['lat'], .3, 'male', .4, g), K.born(BOOK[city]['lat'], .3, 'female', .35, g)
        p = K.child_of(a, b, sex, age, more.pop('height', 1.30), seed)
    else:
        p = K.born(BOOK[city]['lat'], BOOK[city]['mixture'], sex, age, g)
        p['stoop'] = p['stoop'] * .6
        near = [w for w in K.WAYS[sex][int(round(p['curl']))] if w in NEAT[sex]]
        if p['style'] not in near and near:
            p['style'] = near[seed % len(near)]
    p.update(more)
    o = {k: v for k, v in BOOK[city]['outfits'][outfit].items() if k not in ('held', 'top load', 'back')}
    names(city)
    import hashlib
    key = f'p17-{city}-{outfit}-{sex}-{age}-{seed}-{sorted(more.items())}'
    key = f'p17-{city}-{outfit}-' + hashlib.md5(key.encode()).hexdigest()[:12]
    return kept(key, lambda: slim(dressed(p, city, o, looks=LOOKING)))


CAST = {
    'mender': ('home', 'weaver', 'female', .93, 12),
    'boatwright': ('home', 'boatwright', 'male', .42, 21),
    'weaver': ('home', 'grower', 'female', .36, 33),
    'old man': ('home', 'elder', 'male', .96, 44),
    'girl': ('home', 'child', 'female', -.8, 55),
    'hens': ('hulks', 'net seller', 'female', .97, 63),
    'bell': ('cone', 'smith', 'male', -.8, 74),
    'seedlings': ('giant', 'weed carrier', 'male', .44, 85),
    'boat': ('rookery', 'lift-keeper', 'female', .46, 97),
}
SOFTER = dict(jaw=-.6, length=-.1, full=.25, nose=.2, nostrils=0, bridge=-.1, brow=-.7, lips=.5)
MORE = {
    'bell': dict(height=1.42, style='mop'), 'mender': dict(style='bun', face=SOFTER), 'weaver': dict(style='bob', face=dict(SOFTER, lips=.8)),
    'hens': dict(style='bun', face=dict(SOFTER, full=.5, nose=.45)), 'boat': dict(face=dict(SOFTER, jaw=-.2)),
}


def who(name):
    return person_of(*CAST[name], **MORE.get(name, {}))


def hen(at, turn, colour):
    B = rot((0, 0, 1), turn)
    P = lambda *v: B @ np.array(v, float) + at
    comb, beak = (.72, .16, .10), (.85, .62, .22)
    return [lathe([(-.075, .03), (-.045, .078), (.010, .088), (.055, .05), (.075, .012)], 8, [colour] * 4, at=P(0, .02, 0)), stick(P(0, -.03, .03), P(0, -.085, .125), .036, np.array(colour) * 1.06, 6, .024),
            lump(P(0, -.092, .135), .033, np.array(colour) * 1.1, n=2, m=6), stick(P(0, -.115, .135), P(0, -.150, .126), .010, beak, 4, .002), slab(P(0, -.090, .172), (.010, .042, .022), comb), lump(P(0, -.116, .108), .010, comb, n=2, m=5),
            stick(P(0, .07, .03), P(0, .135, .105), .030, np.array(colour) * .8, 5, .010)]


def basket(at):
    straw, dark = np.array((.76, .60, .34)), np.array((.52, .39, .22))
    out = [lathe([(-.13, .13), (-.10, .20), (-.03, .235), (.04, .255), (.05, .245)], 12, [dark, straw, dark * 1.2, straw * 1.08], at=at)]
    for i, c in enumerate([(.62, .30, .16), (.86, .82, .74), (.26, .20, .18), (.70, .42, .20), (.80, .74, .62), (.45, .24, .15)]):
        a = i * 1.047 + .25
        out += hen(at + np.array([np.cos(a) * .135, np.sin(a) * .115, .075]), a * 1.7 + 1.1, c)
    return out


def bell(at, size=1.):
    bronze = np.array((.66, .42, .17))
    q = [(-.20, .205), (-.18, .200), (-.10, .160), (.02, .130), (.12, .115), (.17, .075), (.185, .02)]
    return [lathe([(z * size, r * size) for z, r in q], 14, [bronze * v for v in (1.1, .8, .95, 1., 1.05, 1.1)], at=at), line([at + np.array([.05 * np.cos(a), 0, .185 + .05 * np.sin(a)]) * size for a in np.linspace(0, 3.14, 7)], .014 * size, bronze * .7, 5), lump(at + np.array([0, 0, -.20]) * size, .035 * size, (.2, .17, .15), n=2, m=6)]


def tray(at, turn=0.):
    wood, soil, g = (.50, .37, .24), (.20, .14, .10), np.random.default_rng(3)
    out = [slab(at, (.56, .34, .035), wood), slab(at + [0, 0, .025], (.52, .30, .03), soil)]
    out += [slab(at + np.array(v), s, np.array(wood) * 1.15) for v, s in (((0, .17, .025), (.58, .02, .075)), ((0, -.17, .025), (.58, .02, .075)), ((.285, 0, .025), (.02, .34, .075)), ((-.285, 0, .025), (.02, .34, .075)))]
    for i in range(7):
        for j in range(4):
            b = at + np.array([-.225 + i * .075, -.11 + j * .073, .035]) + np.r_[g.normal(0, .008, 2), 0]
            h, c = g.uniform(.06, .12), np.array((.36, .56, .22)) * g.uniform(.8, 1.25)
            out.append(stick(b, b + [0, 0, h], .004, c, 3))
            out += [stick(b + [0, 0, h * .8], b + [np.cos(a) * .035, np.sin(a) * .035, h + .02], .013, c, 4, .002) for a in (g.uniform(0, 3), g.uniform(3, 6.2))]
    return out


def faced(name, what, seed, looks, side=0., down=0., load=None):
    f = who(name)
    s, props, glow, seat = posed(f, what, seed, False)
    s.head(side, down)
    if load == 'hug':
        J, k = f['d']['J'], f['p']['height'] / 1.76
        for q, sg in (('l', 1), ('r', -1)):
            f0, n0 = handframe(J, q)
            s.arm(q, np.array([sg * .17, -.40, 1.03 if q == 'l' else .92]) * k, fr3((-sg * .8, -.6, -.1), (-sg * .7, .7, .1)) @ fr3(f0, n0).T, (.9, .4, -.8))
    rig = s.solve()
    items = s.dress(f, dict(looks, Seated=seated_share(rig)), 'hat' in f['parts'])
    low = 0 if what == 'floor' else min(X[:, 2].min() for a, q, X, N in items if a in ('skin', 'feet', 'soles'))
    return [(a, q, X - [0, 0, low], N) for a, q, X, N in items], seat


def stand(items, at, turn):
    for a, q, X, N in placed(items, at, turn):
        put(q, X, N)


def things(pieces, at, turn):
    B = rot((0, 0, 1), turn)
    for q in pieces:
        put(q, q.V @ B.T + np.array(at, float))


SING = {'mender': dict(SayOh=.95, Moved=.35), 'boatwright': dict(SayAh=.75), 'weaver': dict(SayOh=.8, Smile=.1), 'old man': dict(SayAh=.6, Blink=.75), 'girl': dict(SayOh=.9), 'hens': dict(SayOh=.9, Moved=.7), 'bell': dict(SayAh=.8, Moved=.4), 'seedlings': dict(SayOh=.8, Moved=.4, Blink=.25), 'boat': dict(SayAh=.8, Moved=.3)}
HUSH = {'mender': dict(Smile=0), 'boatwright': dict(Smile=0), 'weaver': dict(Sad=.25), 'old man': dict(Blink=.5), 'girl': dict(Smile=0)}
SEATS = {
    'mender': ('sit', (-.56, 1.42), .16, 0), 'boatwright': ('sit', (.52, 1.50), -.10, 0), 'weaver': ('sit', (1.30, 1.16), -.42, 0), 'old man': ('sit', (-1.36, 1.14), .44, 0), 'girl': ('floor', (.98, .42), -.62, .06),
    'hens': ('sit', (-2.12, .74), .62, 0), 'bell': ('floor', (-1.24, -.10), .80, .06), 'seedlings': ('sit', (2.14, .72), -.62, 0), 'boat': ('floor', (1.52, -.28), -.86, .06),
}


def ground(sand=(.60, .47, .33)):
    g = np.random.default_rng(8)
    X = np.array([[x + g.normal(0, .07), y + g.normal(0, .07), g.normal(0, .012)] for y in np.arange(-3, 6.3, .42) for x in np.arange(-6.3, 6.4, .42)])
    nx = len(np.arange(-6.3, 6.4, .42))
    F, C = [], []
    for j in range(len(X) // nx - 1):
        for i in range(nx - 1):
            a = j * nx + i
            F += [(a, a + 1, a + nx + 1), (a, a + nx + 1, a + nx)]
            C += [np.array(sand) * g.uniform(.93, 1.07)] * 2
    put(Piece(X, np.array(F), np.array(C)))


def log(a, b, r):
    put(stick((*a, r), (*b, r), r, (.40, .28, .19), 11))


def hearth():
    for i in range(11):
        a = i * 2 * np.pi / 11
        put(lump((np.cos(a) * .43, np.sin(a) * .43, .07), .115 + .02 * (i % 3), (.40, .38, .36), n=2, m=7, seed=i))
    for i in range(5):
        a = i * .63 + .2
        put(stick((-np.cos(a) * .33, -np.sin(a) * .33, .05), (np.cos(a) * .30, np.sin(a) * .30, .16), .048, (.15, .10, .08), 6))


def begin(dim=1.):
    R.reset()
    s = bpy.context.scene
    s.render.film_transparent = True
    s.render.image_settings.color_mode = 'RGBA'
    R.world((.30, .33, .56), .34 * dim)


def firelight(watts=150):
    light((0, -.05, .62), GLOW, watts, .16)
    light((.03, .02, .28), (1., .40, .12), watts * .22, .12)


def circle(state, guests):
    begin()
    ground()
    hearth()
    firelight()
    light((-2.4, -4.4, 2.8), (.50, .56, .82), 60, 1.4)
    light((-.75, -1.05, .75), GLOW, 26, .3)
    light((.75, -1.05, .75), GLOW, 26, .3)
    log((-2.45, .92), (-1.02, 1.56), .19)
    log((-.98, 1.72), (1.02, 1.78), .19)
    log((1.02, 1.62), (2.45, .86), .19)
    for n, (what, at, turn, up) in SEATS.items():
        if n not in ('mender', 'boatwright', 'weaver', 'old man', 'girl') and n not in guests:
            continue
        guest = n in guests
        look, side, down = dict(SING[n] if state == 'sing' and not guest else HUSH.get(n, dict(Smile=.05))), .0, .16
        if state == 'look' and n == 'mender':
            look, side, down = dict(Listening=.35, LookUp=.10, Moved=.30), -.03, -.05
        if state == 'sing' and n in ('boatwright', 'girl'):
            side = .18 if n == 'boatwright' else -.15
        if state != 'sing' and not guest:
            down = .30 if state == 'hush' or n != 'girl' else .12
        items, seat = faced(n, what, 7, look, side, down)
        stand(items, (*at, 0), turn)
    x, y = SEATS['hens'][1]
    if 'hens' in guests:
        things(basket(np.zeros(3)), (x + .02, y - .62, .15), .3)
    if 'bell' in guests:
        things(bell(np.zeros(3), .72), (-.86, -.52, .16), .2)
    if 'seedlings' in guests:
        things(tray(np.zeros(3)), (2.02, .10, .03), -.5)
    shot(f'circle-{state}-{"".join(g[0] if g != "boat" else "o" for g in guests) or "none"}', (0, -3.95, 1.26), (0, .8, .74), 33.5)


def shot(name, eye, at, fov, res=WIDE):
    R.shot(os.path.join(HERE_OUT, name + '.png'), eye, at, res, fov=fov, samples=SAMPLES)


def close(name, state):
    begin(.9)
    ground()
    f = who(name)
    k = f['p']['height'] / 1.76
    mender = name == 'mender'
    looks = {'sing': SING[name], 'wait': dict(Moved=.35), 'look': dict(Listening=.30, Moved=.35)}[state]
    side, down = {'sing': (-.10, -.04), 'wait': (-.16, .24), 'look': (.02, .0)}[state]
    items, seat = faced(name, 'sit', 7, looks, side, down)
    stand(items, (0, 0, 0), .10)
    if name == 'hens':
        things(basket(np.zeros(3)), (.02, -.42, .58), .3)
    if name == 'bell':
        things(bell(np.zeros(3), .62), (.02, -.36, .60), .2)
    if name == 'seedlings':
        things(tray(np.zeros(3)), (0, -.46, .56), .1)
    top = max(X[:, 2].max() for a, q, X, N in items if a == 'skin')
    light((.42, -1.15, .45), GLOW, 74, .16)
    light((-.5, -1.7, top + .1), (1., .62, .34), 11, .3)
    light((-1.6, .9, 1.9), (.44, .46, .86), 34, .7)
    eye = np.array([-.10, -1.95, top - .16])
    shot(f'close-{name}-{state}', eye, (.22 if not mender else .17, 0, top - .19), 20)


QUAY = {'hens': (.62, (1., .62, .30)), 'bell': (.55, (1., .42, .18)), 'seedlings': (.60, (1., .80, .58)), 'boat': (.58, (1., .70, .36))}


def quay(name):
    begin(1.3)
    k = who(name)['p']['height'] / 1.76
    x, glow = QUAY[name]
    items, seat = faced(name, dict(hens='give', bell='stand', seedlings='give', boat='stand')[name], 4, dict(Smile=.18, Moved=.30), -.04, .02, 'hug' if name == 'bell' else None)
    stand(items, (0, 0, 0), -.16)
    hands = dict(hens=(0, -.50, 1.10), bell=(0, -.33, .99), seedlings=(0, -.50, 1.045), boat=None)[name]
    if hands is not None:
        things(dict(hens=basket, bell=lambda at: bell(at, .78), seedlings=tray)[name](np.zeros(3)), rot((0, 0, 1), -.16) @ (np.array(hands) * k), -.16)
    light((-1.5, -1.5, 1.9 * k), glow, 260 if name == 'bell' else 165, .20)
    light((1.7, 1.3, 2.3), (.86, .52, .60), 170, .9)
    light((1.6, -2.6, 1.8), (.60, .60, .86), 75, 1.2)
    shot(f'quay-{name}', (-.0, -3.1 * k, 1.36 * k), (-.62 * k, 0, 1.16 * k), 27)


SHOTS = {}
for state in ('sing', 'hush', 'look'):
    for guests in ((), ('hens', 'seedlings'), ('bell', 'boat'), ('hens', 'bell', 'seedlings', 'boat')):
        SHOTS[f'circle-{state}-{len(guests)}{guests[0][0] if guests else ""}'] = lambda state=state, guests=guests: circle(state, guests)
for n in ('hens', 'bell', 'seedlings', 'boat'):
    SHOTS[f'close-{n}-wait'] = lambda n=n: close(n, 'wait')
    SHOTS[f'close-{n}-sing'] = lambda n=n: close(n, 'sing')
    SHOTS[f'quay-{n}'] = lambda n=n: quay(n)
SHOTS['close-mender-look'] = lambda: close('mender', 'look')

if __name__ == '__main__':
    SAMPLES = int(sys.argv[2])
    if sys.argv[3:] == ['sheet']:
        print(' '.join(SHOTS))
    if len(sys.argv) > 3 and sys.argv[3] == 'small':
        WIDE = (640, 360)
        shot.__defaults__ = (WIDE,)
        sys.argv.pop(3)
    for a in sys.argv[3:]:
        if a in SHOTS:
            SHOTS[a]()
