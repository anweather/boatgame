import os, sys, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, 'out')
os.makedirs(OUT, exist_ok=True)
sys.path.append(os.path.join(HERE, '../../second/making'))
import mh
from geo import nrm, tris, vnormals, edges, lap, smooth, rot
from fig import base, frame, scalp, EAR, BODY, BE
from styles import LIPS, CHEEK, NOSE, FACE
from carve import carve, mirror_of

FACE_NUMBERS = {
    'jaw': ({'head/head-square': .6, 'chin/chin-width-incr': .7, 'chin/chin-bones-incr': .4, 'chin/chin-prominent-incr': .3},
            {'chin/chin-triangle': .7, 'chin/chin-width-decr': .5, 'chin/chin-bones-decr': .3}),
    'length': ({'head/head-scale-vert-incr': .55, 'chin/chin-height-incr': .5, 'head/head-rectangular': .3, 'cheek/*-cheek-volume-decr': .3},
               {'head/head-round': .7, 'head/head-scale-vert-decr': .45, 'chin/chin-height-decr': .4}),
    'full': ({'head/head-fat-incr': .7, 'cheek/*-cheek-volume-incr': .8, 'neck/neck-double-incr': .3},
             {'head/head-fat-decr': .6, 'cheek/*-cheek-volume-decr': .5, 'cheek/*-cheek-inner-decr': .5, 'cheek/*-cheek-bones-incr': .8}),
    'nose': ({'nose/nose-volume-incr': .6, 'nose/nose-scale-depth-incr': .5, 'nose/nose-scale-vert-incr': .4},
             {'nose/nose-volume-decr': .4, 'nose/nose-scale-depth-decr': .4, 'nose/nose-scale-vert-decr': .5}),
    'nostrils': ({'nose/nose-width3-incr': .8, 'nose/nose-width2-incr': .6, 'nose/nose-flaring-incr': .4},
                 {'nose/nose-width3-decr': .6, 'nose/nose-width2-decr': .3, 'nose/nose-point-width-decr': .4}),
    'bridge': ({'nose/nose-hump-incr': .9, 'nose/nose-greek-incr': .4, 'nose/nose-point-down': .4},
               {'nose/nose-curve-concave': .8, 'nose/nose-point-up': .5}),
    'brow': ({'eyebrows/eyebrows-trans-forward': 1., 'eyebrows/eyebrows-trans-down': .5, 'forehead/forehead-trans-backward': .4},
             {'eyebrows/eyebrows-trans-backward': .6, 'eyebrows/eyebrows-trans-up': .5, 'forehead/forehead-scale-vert-incr': .3}),
    'lips': ({'mouth/mouth-lowerlip-volume-incr': .7, 'mouth/mouth-upperlip-volume-incr': .7, 'mouth/mouth-scale-vert-incr': .3, 'mouth/mouth-scale-horiz-incr': .4},
             {'mouth/mouth-lowerlip-volume-decr': .5, 'mouth/mouth-upperlip-volume-decr': .5, 'mouth/mouth-scale-horiz-decr': .3}),
}
STYLE = {'eyes/*-eye-scale-incr': .75, 'eyes/*-eye-height2-incr': .45, 'expression/units/african/eye-#-opened-up': .65,
         'hands/*-hand-fingers-diameter-incr': .9, 'arms/*-lowerarm-muscle-incr': .5, 'mouth/mouth-angles-up': .35, 'ears/*-ear-scale-incr': .2}
OLD = {'head/head-age-incr': .7, 'eyes/*-eye-bag-incr': .9, 'mouth/mouth-laugh-lines-in': 1., 'cheek/*-cheek-inner-decr': .6, 'cheek/*-cheek-trans-down': .5,
       'forehead/forehead-temple-decr': .7, 'nose/nose-point-down': .5, 'nose/nose-scale-vert-incr': .25, 'ears/*-ear-scale-incr': .5, 'ears/*-ear-lobe-incr': .9,
       'eyes/*-eye-corner2-down': .5, 'neck/neck-double-incr': .5, 'mouth/mouth-upperlip-volume-decr': .5, 'chin/chin-prominent-incr': .5, 'eyes/*-eye-height2-decr': .35}
WEATHER = {'mouth/mouth-laugh-lines-in': .6, 'eyes/*-eye-bag-incr': .3}
SMILE = {'expression/units/african/mouth-upward-retraction': .45, 'expression/units/african/mouth-open': .16,
         'expression/units/african/mouth-corner-puller': .95, 'expression/units/african/eye-#-slit': .3}
HAIR = {'black': (.085, .068, .062), 'brown': (.15, .10, .075), 'dark': (.115, .085, .072), 'grey': (.44, .425, .41), 'white': (.80, .78, .74), 'pepper': (.24, .22, .21)}

