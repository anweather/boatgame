"""High roads: a team map. Two Japanese castles face each other down a straight valley. The valley is the short way and lies open to both high roads; the high roads (torii gates on one side, cherry trees on the other) swing out and climb, so they take longer. From a high road one can jump down into the valley anywhere; the way back up is at the castle ends.
Two garden lakes fill the valley, one before each front of the gatehouse, joined by the water that runs under it: islands, arched bridges, stepping stones, a waterfall out of the wall under the torii road. The water is wading depth, so it is slow ground and never a dead end.
A gatehouse stands across the middle: two passages below, a hall above, and a tower that keeps the castles from seeing each other. Bamboo and rocks are the cover in the valley.
Same coordinates as valley.py (s along, o across) with no bend; castle, trees, roofs, lanterns and paving are shared with it. Units: 1 = 3.048 m.
characterize: nothing yet."""
import math
import numpy as np
import tenshu
import valley as V
from valley import soft, HALF
DEFAULTS = {"gate": 33., "swing": 20., "climb": 2.6, "dip": 1., "lake": [13., 8., 9.], "island": 3.7, "deep": .75, "torii_every": 2.3, "cherry_every": 3.3, "bamboo": 15, "plain": True}
TURN = 28.4                                                                           # how far from the middle the high roads turn off towards the castle steps


class Land(V.Land):
    def __init__(l, s): super().__init__({**V.DEFAULTS, **s, "turn": 0.}); l.end = l.S0 + 12.
    def road(l, s, start):
        q = min(1., abs(s) / TURN); return start + (l.k["swing"] - start) * (1 - q ** 3) ** (1 / 3)
    def torii(l, s): return l.road(s, 4.5)
    def cherry(l, s): return -l.road(s, 7.)
    def wide(l, s): return 12.5 + (l.k["swing"] - 7.5) * soft((l.G + 2 - abs(s)) / 9)
    def rim(l, s, w): return max(6.4, abs(l.torii(s) if w > 0 else l.cherry(s)) - 2.1)
    def path(l, s): return 2.2 * soft((13 - abs(s)) / 9)                                 # over the island, then to the gatehouse's right-hand passage
    def shore(l, t): return 1 + .06 * math.sin(3 * t + .6) + .045 * math.sin(5 * t + 2.)      # the lake is not a plain ellipse
    def wet(l, s, o):
        """How far inside the water a place is; below 0: on land."""
        u = abs(s); c, a, b = l.k["lake"]; t = math.atan2(o / b, (u - c) / a); d = (l.shore(t) - math.hypot((u - c) / a, o / b)) * a
        return max(d, min(1.55 - abs(o + 2.2), 7.5 - u)), max(min(1.35 - abs(u - l.brook(o)), o - 5., 18. - o), 2.9 - math.hypot((u - l.brook(15.)) * .85, o - 15.2))       # lake and the water under the gatehouse; the brook and the pool under the waterfall
    def brook(l, o): return l.k["lake"][0] + 1.1 * math.sin((o - 8.6) / 2.6)
    def high(l, s): return l.k["climb"] * soft((27 - abs(s)) / 13)
    def floor(l, s): return -l.k["dip"] * soft((28.3 - abs(s)) / 6.3)
    def rows(l, s):
        """Where the net of the ground has its knots across the valley: fine at the stream, then foot and crest of the wall, the road's shelf, the bank."""
        out = [[], []]; core = min(10.8, 4.8 + .5 * (min(l.rim(s, 1), l.rim(s, -1)) - 5.6))
        for k, w in enumerate((-1, 1)): r = l.rim(s, w); f = r - .8; e = l.wide(s); b = e - 2.6; out[k] = [core + (f - core) * i / 4 for i in (1, 2, 3, 4)] + [r] + [r + (b - r) * i / 4 for i in (1, 2, 3, 4)] + [b + 1.3, e, e + 1.3]
        return [-o for o in out[0][::-1]] + [core * i / 15 for i in range(-15, 16)] + out[1]
    def z(l, s, o):
        u, a, w = abs(s), abs(o), 1 if o > 0 else -1; r = l.rim(s, w); e = l.wide(s); (lake, brook), out = l.wet(s, o), math.hypot(u - l.k["lake"][0], o); t = min(1., max(0., (a - r + .8) / .8))
        low = l.floor(s) - max(l.k["deep"] * soft(lake / 1.3), .4 * soft(brook / .6)); i = soft((l.k["island"] - out) / .85); low = low * (1 - i) - .7 * i; h = low * (1 - t) + l.high(s) * t + 1.5 * max(0., a - e + 2.6) + 2.4 * max(0., a - e)
        return h - .5 * soft((2.2 - abs(o + 7)) / 1.1) * soft((u - 26) / 1.5) * (u <= l.G + .01)                  # down to the castle's tunnel


