import json
from acts import *


def studio():
    R.reset()
    R.studio()


def raft(o, Z, low, ln=6.4):
    o = np.array(o, float)
    rng = np.random.default_rng(1)
    for i in range(9):
        a = o + [(i - 4) * .31, -ln * .62 + rng.uniform(-.1, .1), Z - .15]
        put(rod(a, o + [(i - 4) * .31, ln * .38, Z - .15], .155, np.array([.52, .41, .31]) * rng.uniform(.88, 1.1), 9))
    for y in (-2.6, -.9, 1.1):
        put(rod(o + [-1.5, y, Z + .055], o + [1.5, y, Z + .055], .055, (.47, .36, .27), 7))
    put(rod(o + [-.95, 1.55, Z], o + [-.95, 1.55, Z + 4.2], .065, (.50, .38, .28), 8))
    X, Y = np.meshgrid(np.linspace(-1.1, 1.9, 7), np.linspace(.75, 4.0, 7))
    yy = 1.72 + .32 * np.sin((X + 1.1) / 3 * np.pi) * np.sin((Y - .6) / 3.5 * np.pi)
    v = np.c_[X.ravel(), yy.ravel(), Y.ravel()] + o + [0, 0, Z]
    f = [t for r in range(6) for c in range(6) for t in ((r * 7 + c, r * 7 + c + 1, r * 7 + c + 8), (r * 7 + c, r * 7 + c + 8, r * 7 + c + 7))]
    put(Piece(v, np.array(f), shaded((.84, .77, .62), rng, 72, .02)))


def at_sea(low):
    R.reset()

    def sky(n, l, b):
        t = n.new('ShaderNodeTexCoord')
        sp = n.new('ShaderNodeSeparateXYZ')
        l.new(t.outputs['Generated'], sp.inputs[0])
        r = n.new('ShaderNodeValToRGB')
        e = r.color_ramp.elements
        c = [(0, (.93, .70, .50)), (.10, (.80, .68, .62)), (.45, (.42, .52, .68))] if low else [(0, (.80, .88, .92)), (.12, (.58, .74, .87)), (.6, (.25, .46, .72))]
        for i, (q, colour) in ((0, c[0]), (1, c[2])):
            e[i].position, e[i].color = q, (*srgb(colour), 1)
        m = e.new(c[1][0])
        m.color = (*srgb(c[1][1]), 1)
        l.new(sp.outputs[2], r.inputs[0])
        l.new(r.outputs[0], b.inputs[0])
    if low:
        R.world((.52, .58, .70), .55, sky)
        R.sun((.80, .52, -.17), 3.6, (1, .60, .32), .02)
    else:
        R.world((.66, .76, .86), 1.5, sky)
        R.sun((.30, .42, -.92), 3.6, (1, .97, .90), .02)
    sea = R.plane(0, (.10, .27, .36) if not low else (.10, .19, .27), 3000)
    m = sea.data.materials[0].copy()
    sea.data.materials[0] = m
    n, l = m.node_tree.nodes, m.node_tree.links
    p = n['Principled BSDF']
    p.inputs['Roughness'].default_value = .18
    p.inputs['Specular IOR Level'].default_value = .5
    w = n.new('ShaderNodeTexNoise')
    w.inputs['Scale'].default_value = 1.4
    w.inputs['Detail'].default_value = 5
    g = n.new('ShaderNodeNewGeometry')
    l.new(g.outputs['Position'], w.inputs['Vector'])
    b = n.new('ShaderNodeBump')
    b.inputs['Strength'].default_value = .55
    b.inputs['Distance'].default_value = .25
    l.new(w.outputs[0], b.inputs['Height'])
    l.new(b.outputs[0], p.inputs['Normal'])


def rule(x, y=0):
    for q in range(18):
        put(rod((x, y, q * .1 + .001), (x, y, q * .1 + .099), .022, (.95, .95, .9) if q % 2 else (.2, .21, .22), 8))


def village(folder):
    k = json.load(open(folder + '/kit.json'))
    V = np.fromfile(folder + '/vertices.bin', '<f4').reshape(-1, 8)
    T = np.fromfile(folder + '/triangles.bin', '<i4')
    straw = np.fromfile(folder + '/straw.rgb', np.uint8).reshape(-1, 3) / 255.
    pal = k['paintings']['straw']
    return k, V, T, straw, pal


def hut(folder, which, at, turn):
    k, V, T, straw, pal = village(folder)
    Q = rot((0, 0, 1), turn)
    thing = k['things'][which]
    lo, hi = np.array(thing['lo']), np.array(thing['hi'])
    mid = np.array([(lo[0] + hi[0]) / 2, (lo[2] + hi[2]) / 2, 0])
    rng = np.random.default_rng(2)
    for s in thing['skins']:
        t = T[s['first']:s['first'] + s['count']].reshape(-1, 3)
        X = V[t.ravel()][:, [0, 2, 1]] - mid
        N = V[t.ravel()][:, [3, 5, 4]]
        if s['look'] == 'the thatch':
            uv = V[t[:, 0]][:, 6:8]
            i = np.clip((uv[:, 0] * pal['width']).astype(int), 0, pal['width'] - 1)
            j = np.clip((uv[:, 1] * pal['height']).astype(int), 0, pal['height'] - 1)
            C = straw[j * pal['width'] + i]
        else:
            C = shaded(s['colour'], rng, len(t), .05)
        F = np.arange(len(X)).reshape(-1, 3)[:, ::-1]
        N3 = (N @ Q.T).reshape(-1, 3, 3)[:, ::-1]
        put(Piece(X @ Q.T + np.array(at), F, C), N=N3)


def rock(which, at, turn=0, size=1.):
    r = json.load(open(os.path.join(folk.HERE, 'rocks.json')))[which]
    X = np.array(r['corners']) @ rot((0, 0, 1), turn).T * size + np.array(at)
    F = np.arange(len(X)).reshape(-1, 3)[:, ::-1]
    put(Piece(X, F, shaded((.40, .375, .35), np.random.default_rng(which), len(F), .05)))
