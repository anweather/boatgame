# Who the people of the reef are, as numbers: the ten builds of the quarter with what they wear and carry, and the four ideas of the whole people that were drawn first (idea-a nearly us, idea-b with legs and a crest, idea-c nearer a fish, idea-d truly strange). `pieces(person, level)` gives one of them whole.
import numpy as np
import body as B
import levels
from parts import *

PALETTES = {
    'gold': [(196, 150, 72), (232, 214, 170), (92, 104, 46), (238, 226, 208), (214, 128, 104), (176, 132, 66), (120, 92, 66), (244, 240, 232)],
    'rose': [(178, 92, 84), (224, 196, 158), (84, 96, 48), (240, 220, 204), (226, 150, 120), (168, 128, 70), (112, 84, 62), (246, 238, 230)],
    'sea': [(72, 124, 118), (214, 206, 170), (104, 112, 50), (232, 232, 220), (120, 168, 170), (160, 128, 76), (106, 88, 70), (240, 244, 240)],
    'plum': [(118, 78, 104), (206, 178, 150), (86, 92, 54), (236, 220, 214), (180, 120, 150), (170, 134, 80), (98, 80, 66), (244, 236, 238)],
    'pale': [(148, 140, 116), (98, 84, 112), (98, 104, 62), (232, 226, 210), (196, 170, 140), (150, 120, 78), (126, 104, 82), (242, 238, 226)],
    'night': [(48, 62, 92), (150, 160, 170), (60, 78, 62), (214, 222, 226), (110, 130, 170), (130, 124, 110), (80, 78, 82), (232, 240, 246)],
}


def hand(w, side):
    return w.b.joints[17 + 3 * side]


def grip(w, side, down=.0):
    first = 23 + 2 * side
    return (w.b.joints[first] + w.b.joints[first + 1]) * .5 + np.array([0, -.022 * w.k - down, 0])


def pole(w, side, up, low, r, tint=6, bend=0., m=6):
    o = grip(w, side)
    z = np.linspace(-low, up, 9)
    line = np.c_[np.full(9, o[0]) + bend * np.sin((z + low) / (up + low) * np.pi), np.full(9, o[1]), o[2] + z]
    return tube(line, r * w.k, 17 + 3 * side, THING, tint, m)


def herder(w, fine):
    crook = [pole(w, 1, 1.05, .75, .011)]
    o = grip(w, 1)
    a = np.linspace(0, np.pi * 1.5, 10)
    crook.append(tube(np.c_[o[0] + .10 - .10 * np.cos(a), np.full(10, o[1]), o[2] + 1.05 + .10 * np.sin(a)], np.linspace(.011, .006, 10), 20, THING, 6))
    s = np.linspace(0, 1, 8)
    crook += [tube(np.c_[o[0] + .2 + .02 * np.sin(s * 9 + k), o[1] - .02 * k + .03 * np.sin(s * 7), o[2] + 1.0 - s * (.42 + .1 * k)], .006 * (1 - .7 * s) + .002, 20, KELP, 2, 4, s) for k in range(3)]
    return [w.tunic(top=-.055, slant=.62, low=-.06, sleeve=0., tint=0), w.skirt(high=.05, low=.42, flare=.03, folds=7, tint=0, slit=.22, rows=fine[0], cols=fine[1], front=.9), w.belt(at=.03, high=.045, cols=fine[1]),
            w.ribbons(9, high=.05, low=(.35, .75), wide=.06, tint=2, over=(-2.6, .2), rows=fine[0]),
            w.scallop('LeftShoulder', w.b.joints[15] + [.045, -.02, 0], (-.25, 1, .05), (-1, -.25, 0), .13, bend=.2), 
            w.band(16, .72, .96, tint=2, part=KELP), w.band(19, .72, .96, tint=2, part=KELP), w.band(3, .55, .9, tint=2, part=KELP), w.band(7, .55, .9, tint=2, part=KELP), w.trunks(.45, tint=2)], crook


