# Three of each city's people close to, at dusk, by that city's own lamp: `dusk.py <city> [samples] [wide]` draws out/nine/dusk_<city>.png in Blender.
import sys
from folk_of import *
import render as R
import bpy
from draw import put

SHOTS = os.path.join(folk.OUT, 'nine')
G = {
    'salt': dict(who=[(0, 'talk'), (9, 'stand'), (1, 'stand')], lamp='square', ground=(.80, .78, .75), wall=(.86, .85, .83), glow=(1., .74, .42), blocks=1),
    'bone': dict(who=[(5, 'talk'), (0, 'stand'), (6, 'sit')], lamp='bone', ground=(.74, .72, .64), wall=(.42, .38, .22), glow=(1., .68, .34), ribs=1),
    'rookery': dict(who=[(7, 'stand'), (3, 'stand'), (6, 'sit')], lamp='egg', ground=(.40, .36, .28), wall=(.78, .76, .68), glow=(1., .72, .36), blocks=1),
    'hulks': dict(who=[(0, 'talk'), (3, 'stand'), (4, 'stand')], lamp='ship', ground=(.40, .35, .29), wall=(.13, .12, .115), glow=(1., .66, .30), planks=1),
    'chalk': dict(who=[(2, 'stand'), (3, 'stand'), (8, 'stand')], lamp='cresset', ground=(.62, .60, .52), wall=(.40, .39, .38), glow=(1., .60, .26), blocks=1),
    'cone': dict(who=[(0, 'stand'), (3, 'stand'), (1, 'stand')], lamp='glass', ground=(.25, .23, .23), wall=(.21, .19, .19), glow=(1., .50, .24), blocks=1),
    'giant': dict(who=[(0, 'stand'), (3, 'stand'), (6, 'sit')], lamp='pearl', ground=(.46, .48, .46), wall=(.40, .44, .34), glow=(1., .84, .62), poles=1),
    'stilt': dict(who=[(4, 'stand'), (3, 'stand'), (6, 'sit')], lamp='candle', ground=(.32, .26, .21), wall=(.55, .47, .28), glow=(1., .72, .34), planks=1),
    'cap': dict(who=[(10, 'stand'), (9, 'stand'), (1, 'talk')], lamp='cap', ground=(.33, .26, .22), wall=(.70, .63, .52), glow=(1., .66, .28), caps=1),
    'home': dict(who=[(0, 'stand'), (3, 'floor'), (6, 'sit')], lamp='fire', ground=(.70, .60, .43), wall=(.58, .47, .27), glow=(1., .52, .20), poles=1),
}


def shining(q, colour, strength):
    o = put(q)
    m = bpy.data.materials.new('shine')
    m.use_nodes = True
    p = m.node_tree.nodes['Principled BSDF']
    p.inputs['Emission Color'].default_value = (*wear_srgb(colour), 1)
    p.inputs['Emission Strength'].default_value = strength * .45
    p.inputs['Base Color'].default_value = (*wear_srgb(colour), 1)
    o.data.materials.clear()
    o.data.materials.append(m)
    o.visible_shadow = False


def wear_srgb(c):
    from geo import srgb
    return srgb(np.asarray(c, float))


def light(at, colour, watts, size=.05):
    b = bpy.data.lights.new('lamp', 'POINT')
    b.energy, b.color, b.shadow_soft_size = watts, wear_srgb(colour), size
    o = bpy.data.objects.new('lamp', b)
    o.location = at
    bpy.context.scene.collection.objects.link(o)


