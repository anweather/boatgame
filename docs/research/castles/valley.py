"""Valley: a team map. Two Japanese castles at the ends of a valley that turns by `turn` degrees at a koi pond; three paths: torii gates (inside of the bend, high), pond with bridge and island (middle), cherry trees (outside, low). Ridges keep them apart; one cut through each ridge, at the elbow.
Everything is drawn in valley coordinates (s along the middle path, 0 at the elbow; o across it, + towards the inside of the bend) and once for each side, so the two halves are mirror images and both teams have the same way to everything.
Sizes: docs/JAPAN_CASTLE_RESEARCH.md; the castle is Edo's idea at about half its size, the hall open through two storeys is Azuchi's. Units: 1 = 3.048 m.
characterize: nothing yet."""
import math
import numpy as np
import tenshu
DEFAULTS = {"turn": 75., "radius": 28., "gate": 32., "lane": 18., "cut": 3.2, "ridge": 4.6, "crag": 6.5, "climb": 3.4, "dip": 1.1, "torii_every": 2.1, "cherry_every": 3.2, "mountain": 14., "plain": True}
BASE, UP, HALF, KEEP, VOID, CX = 1.8, 3., 9., (5.2, 4.6, 4.), 2.7, -1.                # top of the stone base; a storey; half the base; half of each storey; half the open hall; middle of the keep
PATHS = {}                                                                            # filled by generate: name -> points (x, y, z), for check_teams.py
soft = lambda t: (lambda q: q * q * (3 - 2 * q))(min(1., max(0., t)))


class Land:
    """Where things are and how high the ground is."""
    def __init__(l, s): l.A = math.radians(s["turn"]) / 2; l.R = s["radius"]; l.G = s["gate"]; l.S0 = l.G + HALF; l.k = s
    def at(l, s, o):
        a = max(-l.A, min(l.A, s / l.R)); e = s - l.R * a; x, y = l.R * math.sin(a) + e * math.cos(a), l.R - l.R * math.cos(a) + e * math.sin(a); return x - o * math.sin(a), y + o * math.cos(a)
    def back(l, x, y):
        """The other way round: from the map to (s, o)."""
        a = math.atan2(x, l.R - y)
        if abs(a) <= l.A: return l.R * a, l.R - math.hypot(x, l.R - y)
        a = math.copysign(l.A, x); x, y = x - l.R * math.sin(a), y - l.R + l.R * math.cos(a); return l.R * a + x * math.cos(a) + y * math.sin(a), y * math.cos(a) - x * math.sin(a)
    def wide(l, s): return 12.5 + (l.k["lane"] - 9.) * soft((l.G - 1 - abs(s)) / 13)                  # half the valley
    def torii(l, s): return 4.6 + (l.k["lane"] - 4.6) * soft((l.G - abs(s)) / 16)
    def cherry(l, s): return -7. - (l.k["lane"] - 7.) * soft((l.G - abs(s)) / 14)
    def z(l, s, o):
        u = abs(s); b = soft((24 - u) / 20); r, d = math.hypot(s / 9.5, o / 6.4), math.hypot(s, o); h = -.9 * soft((1 - r) / .28) if r < 1 else 0.; i = soft((4.1 - d) / .9); h = h * (1 - i) + .1 * i
        if o >= 0: t = soft((o - l.torii(s) + 5.2) / 3.6); c = soft((3.2 - u) / 1.2); t = t * (1 - c) + min(1., max(0., (o - l.torii(s) + 8.2) / 6.6)) * c; return h * (1 - t) + l.k["climb"] * b * t
        c = -l.cherry(s); t = soft((-o - c + 3.4) / 2.2) * (1 - soft((u - l.G + 5) / 4) * soft((-o - 8.) / 1.)) * (u <= l.G + .01); return h * (1 - t) - (.5 + l.k["dip"] * b) * t + 1.5 * math.exp(-((-o - 9.2) / .9) ** 2) * soft((13 - u) / 3)      # a low ridge hides the cherry path from the pond


