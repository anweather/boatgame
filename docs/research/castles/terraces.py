"""Rice terraces: a team map. One hillside falls from the torii road at the top (+o) over six walled terraces to a lake at the bottom (-o); in the middle it swells into a spur with a temple on it, and every terrace and path bends round that. The top road has the view and the longest climb, the middle path the cherry trees and the temple gate, straight through the temple gate and quickest but seen from above; the road by the lake runs sheltered under the walls.
Every terrace wall is lower than a safe fall and higher than a jump: down anywhere, up by the stairs. Shares castle, trees, paving, lanterns, bamboo with valley.py and highroads.py. Units: 1 = 3.048 m.
characterize: nothing yet."""
import math
import numpy as np
import tenshu
import highroads as H, valley as V
from valley import soft, HALF
DEFAULTS = {"gate": 33., "step": .9, "deep": 4.2, "spur": 6., "torii_every": 2.3, "cherry_every": 3.4, "bamboo": 15, "plain": True}
N = 6; LV = -1.2                                                                      # terraces; level of the lake


class Land(V.Land):
    def __init__(l, s): super().__init__({**V.DEFAULTS, **s, "turn": 0.}); l.end = l.S0 + 12.
    def bump(l, s): return l.k["spur"] * soft((13.5 - abs(s)) / 12)
    def tall(l, k): return -1. + l.k["step"] * k                                      # top of terrace k (1 = lowest)
    def edge(l, k, s): return -8. + l.k["deep"] * (k - 1) - l.bump(s)
    def last(l, k): return 20.4 - .3 * k                                             # how far it reaches towards the castles
    def swing(l, s, a, b, turn=28.4): q = min(1., abs(s) / turn); return a + (b - a) * (1 - q ** 3) ** (1 / 3)
    def torii(l, s): return l.swing(s, 4.5, 15.2) - l.bump(s)
    def cherry(l, s): return 2.4 * soft((29 - abs(s)) / 7) - l.bump(s)
    def lake(l, s): return -l.swing(s, 7., 10.3) - l.bump(s)
    def back(l, s): return max(12.5, l.torii(s) + 3.2)
    def base(l, s): return -1. * soft((28.3 - abs(s)) / 6.3)
    def way(l, n, s):
        """Height of a path: a steady climb from the castle to its terrace."""
        return l.tall(3) * soft((28 - abs(s)) / 7.5) if n == "cherry" else l.tall(6) * (28.2 - l.arc(abs(s)))
    def arc(l, u):                                                                    # the top road climbs evenly over its own length, not over s
        if not hasattr(l, "_a"): x = np.linspace(28.6, 0, 1500); y = np.array([l.torii(q) for q in x]); far = np.r_[0, np.cumsum(np.hypot(np.diff(x), np.diff(y)))]; l._a = (x[::-1], (28.2 - np.clip((far - 1.) / 17., 0, 1))[::-1])
        return float(np.interp(u, *l._a))
    def wet(l, s, o): u = abs(s); t = math.atan2((o + 19.2) / 5.2, (u - 12.5) / 9.); return (1 + .05 * math.sin(3 * t) + .05 * math.sin(5 * t + 1) - math.hypot((u - 12.5) / 9., (o + 19.2) / 5.2)) * 5.2
    def low(l, s, o):
        """The ground under the terraces."""
        u = abs(s); e = l.back(s); h = l.base(s) - .75 * soft(l.wet(s, o) / 1.3); h -= .5 * soft((2.2 - abs(o + 7)) / 1.1) * soft((u - 26) / 1.5) * (u <= l.G + .01); left = l.left(s)
        if 17 < u < 28.6 and o > l.torii(s) + .9: h = max(h, l.way("torii", s) - .03)              # behind the top road the ground climbs with it: no blind ditch
        return h + min(1., max(0., (o - e + .6) / .6)) * max(0., l.tall(6) + .02 - h) * soft((26 - u) / 9) + sum(min(1.3, 13 * v) + 2.4 * v for v in (max(0., o - e), max(0., left - o)))      # the outer banks start with a step too high to climb
    def left(l, s): return -12.5 - 13.5 * soft((l.G + 1 - abs(s)) / 11)
    def level(l, s, o): return max([0] + [k for k in range(1, N + 1) if abs(s) <= l.last(k) and l.edge(k, s) <= o <= l.back(s)])
    def z(l, s, o):
        k = l.level(s, o); h = max(l.low(s, o), l.tall(k) if k else -9.)
        for n, f in (("torii", l.torii), ("cherry", l.cherry)):
            if abs(s) < 28.6 and abs(o - f(s)) < 1.3: h = max(h, l.way(n, s) + .05)
        return h