def generate(scene, s, R):
    from shapes import Castle
    L = Castle("highroads", 1); L.R = R; L.fittings, L.fires, L.effects, L.shade, L.lanes = [], [], [], [], []; L.links = {}; L.spawns, L.pads, L.teams, L.flags = [], [], [], []; D = Land(s); G, S0, end = D.G, D.S0, D.end
    top = ground(L, D)
    fine = lambda f, a, b: [(x, f(x)) for x in np.linspace(a, b, int(abs(b - a) * 40))]; c, a, _ = s["lake"]; r = s["island"] - 1.05; spans = [(c + a * 1.09, c + r), (c - r, c - a * 1.07)]; under = .4; stops = [-30.2, -spans[0][0] + under, -spans[0][1] - under, -spans[1][0] + under, -spans[1][1] - under, spans[1][1] + under, spans[1][0] - under, spans[0][1] + under, spans[0][0] - under, 30.2]      # the bridges land on the level top of the island; the paving runs a little way under their ends
    ways = [(fine(D.torii, -30.2, 30.2), 1.3), (fine(D.cherry, -G - .4, G + .4), 1.3)] + [(fine(D.path, a, b), 1.3) for a, b in zip(stops[::2], stops[1::2])]
    V.paths(L, D, s, top, ways)
    for g in (-1, 1): L.prism("rock", [(g * end, -14), (g * end, 14), (g * (end + 1.6), 14), (g * (end + 1.6), -14)], -6, 6.5)
    for g in (-1, 1): V.castle(L, lambda x, y, g=g: (g * (S0 - x), y), g)
    gatehouse(L, D); water(L, D, spans); parapet(L, D); gates(L, D, s); trees(L, D, s); bamboo(L, D, s); lights(L, D)
    for g in (-1, 1):                                                                 # rocks to hide behind: on the shore, and in the water for those who wade
        for a, o, r, h in ((23.4, -3., .85, 1.05), (24.6, 4.6, .8, 1.), (5.3, -7.2, .8, 1.), (20.6, -8.4, 1., 1.15), (8.7, 10.4, .95, 1.1), (16.2, -11.4, .9, 1.05), (3.9, 6.2, .6, .85), (17.6, 4.9, .85, 1.75), (17.3, -4.8, .75, 1.6), (9., 5., .7, 1.6), (9.2, -5.6, .85, 1.7), (13.9, 1.9, .6, .9)): L.ngon("rock", g * a, o, r, 7, D.z(a, o) - .6, D.z(a, o) + h, r * .55)
    line = lambda f, n=121: [(a, f(a), D.z(a, f(a))) for a in np.linspace(-G - .5, G + .5, n)]
    V.PATHS.clear(); V.PATHS.update(torii=line(D.torii), valley=line(D.path), cherry=line(D.cherry)); L.kill = None; L.drops = [("torii", "valley"), ("cherry", "valley")]
    L.pads += [("rocket", 0, 0, 2.), ("sniper", 0, D.torii(0), D.z(0, D.torii(0))), ("shotgun", 0, D.cherry(0), D.z(0, D.cherry(0)))]
    return L


