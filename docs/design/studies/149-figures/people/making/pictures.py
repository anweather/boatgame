import sys
from scene import *

EVERY = ['man', 'woman', 'fisher', 'weaver', 'cook', 'grower', 'old man', 'old woman', 'boy', 'girl']
HUT = os.environ.get('HUT', os.path.join(folk.OUT, 'hut'))
SAMPLES = int(os.environ.get('SAMPLES', 40))


def shot(name, eye, at, size, **k):
    R.shot(os.path.join(folk.OUT, name + '.png'), eye, at, size, samples=SAMPLES, **k)


def strengths(which):
    studio()
    for i, w in enumerate(('man', 'woman')):
        f = person(w, which)
        print(which, w, count(f))
        s = standing(f)
        lay(s.dress(f, .2), (i * .95, 0, 0), .25)
        lay(s.dress(f, .2, False), (6 + i * .85, 0, 0), np.pi + .45)
        z = f['d']['fr']['e'][2]
        lay(s.dress(f, .2, False), (3 + i * .44, 0, 4 - z), 0, False)
    shot(f'strength_{which}_full', (3.475, -14, 2.2), (.475, 0, .93), (640, 660), ortho=2.0)
    shot(f'strength_{which}_back', (3.475 + 5.95, -14, 2.2), (6.425, 0, .93), (640, 660), ortho=2.0)
    shot(f'strength_{which}_face', (5.8, -9, 4.58), (3.22, 0, 3.995), (640, 430), ortho=.565)


def family(part):
    names = EVERY[:5] if part == '0' else EVERY[5:]
    if part in '01':
        studio()
        x = 0
        for i, w in enumerate(names):
            f = person(w)
            s = standing(f)
            lay(s.dress(f, .25, w in ('man', 'cook', 'old man', 'boy', 'weaver')), (i * .92, 0, 0), .12)
        rule(-.55)
        shot(f'family_{part}', (1.84 + 1, -14, 1.7), (1.80, 0, .96), (1500, 640), ortho=2.06)
    else:
        studio()
        for i, w in enumerate(EVERY):
            f = person(w)
            s = standing(f)
            lay(s.dress(f, .25, False), (i * .80, 0, 0), np.pi + .5)
        shot('family_back', (3.6 + 1, -14, 2.2), (3.6, 0, 1.00), (1500, 400), ortho=2.14)


def faces(part):
    names = EVERY[:5] if part[0] == '0' else EVERY[5:]
    smile = {'r': .12, 's': 1.}[part[1]]
    studio()
    for i, w in enumerate(names):
        f = person(w)
        s = Pose(f['d'])
        it = s.dress(f, smile, False)
        z = s.rig.at('head', f['d']['fr']['e'])[2]
        lay(it, (i * .9, 0, 4 - z), 0, False)
    im = []
    for i, w in enumerate(names):
        x = i * .9
        shot(f'face_{EVERY.index(w)}{part[1]}', (x + .62, -2.3, 4.10), (x, 0, 3.965), (400, 430), ortho=.40)


def poses(what):
    who = dict(oar='man', haul='woman', sit='fisher', lie='weaver', wave='girl', coconut='cook')[what]
    studio()
    f = person(who)
    s, Q, move = act(f, what, (0, 0, 0), dict(oar=.25, haul=.95, sit=.55, lie=1.25, wave=.1, coconut=.35)[what], smile=.5, hat=what in ('oar', 'sit', 'coconut'))
    at = lambda b: Q @ s.rig.P[b] + move
    if what == 'lie':
        shot('pose_lie', (.4, -9, 4.2), (-.84, 0, .25), (640, 505), ortho=1.60)
        return
    shot('pose_' + what, (2.2, -11, 2.6), (dict(oar=-.12, haul=.1).get(what, 0), 0, dict(sit=.72, wave=.80).get(what, .98)), (640, 700), ortho=dict(sit=1.70, wave=1.72, haul=2.10).get(what, 1.98))
    if what == 'oar':
        p = at('hand_l')
        shot('near_oar', p + [1.1, -2.2, .7], p + [-.02, -.05, -.02], (480, 400), ortho=.36)
        p = at('lowerarm_r')
        shot('near_elbow', p + [-1.3, -2.2, .5], p + [.05, 0, .05], (480, 400), ortho=.60)
    if what == 'haul':
        p = at('hand_r')
        shot('near_rope', p + [1.2, -2.2, .4], p + [.04, -.05, .10], (480, 400), ortho=.62)
    if what == 'sit':
        p = at('calf_l')
        shot('near_knee', p + [1.3, -2.2, .6], p + [-.10, 0, -.04], (480, 400), ortho=.70)