P = {
    'man': dict(crew='red', wear='shorts', cloth=('crew', 'cream'), sex='male', age=.38, height=1.76, muscle=.95, fat=.74, hand=1.24, skin=(.56, .37, .255), hair='dark', style='swept', beard='full', weather=1,
                face=dict(jaw=.8, length=0, full=.1, nose=.7, nostrils=.5, bridge=.5, brow=.6, lips=.1)),
    'woman': dict(crew='blue', wear='wrap', cloth=('cream', 'crew'), sex='female', age=.24, height=1.65, muscle=.85, fat=.70, hand=1.16, skin=(.60, .41, .29), hair='black', style='braid', weather=.6,
                  face=dict(jaw=.3, length=-.15, full=.15, nose=.3, nostrils=.3, bridge=0, brow=0, lips=.5)),
    'fisher': dict(crew='blue', wear='shorts', cloth=('crew', 'cream'), sex='male', age=.30, height=1.86, muscle=.80, fat=.36, hand=1.20, skin=(.42, .27, .19), hair='black', style='topknot', beard='moustache', weather=.8,
                   face=dict(jaw=0, length=.7, full=-.9, nose=.5, nostrils=-.3, bridge=1., brow=.4, lips=-.2)),
    'cook': dict(crew='red', wear='wrap', cloth=('cream', 'crew'), long=.55, sex='male', age=.22, height=1.67, muscle=.75, fat=1., hand=1.2, skin=(.36, .235, .175), hair='black', style='crop', beard='chin', weather=.3,
                 face=dict(jaw=.4, length=-.9, full=1., nose=.2, nostrils=1., bridge=-.7, brow=0, lips=.9)),
    'weaver': dict(crew='red', wear='wrap', cloth=('crew', 'cream'), long=.80, sex='female', age=.20, height=1.76, muscle=.75, fat=.42, hand=1.12, skin=(.38, .245, .175), hair='black', style='curls', volume=1.7, weather=.3,
                   face=dict(jaw=-.5, length=.45, full=-.7, nose=0, nostrils=.4, bridge=.2, brow=-.6, lips=1.)),
    'grower': dict(crew='blue', wear='wrap', cloth=('ochre', 'crew'), sex='female', age=.34, height=1.56, muscle=.70, fat=.95, hand=1.14, skin=(.66, .465, .335), hair='brown', style='long', weather=.6,
                   face=dict(jaw=-.2, length=-.8, full=.9, nose=-.3, nostrils=.3, bridge=-.8, brow=-.2, lips=.2)),
    'old man': dict(crew='red', wear='wrap', cloth=('cream', 'crew'), long=.85, sex='male', age=1., height=1.68, muscle=.62, fat=.40, hand=1.24, skin=(.50, .33, .235), hair='white', style='fringe', beard='long', weather=2, stoop=.8,
                    face=dict(jaw=.2, length=.4, full=-.7, nose=.8, nostrils=.3, bridge=.8, brow=.7, lips=-.6)),
    'old woman': dict(crew='blue', wear='wrap', cloth=('green', 'crew'), long=.95, sex='female', age=1., height=1.53, muscle=.50, fat=.66, hand=1.2, skin=(.58, .40, .29), hair='grey', style='bun', weather=2, stoop=1.,
                      face=dict(jaw=-.1, length=-.4, full=.1, nose=.6, nostrils=.5, bridge=.3, brow=.1, lips=-.4)),
    'boy': dict(crew='blue', wear='shorts', cloth=('cream', 'crew'), sex='male', age=-1., height=1.24, muscle=.55, fat=.45, hand=1.10, skin=(.47, .31, .22), hair='black', style='mop', weather=0,
                face=dict(jaw=0, length=-.3, full=.2, nose=-.1, nostrils=.4, bridge=-.5, brow=-.3, lips=.3)),
    'girl': dict(crew='red', wear='shorts', cloth=('ochre', 'crew'), sex='female', age=-.9, height=1.34, muscle=.45, fat=.45, hand=1.08, skin=(.62, .43, .31), hair='dark', style='puffs', weather=0,
                 face=dict(jaw=-.3, length=0, full=-.1, nose=-.2, nostrils=0, bridge=-.3, brow=-.4, lips=.3)),
}
NAMES = {'man': 'Sailor', 'woman': 'Sailor', 'fisher': 'Fisher', 'cook': 'Cook', 'weaver': 'Weaver', 'grower': 'Grower', 'old man': 'Old man', 'old woman': 'Old woman', 'boy': 'Boy', 'girl': 'Girl'}


def mixed(*parts):
    out = {}
    for d, k in parts:
        for t, w in d.items():
            out[t] = out.get(t, 0) + w * k
    return out


def number(name, k):
    plus, minus = FACE_NUMBERS[name]
    return mixed((plus, k / 2), (minus, -k / 2))