def ground(L, D):
    """The ground as a net of triangles; returns the height of the finished net at any place."""
    n1, n2 = 44, 12; half = [D.G * i / n1 for i in range(n1 + 1)] + [D.G + (D.end - D.G) * i / n2 for i in range(1, n2 + 1)]; side = D.side = sorted({-q for q in half} | set(half)); rows = [D.rows(a) for a in side]; cols = []; m = len(rows[0])
    for i in range(len(side) - 1):
        tri = []
        for j in range(m - 1):
            c = [(side[i], rows[i][j]), (side[i + 1], rows[i + 1][j]), (side[i + 1], rows[i + 1][j + 1]), (side[i], rows[i][j + 1])]
            if all(abs(D.S0 - abs(a)) <= HALF + .01 and abs(o) <= HALF + .01 for a, o in c): continue
            wall = j in (7, m - 9) and max(D.high(q[0]) - D.floor(q[0]) for q in c) > .5
            for t in ((0, 1, 2), (0, 2, 3)) if side[i] >= 0 else ((0, 1, 3), (1, 2, 3)):
                p = [c[k] for k in t]; h = [D.z(*q) for q in p]; tri.append([(*q, e) for q, e in zip(p, h)]); L.prism("foundation" if wall else "rock" if j in (0, m - 2) else "lawn", p, -6.4, 0, h)
        cols.append(np.array(tri))
    L.ground = [0, len(L.parts)]; print(f"highroads: {len(L.parts)} ground triangles")
    def top(x, y):
        T = cols[min(len(cols) - 1, max(0, int(np.searchsorted(side, x, "right")) - 1))]; a, b, c = T[:, 0], T[:, 1], T[:, 2]; det = (b[:, 0] - a[:, 0]) * (c[:, 1] - a[:, 1]) - (c[:, 0] - a[:, 0]) * (b[:, 1] - a[:, 1])
        u = ((x - a[:, 0]) * (c[:, 1] - a[:, 1]) - (c[:, 0] - a[:, 0]) * (y - a[:, 1])) / det; v = ((b[:, 0] - a[:, 0]) * (y - a[:, 1]) - (x - a[:, 0]) * (b[:, 1] - a[:, 1])) / det; k = np.argmax(np.minimum(np.minimum(u, v), 1 - u - v))
        return float(a[k, 2] + u[k] * (b[k, 2] - a[k, 2]) + v[k] * (c[k, 2] - a[k, 2]))
    return top