def gossip_round(w, fine):
    return [w.tunic(top=.0, low=-.02, sleeve=.55, tint=0, off=.009), w.trunks(.5, tint=2), w.skirt(high=.0, ease=.014, low=1.45, flare=.10, folds=13, deep=.012, tint=1, slit=.10, rows=fine[0] + 1, cols=fine[1] + 8, front=2.2), w.skirt(high=.08, low=.55, flare=.09, folds=9, tint=0, slit=.16, rows=fine[0], cols=fine[1], front=1.2, ease=.036),
            w.belt(at=.07, high=.06, cols=fine[1]), w.cape(.20, tint=4, scallops=6, flare=.045), w.necklace(size=.013, many=20, drop=.07, tint=7), w.necklace(size=.009, many=22, drop=.035, tint=4)], []


def basket(w, side, fine):
    o = grip(w, side)
    a = np.linspace(-np.pi / 2, np.pi / 2, 9)
    out = [tube(np.c_[np.full(9, o[0]) + (.30 - .28 * np.cos(a)) * (1 if side else -1), np.full(9, o[1]), o[2] + .13 * np.sin(a)], .006, 17 + 3 * side, THING, 6, 5)]
    n, P, uv = 24, [], []
    for t, r in ((0, .125), (.04, .137), (.08, .13), (.3, .15), (.55, .155), (.78, .13), (.94, .08), (1, .0)):
        for j in range(n):
            q = 2 * np.pi * j / n
            P.append([o[0] + (.28 + .2 * t) * (1 if side else -1), o[1] + r * np.sin(q) * .8, o[2] + r * np.cos(q)])
            uv.append((j / n, t))
    out.append(Piece(P, grid(8, n, True), 17 + 3 * side, THING, 6, uv=uv))
    rng = np.random.default_rng(4)
    for i in range(7):
        q = rng.uniform(-1, 1, 2)
        out.append(ball([o[0] + (.27 + .02 * rng.random()) * (1 if side else -1), o[1] + q[0] * .07, o[2] + q[1] * .09], .036, 17 + 3 * side, SHELL, int(rng.choice([3, 4, 4, 0])), 4, 7))
    return out


def gossip_long(w, fine):
    return [w.tunic(top=.01, low=-.08, sleeve=.95, tint=0, off=.006), w.trunks(.5, tint=2), w.skirt(high=.02, low=1.05, flare=.035, folds=5, deep=.006, tint=0, slit=.5, rows=fine[0], cols=fine[1], front=-1.4), w.ribbons(7, high=.07, low=(.9, 1.5), wide=.045, tint=2, over=(-1.9, -.7), rows=fine[0]),
            w.belt(at=.05, high=.03, tint=4, cols=fine[1]), w.necklace(at=.06, size=.010, many=16, drop=.13, tint=3), w.scallop('UpperChest', w.b.joints[12] + [0, .02, 0], (0, .15, 1), (0, 1, 0), .10, 4)], basket(w, 0, fine)


def finds(w):
    b, out = w.b, []
    o = b.joints[21]
    for i, a in enumerate(np.linspace(-1.15, 1.15, 11)):
        q, n = w.outside(o + [0, -.02 - .075 * np.cos(a), 0], [np.sin(a), .0, np.cos(a)], .3)
        if q is None:
            continue
        q, W = q + n * .012, w.hung([q])[0]
        kind = i % 6
        if kind == 0:
            out.append(ball(q, .016, W, THING, 5, 4, 8, (1, 1, .3)))
        elif kind == 1:
            out += [tube([q + [0, .012, 0], q + [0, -.035, .002], q + [0, -.06, .004]], [.004, .003, .003], np.tile(W, (3, 1)), THING, 5, 5), ball(q + [0, -.074, .006], .017, W, THING, 5, 4, 7, (.8, 1.25, .35))]
        elif kind == 2:
            out += [tube([q + [0, .01, 0], q + [0, -.05, .002]], .004, np.tile(W, (2, 1)), THING, 6, 5), ball(q + [0, .018, 0], .012, W, THING, 6, 4, 7, (1, 1, .3)), ball(q + [.009, -.045, 0], .008, W, THING, 6, 3, 5, (1, .8, .4))]
        elif kind == 3:
            out.append(ball(q, .013, W, SHELL, 4, 4, 7))
        elif kind == 4:
            out.append(tube([q + [-.013, 0, 0], q + [0, -.022, .003], q + [.013, 0, 0]], .0035, np.tile(W, (3, 1)), THING, 5, 5))
        else:
            out.append(ball(q, .014, W, THING, 7, 4, 8, (1, 1, .35)))
    return out