def generate(scene, s, R):
    from shapes import Castle
    L = Castle("valley", 1); L.R = R; L.fittings, L.fires, L.effects, L.shade, L.lanes = [], [], [], [], []; L.links = {}; D = Land(s); at, z = D.at, D.z; L.spawns, L.pads, L.teams, L.flags = [], [], [], []; S0, G = D.S0, D.G

    # ---- the ground: a net of triangles that follows the bend
    row = [-12.5, -11.6, -10.7, -9.85, -9., -7.9, -7., -6.1, -5.3, -4.5, -3.75, -3., -2.25, -1.5, -.75]; row = sorted(row + [(a + b) / 2 for a, b in zip(row, row[1:]) if b < -3]); row = row + [0.] + [-q for q in row[::-1]]; end = S0 + 12.; half = [G * i / 21 for i in range(22)] + [G + (end - G) * i / 12 for i in range(1, 13)];
    side = sorted(set([-q for q in half] + half)); P = {(i, j): (a, o / 12.5 * D.wide(a)) for i, a in enumerate(side) for j, o in enumerate(row)}; n = 0
    inside = lambda c: all(abs(S0 - abs(a)) <= HALF + .01 and abs(o) <= HALF + .01 for a, o in c)
    for i in range(len(side) - 1):
        for j in range(len(row) - 1):
            c = [P[i, j], P[i + 1, j], P[i + 1, j + 1], P[i, j + 1]]
            if inside(c): continue                                                    # the castle's own stone base stands here
            for t in ((0, 1, 2), (0, 2, 3)) if side[i] >= 0 else ((0, 1, 3), (1, 2, 3)):
                a, o = np.mean([c[k] for k in t], axis=0); p = [at(*c[k]) for k in t]; h = [z(*c[k]) for k in t]; m = np.cross((*np.subtract(p[1], p[0]), h[1] - h[0]), (*np.subtract(p[2], p[0]), h[2] - h[0])); steep = abs(m[2]) / np.linalg.norm(m) < .5
                L.prism("rock" if steep else "lawn", p, -6.4, 0, h); n += 1
    L.ground = [0, len(L.parts)]                                                      # these become a few joined skins in Halo (build_level.py): their corners must stay exactly where they are
    def top(x, y):
        """Height of the ground as it is built, triangle by triangle, at a place on the map."""
        a, o = D.back(x, y); i = min(len(side) - 2, max(0, int(np.searchsorted(side, a, "right")) - 1)); u = (a - side[i]) / (side[i + 1] - side[i]); w = o / D.wide(a) * 12.5; j = min(len(row) - 2, max(0, int(np.searchsorted(row, w, "right")) - 1)); v = (w - row[j]) / (row[j + 1] - row[j])
        h = [z(*P[k]) for k in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))]
        if side[i] >= 0: return h[0] + u * (h[1] - h[0]) + v * (h[2] - h[1]) if u >= v else h[0] + v * (h[3] - h[0]) + u * (h[2] - h[3])
        return h[0] + u * (h[1] - h[0]) + v * (h[3] - h[0]) if u + v <= 1 else h[2] + (1 - u) * (h[3] - h[2]) + (1 - v) * (h[1] - h[2])
    paths(L, D, s, top)
    for i in range(len(side) - 1):                                                    # cliffs along both edges and behind the castles: nobody leaves
        for w in (-1, 1): a, b = side[i], side[i + 1]; e, f = w * D.wide(a), w * D.wide(b); leaf(L, "rock", [at(a, e), at(b, f), at(b, f + w * 1.6), at(a, e + w * 1.6)], None, [z(a, e) - .02, z(b, f) - .02, z(b, f) + 6.5, z(a, e) + 6.5])
    for g in (-1, 1): L.prism("rock", [at(g * end, -14), at(g * end, 14), at(g * (end + 1.6), 14), at(g * (end + 1.6), -14)], -6, 6.5)
    m = at(0, 0)[1] + D.R + 2.6                                                       # the mountain inside the bend: higher than the castles' windows
    for r0, r1, z0, z1 in ((10.8, 10.7, -6, 5.), (10.75, 10.6, 5., 9.8), (10.65, 4., 9.8, s["mountain"])): L.ngon("rock", 0, m, r0, 24, z0, z1, r1)

    for g in (-1, 1): castle(L, lambda x, y, g=g: at(g * (S0 - x), y), g)
    pond(L, D); torii(L, D, s); cherry(L, D, s); lanterns(L, D)
    line = lambda f, n=61: [(*at(a, f(a)), z(a, f(a))) for a in np.linspace(-G - .5, G + .5, n)]
    PATHS.clear(); PATHS.update(torii=line(D.torii), pond=line(lambda a: 0.), cherry=line(D.cherry)); L.kill = None
    ridges(L, D, s)
    L.pads += [("rocket", *at(0, 0), .18), ("sniper", *at(0, D.torii(0)), z(0, D.torii(0))), ("shotgun", *at(0, D.cherry(0)), z(0, D.cherry(0)))]
    print(f"valley: {n} ground triangles, turn {s['turn']:.0f} degrees"); return L