def gatehouse(L, D):
    """Yagura-mon: a leaning stone base with two passages (path and stream), a long hall on it reached by four stairs, and a blind tower on top."""
    F, T, d, w = D.floor(0), 1.7, 2.3, 10.; q = lambda x, y: (x, y)
    def box(tag, s0, s1, o0, o1, z0, z1): L.prism(tag, [(s0, o0), (s1, o0), (s1, o1), (s0, o1)], z0, z1)
    def wall(line, c, a, b, z0, z1, holes=(), t=.3, tag="daub"):                      # line "s": the wall stands at s = c and runs along o; "o": the other way round
        put = lambda e, f, g, h: (box(tag, c - t / 2, c + t / 2, e, f, g, h) if line == "s" else box(tag, e, f, c - t / 2, c + t / 2, g, h)) if f - e > .01 and h - g > .01 else None; x = a
        for m, v, sill, h in sorted(holes): put(x, m - v / 2, z0, z1); put(m - v / 2, m + v / 2, z0, z0 + sill); put(m - v / 2, m + v / 2, z0 + sill + h, z1); x = m + v / 2
        put(x, b, z0, z1)
    for o0, o1, l, r in ((-w, -3.8, .5, 0), (-.6, .6, 0, 0), (3.8, w, 0, .5)): L.prism("foundation", [(-d - .5, o0 - l), (d + .5, o0 - l), (d + .5, o1 + r), (-d - .5, o1 + r)], F - 2, T, [(-d, o0), (d, o0), (d, o1), (-d, o1)])
    for o in (-2.2, 2.2):
        box("beam", -d - .05, d + .05, o - 1.6, o + 1.6, T - .25, T)
        for g in (-1, 1): box("beam~", *sorted((g * (d + .06), g * (d + .3))), o - 1.8, o + 1.8, T - .3, T + .02)
    box("deck", -d - .1, d + .1, -w - .1, w + .1, T, T + .3); Z, C = T + .3, T + 3.1; o1 = w - .25; s1 = d - .2
    for g in (-1, 1):
        wall("s", g * s1, -o1, o1, Z, C, [(v * o, *h) for v in (-1, 1) for o, h in ((8.6, (1.3, 0, 2.)), (6., (1.4, .55, .9)), (3., (1.4, .55, .9)))]); wall("o", g * o1, -s1 + .15, s1 - .15, Z, C, [(0, 1.2, 0, 2.)])
        for o in (-9.6, -7.4, -4.5, -1.5, 1.5, 4.5, 7.4, 9.6): box("beam~", *sorted((g * (s1 + .14), g * (s1 + .22))), o - .1, o + .1, Z, C)
        for v in (-1, 1): h = [Z, F - .02, F - .02, Z]; L.prism("trim", [(g * (d + .09), v * 7.9), (g * 7.4, v * 7.9), (g * 7.4, v * 9.3), (g * (d + .09), v * 9.3)], F - 1.5, 0, h)
    wall("s", 0, -o1 + .15, o1 - .15, Z, C, [(0, 1.7, 0, 2.1), (-7.3, 1., 0, 2.), (7.3, 1., 0, 2.)], .2)                                # a screen wall, so nobody looks straight through the hall
    box("deck", -d, d, -w, w, C, C + .2); V.roof(L, q, 0, 0, d, w, C + .2, .95, 1.5)
    for a, b, z0, z1, high in ((2., 6.3, C + .4, 7.5, 1.1), (1.7, 5.6, 7.5, 10.2, 2.)): box("daub", -a, a, -b, b, z0, z1); V.roof(L, q, 0, 0, a, b, z1, .8, high)
    tenshu.crown(L, q, 1.7, 5.6, 10.2, 2.); tenshu.brow(L, q, 2., 6.3, 7.5, (-3.6, 3.6)); tenshu.brow(L, q, d, w, C + .2, (-6.5, 0, 6.5), 1.15, .9)
    for g in (-1, 1):
        for o in (-4.4, -1.5, 1.5, 4.4):
            for a, z in ((2., 6.4), (1.7, 8.7)): box("beam~", *sorted((g * a, g * (a + .05))), o * .85 - .5, o * .85 + .5, z - .35, z + .4)
        for o in (-8., -4.5, 4.5, 8.): V.paper(L, g * 1.05, o, C)
        for o in (-2.2, 2.2): V.paper(L, g * 1.2, o, T - .25)