def generate(scene, s, R):
    from shapes import Castle
    L = Castle("terraces", 1); L.R = R; L.fittings, L.fires, L.effects, L.shade, L.lanes = [], [], [], [], []; L.links = {}; L.spawns, L.pads, L.teams, L.flags = [], [], [], []; D = Land(s); G, S0, end = D.G, D.S0, D.end
    # ---- the ground below, then the flat tops of the terraces, then the paths: all joined into skins in Halo
    half = [G * i / 44 for i in range(45)] + [G + (end - G) * i / 12 for i in range(1, 13)]; side = sorted({-q for q in half} | set(half)); T = []
    rows = lambda a: [D.left(a) - 3.6, D.left(a) - 1.3, D.left(a) - .1] + [D.left(a) + (-5 - D.left(a)) * i / 24 for i in range(25)] + [-5 + (D.torii(a) + 5.9) * i / 9 for i in range(1, 10)] + [D.torii(a) + 1.2, D.back(a) - .6, D.back(a), D.back(a) + .1, D.back(a) + 1.3, D.back(a) + 3.6]; net = [rows(a) for a in side]
    for i in range(len(side) - 1):
        for j in range(len(net[0]) - 1):
            c = [(side[i], net[i][j]), (side[i + 1], net[i + 1][j]), (side[i + 1], net[i + 1][j + 1]), (side[i], net[i][j + 1])]
            if all(abs(S0 - abs(a)) <= HALF + .01 and abs(o) <= HALF + .01 for a, o in c): continue
            for t in ((0, 1, 2), (0, 2, 3)) if side[i] >= 0 else ((0, 1, 3), (1, 2, 3)): p = [c[k] for k in t]; h = [D.low(*q) for q in p]; L.prism("rock" if j in (0, len(net[0]) - 2) else "lawn", p, -6.4, 0, h)
    cuts = sorted({0.} | {D.last(k) for k in range(1, N + 1)} | {1.2 * i for i in range(1, 19) if min(abs(1.2 * i - D.last(k)) for k in range(1, N + 1)) > .3}); cuts = [c for c in cuts if c <= D.last(1)]; walls = []
    for g in (-1, 1):
        for a, b in zip(cuts, cuts[1:]):
            for k in range(1, N + 1):
                if b > D.last(k) + .001: continue
                far = (lambda q: D.edge(k + 1, q) + .3) if k < N and b <= D.last(k + 1) + .001 else D.back; p = [(g * a, D.edge(k, a)), (g * b, D.edge(k, b)), (g * b, far(b)), (g * a, far(a))]; z = D.tall(k)
                for t in ((0, 1, 2), (0, 2, 3)): L.prism("lawn", [p[i] for i in t], -6.35, z)
                walls.append(([(g * a, D.edge(k, a) - .1), (g * b, D.edge(k, b) - .1), (g * b, D.edge(k, b) + .35), (g * a, D.edge(k, a) + .35)], z)); abs(b - D.last(k)) < .001 and walls.append(([(g * (b - .35), D.edge(k, b) - .1), (g * (b + .1), D.edge(k, b) - .1), (g * (b + .1), D.back(b)), (g * (b - .35), D.back(b))], z))
    L.ground = [0, len(L.parts)]; stones = []; fine = lambda f, e: [(x, f(x)) for x in np.linspace(-e, e, 2600)]
    for n, f, e, w in (("torii", D.torii, 30.2, 1.3), ("cherry", D.cherry, 30.2, 1.3), ("lake", D.lake, G + .4, 1.4)):
        V.paths(L, D, s, (lambda x, y: D.low(x, y)) if n == "lake" else (lambda x, y, n=n: max(D.way(n, x), D.low(x, y) if abs(x) > 27 else -9)), [(fine(f, e), w)], stones)
    for q in stones: L.ngon("edging~", *q)
    crossing = lambda p: any(min(abs(q[1] - f(q[0])) for q in p) < 1.25 and abs(p[0][0]) > 14 for f in (D.torii, D.cherry))
    for p, z in walls: L.prism("foundation", p, z - D.k["step"] - .5, z - (.02 if not crossing(p) else .03))
    n = len(L.parts); print(f"terraces: {L.ground[1]} ground triangles")
    for g in (-1, 1): L.prism("rock", [(g * end, -14), (g * end, 14), (g * (end + 1.6), 14), (g * (end + 1.6), -14)], -6, 6.5)
    for g in (-1, 1): V.castle(L, lambda x, y, g=g: (g * (S0 - x), y), g)
    up = stairs(L, D); temple(L, D); paddies(L, D, up); lake(L, D); H.gates(L, D, s)
    for k, (a, o, d) in enumerate(H.along(D, D.cherry, s["cherry_every"], 24.)):
        if 5.2 < a < 20.5:                                                             # farther out the path climbs past low ground: the crowns would hang in the walkers' faces
            for g in (-1, 1): V.tree(L, D, g, a, o - 1.75 if k % 2 or a > 19 else o + 1.75, k + 1)
    for k, (a, o) in enumerate(((5.6, -21.4), (21.6, -14.6), (16.6, -13.1))):
        for g in (-1, 1): V.tree(L, D, g, a, o, 30 + k)
    H.bamboo(L, D, s, [(2.2, -22.4), (0.8, -20.4), (23.6, -18.4), (24.4, 11.), (22.6, -5.2), (12.5, -25.2), (18.5, -25.), (7., -25.)])
    for g in (-1, 1):
        for a, o, r, h in ((3.4, -18.6, .9, 1.1), (9.6, -13., .75, .95), (19.8, -11.6, .8, 1.), (24.4, -4.6, .85, 1.), (25.4, 6.2, .8, 1.), (14.2, -21., .9, 1.7), (9.8, -18.2, .7, 1.6)): L.ngon("rock", g * a, o, r, 7, D.z(a, o) - .6, D.z(a, o) + h, r * .55)
        for a, f, off in ((4.6, D.lake, -1.95), (13.4, D.lake, -1.95), (22.4, D.lake, 1.95), (10.4, D.cherry, -1.7), (17.2, D.cherry, -1.7), (25.6, D.cherry, 1.8), (6.4, D.torii, 1.9), (19.6, D.torii, 1.95)):
            x, y = g * a, f(a) + off; z = D.z(a, y); L.ngon("trim", x, y, .2, 6, z - .4, z + .62, .12); L.ngon("lamp~", x, y, .13, 6, z + .62, z + .86); L.ngon("trim", x, y, .3, 6, z + .86, z + 1.06, .06); L.lights.append((x, y - math.copysign(.45, off), z + .95, "lantern"))
    line = lambda f, m=121: [(a, f(a), D.z(a, f(a))) for a in np.linspace(-G - .5, G + .5, m)]
    V.PATHS.clear(); V.PATHS.update(top=line(D.torii), middle=line(D.cherry), lake=line(D.lake)); L.kill = None; L.drops = [("top", "middle"), ("middle", "lake")]
    L.pads += [("rocket", 0, 3.4, D.tall(5) + .02), ("sniper", 0, D.torii(0), D.tall(6)), ("shotgun", 0, D.lake(0), D.z(0, D.lake(0)))]
    return L