def bottle(w, side):
    o = grip(w, side)
    z = np.array([-.10, -.098, .02, .05, .075, .12, .122])
    return tube(np.c_[np.full(7, o[0]), np.full(7, o[1] - .012), o[2] + z], np.array([.004, .034, .035, .026, .013, .012, .002]), 17 + 3 * side, GLOW, 2, 9)


def child(w, fine):
    return [w.tunic(top=-.01, low=-.05, sleeve=.3, tint=0), w.trunks(.55, tint=2, off=.008), w.belt(at=.03, high=.05, tint=6, cols=fine[1]), w.ribbons(5, high=.05, low=(.25, .5), wide=.05, tint=2, over=(.6, 2.4), rows=fine[0])] + (finds(w) if w.fine < 2 else []), [bottle(w, 1)]


def paddle(w, side):
    o = grip(w, side)
    z = np.linspace(-.72, .62, 10)
    out = [tube(np.c_[np.full(10, o[0]), np.full(10, o[1]), o[2] + z], .013, 17 + 3 * side, THING, 6, 6)]
    P, uv = [], []
    for t, r in ((0, .014), (.15, .06), (.45, .085), (.75, .075), (.93, .045), (1, .008)):
        for d, f in ((-1, 0), (0, 1), (1, 0), (0, -1)):
            P.append([o[0] + d * r, o[1] + f * .009, o[2] + .60 + t * .42])
            uv.append((.5 + d * .5, t))
    return out + [Piece(P, grid(6, 4, True), 17 + 3 * side, THING, 6, uv=uv)]


def elder(w, fine):
    return [w.tunic(top=.01, low=-.05, sleeve=1.35, tint=0), w.trunks(.5, tint=2), w.skirt(high=.06, low=1.4, flare=.02, folds=9, tint=0, slit=0, rows=fine[0] + 1, cols=fine[1]), w.cape(.40, tint=1, flare=.07, back=1.5, scallops=0), w.belt(at=.06, high=.03, tint=6, cols=fine[1]),
            w.ribbons(7, high=.07, low=(.5, 1.1), wide=.05, tint=2, over=(-.7, .7), rows=fine[0], ruffle=.004), w.necklace(size=.012, many=18, drop=.10, tint=3), w.necklace(size=.010, many=18, drop=.06, tint=5)], paddle(w, 1)


def lamp(w, side):
    o = grip(w, side)
    x = 1 if side else -1
    out = [tube(np.c_[o[0] + np.array([0, .06, .12]) * x, np.full(3, o[1]), np.full(3, o[2])], .004, 17 + 3 * side, KELP, 2, 5)]
    out.append(ball([o[0] + .19 * x, o[1], o[2]], .07, 17 + 3 * side, GLOW, 7, 6, 10, (1.15, 1, 1)))
    return out + [tube(np.c_[o[0] + np.array([.115, .13]) * x, np.full(2, o[1]), np.full(2, o[2])], [.03, .045], 17 + 3 * side, THING, 6, 8)]


def deepling(w, fine):
    return [w.tunic(top=-.05, slant=-.5, low=-.10, sleeve=0, tint=0), w.trunks(.4, tint=2), w.skirt(high=.03, low=.95, flare=.05, folds=6, tint=0, slit=.35, rows=fine[0], cols=fine[1], front=-.8), w.belt(at=.04, high=.025, tint=1, cols=fine[1]), w.band(15, .25, .5, tint=1, part=SILK), w.band(18, .25, .5, tint=1, part=SILK),
            w.necklace(size=.012, many=14, drop=.05, tint=7), w.band(3, .5, .92, tint=1, part=SILK), w.band(7, .5, .92, tint=1, part=SILK)], lamp(w, 0)