def castle(L, q, team):
    """In its own frame: x towards the valley, y across; q turns that into the level's x, y."""
    def box(tag, x0, x1, y0, y1, z0, z1): L.prism(tag, [q(x0, y0), q(x1, y0), q(x1, y1), q(x0, y1)], z0, z1)
    def tilt(tag, p, z0, zs): L.prism(tag, [q(*a) for a in p], z0, 0, zs)
    def wall(x0, y0, x1, y1, z0, z1, t=.35, holes=(), tag="daub"):
        """Along x or along y; holes = (middle, width, sill, height), square like Japanese doors."""
        l = math.hypot(x1 - x0, y1 - y0); u = ((x1 - x0) / l, (y1 - y0) / l); c = 0.
        def part(a, b, e, f):
            if b - a > .01 and f - e > .01: p, r = (x0 + u[0] * a, y0 + u[1] * a), (x0 + u[0] * b, y0 + u[1] * b); box(tag, *(sorted((p[0], r[0])) if abs(u[0]) > .5 else (p[0] - t / 2, p[0] + t / 2)), *(sorted((p[1], r[1])) if abs(u[1]) > .5 else (p[1] - t / 2, p[1] + t / 2)), e, f)
        for m, w, sill, h in sorted(holes): part(c, m - w / 2, z0, z1); part(m - w / 2, m + w / 2, z0, z0 + sill); part(m - w / 2, m + w / 2, z0 + sill + h, z1); c = m + w / 2
        part(c, l, z0, z1)
    def rail(x0, y0, x1, y1, z0): wall(x0, y0, x1, y1, z0, z0 + .42, .27, tag="beam")
    B, H = BASE, HALF; TX, TY, T0 = (-5.5, -4.), (-7.9, -6.1), -.5                    # the tunnel: along y = -7 from the front, then under the keep and up
    for a in ((-H, H, -H, TY[0]), (-H, TX[0], TY[0], H), (TX[1], H, TY[1], H), (*TX, -1., H)): box("foundation", *a, -6, B - .3)
    box("foundation", TX[0], H, *TY, -6, T0); box("foundation", *TX, TY[1], -4.6, -6, T0); tilt("foundation", [(TX[0], -4.6), (TX[1], -4.6), (TX[1], -1.), (TX[0], -1.)], -6, [T0, T0, B, B])
    for a in ((-H, TX[0], -H, H), (TX[1], H, -H, H), (*TX, -H, -3.9), (*TX, -1.06, H)): box("floor", *a, B - .3, B)
    rail(TX[1], -3.9, TX[1], -1., B); rail(TX[0], -3.9, TX[1], -3.9, B)
    def skirt(x0, x1, y0, y1, dx, dy):                                                # the stone base leans outward to its foot
        lean = lambda e: [q(x0 + (e if dx < 0 else 0), y0 + (e if dy < 0 else 0)), q(x1 + (e if dx > 0 else 0), y0 + (e if dy < 0 else 0)), q(x1 + (e if dx > 0 else 0), y1 + (e if dy > 0 else 0)), q(x0 + (e if dx < 0 else 0), y1 + (e if dy > 0 else 0))]
        grow = lambda e: [q(x0 - (e if dx < 0 else 0), y0 - (e if dy < 0 else 0)), q(x1 + (e if dx > 0 else 0), y0 - (e if dy < 0 else 0)), q(x1 + (e if dx > 0 else 0), y1 + (e if dy > 0 else 0)), q(x0 - (e if dx < 0 else 0), y1 + (e if dy > 0 else 0))]; L.prism("foundation", grow(.75), -1.2, B - .02, grow(.03))
    for y0, y1 in ((-H, -8.1), (-5.9, H)): skirt(H - .3, H - .02, y0, y1, 1, 0)
    skirt(-H + .02, -H + .3, -H, H, -1, 0); skirt(-H, H, H - .3, H - .02, 0, 1); skirt(-H, H, -H + .02, -H + .3, 0, -1)
    for y0, y1 in ((-1.3, 1.3), (3.6, 5.4)): tilt("trim", [(H - .01, y0), (H + 3., y0), (H + 3., y1), (H - .01, y1)], -1.2, [B, 0., 0., B])
    box("trim", -H - 1.5, -H, .5, 2.2, -1.2, B); tilt("trim", [(-H - 1.5, -3.), (-H, -3.), (-H, .5), (-H - 1.5, .5)], -1.2, [0., 0., B, B])      # the back way up, along the wall
    e = H - .13
    for a in ((e, -H, e, -1.4), (e, 1.4, e, 3.5), (e, 5.5, e, H), (-e, -H, -e, .4), (-e, 2.3, -e, H), (-H, e, H, e), (-H, -e, H, -e)): wall(*a, B, B + .5, .24, tag="house"); 
    # the gate: two posts and a roof over the front steps
    for y in (-1.6, 1.6): box("beam", H - .55, H - .2, y - .18, y + .18, B, B + 2.3)
    colour = tenshu.TEAM[1 if team > 0 else -1][0]; roof(L, q, H - .38, 0, .5, 2.1, B + 2.3, .5, 1., None, colour)
    # two small towers on the front corners
    for y in (-7.15, 7.15):
        x, h, t = 7.15, 1.5, B + 1.85; w = 1 if y < 0 else -1
        wall(x - h, y - h, x - h, y + h, B, t, .25, [(h, 1.1, 0, 1.6)]); wall(x + h, y - h, x + h, y + h, B, t, .25, [(h, 1., .5, .7)])
        for v in (-1, 1): wall(x - h, y + v * h, x + h, y + v * h, B, t, .25, [(h, 1.1, 0, 1.6)] if v == w else [(h, 1., .5, .7)])
        roof(L, q, x, y, h, h, t, .3, 1.4, None, colour)
    # the keep
    for l, K in enumerate(KEEP):
        z0, z1 = B + UP * l, B + UP * (l + 1); a = K - .175; ceiling = z1 - .3; win = [(K - 2.6 + .0, .8, .55, .9), (K + 2.6, .8, .55, .9)]; door = 2. if not l else 1.1
        for v in (-1, 1): wall(CX + v * a, -K, CX + v * a, K, z0, ceiling, .35, [(K, door, 0, 2.)] + win); wall(CX - K, v * a, CX + K, v * a, z0, ceiling, .35, [(K, 1.3 if not l else 1.1, 0, 2.)] + win)
        if l < 2:                                                                     # the floor above, open over the hall; then a skirt of roof to run on
            for b in ((CX - K, CX - VOID, -K, K), (CX + VOID, CX + K, -K, K), (CX - VOID, CX + VOID, VOID, K), (CX - VOID, CX + VOID, -K, -VOID)): box("deck", *b, ceiling, z1)
            if l: box("deck", CX - VOID, CX + VOID, -1.35, 1.35, ceiling, z1)
            r = K + 1.15
            for turn in range(4): f = lambda x, y: [(x, y), (-y, x), (-x, -y), (y, -x)][turn]; tilt("roof", [(CX + f(*p)[0], f(*p)[1]) for p in ((K - .01, -K), (r, -r), (r, r), (K - .01, K))], z1 - .75, [z1 - .02, z1 - .55, z1 - .55, z1 - .02])
        else: roof(L, q, CX, 0, K, K, ceiling, 1.1, 3.2, 1.9, colour)
    for v in (-1, 1):                                                                 # two pairs of flights inside the hall, one pair on each side, going up opposite ways
        y0, y1 = sorted((v * 1.4, v * VOID)); X = lambda x: CX + v * x
        for (x0, h0), (x1, h1) in (((-1.5, B), (VOID, B + UP)), ((-VOID, B + UP), (VOID, B + 2 * UP))): p = [(X(x0), y0), (X(x1), y0), (X(x1), y1), (X(x0), y1)]; steps(L, q, p, h0, h1)
        for h in (B + UP, B + 2 * UP): rail(CX - VOID, v * (VOID + .06), CX + VOID, v * (VOID + .06), h)
        rail(X(VOID + .06), -1.35, X(VOID + .06), 1.35, B + UP); rail(*(min(X(-VOID), X(VOID - .1)), v * 1.32), max(X(-VOID), X(VOID - .1)), v * 1.32, B + 2 * UP); rail(X(-VOID - .06), y0, X(-VOID - .06), y1, B + 2 * UP)
    for x in (-VOID - .15, VOID + .15):
        for y in (-VOID - .15, VOID + .15): box("beam", CX + x - .15, CX + x + .15, y - .15, y + .15, B, B + 3 * UP - .3)
    for l, K in enumerate(KEEP):                                                      # light: four lanterns round the hall on each storey, one in each tower, two at the gate, two in the tunnel
        for i in (-1, 1):
            for j in (-1, 1): e = (VOID + K) / 2 + .1; paper(L, *q(CX + i * e, j * e), B + UP * (l + 1) - .3)
    for y in (-7.15, 7.15): paper(L, *q(7.15, y), B + 1.85)
    for y in (-1.1, 1.1): paper(L, *q(H - .38, y), B + 2.3, "lantern")
    for x in (4., -2.): paper(L, *q(x, -7.6), B - .3)
    tenshu.dress(L, q, 1 if team > 0 else -1, B, UP, H, KEEP, CX, 1.9)
    L.flags.append((*q(CX - 1.2, 0.), B)); start = [(6.4, -4.2, B), (6.2, 3.2, B), (CX + 3.6, 4., B), (CX + 3.6, -4., B), (-7.6, 5., B), (-7.6, -5.4, B), (CX, 3.7, B + UP), (CX, -3.7, B + UP)]; L.spawns += [(*q(x, y), h) for x, y, h in start]; L.teams += [("red", "blue")[team > 0]] * len(start)
    L.pads += [("rifle", *q(CX + 3.3, 0), B + UP), ("needle", *q(CX, 0), B + 2 * UP), ("rifle", *q(6.6, 1.9), B), ("grenades", *q(CX, -6.6), B), ("grenades", *q(CX, 6.6), B)]