def stairs(L, D):
    """Up from terrace to terrace; those of neighbouring walls are staggered. Returns their places for the paddies to keep clear."""
    out = []
    for k in range(1, N + 1):
        for a in ((8.4,) if k % 2 else (14.6,)):
            if a + 1 > D.last(k): a = D.last(k) - 1.2
            e = min(D.edge(k, a - .8), D.edge(k, a), D.edge(k, a + .8)) - .08; hi, lo = D.tall(k), D.tall(k - 1) if k > 1 else D.low(a, e - 1.6)
            for g in (-1, 1): x = sorted((g * (a - .8), g * (a + .8))); L.prism("trim", [(x[0], e - 1.5), (x[1], e - 1.5), (x[1], e + .35), (x[0], e + .35)], lo - .4, 0, [lo, lo, hi + .015, hi + .015])
            out.append((k, a))
    return out


def temple(L, D):
    """On the spur, across the line between the castles: a gate over the middle path, a hall on the fifth terrace, blind storeys above."""
    q = lambda x, y: (x, y + .6); d = 2.4; z3, z5 = D.tall(3), D.tall(5); top = z5 + 2.6
    def box(tag, s0, s1, o0, o1, z0, z1): L.prism(tag, [(s0, o0), (s1, o0), (s1, o1), (s0, o1)], z0, z1)
    def front(o0, o1, z0, z1, holes=()):
        for g in (-1, 1):
            x = o0; a, b = sorted((g * (d - .3), g * d))
            for m, w, sill, h in sorted(holes):
                box("daub", a, b, x, m - w / 2, z0, z1); box("daub", a, b, m - w / 2, m + w / 2, z0 + sill + h, z1); sill and box("daub", a, b, m - w / 2, m + w / 2, z0, z0 + sill); x = m + w / 2
            box("daub", a, b, x, o1, z0, z1)
    box("foundation", -d - .15, d + .15, -1.5, 7.1, z3 - .6, z5 - .28); box("deck", -d - .1, d + .1, -1.45, 7.05, z5 - .28, z5 + .02)
    front(-1.3, 6.9, z5 + .02, top, [(5.4, 1.4, 0, 2.), (1.75, 1.3, .6, .9), (.3, 1.3, .6, .9)])
    for o0, o1 in ((-1.3, -1.), (6.6, 6.9)): box("daub", -d + .3, d - .3, o0, o1, z5 + .02, top) if o0 < 0 else (box("daub", -d + .3, -.65, o0, o1, z5 + .02, top), box("daub", .65, d - .3, o0, o1, z5 + .02, top), box("daub", -.65, .65, o0, o1, z5 + 2.02, top))
    box("daub", -.1, .1, -.95, 2.4, z5 + .02, top); box("daub", -.1, .1, 4.4, 6.55, z5 + .02, top)
    for g in (-1, 1):                                                                 # steps from the fourth terrace up to the hall doors, and the gate's legs
        z4 = D.tall(4); a, b = sorted((g * (d + .12), g * (d + 1.9))); lo, hi = (z5 - .9, z5 + .02) if g < 0 else (z5 + .02, z5 - .9)
        L.prism("trim", [(a, 1.6), (b, 1.6), (b, 2.7), (a, 2.7)], z4 - .4, 0, [lo, hi, hi, lo]); L.prism("trim", [(a, 4.7), (b, 4.7), (b, 6.1), (a, 6.1)], z5 - .5, 0, [z5 - .0, z5 + .02, z5 + .02, z5 - .0] if g < 0 else [z5 + .02, z5, z5, z5 + .02])
        for o in (-5.75, -1.75): box("beam", *sorted((g * (d - .35), g * d)), o - .2, o + .2, z3 - .3, top)
        for o in (-1.2, 1.9, 4.5, 6.8): box("beam~", *sorted((g * (d + .01), g * (d + .08))), o - .1, o + .1, z5 + .02, top)
        box("house", *sorted((g * 4.5, g * 4.75)), -6.2, -1.95, z3 - 1.2, z3 + 1.95); L.prism("roof", [(g * 4.62 - .38, -6.45), (g * 4.62 + .38, -6.45), (g * 4.62 + .38, -1.75), (g * 4.62 - .38, -1.75)], z3 + 1.95, z3 + 2.25, [(g * 4.62 - .08, -6.3), (g * 4.62 + .08, -6.3), (g * 4.62 + .08, -1.9), (g * 4.62 - .08, -1.9)])      # a screen before the gate: one cannot look through
        V.paper(L, g * 1.2, -3.6, z3 + 2.45); V.paper(L, g * 1.2, 1., top); V.paper(L, g * 1.2, 5.4, top)
    box("daub", -d + .05, d - .05, -5.9, -1.35, z3 + 2.45, top - .02); box("house", -.15, .15, -9.7, -5.95, D.tall(2) - .3, D.tall(2) + 5.); L.prism("roof", [(-.42, -9.9), (.42, -9.9), (.42, -5.95), (-.42, -5.95)], D.tall(2) + 5., D.tall(2) + 5.3, [(-.1, -9.75), (.1, -9.75), (.1, -6.), (-.1, -6.)])
    box("deck", -d, d, -5.9, 7.1, top, top + .2); V.roof(L, q, 0, 0, d, 6.5, top + .2, .9, 1.4); tenshu.brow(L, q, d, 6.5, top + .2, (-4.2, 0, 4.2), 1.1, .88)
    for a, b, z0, z1, high in ((2.1, 6.2, top + .5, top + 3.1, 1.1), (1.8, 5.5, top + 3.1, top + 5.2, 1.9)):
        L.prism("daub", [q(-a, -b), q(a, -b), q(a, b), q(-a, b)], z0, z1); V.roof(L, q, 0, 0, a, b, z1, .85, high); tenshu.crown(L, q, a, b, z1, high) if high > 1.5 else tenshu.brow(L, q, a, b, z1, (-3.4, 3.4))
        for g in (-1, 1):
            for o in (-4.2, -1.4, 1.4, 4.2): box("beam~", *sorted((g * a, g * (a + .05))), o * b / 6.2 + .1, o * b / 6.2 + 1.1, z1 - 1.05, z1 - .3)


