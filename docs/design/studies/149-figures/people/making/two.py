# The peoples of the peak and of the hollow in their own light: `two.py peak|hollow [samples] [wide]`, all eight outfits above the clouds in a low sun, or by the lamps on their own shoulders, drawn in Blender into out/nine/own_<city>.png.
import sys
from folk_of import *
import render as R
from draw import put
from dusk import light, shining, wear_srgb

SHOTS = os.path.join(folk.OUT, 'nine')
WHO = {
    'peak': [(1, 'stand', -2.30, .55, .42), (4, 'stand', -1.62, -.10, .30), (7, 'work', -.92, .75, .15), (0, 'stand', -.30, -.05, .10), (3, 'wave', .34, -.45, -.10), (2, 'talk', .98, .35, -.30), (5, 'stand', 1.68, -.15, -.32), (6, 'sit', 2.36, .45, -.50)],
    'hollow': [(1, 'stand', -2.30, .45, .45), (5, 'stand', -1.62, -.10, .35), (7, 'work', -.98, .85, .10), (0, 'stand', -.30, .0, .12), (3, 'stand', .36, -.45, -.05), (2, 'talk', .98, .30, -.30), (4, 'stand', 1.66, -.10, -.35), (6, 'sit', 2.36, .40, -.55)],
}


def cloud(rng):
    for i in range(150):
        far = 14 + 90 * rng.random() ** 1.5
        x, r = rng.uniform(-1, 1) * far * .95, (1.6 + 2.6 * rng.random()) * (far / 30) ** .7
        put(lump((x, far, -7.5 - far * .035 + .3 * r * rng.random()), r, np.array([.95, .93, .91]) * rng.uniform(.95, 1.02), (2.2, 1.5, .62), 4, 10, i, .10))
    for x, y, h, r in ((-31, 74, 6.5, 9.), (22, 88, 9., 10.), (46, 98, 4., 9.)):
        put(lathe([(-9, r), (-5 + h * .2, r * .62), (h * .45, r * .30), (h, .1)], 7, [(.47, .45, .45), (.52, .48, .46), (.62, .58, .54)], at=(x, y, -4)))


def deck(rng):
    for i in range(-16, 17):
        put(slab((i * .30, 1.05, -.035), (.262, 4.6 + .25 * rng.random(), .07), np.array([.55, .54, .52]) * rng.uniform(.82, 1.14)))
    for y in (-.8, 1.2, 3.):
        put(stick((-5, y, -.17), (5, y, -.17), .10, (.42, .38, .33), 7))
    for x in (-3.6, 0., 3.6):
        put(stick((x, 3.15, -.3), (x, 3.15, 1.15), .055, (.60, .56, .48), 7))
    put(line([(-5 + 10 * t, 3.12, 1.02 - .10 * np.sin(t * np.pi * 2.8) ** 2) for t in np.linspace(0, 1, 22)], .022, (.74, .64, .44), 5))
    put(line([(-5 + 10 * t, 3.28, .80) for t in np.linspace(0, 1, 5)], .055, (.70, .66, .42), 6))


def cavern(rng):
    for i in range(-6, 7):
        for j in range(-2, 6):
            put(slab((i * 1.0 + .4 * (j % 2), j * .95, -.06 + .012 * rng.random()), (.98, .93, .12), np.array([.40, .385, .37]) * rng.uniform(.85, 1.12)))
    for i in range(34):
        x, y = rng.uniform(-8, 8), rng.uniform(4.2, 8.5)
        put(lathe([(0, .55 * rng.uniform(.5, 1.2)), (1.1, .30), (2.2 + rng.random(), .20), (5.4, .5)], 7, [np.array([.60, .57, .52]) * rng.uniform(.6, 1.0)] * 3, at=(x, y, -.1)))
    for r in range(5):
        for i in range(-7, 8):
            put(slab((i * .66 + .3 * (r % 2), 3.2 + .05 * rng.random(), .15 + r * .27), (.64, .4, .26), np.array([.44, .42, .40]) * rng.uniform(.75, 1.12)))
    for i in range(26):
        x, y, z = rng.uniform(-13, 13), rng.uniform(16, 34), rng.uniform(.6, 9)
        shining(lump((x, y, z), .055 + .003 * y, (1., .74, .38), n=2, m=6), (1., .70, .34), 5)


def shot(city, samples, wide):
    rng = np.random.default_rng(6)
    R.reset()
    names(city)
    high = city == 'peak'

    def sky(n, l, b):
        t = n.new('ShaderNodeTexCoord')
        s = n.new('ShaderNodeSeparateXYZ')
        l.new(t.outputs['Generated'], s.inputs[0])
        r = n.new('ShaderNodeValToRGB')
        e = r.color_ramp.elements
        e[0].position, e[0].color = 0, (*wear_srgb((.96, .82, .66)), 1)
        e[1].position, e[1].color = .55, (*wear_srgb((.24, .42, .70)), 1)
        l.new(s.outputs[2], r.inputs[0])
        l.new(r.outputs[0], b.inputs[0])
    if high:
        R.world((.6, .7, .85), .85, sky)
        R.sun((.72, .62, -.42), 3.6, (1., .84, .64), .02)
        light((0, -5.5, -1.2), (1., .93, .84), 190, 3.)
        cloud(rng)
        deck(rng)
    else:
        R.world((.05, .06, .08), .16)
        light((-3.5, -5., 4.5), (.62, .62, .74), 150, 1.8)
        light((.4, -2.2, 3.1), (1., .72, .42), 70, .3)
        cavern(rng)
    for i, what, x, y, turn in WHO[city]:
        items, glow, _ = laid(made(city, i), what, i * 5 + 2, .4, wind=.8 if high else 0.)
        for a, q, X, N in placed(items, (x, y, 0), turn):
            if a == 'lamp' or a == 'held' and np.abs(q.C - FLAME).max(1).min() < 1e-6:
                on = np.abs(q.C - FLAME).max(1) < 1e-6
                if (~on).any():
                    rest = q.only(~on)
                    put(rest, X[np.unique(q.F[~on])] if len(rest.V) != len(q.V) else X, N[~on])
                lit = Piece(X, q.F[on], q.C[on])
                shining(lit, (1., .72, .36), 5)
                continue
            put(q, X, N)
        for p in glow:
            w = rot((0, 0, 1), turn) @ p + [x, y, 0]
            light(w + [0, -.03, .0], (1., .70, .38), 6.5, .05)
        if city == 'hollow' and i == 7:
            light((x, y - .8, .9), (1., .50, .20), 26, .15)
    R.shot(os.path.join(SHOTS, f'own_{city}.png'), (.1, -6.6, 1.42), (.04, .3, 1.08), (wide, wide * 9 // 20), fov=25.5, samples=samples)


if __name__ == '__main__':
    shot(sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 48, int(sys.argv[3]) if len(sys.argv) > 3 else 1800)