def crew(when):
    low = when.startswith('low')
    metres = int(when[3:])
    at_sea(low)
    Z = .28
    raft((0, 0, 0), Z, low)
    far = metres >= 40
    act(person('man', far=far), 'oar', (-.52, 0, Z), -.15, .6)
    f = person('woman', far=far)
    s = standing(f)
    s.head(-.12)
    lay(s.dress(f, .6), (.52, -.05, Z), -.22)
    eye = Z + 1.62
    h = {4: 760, 15: 420, 40: 210}[metres]
    w = {4: 900, 15: 420, 40: 280}[metres]
    drop = {4: .62, 15: .35, 40: .2}[metres]
    shot(f'crew_{when}', (0, -metres, eye), (0, 0, eye - drop), (w, h), fov=2 * np.degrees(np.arctan(h / 1080 * np.tan(np.radians(30)))))


def nearfar(_):
    studio()
    for i, w in enumerate(('man', 'woman')):
        for j, far in enumerate((False, True)):
            f = person(w, far=far)
            print(w, 'far' if far else 'near', count(f), {a: len(q.F) for a, q in f['parts'].items()})
            lay(standing(f).dress(f, .25), ((i + j * 2) * .95, 0, 0), .3)
    shot('nearfar', (4.4, -14, 2.2), (1.425, 0, .93), (1200, 620), ortho=2.0)


def beside(_):
    R.reset()
    R.world((.66, .74, .82), 1.0, (.62, .74, .84))
    R.sun((.50, .62, -.62), 3.4, (1, .95, .87), .03)
    g = np.random.default_rng(3)
    X, Y = np.meshgrid(np.linspace(-14, 14, 36), np.linspace(-9, 19, 36))
    v = np.c_[X.ravel() + g.uniform(-.2, .2, X.size), Y.ravel() + g.uniform(-.2, .2, X.size), g.uniform(-.03, .03, X.size)]
    f = [t for r in range(35) for c in range(35) for t in ((r * 36 + c, r * 36 + c + 1, r * 36 + c + 37), (r * 36 + c, r * 36 + c + 37, r * 36 + c + 36))]
    put(Piece(v, np.array(f), shaded((.72, .64, .47), g, len(f), .03)))
    hut(HUT, 0, (-1.7, 4.0, .02), .35)
    rock(0, (2.35, 1.1, .0), .4, 1.0)
    rock(1, (3.15, .35, .0), 1.4, 1.0)
    act(person('man'), 'coconut', (-.30, 0, .0), .20, .7)
    f = person('woman')
    act(f, 'wave', (.85, .15, .0), .02, .8, hat=False)
    shot('beside', (.9, -5.0, 1.62), (.45, 0, 1.20), (1600, 900), fov=36)


NUMBERS = list(folk.FACE_NUMBERS)


def numbers(part):
    studio()
    base_ = dict(folk.P['man'], beard=None, style='crop', age=.2, weather=.3, face={})
    n = 0
    for i, name in enumerate(NUMBERS):
        for j, k in enumerate((-1., 1.)):
            p = dict(base_, face={name: k})
            f = person('man', p=p)
            s = Pose(f['d'])
            lay(s.dress(f, .15, False), ((i + j * 8) * .9, 0, 4 - f['d']['fr']['e'][2]), 0, False)
    for i in range(8):
        for j in range(2):
            if (i % 2) == int(part):
                shot(f'number_{i}{j}', ((i + j * 8) * .9 + .62, -2.3, 4.10), ((i + j * 8) * .9, 0, 3.965), (230, 250), ortho=.40)


def stranger(i):
    g = np.random.default_rng(100 + i)
    sex = ('male', 'female')[i % 2]
    kin = [n for n in ('man', 'fisher', 'cook') if sex == 'male'] + [n for n in ('woman', 'weaver', 'grower') if sex == 'female']
    p = dict(folk.P[kin[g.integers(3)]])
    p['face'] = {n: float(g.uniform(-.9, .9)) for n in NUMBERS}
    p['age'] = float(g.choice([.15, .3, .45, .75]))
    p['weather'] = 2 if p['age'] > .7 else p['age'] * 2
    p['fat'], p['muscle'] = float(g.uniform(.35, .95)), float(g.uniform(.55, .95))
    a, b = np.array([.68, .48, .345]), np.array([.34, .22, .16])
    p['skin'] = tuple(a + (b - a) * g.uniform(0, 1))
    p['hair'] = 'grey' if p['age'] > .7 else str(g.choice(['black', 'dark', 'brown']))
    p['style'] = str(g.choice(['swept', 'topknot', 'curls', 'crop'] if sex == 'male' else ['braid', 'bun', 'long', 'crop', 'curls']))
    p['beard'] = [None, 'moustache', 'chin', 'full', None][g.integers(5)] if sex == 'male' else None
    return p


def strangers(part):
    studio()
    own = [i for i in range(10) if i % 2 == int(part)]
    for i in own:
        p = stranger(i)
        f = person('man', p=p)
        s = Pose(f['d'])
        lay(s.dress(f, .3, False), (i * .9, 0, 4 - f['d']['fr']['e'][2]), 0, False)
        shot(f'stranger_{i}', (i * .9 + .62, -2.3, 4.10), (i * .9, 0, 3.965), (360, 390), ortho=.40)


if __name__ == '__main__':
    for a in sys.argv[1:]:
        name, _, part = a.partition(':')
        globals()[name](part)