def grower(w, fine):
    b = w.b
    o = grip(w, 1)
    mallet = [pole(w, 1, .20, .10, .012), ball([o[0], o[1], o[2] + .24], .055, 20, THING, 6, 6, 10, (1.5, .9, .8))]
    return [w.tunic(top=-.02, low=-.03, sleeve=.15, tint=0, off=.008), w.trunks(.80, tint=2, off=.010), w.belt(at=.05, high=.06, tint=6, cols=fine[1]), w.ribbons(9, high=.07, low=(.75, 1.0), wide=.085, tint=2, over=(-1.05, 1.05), rows=fine[0], ease=.028, ruffle=.003), w.band(16, .35, .95, tint=2, part=KELP, off=.009), w.band(19, .35, .95, tint=2, part=KELP, off=.009),
            w.scallop('Hips', b.joints[1] + [.0, .07, 0], (.75, .1, .65), (0, 1, 0), .09, 3), w.necklace(size=.016, many=12, drop=.05, tint=6, part=THING)], mallet


def keeper(w, fine):
    b, back = w.b, []
    o = b.joints[12] + np.array([0, .03, 0])
    for x in (-.075, .075):
        q, n = w.outside(o + [x, 0, 0], [0, 0, -1], .4)
        back.append(ball(q + np.array([0, -.03, -.055]) * w.k, .068 * w.k, 12, SHELL, 7, 7, 10, (.95, 1.9, .85)))
    sash = [w.shell(np.where(w.armed > .35, -1, .013 * w.k - np.abs((b.V[:, 1] - b.joints[12][1] - .02) - x_ * b.V[:, 0] * 1.15) * .7) - np.where(b.V[:, 1] < w.neck + .01, 0, 1), .014 * w.k, THING, 6) for x_ in (-1, 1)]
    return [w.tunic(top=-.015, low=-.05, sleeve=.12, tint=0), w.trunks(.62, tint=2, off=.008), w.skirt(high=.04, low=.40, flare=.035, folds=6, tint=0, slit=.3, rows=fine[0], cols=fine[1], front=1.57), w.belt(at=.03, high=.05, tint=4, cols=fine[1]), w.ribbons(6, high=.04, low=(.4, .8), wide=.05, tint=2, over=(2.0, 3.6), rows=fine[0]),
            w.band(16, .6, .95, tint=1), w.band(19, .6, .95, tint=1), w.necklace(size=.011, many=16, drop=.05, tint=5, part=THING)] + sash + back, []


def father(w, fine):
    b = w.b
    y, x = b.V[:, 1], b.V[:, 0]
    sling = w.shell(np.where(w.armed > .4, -1, .065 * w.k - np.abs((y - b.joints[12][1] + .015) - x * .95) * .72) - np.where(y < w.neck + .02, 0, 1), .015 * w.k, SILK, 1)
    return [w.tunic(top=-.03, low=-.05, sleeve=.45, tint=0), sling, w.trunks(.5, tint=2), w.skirt(high=.05, low=.95, flare=.05, folds=8, tint=1, slit=.2, rows=fine[0], cols=fine[1], front=-1.2), w.belt(at=.04, high=.035, tint=2, cols=fine[1]), w.ribbons(6, high=.04, low=(.3, .7), wide=.05, tint=2, over=(.3, 1.9), rows=fine[0]), w.necklace(size=.010, many=14, drop=.05, tint=4)], []


def small(w, fine):
    return [w.tunic(top=-.01, low=-.05, sleeve=.35, tint=0, off=.009), w.trunks(.6, tint=2, off=.011), w.belt(at=.03, high=.05, tint=1, cols=fine[1], part=SILK), w.necklace(size=.012, many=12, drop=.05, tint=4)], []