def lamp(kind, x, y, c):
    P = lambda q: put(q)
    dark, wood = (.16, .15, .15), (.38, .28, .19)
    top = 2.12
    if kind == 'fire':
        for i in range(8):
            a = i * .785
            P(lump((x + np.cos(a) * .36, y + np.sin(a) * .36, .06), .10, (.35, .33, .31), n=2, m=6, seed=i))
        for i in range(4):
            a = i * .8
            P(stick((x - np.cos(a) * .32, y - np.sin(a) * .32, .06), (x + np.cos(a) * .32, y + np.sin(a) * .32, .14), .045, (.20, .14, .10), 6))
        for i, (dx, dy, h, r) in enumerate([(0, 0, .62, .13), (.12, .05, .42, .09), (-.12, .03, .46, .09), (.02, -.12, .36, .08)]):
            shining(lathe([(.10, r * .6), (.22, r), (h * .7, r * .5), (h, .01)], 6, [c, c, c], at=(x + dx, y + dy, 0)), (1., .56 - .08 * i, .16), 7)
        return np.array([x, y, .55]), 150
    if kind in ('square', 'cresset', 'cap', 'bone', 'candle'):
        post = {'square': (.88, .87, .84), 'bone': (.82, .79, .70), 'cap': (.80, .74, .62), 'candle': (.46, .24, .16)}.get(kind, wood)
        if kind == 'bone':
            P(line([(x + .38 * np.sin(a * 1.5) - .38, y, a * 2.35) for a in np.linspace(0, 1, 9)], .060, post, 7))
        else:
            P(stick((x, y, 0), (x, y, 1.90), .055 if kind != 'cap' else .075, post, 7, .040))
    if kind == 'square':
        P(slab((x, y, 1.93), (.26, .26, .05), (.88, .87, .84)))
        P(slab((x, y, 2.33), (.28, .28, .05), (.88, .87, .84)))
        for sx in (-1, 1):
            for sy in (-1, 1):
                P(slab((x + sx * .105, y + sy * .105, 2.13), (.025, .025, .36), (.50, .38, .24)))
        shining(slab((x, y, 2.13), (.19, .19, .33), c), c, 2.6)
    if kind == 'cresset':
        for i in range(8):
            a = i * .785
            P(stick((x + np.cos(a) * .07, y + np.sin(a) * .07, 1.88), (x + np.cos(a) * .15, y + np.sin(a) * .15, 2.16), .011, dark, 4))
        P(line([(x + np.cos(a) * .15, y + np.sin(a) * .15, 2.16) for a in np.linspace(0, 2 * np.pi, 9, endpoint=False)], .012, dark, 4, True))
        for i, (dx, h) in enumerate([(0, .42), (.06, .28), (-.06, .30)]):
            shining(lathe([(0, .05), (.10, .08), (h * .7, .045), (h, .006)], 6, [c, c, c], at=(x + dx, y, 2.02)), (1., .58 - .08 * i, .18), 7)
    if kind == 'cap':
        P(lathe([(2.20, .30), (2.28, .31), (2.42, .22), (2.50, .06)], 12, [(.62, .30, .24)] * 3, at=(x, y, 0)))
        shining(lathe([(1.98, .06), (2.05, .17), (2.18, .19), (2.21, .10)], 10, [c] * 3, at=(x, y, 0)), (1., .68, .26), 3)
    if kind == 'candle':
        P(lathe([(1.90, .05), (1.98, .15), (2.03, .17), (2.04, .14)], 9, [(.84, .80, .72)] * 3, at=(x, y, 0)))
        P(stick((x, y, 1.96), (x, y, 2.12), .035, (.88, .68, .32), 7))
        shining(lathe([(2.12, .012), (2.16, .030), (2.25, .004)], 6, [c] * 2, at=(x, y, 0)), (1., .74, .32), 14)
    if kind in ('ship', 'egg', 'glass', 'pearl', 'bone'):
        hx = x - .02 if kind != 'bone' else x + .02
        if kind != 'bone':
            P(stick((x + .30, y, 0), (x + .30, y, 2.52), .055, wood if kind != 'glass' else (.44, .22, .16), 7))
            P(stick((x + .34, y, 2.44), (x - .10, y, 2.44), .030, wood if kind != 'glass' else (.44, .22, .16), 6))
        P(stick((hx, y, 2.42), (hx, y, 2.22), .006, dark, 3))
        if kind == 'ship':
            for z in (1.88, 2.20):
                P(lathe([(z, .10), (z + .04, .10)], 8, [dark], at=(hx, y, 0)))
            for i in range(6):
                P(stick((hx + np.cos(i * 1.047) * .095, y + np.sin(i * 1.047) * .095, 1.9), (hx + np.cos(i * 1.047) * .095, y + np.sin(i * 1.047) * .095, 2.21), .008, dark, 4))
            shining(lathe([(1.93, .078), (2.19, .078)], 8, [c], at=(hx, y, 0)), c, 3)
        if kind == 'egg':
            shining(lathe([(1.86, .05), (1.94, .13), (2.06, .14), (2.17, .085), (2.22, .03)], 9, [c] * 4, at=(hx, y, 0)), (1., .74, .38), 2.4)
        if kind == 'glass':
            for i, (dx, dz, g) in enumerate([(0, 0, (1., .26, .12)), (.20, -.10, (1., .62, .14)), (-.17, -.16, (.95, .20, .10))]):
                shining(lathe([(1.92, .04), (1.98, .09), (2.08, .09), (2.15, .03)], 8, [c] * 3, at=(hx + dx, y, dz)), g, 3)
                P(stick((hx + dx, y, 2.15 + dz), (hx + dx * .4, y, 2.44), .005, dark, 3))
        if kind == 'pearl':
            shining(lathe([(1.88, .03), (1.95, .11), (2.05, .135), (2.14, .09), (2.18, .03)], 10, [c] * 4, at=(hx, y, 0)), (1., .88, .70), 2.2)
            P(lathe([(2.10, .19), (2.18, .13), (2.24, .03)], 9, [(.62, .66, .62)] * 2, at=(hx, y, 0)))
        if kind == 'bone':
            P(lathe([(1.90, .05), (1.95, .14), (2.02, .18), (2.03, .15)], 9, [(.82, .79, .70)] * 3, at=(hx, y, 0)))
            shining(lathe([(2.02, .05), (2.08, .06), (2.18, .008)], 6, [c] * 2, at=(hx, y, 0)), (1., .68, .28), 8)
        return np.array([hx, y - .02, 2.04]), 62
    return np.array([x, y - .02, 2.12]), 62