def paper(L, x, y, z, kind="indoors"):
    """A paper lantern hanging from a ceiling at height z."""
    L.ngon("beam~", x, y, .02, 4, z - .45, z); L.ngon("lamp~", x, y, .1, 8, z - .62, z - .53, .17); L.ngon("lamp~", x, y, .17, 8, z - .53, z - .45, .1); L.lights.append((x, y, z - .8, kind))


def lanterns(L, D):
    """Stone lanterns beside the paths, always on the side away from the walking line."""
    for f, off, along in ((lambda a: 0., 1.9, (13.5, 20., 26.5)), (D.cherry, 1.75, (4.8, 14.4, 24.)), (D.torii, -1.95, (20.5,))):
        for a in along:
            for g in (-1, 1): o = f(a) + off; x, y = D.at(g * a, o); z = D.z(a, o); L.ngon("trim", x, y, .2, 6, z - .4, z + .62, .12); L.ngon("lamp~", x, y, .13, 6, z + .62, z + .86); L.ngon("trim", x, y, .3, 6, z + .86, z + 1.06, .06); L.lights.append((*D.at(g * a, o - math.copysign(.45, off)), z + .95, "lantern"))


def leaf(L, tag, p, low, high):
    """Four corners that need not lie in one plane: two three-cornered pieces, split the same way on both sides of the mirror line."""
    c = lambda i: (abs(round(p[i][0], 6)), p[i][1]); ways = ((0, 1, 2), (0, 2, 3)), ((0, 1, 3), (1, 2, 3)); near = min(range(4), key=c)
    for t in ways[near % 2]:
        lo = [-6.] * 3 if low is None else [low[i] for i in t]; L.solid(tag, [(*p[i], z) for i, z in zip(t, lo)] + [(*p[i], high[i]) for i in t], [[0, 1, 2], [3, 4, 5]] + [[i, (i + 1) % 3, 3 + (i + 1) % 3, 3 + i] for i in range(3)])