def water(L, D, spans):
    lv = -D.k["dip"] - .2; r = np.random.default_rng(3); c, a, b = D.k["lake"]
    def rim(t, f=1.): q = D.shore(t) * f; return c + a * q * math.cos(t), b * q * math.sin(t)
    ts = [math.tau * i / 44 for i in range(45)]
    for g in (-1, 1):
        m = lambda p: (g * p[0], p[1])
        for t, u in zip(ts, ts[1:]): L.prism("water~", [m((c, 0.)), m(rim(t)), m(rim(u))], lv - .06, lv)
        for o in np.arange(8.2, 13.2, .5): L.prism("water~", [m((D.brook(o) - 1.3, o)), m((D.brook(o) + 1.3, o)), m((D.brook(o + .5) + 1.3, o + .5)), m((D.brook(o + .5) - 1.3, o + .5))], lv - .066, lv - .006)
        L.ngon("water~", g * D.brook(15.), 15.2, 3.3, 20, lv - .07, lv - .01)
        for i, t in enumerate(np.arange(0, math.tau, .125)):                          # stones round the shore, none where bridges, brook and channel meet it
            x, o = rim(t, 1.045)
            if abs(o - D.path(x)) < 1.7 or (o > 0 and abs(x - c) < 1.5) or (x < 7.5 and abs(o + 2.2) < 1.9): continue
            e = r.uniform(.2, .42); L.ngon("shore~", g * x, o, e, 7, D.z(x, o) - .3, D.z(x, o) + e * r.uniform(.35, .75), e * .65, r.uniform(0, 1))
        for t in np.arange(0, math.tau, .17):                                         # a ring of stones holds the island's bank
            x, o = c + (D.k["island"] - .32) * math.cos(t), (D.k["island"] - .32) * math.sin(t)
            if abs(o - D.path(x)) > 1.55 and abs(x - c) > .45: e = r.uniform(.24, .36); L.ngon("shore~", g * x, o, e, 7, lv - .5, -D.k["dip"] + .3 + r.uniform(-.02, .12), e * .72, r.uniform(0, 1))
        for k in range(6):                                                            # stepping stones from the island to both shores: the narrow way over
            for w in (-1, 1): o = w * (3.95 + .95 * k); x = c + .28 * math.sin(2.1 * k + w) + (.5 * k if w > 0 else 0); L.ngon("step", g * x, o, .42, 7, D.z(x, o) - .3, max(lv + .13, D.z(x, o) + .06), .36)
        for k in range(11):                                                           # koi just under the surface, red and white
            t, f = r.uniform(0, math.tau), r.uniform(.5, .82); x, o = rim(t, f); t = r.uniform(0, math.tau); q, k1 = math.cos(t) * 1.7, math.sin(t) * 1.7; p = lambda u, v: (g * (x + q * u - k1 * v), o + k1 * u + q * v); tag = ("koi~", "shiro~", "koi~")[k % 3]
            e = .2; q = [(*p(*c), lv + .045) for c in ((-e, -e), (e, -e), (e, e), (-e, e))]; q = q if g > 0 else q[::-1]; L.parts.append((tag, np.array(q), [[0, 1, 2, 3]]))
        for t0 in (.75, 2.35, 3.7, 5.6):                                              # water lilies in rafts near the shore
            for k in range(9):
                x, o = rim(t0 + r.normal() * .13, r.uniform(.72, .93)); e = r.uniform(.13, .27)
                if D.wet(x, o)[0] < .5: continue
                L.ngon("lily~", g * x, o, e, 9, lv, lv + .05, e, r.uniform(0, 1))
                if k % 3 == 0: L.ngon("lotus~", g * x, o, .05, 6, lv + .05, lv + .18, .12)
        w = D.rim(c, 1); z1 = D.high(c); x0 = D.brook(15.); wide = 1.55                 # the waterfall: a broad sheet out of the wall, broken by a ledge, into a round pool
        for x, e, h in ((-1.1, .95, .5), (.2, 1.1, .62), (1.25, .9, .46)): L.ngon("rock", g * (x0 + x), w - .75, e, 8, -2.2, h, e * .16, x)
        line = [(-.02, z1 - .2, 1.3), (-.3, z1 - .34, 1.34), (-.52, 1.3, 1.42), (-.66, .62, 1.5), (-1.15, .5, 1.6), (-1.5, .2, 1.66), (-1.68, -.5, 1.72), (-1.78, lv - .02, 1.8)]; p, f = [], []      # one bent sheet
        for y, z, e in line: p += [(g * (x0 + e * v), w + y - .1 * (1 - v * v), z + .05 * math.sin(5 * v + y)) for v in np.linspace(-1, 1, 7)]
        for a in range(len(line) - 1):
            for b in range(6): q = [7 * a + b, 7 * a + b + 1, 7 * a + b + 8, 7 * a + b + 7]; f.append(q if g < 0 else q[::-1])
        L.parts.append(("fall~", np.array(p), f))
        for x, o, e, h, f in ((-2.15, -.75, 1.35, 2.5, .14), (2.2, -.75, 1.4, 2.3, .14), (-3.7, -1., 1.05, 1.3, .12), (3.8, -1.1, 1.1, 1.1, .12), (-2.3, -1.9, .85, .4, .14), (2.4, -2., .9, .55, .14)): L.ngon("rock", g * (x0 + x), w + o, e, 7, -2.2, h, e * f, .4 + x)
        for i, t in enumerate(np.arange(2.7, 6.9, .34)):                              # stones round the pool, open where the brook leaves
            x, o = x0 + 3.5 * math.cos(t), 15.2 + 3.1 * math.sin(t)
            if abs(x - D.brook(o)) > 1.7 and o < w - 1.2: e = r.uniform(.25, .48); L.ngon("shore~", g * x, o, e, 7, -1.5, D.z(x, o) + e * r.uniform(.4, .8), e * .65, r.uniform(0, 1))
        for a0, a1 in spans:                                                          # arched bridges with railings: shore, island, gatehouse
            n = 10; at = [a0 + (a1 - a0) * i / n for i in range(n + 1)]; h0, h1 = (D.z(x, D.path(x)) + .1 for x in (a0, a1)); h = [h0 + (h1 - h0) * i / n + .95 * math.sin(math.pi * i / n) for i in range(n + 1)]
            def side(i, y): x = at[i]; k = (D.path(x + .05) - D.path(x - .05)) / .1; e = math.hypot(1, k); return x - k / e * y, D.path(x) + y / e
            for i in range(n):
                f = lambda y0, y1: [m(side(i, y0)), m(side(i + 1, y0)), m(side(i + 1, y1)), m(side(i, y1))]; H = [h[i], h[i + 1], h[i + 1], h[i]]
                V.leaf(L, "torii", f(-1.25, 1.25), [x - .2 for x in H], H)
                for y in (-1.2, 1.2): V.leaf(L, "torii~", f(y - .05, y + .05), [x + .36 for x in H], [x + .45 for x in H]); V.leaf(L, "torii~", f(y - .03, y + .03), [x + .17 for x in H], [x + .22 for x in H])
            for i in range(0, n + 1, 2):
                for y in (-1.2, 1.2): L.ngon("torii~", *m(side(i, y)), .07, 6, h[i] - .15, h[i] + .54); L.ngon("band~", *m(side(i, y)), .085, 6, h[i] + .54, h[i] + .66, .03)
            for i in (3, 7):
                for y in (-.95, .95): x, o = side(i, y); L.ngon("torii", *m((x, o)), .11, 6, D.z(x, o) - .3, h[i] - .1)