def setting(g, rng):
    c = np.array(g['ground'])
    for i in range(-7, 8):
        for j in range(-3, 6):
            if g.get('planks'):
                put(slab((i * .62, 1. + j * 2.4, -.03), (.60, 2.38, .06), c * rng.uniform(.85, 1.12)))
            else:
                put(slab((i * .92 + .3 * (j % 2), j * .92, -.05), (.90, .90, .10), c * rng.uniform(.92, 1.06)))
    w = np.array(g['wall'])
    if g.get('blocks'):
        for r in range(8):
            for i in range(-6, 7):
                put(slab((i * .80 + .4 * (r % 2), 3.3 + .02 * rng.random(), .20 + r * .40), (.79, .3, .39), w * rng.uniform(.90, 1.06)))
    if g.get('planks'):
        for r in range(11):
            put(slab((0, 3.3 + .03 * (r % 2), .14 + r * .29), (12, .08, .28), w * rng.uniform(.8, 1.25)))
    if g.get('ribs'):
        for i in range(-4, 5):
            put(line([(i * 1.25, 3.4 - .5 * np.sin(a * 1.6), a * 3.4) for a in np.linspace(0, 1, 8)], .10, (.82, .79, .70), 7))
        for r in range(9):
            put(slab((0, 3.55 - .4 * np.sin(r / 9 * 1.6), .2 + r * .37), (12, .10, .38), w * rng.uniform(.75, 1.1)))
    if g.get('poles'):
        for i in range(-26, 27):
            put(stick((i * .19, 3.3 + .05 * (i % 2), 0), (i * .19, 3.3 + .05 * (i % 2), 2.3 + .1 * rng.random()), .095, w * rng.uniform(.78, 1.15), 5))
    put(slab((0, 2., -.12), (16, 12, .06), c * .7))
    if not g.get('caps'):
        put(slab((0, 3.72, 1.2 if g.get('poles') else 1.7), (14, .05, 2.2 if g.get('poles') else 3.6), w * .55))
    if g.get('caps'):
        for x, y, h, r in ((-2.6, 4.2, 3.0, 1.9), (1.2, 5.6, 3.9, 2.4), (3.6, 3.9, 2.3, 1.3)):
            put(stick((x, y, 0), (x, y, h), .34, w, 10, .24))
            put(lathe([(h - .25, r), (h + .05, r * 1.02), (h + .6, r * .7), (h + .9, r * .2)], 14, [(.56, .26, .20)] * 3, at=(x, y, 0)))


def shot(city, samples, wide):
    g = G[city]
    rng = np.random.default_rng(4)
    R.reset()
    names(city)

    def sky(n, l, b):
        t = n.new('ShaderNodeTexCoord')
        s = n.new('ShaderNodeSeparateXYZ')
        l.new(t.outputs['Generated'], s.inputs[0])
        r = n.new('ShaderNodeValToRGB')
        e = r.color_ramp.elements
        e[0].position, e[0].color = 0, (*wear_srgb((.62, .40, .36)), 1)
        e[1].position, e[1].color = .5, (*wear_srgb((.10, .15, .31)), 1)
        l.new(s.outputs[2], r.inputs[0])
        l.new(r.outputs[0], b.inputs[0])
    R.world((.30, .36, .56), .42, sky)
    R.sun((.75, .55, -.16), .30, (1, .55, .40), .1)
    setting(g, rng)
    fire = g['lamp'] == 'fire'
    at, watts = lamp(g['lamp'], .62 if not fire else .05, .55 if not fire else -.35, np.array(g['glow']))
    light(at - [.12, 1.15, .10] if not fire else at + [0, -.10, .25], g['glow'], watts * (.62 if fire else 1.9), .12)
    if not fire:
        light(at - [0, .16, 0], g['glow'], watts * .7, .08)
    light((-2.6, -4.2, 2.6), (.56, .62, .84), 85, 1.2)
    for (i, what), (x, y, turn) in zip(g['who'], ((-.50, .02, .50), (.15, -.22, .10), (1.18, .02, -.62))):
        if fire:
            x, y, turn = ((-.95, .15, .75), (-.32, .75, .15), (1.05, .10, -.80))[[q[0] for q in g['who']].index(i)]
        items, glow, _ = laid(made(city, i), what, i * 5 + 2, .35)
        for a, q, X, N in placed(items, (x, y, 0), turn):
            put(q, X, N)
        for p in glow:
            w = rot((0, 0, 1), turn) @ p + [x, y, 0]
            light(w + [0, -.10, .02], g['glow'], 7, .04)
            shining(lump(w, .035, g['glow'], n=2, m=6), g['glow'], 9)
    R.shot(os.path.join(SHOTS, f'dusk_{city}.png'), (.32, -4.9, 1.62), (.34, .2, 1.24 if not fire else .95), (wide, wide * 9 // 16), fov=29.5 if not fire else 26, samples=samples)


if __name__ == '__main__':
    shot(sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 48, int(sys.argv[3]) if len(sys.argv) > 3 else 1600)
