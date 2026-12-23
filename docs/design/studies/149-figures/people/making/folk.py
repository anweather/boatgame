import os, sys, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, 'out')
os.makedirs(OUT, exist_ok=True)
sys.path.append(os.path.join(HERE, '../../second/making'))
import mh
from geo import nrm, tris, vnormals, edges, lap, smooth, rot
from fig import base, frame, scalp, EAR, BODY, BE, SM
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
    'root': ({'nose/nose-greek-incr': .8, 'nose/nose-width1-decr': .8, 'nose/nose-compression-uncompress': .4},
             {'nose/nose-greek-decr': 1.2, 'nose/nose-width1-incr': .9, 'nose/nose-scale-depth-decr': .35}),
    'tip': ({'nose/nose-point-up': .7, 'nose/nose-point-width-incr': .9, 'nose/nose-base-up': .4},
            {'nose/nose-point-down': .8, 'nose/nose-point-width-decr': .9}),
    'cheek': ({'cheek/*-cheek-bones-incr': 1.2, 'cheek/*-cheek-trans-up': .5, 'head/head-diamond': .6, 'head/head-scale-horiz-incr': .25},
              {'cheek/*-cheek-bones-decr': .9, 'head/head-oval': .5, 'head/head-scale-horiz-decr': .3}),
    'set': ({'eyes/*-eye-trans-out': 1.}, {'eyes/*-eye-trans-in': .9}),
    'open': ({'eyes/*-eye-height1-incr': .4, 'eyes/*-eye-height2-incr': .6, 'eyes/*-eye-height3-incr': .4, 'eyes/*-eye-scale-incr': .4},
             {'eyes/*-eye-height1-decr': .5, 'eyes/*-eye-height2-decr': .8, 'eyes/*-eye-height3-decr': .5, 'expression/units/african/eye-#-opened-up': -.35}),
    'tilt': ({'eyes/*-eye-corner2-up': 1.3, 'eyes/*-eye-corner1-down': .6}, {'eyes/*-eye-corner2-down': 1.1, 'eyes/*-eye-corner1-up': .4}),
    'fold': ({'eyes/*-eye-epicanthus-in': 1.2, 'eyes/*-eye-eyefold-down': 1., 'eyes/*-eye-eyefold-convex': 1.},
             {'eyes/*-eye-epicanthus-out': .6, 'eyes/*-eye-eyefold-up': .9, 'eyes/*-eye-eyefold-concave': 1.}),
    'ears': ({'ears/*-ear-scale-incr': .6, 'ears/*-ear-wing-incr': .6, 'ears/*-ear-lobe-incr': .5},
             {'ears/*-ear-scale-decr': .5, 'ears/*-ear-wing-decr': .5, 'ears/*-ear-lobe-decr': .4}),
}
BODY_NUMBERS = {
    'shoulders': ({'torso/torso-scale-horiz-incr': .55, 'torso/torso-vshape-incr': .6}, {'torso/torso-scale-horiz-decr': .5, 'torso/torso-vshape-decr': .5}),
    'chest': ({'torso/measure-bust-circ-incr': .7}, {'torso/measure-bust-circ-decr': .55}),
    'waist': ({'torso/measure-waist-circ-incr': .7, 'stomach/stomach-tone-decr': .4}, {'torso/measure-waist-circ-decr': .7}),
    'hips': ({'hip/hip-scale-horiz-incr': .8, 'torso/measure-hips-circ-incr': .5, 'buttocks/buttocks-volume-incr': .5}, {'hip/hip-scale-horiz-decr': .6, 'torso/measure-hips-circ-decr': .4}),
}
_U = 'expression/units/african/'
LOOKS = {
    'Blink': {_U + 'eye-#-closure': 1.10},
    'Worry': {_U + 'eyebrows-#-inner-up': 3.4, _U + 'eyebrows-#-down': .35, 'eyebrows/eyebrows-angle-up': 1.4, _U + 'mouth-depression': 1.2, _U + 'mouth-compression': .5, _U + 'eye-#-opened-up': .3, 'mouth/mouth-angles-down': .5},
    'Surprise': {_U + 'eyebrows-#-up': 1.7, _U + 'eyebrows-#-inner-up': 1.2, _U + 'eyebrows-#-extern-up': .8, _U + 'eye-#-opened-up': 1.3, _U + 'mouth-open': .7, _U + 'mouth-pursing': .45},
    'Effort': {_U + 'eyebrows-#-down': 1.35, 'eyebrows/eyebrows-angle-down': .45, _U + 'eye-#-slit': .9, _U + 'eye-#-closure': .30, 'cheek/*-cheek-trans-up': 1.1, _U + 'nose-#-elevation': .9, _U + 'nose-compression': .7, _U + 'mouth-depression': .9, _U + 'mouth-retraction': .5, 'mouth/mouth-angles-down': 1.6, 'mouth/mouth-lowerlip-middle-up': .5, _U + 'neck-platysma': 1.},
    'Laugh': {_U + 'mouth-corner-puller': 1.1, _U + 'mouth-upward-retraction': .5, _U + 'mouth-open': .60, _U + 'eye-#-slit': .85, _U + 'eyebrows-#-up': .35, 'cheek/*-cheek-volume-incr': .4, 'cheek/*-cheek-trans-up': .5, 'mouth/mouth-dimples-in': .5},
    'Sad': {_U + 'eyebrows-#-inner-up': 2.8, 'eyebrows/eyebrows-angle-up': 1.6, _U + 'eye-#-closure': .30, _U + 'mouth-depression': 1.7, 'mouth/mouth-angles-down': 1.4, 'mouth/mouth-lowerlip-middle-up': .5, 'cheek/*-cheek-trans-down': .5},
    'Afraid': {_U + 'eyebrows-#-up': 1.2, _U + 'eyebrows-#-inner-up': 2.8, 'eyebrows/eyebrows-angle-up': 1.4, _U + 'eye-#-opened-up': 1.7, _U + 'mouth-depression': 1.1, _U + 'mouth-retraction': .7, _U + 'mouth-part-later': .7, _U + 'mouth-open': .30, 'mouth/mouth-angles-down': 1.8, _U + 'neck-platysma': 1.2},
    'Stern': {_U + 'eyebrows-#-down': 1.25, 'eyebrows/eyebrows-angle-down': .55, _U + 'eye-#-slit': .4, _U + 'mouth-compression': .8, 'mouth/mouth-angles-down': 1.1, _U + 'nose-#-dilatation': .5},
    'Tired': {_U + 'eye-#-closure': .60, _U + 'eyebrows-#-inner-up': 1.3, 'eyebrows/eyebrows-trans-down': .5, 'eyes/*-eye-bag-incr': 1., 'cheek/*-cheek-trans-down': 1., _U + 'mouth-depression': .7, 'mouth/mouth-angles-down': .9, _U + 'mouth-part-later': .3},
    'Cold': {_U + 'eyebrows-#-inner-up': 2.0, _U + 'eyebrows-#-down': 1.0, 'eyebrows/eyebrows-angle-up': 1.0, _U + 'eye-#-slit': .85, _U + 'mouth-depression': .9, _U + 'mouth-retraction': .5, _U + 'mouth-part-later': .75, 'mouth/mouth-angles-down': 1.5, 'cheek/*-cheek-volume-decr': .5, _U + 'neck-platysma': .7},
    'Moved': {_U + 'eyebrows-#-inner-up': 3.0, 'eyebrows/eyebrows-angle-up': 1.0, _U + 'mouth-corner-puller': .55, _U + 'mouth-compression': .8, 'mouth/mouth-lowerlip-middle-up': .4, _U + 'eye-#-slit': .45, 'cheek/*-cheek-trans-up': .4},
    'Proud': {_U + 'mouth-corner-puller': .55, _U + 'mouth-compression': .7, _U + 'mouth-elevation': .5, _U + 'eye-#-closure': .22, _U + 'eyebrows-#-up': .7, _U + 'eyebrows-#-extern-up': .5, 'mouth/mouth-dimples-in': .5},
    'Listening': {_U + 'eyebrows-left-up': 1.5, _U + 'eyebrows-left-extern-up': .8, _U + 'eyebrows-right-inner-up': .8, _U + 'eye-#-opened-up': .45, _U + 'mouth-part-later': .15, _U + 'mouth-corner-puller': .18},
    'BrowUp': {_U + 'eyebrows-#-up': 1.3, _U + 'eyebrows-#-extern-up': .6, _U + 'eyebrows-#-inner-up': .5, _U + 'eye-#-opened-up': .25},
    'Squint': {_U + 'eye-#-slit': 1., _U + 'eyebrows-#-down': .9, 'cheek/*-cheek-trans-up': .7, _U + 'nose-compression': .3},
    'SayAh': {_U + 'mouth-open': .95},
    'SayEe': {_U + 'mouth-retraction': .8, _U + 'mouth-part-later': .7, _U + 'mouth-open': .22, _U + 'mouth-upward-retraction': .2},
    'SayOh': {_U + 'mouth-open': .75, _U + 'mouth-pursing': .9},
    'SayOo': {_U + 'mouth-pursing': .5, _U + 'mouth-protusion': 1.2, _U + 'mouth-part-later': .4, 'mouth/mouth-scale-horiz-decr': .6},
    'SayMm': {_U + 'mouth-compression': 1.1},
}
EYES = {'LookLeft': (1, 0), 'LookRight': (-1, 0), 'LookUp': (0, 1), 'LookDown': (0, -1)}
EYE_TURN = (.55, .42)
STYLE = {'eyes/*-eye-scale-incr': .75, 'eyes/*-eye-height2-incr': .45, 'expression/units/african/eye-#-opened-up': .65,
         'hands/*-hand-fingers-diameter-incr': .9, 'arms/*-lowerarm-muscle-incr': .5, 'mouth/mouth-angles-up': .35, 'ears/*-ear-scale-incr': .2}