def parapet(L, D):
    """White garden walls with a tiled cap along the edge of the high roads: cover from below, low enough to vault, with gaps."""
    for w in (-1, 1):
        for g in (-1, 1):
            for k in range(7):
                a = 1.3 + 2.9 * k; b = a + 2.1
                if D.high(b) - D.floor(b) < 1.6: continue
                r = lambda x, e: (g * x, w * (D.rim(x, w) + e)); H = lambda x: D.z(x, w * (D.rim(x, w) + .3)); lo, hi = H(a), H(b)
                V.leaf(L, "house", [r(a, .12), r(b, .12), r(b, .38), r(a, .38)], [lo - .3, hi - .3, hi - .3, lo - .3], [lo + .42, hi + .42, hi + .42, lo + .42]); V.leaf(L, "roof", [r(a - .05, .03), r(b + .05, .03), r(b + .05, .47), r(a - .05, .47)], [lo + .42, hi + .42, hi + .42, lo + .42], [lo + .5, hi + .5, hi + .5, lo + .5])


def along(D, f, every, last):
    """Places on a road at equal distances from its middle: (s, o, direction)."""
    x = np.linspace(0, last, 3000); y = np.array([f(a) for a in x]); far = np.r_[0, np.cumsum(np.hypot(np.diff(x), np.diff(y)))]; out = []
    for t in np.arange(every, far[-1], every): i = min(len(x) - 2, int(np.searchsorted(far, t))); d = np.array([x[i + 1] - x[i], y[i + 1] - y[i]]); out.append((x[i], y[i], d / np.linalg.norm(d)))
    return out


def gates(L, D, s):
    for k, (a, o, d) in enumerate(along(D, D.torii, s["torii_every"], 26.5)):
        for g in (-1, 1):
            z = D.z(a, o); q = lambda x, y: (g * (a + d[0] * x - d[1] * y), o + d[1] * x + d[0] * y); L.lanes.append(((g * a, o, z), (g * a, o, z)))
            for e in (-1.5, 1.5): c = q(0, e); L.ngon("torii", *c, .13, 8, D.z(*c) - .4, z + 2.5)
            for h, w, t in ((2.02, 1.8, .13), (2.5, 2.1, .2)): L.prism("torii", [q(-.13, -w), q(.13, -w), q(.13, w), q(-.13, w)], z + h, z + h + t)
            if k % 3 == 1: V.paper(L, g * a, o, z + 2.5)