def plain_clothes(w, fine):
    return [w.tunic(top=0., low=-.04, sleeve=.4, tint=0), w.trunks(.5, tint=2), w.skirt(high=.05, low=.8, flare=.04, folds=7, tint=1, slit=.2, rows=fine[0], cols=fine[1], front=1.), w.belt(at=.04, high=.045, cols=fine[1])], []


ROUND = {'stomach/stomach-tone-decr': .8, 'stomach/stomach-pregnant-incr': .45, 'torso/torso-scale-horiz-incr': .7, 'torso/torso-scale-depth-incr': .6, 'hip/hip-scale-horiz-incr': .9, 'hip/hip-scale-depth-incr': .5, 'arms/*-upperarm-fat-incr': .9, 'arms/*-lowerarm-fat-incr': .5, 'legs/*-upperleg-fat-incr': .8, 'legs/*-lowerleg-fat-incr': .5}
STOUT = {k: v * .6 for k, v in ROUND.items()}
TEN = [
    dict(name='herder', grips=(1, 'upright'), idle=1, details={'head/head-scale-vert-incr': .6, 'cheek/*-cheek-bones-incr': .8, 'nose/nose-hump-incr': 1.2}, called='Oru', like='man', sex='male', height=1.84, muscle=.62, weight=.22, limb=1.05, wears=herder, colours='gold', family=3, crest=dict(high=0.184), voice='man'),
    dict(name='gossip-round', idle=2, called='Semma', like='woman', sex='female', height=1.60, muscle=.42, weight=1.0, hand=1.4, treads=.5, wears=gossip_round, colours='rose', family=11, crest=dict(high=0.145, peak=.3), details={**ROUND, 'head/head-round': .8, 'head/head-fat-incr': .7, 'mouth/mouth-lowerlip-volume-incr': .5, 'neck/neck-double-incr': .5}, voice='woman'),
    dict(name='gossip-long', grips=(0, 'hangs'), idle=1, called='Ilu', like='woman', sex='female', height=1.79, muscle=.40, weight=.12, limb=1.05, neck=1.35, treads=.7, wears=gossip_long, colours='plum', family=11, crest=dict(high=0.214, peak=.7), details={'head/head-scale-vert-incr': .9, 'nose/nose-scale-vert-incr': .8, 'eyes/*-eye-corner2-down': .8, 'cheek/*-cheek-volume-decr': .8}, voice='woman'),
    dict(name='child', grips=(1, 'upright'), idle=6, called='Tikko', like='girl', sex='male', height=1.27, age={'child': 1.}, muscle=.4, weight=.55, head=1.2, limb=.95, eyes=1.5, hand=1.4, foot=1.45, wears=child, colours='sea', family=5, crest=dict(high=0.116, rays=7, lean=.25), voice='child'),
    dict(name='elder', grips=(1, 'upright'), idle=3, called='Haru', like='old-woman', sex='female', height=1.56, age={'old': 1.}, muscle=.35, weight=.38, stoop=1., smile=.75, treads=.4, threads=True, wears=elder, colours='pale', family=5, crest=dict(high=0.116, peak=.55, lean=.9), details={'head/head-age-incr': .6, 'eyes/*-eye-bag-incr': .8, 'mouth/mouth-laugh-lines-in': 1.}, voice='old'),
    dict(name='deepling', grips=(0, 'hangs'), idle=4, details={'chin/chin-triangle': 1., 'mouth/mouth-scale-horiz-decr': 1.2, 'head/head-invertedtriangular': .8}, called='Noe', like='man', sex='male', height=1.70, age={'young': .85, 'child': .15}, muscle=.35, weight=.2, eyes=1.85, limb=1.04, wears=deepling, colours='night', family=20, crest=dict(high=0.194, lean=.8, peak=.6), voice='young'),
    dict(name='grower', grips=(1, 'upright'), idle=2, called='Baro', like='man', sex='male', height=1.69, muscle=.98, weight=.85, hand=1.42, neck=1.02, threads=True, wears=grower, colours='rose', family=8, crest=dict(high=0.098, peak=.35), details={**STOUT, 'head/head-square': .6, 'chin/chin-prominent-incr': 1., 'chin/chin-width-incr': .9, 'mouth/mouth-scale-horiz-incr': .8}, voice='man'),
    dict(name='keeper', idle=0, details={'chin/chin-triangle': .9, 'eyes/*-eye-corner2-up': .9, 'mouth/mouth-upperlip-volume-incr': .8}, called='Ashi', like='woman', sex='female', height=1.72, muscle=.62, weight=.35, wears=keeper, colours='sea', family=14, crest=dict(high=0.174, lean=.3), voice='woman'),
    dict(name='father', idle=5, called='Dovo', like='man', sex='male', height=1.75, muscle=.5, weight=.55, details={**STOUT, 'head/head-round': .6, 'mouth/mouth-lowerlip-volume-incr': .9, 'chin/chin-prominent-decr': .8, 'eyes/*-eye-corner2-down': .6}, wears=father, colours='gold', family=9, crest=dict(high=0.136, peak=.5), voice='man'),
    dict(name='small', idle=0, called='Lull', like='girl', sex='female', height=.86, age={'child': .55, 'baby': .45}, muscle=.4, weight=.7, eyes=1.45, hand=1.2, foot=1.3, head=1.12, limb=.95, wears=small, colours='rose', family=9, crest=dict(high=0.098, rays=6, lean=.2), voice='child'),
]
IDEAS = [
    dict(name='idea-a', called='Nearly us', like='man', sex='male', height=1.76, muscle=.6, weight=.35, eyes=1.12, nose=.25, hand=1.25, palm=1.08, foot=1.12, toes=1.35, spread=1.25, neck=1.05, skull=.0, wears=plain_clothes, colours='gold', family=12, crest=dict(high=0.030, first=-.1, last=1.9), cheeks=None, web=.45, voice='man'),
    dict(name='idea-b', called='The people of the reef', like='man', sex='male', height=1.76, muscle=.55, weight=.35, wears=plain_clothes, colours='gold', family=3, crest=dict(high=0.174), voice='man'),
    dict(name='idea-c', called='Nearer a fish', like='man', sex='male', height=1.76, muscle=.5, weight=.35, eyes=1.7, nose=.95, hand=1.6, palm=1.35, foot=1.7, toes=2.1, spread=1.9, neck=.82, skull=.03, wears=plain_clothes, colours='gold', family=11, crest=dict(high=0.290, last=2.6, peak=.35, rays=12), cheeks=dict(long=.12, rays=7), fins=.10, fish=1., voice='man'),
    dict(name='idea-d', called='Truly strange', like='man', sex='male', height=1.76, muscle=.1, weight=.0, eyes=2.0, nose=1.15, hand=2.1, palm=1.1, foot=1.7, toes=2.4, spread=2.1, limb=1.22, neck=1.7, skull=.05, head=.94, wears=plain_clothes, colours='night', family=20, crest=dict(high=0.098, last=2.0), cheeks=dict(long=.20, rays=8, spread=2.6, out_=1.6), threads=True, fins=.05, voice='young'),
]