SOFT = {'neck/neck-scale-horiz-decr': .6, 'neck/neck-scale-depth-decr': .4, 'chin/chin-width-decr': .35, 'head/head-oval': .35, 'mouth/mouth-lowerlip-volume-incr': .25, 'mouth/mouth-upperlip-volume-incr': .25, 'eyebrows/eyebrows-trans-up': .35, 'eyebrows/eyebrows-trans-backward': .3, 'eyes/*-eye-scale-incr': .2}
OLD = {'head/head-age-incr': .7, 'eyes/*-eye-bag-incr': .9, 'mouth/mouth-laugh-lines-in': 1., 'cheek/*-cheek-inner-decr': .6, 'cheek/*-cheek-trans-down': .5,
       'forehead/forehead-temple-decr': .7, 'nose/nose-point-down': .5, 'nose/nose-scale-vert-incr': .25, 'ears/*-ear-scale-incr': .5, 'ears/*-ear-lobe-incr': .9,
       'eyes/*-eye-corner2-down': .5, 'neck/neck-double-incr': .5, 'mouth/mouth-upperlip-volume-decr': .5, 'chin/chin-prominent-incr': .5, 'eyes/*-eye-height2-decr': .35}
WEATHER = {'mouth/mouth-laugh-lines-in': .6, 'eyes/*-eye-bag-incr': .3}
SMILE = {'expression/units/african/mouth-upward-retraction': .45, 'expression/units/african/mouth-open': .16,
         'expression/units/african/mouth-corner-puller': .95, 'expression/units/african/eye-#-slit': .3}