def steps(L, q, p, h0, h1):
    """A walkable flight as one leaning board."""
    up = [h0, h1, h1, h0]; L.solid("trim", [(*q(*a), h - .28) for a, h in zip(p, up)] + [(*q(*a), h) for a, h in zip(p, up)], [[0, 1, 2, 3], [4, 5, 6, 7]] + [[i, (i + 1) % 4, 4 + (i + 1) % 4, 4 + i] for i in range(4)])


def roof(L, q, x, y, a, b, z, over, high, ridge=None, trim="beam~"):
    """Hipped roof over a rectangle of half sizes a, b: steep above, flat below, corners raised (tenshu.py). ridge: half its length along y."""
    k = min(a, b); A, B = a + over, b + over; ta, tb = a - k + .12, ridge or b - k + .12; ring = lambda t: [q(x + u * (A + (ta - A) * t), y + v * (B + (tb - B) * t)) for u, v in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; h = lambda t: z + .14 + high * t ** 1.45; L.prism("roof", ring(0), z, z + .14)
    for t, u in ((0, .4), (.4, .72), (.72, 1)): L.prism("roof", ring(t), h(t), h(u), ring(u))
    tenshu.eaves(L, q, x, y, (A, B), z, (A + (ta - A) * .4, B + (tb - B) * .4), h(.4), min(.45, .2 + .06 * min(A, B)), trim)


def pond(L, D):
    at = D.at; e = [at(9.3 * math.cos(t), 6.2 * math.sin(t)) for t in (math.tau * i / 28 for i in range(28))]; L.prism("water~", e, -.45, -.35)
    for g in (-1, 1):                                                                 # the bridge: two arched halves, over the island in the middle
        n = 6; top = lambda i: .1 + .75 * math.sin(math.pi * i / n) - (0 if i else .02)
        for i in range(n):
            a, b = (g * (10.4 - 8.4 * k / n) for k in (i, i + 1)); p = [at(a, -.9), at(b, -.9), at(b, .9), at(a, .9)]; h = [top(i), top(i + 1), top(i + 1), top(i)]
            leaf(L, "torii", p, [w - .22 for w in h], h)
            for y in (-.86, .86): u = [at(a, y - .05), at(b, y - .05), at(b, y + .05), at(a, y + .05)]; leaf(L, "torii", u, [w + .3 for w in h], [w + .4 for w in h])
        for x, y, r, h in ((11.2, 3.2, .9, 1.), (11.6, -3.4, .8, .9), (6.6, 7.2, 1., 1.1), (6., -7.1, .8, .9)): c = at(g * x, y); L.ngon("rock", *c, r, 7, -1.2, D.z(g * x, y) + h, r * .55)      # boulders on the shore: cover
    for g in (-1, 1): L.ngon("trim", *at(g * 1.4, 1.5), .22, 6, 0, 1.2, .3)
    L.ngon("trim", *at(0, 0), .7, 8, -.2, .18, .62)                                   # a plinth for the best weapon
    L.ngon("trim", *at(0, -1.7), .5, 6, 0, .9, .4)


def paths(L, D, s, top, lines=None, later=None):
    """Paved ribbons laid on the ground: smooth edges, the same width everywhere, small stones along both sides."""
    r = np.random.default_rng(5); G = D.G; stones = [] if later is None else later
    if not lines:
        ways = [(D.torii, -29.3, 29.3, 1.3), (D.cherry, -G - .4, G + .4, 1.3), (lambda a: 0., 10.2, 29.3, 1.45), (lambda a: 0., -29.3, -10.2, 1.45)]
        lines = [([D.at(a, f(a)) for a in np.linspace(b, c, int((c - b) * 2))], w) for f, b, c, w in ways] + [([(0., y) for y in np.linspace(b, c, 24)], 1.15) for b, c in ((6.5, D.torii(0) - .9), (D.cherry(0) + .9, -6.5))]
    lines = [(np.array(p), w) for p, w in lines]
    for n, (line, w) in enumerate(lines):
        p = line; far = np.r_[0, np.cumsum(np.hypot(*np.diff(p, axis=0).T))]; m = max(2, round(far[-1] / (.7 if far[-1] > 7 else .3))); p = np.c_[[np.interp(np.linspace(0, far[-1], m + 1), far, p[:, k]) for k in (0, 1)]].T; t = np.gradient(p, axis=0); t /= np.linalg.norm(t, axis=1)[:, None]; side = np.c_[-t[:, 1], t[:, 0]]
        across = np.linspace(-w, w, 6); lift = .035 + .009 * n; net = [[(*(q + e * d), ) for e in across] for q, d in zip(p, side)]; high = [[max(top(x + i, y + j) for i, j in ((0, 0), (.12, 0), (-.12, 0), (0, .12), (0, -.12))) + lift for x, y in q] for q in net]
        for i in range(m):
            for j in range(5):
                c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
                for k in ((0, 1, 2), (0, 2, 3)): L.prism("path", [net[c[q][0]][c[q][1]] for q in k], -6.3, 0, [high[c[q][0]][c[q][1]] for q in k])
        for e in (-1, 1):                                                             # edging stones
            x = 0.
            while x < far[-1]:
                i = min(m - 1, int(x / far[-1] * m)); g = x / far[-1] * m - i; q = p[i] * (1 - g) + p[i + 1] * g + e * (w + r.uniform(.0, .07)) * side[i]; a = r.uniform(.12, .2); x += a * 2 + r.uniform(-.02, .1)
                if any(k != n and np.hypot(*(o - q).T).min() < v - .05 for k, (o, v) in enumerate(lines)): continue      # not across another path
                h = top(*q); stones.append((*q, a, 6, h - .12, h + r.uniform(.07, .14), a * .72, r.uniform(0, 1)))
    L.ground[1] = len(L.parts)                                                        # the paving is joined with the ground; the stones are decoration
    for q in stones if later is None else (): L.ngon("edging~", *q)                  # later: the caller has more paths to lay and sets the stones itself


def ridges(L, D, s):
    """A rocky ridge on each side of the pond path keeps the three paths apart; its only gap is at the elbow, the same distance from both castles."""
    first, last = s["cut"], D.G - 6.; n = 11; A = [first + (last - first) * i / n for i in range(n + 1)]
    for lane in (D.torii, D.cherry):
        def cut(i):                                                                   # foot towards the pond, crest, outer foot; and the crest's height
            a = A[i]; m = lane(a) / 2; w = min(2.4, abs(lane(a)) / 2 - 1.7); e = math.copysign(w, m); h = 0. if i in (0, n) else s["ridge"] + .55 * math.sin(2.3 * i) + .35 * math.sin(5.1 * i)
            if m > 0: k = h + s["crag"] * soft((a - 4) / 4) * (h > 0); c = m - e + .8 * (m + e - 2.2); return a, (c - max(1.8, k / 2.5), c, 2 * m - 2.2), k      # crags beside the torii gates, too steep to climb: they also close the view from castle to castle
            return a, (m - e, m, m + e), h
        for i in range(n):
            (a, p, h), (b, q, k) = cut(i), cut(i + 1)
            if i == 0: a = b - 1.3
            if i == n - 1: b = a + 1.3
            for g in (-1, 1):
                for u, v in ((0, 1), (2, 1)):
                    c = [(a, p[u]), (b, q[u]), (b, q[v]), (a, p[v])]; low = [D.z(*x) - .05 for x in c]; leaf(L, "rock", [D.at(g * x, y) for x, y in c], [-5. - .03 * (i % 3) - .1 * u] * 4, [low[0], low[1], low[2] + k, low[3] + h])


def torii(L, D, s):
    n = int(17 // s["torii_every"])
    for k in range(-n, n + 1):
        a = k * s["torii_every"]
        if not k: continue                                                            # the shrine stands in the middle
        o = D.torii(a); d = (D.torii(a + .1) - D.torii(a - .1)) / .2; L.lanes.append((at3(D, a, o), at3(D, a, o)))
        for e in (-1.45, 1.45): c = D.at(a, o + e); L.ngon("torii", *c, .13, 8, D.z(a, o + e) - .3, D.z(a, o) + 2.5)
        for h, w, t in ((2.02, 1.75, .13), (2.5, 2.05, .2)): p = [D.at(a + x, o + y) for x, y in ((-.13, -w), (.13, -w), (.13, w), (-.13, w))]; L.prism("torii", p, D.z(a, o) + h, D.z(a, o) + h + t)
    o = D.torii(0); z = D.z(0, o); c = D.at(0, o); q = lambda x, y: (c[0] + x, c[1] + y)
    for x in (-1.3, 1.3): paper(L, *q(x, -1.3), z + 2.3, "lantern")
    for k in range(2, n, 2):
        for g in (-1, 1): a = k * s["torii_every"]; paper(L, *D.at(g * a, D.torii(a)), D.z(a, D.torii(a)) + 2.5, "indoors")      # small lights under the gates
    for x in (-1.7, 1.7):
        L.prism("beam", [q(x - .1, -1.9), q(x + .1, -1.9), q(x + .1, 1.9), q(x - .1, 1.9)], z + 1.6, z + 2.32)
        for y in (-1.7, 1.7): L.ngon("beam", *q(x, y), .15, 8, z - .3, z + 2.3)
    for h, e, high, body in ((2.3, 1.9, .9, 0.), (3.1, 1.95, .9, 2.3), (6.2, 1.75, .9, 1.5), (8.5, 1.5, 1.9, 1.3)):            # a little pagoda over the crossing: nobody goes up, but it closes the last line between the castles' top windows
        L.prism("daub", [q(-e, -e), q(e, -e), q(e, e), q(-e, e)], z + h, z + h + body) if body else None; roof(L, q, 0, 0, e, e, z + h + body, .7, high)


def at3(D, a, o): return (*D.at(a, o), D.z(a, o))


def tree(L, D, g, a, o, seed):
    """A cherry tree: a leaning trunk that forks into five boughs, a wide crown of small cards with our blossom picture (pictures.py), petals on the grass. The same tree on both sides of the mirror line."""
    r = np.random.default_rng(seed); low = D.z(a, o); put = lambda p: (*D.at(g * (a + p[0]), o + p[1]), low + p[2]); tilt = r.uniform(-.22, .22, 2); high = r.uniform(1.25, 1.5); size = r.uniform(.92, 1.12); fork = np.array([*tilt, high]); cards = []
    def limb(tag, p, q, r0, r1, n=6):
        d = (q - p) / np.linalg.norm(q - p); u = np.cross(d, (0, 0, 1.) if abs(d[2]) < .9 else (1., 0, 0)); u /= np.linalg.norm(u); v = np.cross(d, u); ring = lambda c, e: [put(c + e * (u * math.cos(t) + v * math.sin(t))) for t in np.arange(n) * math.tau / n]
        f = [list(range(n))[::-1], list(range(n, 2 * n))] + [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)]; L.solid(tag, ring(p, r0) + ring(q, r1), f if g > 0 else [x[::-1] for x in f])
    def card(c, n, e):
        n = n / np.linalg.norm(n); u = np.cross(n, r.normal(size=3)); u /= np.linalg.norm(u); v = np.cross(n, u); q = [c - e * u - e * v, c + e * u - e * v, c + e * u + e * v, c - e * u + e * v]; cards.append([put(p) for p in q]); cards.append([put(p - n * .01) for p in q[::-1]])
    limb("bark", np.array([0, 0, -.4]), fork, .27, .19); lumps = [(np.array([*(tilt * 1.5), high + 2.15 * size]), .8 * size)]; turn = r.uniform(0, math.tau)
    for i in range(5):
        t = turn + i * math.tau / 5 + r.uniform(-.25, .25); far = r.uniform(1.15, 1.6) * size; tip = np.array([tilt[0] + far * math.cos(t), tilt[1] + far * math.sin(t), high + r.uniform(1.05, 1.5) * size]); knee = fork + (tip - fork) * (.5, .5, .38) + (0, 0, r.uniform(0, .12))
        limb("bark~", fork - (0, 0, .08), knee, .13, .085, 5); limb("bark~", knee, tip, .085, .03, 5); lumps += [(tip + (0, 0, .15), r.uniform(.66, .85) * size), (fork + (tip - fork) * .55 + (0, 0, .75), .62 * size)]
    for c, e in lumps:
        for _ in range(11): n = r.normal(size=3); n[2] = abs(n[2]) * .9 - .25; n /= np.linalg.norm(n); card(c + n * e * (1, 1, .62) * r.uniform(.55, 1.), n + r.normal(size=3) * .45, r.uniform(.42, .6))
    crown = len(cards)
    for _ in range(9):                                                                # fallen petals
        x, y, e, t = *r.normal(size=2) * 1.2, r.uniform(.7, 1.1), r.uniform(0, math.tau); q = [(x + e * math.cos(t + i * math.pi / 2), y + e * math.sin(t + i * math.pi / 2)) for i in range(4)]; q = q if g > 0 else q[::-1]; cards.append([(*D.at(g * (a + b), o + c), D.z(a + b, o + c) + .035) for b, c in q])
    cards.append([put((tilt[0] + x, tilt[1] + y, high + 1.3)) for x, y in ((0, 0), (.02, 0), (.02, .02), (0, .02))])      # hidden in the crown: lifts the middle of the petals off the ground, where Halo takes its one light sample
    for tag, some in (("petals~", cards[:crown]), ("fallen~", cards[crown:])): L.parts.append((tag, np.array([p for q in some for p in q]), [[4 * i + k for k in range(4)] for i in range(len(some))]))


def cherry(L, D, s):
    n = int(24 // s["cherry_every"])
    for k in range(1, n + 1):
        for g in (-1, 1):
            a = (k - .5) * s["cherry_every"]; w = 1 if k % 2 else -1; tree(L, D, g, a, D.cherry(a) + w * 2.1, k)
        if k % 3 == 0:
            for g in (-1, 1): a = k * s["cherry_every"]; o = D.cherry(a); L.ngon("rock", *D.at(g * a, o + .9), .55, 7, D.z(a, o) - .4, D.z(a, o) + .75, .35)