def trees(L, D, s):
    for k, (a, o, d) in enumerate(along(D, D.cherry, s["cherry_every"], 25.5)):
        for g in (-1, 1): V.tree(L, D, g, a + d[1] * 2.05 if d[1] > .5 else a, o - 2.05 * d[0], k + 1)
    for k, (a, o) in enumerate(((12.3, -1.75), (9.6, -11.2), (20.8, 9.8), (18.2, 11.9))):
        for g in (-1, 1): V.tree(L, D, g, a, o, 20 + k)


def bamboo(L, D, s, places=None):
    """Thickets one can walk through but not see through: along the foot of the walls and beside the gatehouse."""
    r = np.random.default_rng(9); spots = [(3.6, 13.), (3.4, -13.2), (6.6, 14.6), (7.8, 13.2), (13., -13.8), (19.6, 13.), (20.4, -11.4), (6.4, -14.8), (23., 9.2), (16.4, -12.4), (0.9, 15.2), (0.9, -15.2)]
    for a, o in places or spots:
        o = o if places else math.copysign(min(abs(o), D.rim(a, o) - 1.6), o); stems, cards = [], []
        for _ in range(int(s["bamboo"])):
            t, e = r.uniform(0, math.tau), 1.35 * math.sqrt(r.uniform()); x, y = a + 1.15 * e * math.cos(t), o + .85 * e * math.sin(t); z = D.z(x, y); lean = r.normal(size=2) * .22; h = r.uniform(3.4, 4.9); stems.append((x, y, z, lean, h, r.uniform(.035, .055)))
            for v in np.linspace(.38, 1., 6):
                c = np.array([x + lean[0] * v * v, y + lean[1] * v * v, z + h * v]) + r.normal(size=3) * (.16, .16, .08); u = r.normal(size=3) * (1, 1, .25); u /= np.linalg.norm(u); n = np.cross(u, r.normal(size=3) * (1, 1, .4)); n /= np.linalg.norm(n); p = np.cross(n, u); e = r.uniform(.34, .52); q = [c - e * u - e * p, c + e * u - e * p, c + e * u + e * p, c - e * u + e * p]; cards += [q, [k - n * .01 for k in q[::-1]]]
        for g in (-1, 1):
            m = lambda p: np.array(p) * (g, 1, 1); turn = lambda f: f if g > 0 else [k[::-1] for k in f]; P, F = [], []
            for x, y, z, l, h, e in stems:
                b = len(P); ring = [(math.cos(k * math.tau / 5), math.sin(k * math.tau / 5)) for k in range(5)]
                for v in (0, .55, 1.): P += [m((x + l[0] * v * v + e * (1 - .5 * v) * i, y + l[1] * v * v + e * (1 - .5 * v) * j, z - .2 + (h + .2) * v)) for i, j in ring]
                F += [[b + 5 * v + k, b + 5 * v + (k + 1) % 5, b + 5 * v + 5 + (k + 1) % 5, b + 5 * v + 5 + k] for v in (0, 1) for k in range(5)]
            L.parts.append(("bamboo~", np.array(P), turn(F))); L.parts.append(("leaves~", np.array([m(p) for q in cards for p in q]), turn([[4 * i + k for k in range(4)] for i in range(len(cards))])))


def lights(L, D):
    """Stone lanterns, always beside the walking line."""
    def stone(x, y, tx, ty): z = D.z(x, y); L.ngon("trim", x, y, .2, 6, z - .4, z + .62, .12); L.ngon("lamp~", x, y, .13, 6, z + .62, z + .86); L.ngon("trim", x, y, .3, 6, z + .86, z + 1.06, .06); L.lights.append((x + tx, y + ty, z + .95, "lantern"))
    for g in (-1, 1):
        stone(g * 11.6, 1.75, 0, .4)
        for a in (22.6, 27.): o = D.path(a) + (1.95 if D.path(a) >= 0 else -1.95); stone(g * a, o, 0, math.copysign(.45, -o))
        for a in (4.95, 13.4, 21.6): stone(g * a, D.cherry(a) - 1.75, 0, .45)
        for a in (0.6, 17.): stone(g * a, D.torii(a) + 1.95, 0, -.45)