HAIR = {'black': (.085, .068, .062), 'brown': (.15, .10, .075), 'dark': (.115, .085, .072), 'grey': (.44, .425, .41), 'white': (.80, .78, .74), 'pepper': (.24, .22, .21),
        'chestnut': (.27, .145, .085), 'auburn': (.38, .155, .08), 'red': (.62, .265, .105), 'light brown': (.41, .28, .18), 'sandy': (.60, .44, .28), 'fair': (.76, .60, .37), 'pale': (.86, .75, .55), 'ash': (.50, .42, .33)}
IRIS = {'black': (.12, .07, .045), 'brown': (.27, .15, .075), 'amber': (.45, .27, .09), 'hazel': (.40, .32, .15), 'green': (.30, .43, .27), 'grey': (.43, .50, .53), 'blue': (.33, .46, .57)}
TONES = np.array([(.945, .825, .740), (.930, .790, .692), (.905, .750, .635), (.855, .680, .545), (.770, .580, .440), (.655, .470, .340), (.525, .360, .255), (.400, .265, .190), (.295, .195, .148), (.215, .147, .120)])


def tone(t, warm=0.):
    c = np.array([np.interp(t, np.arange(1, 11), TONES[:, k]) for k in range(3)])
    return tuple(np.clip(c * (1 + np.array([.012, .010, -.095]) * warm) if warm > 0 else c * (1 + np.array([.0, .012, -.055]) * warm), 0, 1))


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