def fishlike(b, much):
    head = b.W[:, 22][:, None]
    o = b.joints[22]
    eye = b.eyes[0][0][1]
    P = b.V - o
    front = np.clip(P[:, 2] / .11, 0, 1.2)
    low = np.clip((eye - .01 - b.V[:, 1]) / .07, 0, 1)
    move = np.c_[-P[:, 0] * .20 * front, -.004 * low, .030 * front ** 2 * low - .02 * np.clip((o[1] + .02 - b.V[:, 1]) / .05, 0, 1) * front]
    b.V = b.V + move * head * much
    eyes = []
    for c, r in b.eyes:
        shift = np.array([np.sign(c[0]) * .012, .004, -.012]) * much
        near = np.exp(-((b.V - c) ** 2).sum(1) / (r * 1.7) ** 2)
        b.V = b.V + shift * near[:, None]
        eyes.append((c + shift * .9, r))
    b.eyes = eyes
    return b


def threads(w):
    out = []
    o = w.b.joints[22]
    for i, (x, y) in enumerate([(-.03, -.06), (.03, -.06), (-.012, -.07), (.012, -.07)]):
        q, n = w.outside(o + [x, y, .02], [0, -.1, 1], .3)
        if q is not None:
            s = np.linspace(0, 1, 7)
            out.append(tube(np.c_[q[0] + x * s * .8, q[1] - .02 * s - .16 * s ** 1.5, q[2] + .03 * np.sin(s * 3)], .006 * (1 - .75 * s), 22, FIN, 0, 5, s * .8))
    return out