def paddies(L, D, up):
    """Flooded fields with mud rims and rows of rice on every terrace but the paths' own."""
    r = np.random.default_rng(4)
    for k in (1, 2, 4, 5):
        spans = []; a = 1.2 if k < 3 else 5.2
        for b in sorted([c for j, c in up if j in (k, k + 1)]) + [D.last(k) + .75]:
            if b - 1.2 - a > 1.4: spans.append((a, b - 1.2))
            a = b + 1.2
        for a, b in spans:
            xs = np.linspace(a, b, max(2, int((b - a) / 1.) + 1)); z = D.tall(k); lo, hi = lambda x: D.edge(k, x) + .5, lambda x: D.edge(k + 1, x) - .45
            for g in (-1, 1):
                for x, y in zip(xs, xs[1:]):
                    L.prism("water~", [(g * x, lo(x) + .15), (g * y, lo(y) + .15), (g * y, hi(y) - .15), (g * x, hi(x) - .15)], z - .05, z + .05)
                    for f in (lo, lambda q: hi(q) - .22): L.prism("mud~", [(g * x, f(x)), (g * y, f(y)), (g * y, f(y) + .22), (g * x, f(x) + .22)], z - .05, z + .1)
                for x in (a, b - .22): L.prism("mud~", [(g * x, lo(x)), (g * (x + .22), lo(x + .22)), (g * (x + .22), hi(x + .22)), (g * x, hi(x))], z - .05, z + .101)
                cards = []
                for i in range(1, 6):
                    for x in np.arange(a + .75, b - .55, .8):
                        o = lo(x) + (hi(x) - lo(x)) * i / 6; t = r.uniform(-.12, .12); h = r.uniform(.3, .42); c, w = .4 * math.cos(t), .4 * math.sin(t); q = [(g * (x - c), o - w, z + .02), (g * (x + c), o + w, z + .02), (g * (x + c), o + w, z + h), (g * (x - c), o - w, z + h)]; cards += [q, [(u, v + .01, m) for u, v, m in (q[1], q[0], q[3], q[2])]]
                if cards: L.parts.append(("rice~", np.array([p for q in cards for p in q]), [[4 * i + j for j in range(4)] for i in range(len(cards))]))