def number(name, k, table=None):
    plus, minus = (table or FACE_NUMBERS)[name]
    return mixed((plus, k / 2), (minus, -k / 2))


def ages(a):
    return {'young': 1 - a, 'old': a} if a >= 0 else {'child': -a, 'young': 1 + a}


STILL = {k: 0 for k in SM}


def body_of(p, look=None):
    child = p['age'] < 0
    det = mixed((STYLE, .45 if child else 1.), (SOFT, p.get('soft', 0)), (OLD, max(0, p['age'] - .45) / .55), (WEATHER, min(p['weather'], 1) * (p['age'] < .9)),
                *[(number(n, k), 1) for n, k in p['face'].items()], *[(number(n, k, BODY_NUMBERS), 1) for n, k in p.get('body', {}).items()])
    head = (1.12, 1.12, 1.10) if child else (1.10, 1.10, 1.07)
    st = dict(person=dict(muscle=p['muscle'], weight=p['fat'], race=p.get('base', (.5, .2, .3)), age=ages(p['age']), details=det), height=p['height'], head=head,
              hand=p['hand'], foot=1.05 if child else 1.1, smile=SMILE if look is None else {**STILL, **LOOKS[look]}, smilek=(1.05 if look is None else 1.) * (1 - p.get('gentle', 0) * .52 * max(0, p['age'] - .45) / .55 * (look != 'Blink')))
    V, S = base(p['sex'], st)
    return V, S


_made = {}


SHAPES = ('gentle', 'sex', 'soft', 'age', 'weather', 'face', 'body', 'base', 'muscle', 'fat', 'height', 'hand')


def look(p, name):
    raw = np.zeros_like(mh.V0)
    if name in EYES:
        way = EYES[name][1]
        targets = {_U + 'eye-#-closure': .30} if way < 0 else {_U + 'eye-#-opened-up': .30, _U + 'eyebrows-#-up': .25} if way > 0 else {}
    else:
        targets = LOOKS[name]
    mh.apply(raw, targets)
    child = p['age'] < 0
    old = max(0, p['age'] - .45) / .55
    calm = 1 if name in ('Blink', *EYES) else 1 - p.get('gentle', 0) * .52 * old
    D = mh.conv(raw)
    w = mh.W0[:, mh.BN.index('head')][:, None]
    D = D * (1 + w * (np.array((1.12, 1.12, 1.10) if child else (1.10, 1.10, 1.07)) - 1))
    return D * tall(p) * calm


def tall(p):
    d = shaped(p)
    if 'tall' not in d:
        raw = np.zeros_like(mh.V0)
        mh.apply(raw, LOOKS['Blink'])
        V, S = body_of(p, 'Blink')
        a = np.linalg.norm(S - V, axis=1)
        w = mh.W0[:, mh.BN.index('head')]
        i = np.argmax(a * (w > .999))
        h = np.array((1.12, 1.12, 1.10) if p['age'] < 0 else (1.10, 1.10, 1.07))
        d['tall'] = a[i] / np.linalg.norm(mh.conv(raw)[i] * h)
    return d['tall']


def shaped(p):
    key = repr([(k, p.get(k)) for k in SHAPES])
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