def ages(a):
    return {'young': 1 - a, 'old': a} if a >= 0 else {'child': -a, 'young': 1 + a}


def body_of(p):
    child = p['age'] < 0
    det = mixed((STYLE, .45 if child else 1.), (OLD, max(0, p['age'] - .45) / .55), (WEATHER, min(p['weather'], 1) * (p['age'] < .9)),
                *[(number(n, k), 1) for n, k in p['face'].items()])
    head = (1.12, 1.12, 1.10) if child else (1.10, 1.10, 1.07)
    st = dict(person=dict(muscle=p['muscle'], weight=p['fat'], race=(.5, .2, .3), age=ages(p['age']), details=det), height=p['height'], head=head,
              hand=p['hand'], foot=1.05 if child else 1.1, smile=SMILE, smilek=1.05)
    V, S = base(p['sex'], st)
    return V, S


_made = {}


def shaped(p):
    key = repr(sorted((k, repr(v)) for k, v in p.items() if k not in ('skin', 'hair', 'style', 'beard')))
    if key not in _made:
        V, S = body_of(p)
        _made[key] = dict(V=V, S=S, J=mh.joints(V), fr=frame(V))
    return _made[key]


HANDS = np.array([b.startswith(('hand', 'index', 'middle', 'ring', 'pinky', 'thumb')) for b in mh.BN])
MOUTH = None


def inside_mouth(V, fr):
    lp = np.where(LIPS > .3)[0]
    lo, hi = V[lp].min(0), V[lp].max(0)
    N = vnormals(V, BODY)
    from geo import bvh
    tree = bvh(V, BODY)
    m = np.zeros(len(V), bool)
    for i in range(13380):
        v = V[i]
        if FACE[i] > .5 and abs(v[0]) < hi[0] * 1.3 and lo[2] - .03 < v[2] < hi[2] + .02 and v[1] > lo[1] + .002:
            m[i] = tree.ray_cast(tuple(v + np.array([0, -4e-4, 0]) + N[i] * 2e-4), (0, -1, 0))[0] is not None
    return m


STRENGTHS = {'third': 9600, 'half': 5400, 'two': 3900}
FAR = 1500


def points(strength='half'):
    path = os.path.join(OUT, f'points_{strength}.npz')
    if os.path.exists(path):
        z = np.load(path)
        return z['near'], z['far']
    man, old, boy, cook = [shaped(P[k]) for k in ('man', 'old woman', 'boy', 'cook')]
    flat = mh.conv(mh.V0)[:13380]
    mir = mirror_of(flat)
    scale = lambda q, X: X[:13380] * 1.75 / P[q]['height']
    shapes = [scale('man', man['V']), scale('man', man['S']), scale('old woman', old['V']), scale('boy', boy['V']), scale('cook', cook['V'])]
    V, fr = man['V'], man['fr']
    keep = np.ones(13380)
    x, y, z = np.abs(V[:13380]).T[0], V[:13380, 1], V[:13380, 2]
    face = (FACE[:13380] > .5) & (y < fr['front'] + .085) & (z > fr['e'][2] - .15) & (z < fr['e'][2] + .06)
    fine = dict(third=1, half=1, two=.8)[strength]
    keep[face] = 14 * fine
    lips = LIPS[:13380] > .25
    keep[lips] = 45
    keep[NOSE[:13380] > .35] = 26 * fine
    inner = inside_mouth(V, fr)[:13380]
    keep[inner] = .3
    for c, r in fr['eyes']:
        d = np.linalg.norm(V[:13380] - c, axis=1)
        keep[d < r * 1.5] = np.maximum(keep[d < r * 1.5], 60)
        keep[d < r * 1.18] = 260
    keep[EAR[EAR < 13380]] = 1.6
    W = mh.W0[:13380]
    keep[W[:, HANDS].sum(1) > .5] = 5
    toes = W[:, [mh.BN.index('ball_l'), mh.BN.index('ball_r')]].sum(1) > .5
    keep[toes] = 1.5
    for a, b in (('upperarm', 'lowerarm'), ('thigh', 'calf'), ('lowerarm', 'hand')):
        for s in 'lr':
            blend = np.minimum(W[:, mh.BN.index(f'{a}_{s}')], W[:, mh.BN.index(f'{b}_{s}')]) * 2
            keep = np.maximum(keep, 1 + 9 * np.clip(blend, 0, 1))
    T = tris(BODY)
    near, far = carve(shapes, T, keep, [STRENGTHS[strength], FAR], mir)
    np.savez(path, near=near, far=far)
    return near, far


if __name__ == '__main__':
    import time
    t = time.time()
    n, f = points(sys.argv[1])
    print(sys.argv[1], len(n), len(np.unique(n)), len(f), round(time.time() - t), 's')