def lake(L, D):
    r = np.random.default_rng(3); ts = [math.tau * i / 44 for i in range(45)]
    def rim(t, f=1.): q = (1 + .05 * math.sin(3 * t) + .05 * math.sin(5 * t + 1)) * f; return 12.5 + 9 * q * math.cos(t), -19.2 + 5.2 * q * math.sin(t)
    for g in (-1, 1):
        for t, u in zip(ts, ts[1:]): L.prism("water~", [(g * 12.5, -19.2), (g * rim(t)[0], rim(t)[1]), (g * rim(u)[0], rim(u)[1])], LV - .06, LV)
        for t in np.arange(0, math.tau, .13):
            x, o = rim(t, 1.05); e = r.uniform(.2, .42)
            if abs(o - D.lake(x)) > 1.8: L.ngon("shore~", g * x, o, e, 7, D.z(x, o) - .3, D.z(x, o) + e * r.uniform(.35, .75), e * .65, r.uniform(0, 1))
        for k in range(12):
            x, o = rim(r.uniform(0, math.tau), r.uniform(.2, .8)); t = r.uniform(0, math.tau); c, w, e = math.cos(t) * 1.7, math.sin(t) * 1.7, .2; q = [(g * (x + c * u - w * v), o + w * u + c * v, LV + .045) for u, v in ((-e, -e), (e, -e), (e, e), (-e, e))]; L.parts.append((("koi~", "shiro~")[k % 2], np.array(q if g > 0 else q[::-1]), [[0, 1, 2, 3]]))
        for t0 in (.6, 2.2, 4.4):
            for k in range(9):
                x, o = rim(t0 + r.normal() * .13, r.uniform(.72, .93)); e = r.uniform(.13, .27); L.ngon("lily~", g * x, o, e, 9, LV, LV + .05, e, r.uniform(0, 1)); k % 3 == 0 and L.ngon("lotus~", g * x, o, .05, 6, LV + .05, LV + .18, .12)