def pieces(p, level):
    b = B.person(p)
    if p.get('fish', 0 if p['name'].startswith('idea') else .45):
        b = fishlike(b, p.get('fish', .45))
    whole, near, plain = levels.made()
    T = [whole, near, plain][level]
    w = Worn(b, T, level)
    fine = [(8, 48), (5, 22), (3, 9)][level]
    skin = Piece(b.V, T, b.W, SKIN)
    mouth = b.open + 0
    move, chan = np.zeros_like(b.V), np.zeros(B.N, int)
    o, up = np.linalg.norm(b.open, axis=1), np.linalg.norm(b.brow, axis=1)
    line = b.V[B.LIPS > .3][:, 1].max()
    opens = (b.V[:, 1] < line + .004 * w.k) | (o > up)
    chan[(o > .0004) & opens], chan[(up > .0004) & ~opens] = OPEN, BROW
    move[chan == OPEN], move[chan == BROW] = b.open[chan == OPEN], b.brow[chan == BROW]
    skin.chan, skin.morph = chan, move
    lips = b.V[B.LIPS > .3]
    lo, hi = lips.min(0), lips.max(0)
    inside = (np.abs(b.V[:, 0]) < hi[0]) & (b.V[:, 1] > lo[1] - .012) & (b.V[:, 1] < hi[1] + .012) & (b.V[:, 2] < lo[2] - .010 * w.k) & (b.V[:, 2] > lo[2] - .08) & (b.W[:, 22] > .5) & (w.N[:, 2] < .7)
    skin.part[inside] = MOUTH
    skin.uv[:, 0] = np.clip(B.LIPS * 1.4, 0, 1)
    worn, things = p['wears'](w, fine)
    x, y, z = b.V.T
    hidden = (y < w.neck - .10 * w.k) & (y > w.hip - .22 * w.leg) & (w.armed < .02)
    if p['name'] in ('herder', 'deepling'):
        hidden &= y < w.shoulder[1] - .20 * w.k
    if p['name'] in ('elder', 'gossip-round', 'gossip-long'):
        hidden |= (y < w.hip - .1 * w.leg) & (y > w.hip - (.75 if p['name'] != 'gossip-long' else .4) * w.leg) & (w.armed < .02) & (level == 2)
    skin.kept(~hidden[skin.T].all(1))
    body = [skin, eyes(b, *((7, 16), (5, 10), (3, 6))[level])]
    if level < 2:
        body += [webs(b, p.get('web', .86), (3, 1)[level], (5, 3)[level]), feet(b)]
        if p.get('cheeks', {}) is not None:
            body.append(cheekfins(w, rows=(4, 3)[level], **p.get('cheeks', {})))
        if p.get('fins', .06 if not b.child else .035):
            body += [limbfin(w, k, p.get('fins', .06 if not b.child else .035), way=way) for k, way in ((16, (0, 0, -1)), (19, (0, 0, -1)), (3, (0, 0, -1)), (7, (0, 0, -1)))]
        if p.get('threads'):
            body += threads(w)
    crested = {'last': 2.45, 'rays': 10, 'apart': .42 if level < 2 and p['name'] != 'idea-a' else 0., **p['crest']}
    crested['high'] *= 1.22 if not p['name'].startswith('idea') else 1
    if level == 2:
        crested['rays'] = 5
    body.append(crest(w, rows=(4, 3, 2)[level], between=(2, 2, 1)[level], **crested))
    all_ = closing(joined(body + worn), b)
    return b, all_, joined(things) if things and level < 2 else None
