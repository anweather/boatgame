"""What makes a Japanese castle look like one: sweeping eaves with raised corners, gables, gilded fish on the ridge, dark boards along the foot of white walls, and the owner's colour on banners, curtains, lanterns, tassels and roof edges. Drawn only (tags end in ~): nobody bumps into any of it.
q turns the castle's own frame into the level's x, y (it may mirror), so every face is turned to look where it should."""
import math
import numpy as np
TEAM = {-1: ("crimson~", "noborired~", "makured~"), 1: ("azure~", "noboriblue~", "makublue~")}


def put(L, q, tag, faces):
    """faces: (corners, direction it looks) in the castle's frame."""
    P, F = [], []
    for pts, look in faces:
        w = [np.array((*q(p[0], p[1]), p[2])) for p in pts]; c = np.mean(np.array(pts, float), 0); e = c + np.array(look, float); want = np.array((*q(e[0], e[1]), e[2])) - np.array((*q(c[0], c[1]), c[2])); n = np.cross(w[1] - w[0], w[2] - w[0])
        if n @ n < 1e-12: n = np.cross(w[2] - w[0], w[-1] - w[0])
        w = w if n @ want > 0 else w[::-1]; F.append([len(P) + i for i in range(len(w))]); P += w
    L.parts.append((tag, np.array(P), F))


def card(L, q, tag, a, b, z0, z1, look):
    """A picture on a flat cloth from a to b, seen from both sides."""
    P, F = [], []
    for s in (1, -1):
        off = .012 * s; p = [(a[0] + look[0] * off, a[1] + look[1] * off), (b[0] + look[0] * off, b[1] + look[1] * off)]; w = [np.array(q(*k)) for k in p]; e = np.array(q(p[0][0] + look[0] * s, p[0][1] + look[1] * s)) - w[0]; d = w[1] - w[0]
        if d[1] * e[0] - d[0] * e[1] < 0: w = w[::-1]                             # left to right as the one in front of it sees it
        F.append([len(P) + i for i in range(4)]); P += [(*w[0], z0), (*w[1], z0), (*w[1], z1), (*w[0], z1)]
    L.parts.append((tag, np.array(P, float), F))


def eaves(L, q, x, y, outer, zo, inner, zi, lift=.42, trim="beam~"):
    """The lower part of a roof, bent up towards its corners: tiles above, boards below, a painted edge."""
    us = np.linspace(-1, 1, 13); tiles, boards, edge = [], [], []
    for k in range(4):
        f = lambda n, t: [(x + n, y + t), (x - t, y + n), (x - n, y - t), (x + t, y - n)][k]; (oa, ob), (ia, ib) = (outer, inner) if k % 2 == 0 else (outer[::-1], inner[::-1]); out = [(1, 0), (0, 1), (-1, 0), (0, -1)][k]
        def pt(u, v):                                                                 # v: 0 at the edge, 1 at the inner ring
            w = abs(u) ** 5; r = .05 + .22 * w; n, t = oa + r, u * (ob + r); return (*f(n + (ia - n) * v, t + (u * ib - t) * v), zo + .17 + (zi + .035 - zo - .17) * v + lift * abs(u) ** 4 * (1 - v) ** 1.6)
        for a, b in zip(us, us[1:]):
            for v, w in ((0, .3), (.3, .62), (.62, 1)): tiles.append(([pt(a, v), pt(b, v), pt(b, w), pt(a, w)], (0, 0, 1)))
            p, r = pt(a, 0), pt(b, 0); lo = lambda c: (c[0], c[1], c[2] - .15); m = lambda u: (*f(ia + (oa - ia) * .2, u * (ib + (ob - ib) * .2)), zo - .01); edge.append(([lo(p), lo(r), r, p], (*out, 0))); boards.append(([lo(p), lo(r), m(b), m(a)], (0, 0, -1)))
    put(L, q, "roof~", tiles); put(L, q, trim, edge); put(L, q, "beam~", boards)


def gable(L, q, x, y, z, d, w, h, deep, trim="beam~", gold=True):
    """A triangular gable that looks along d; the foot of its face is at x, y, z."""
    l = (-d[1], d[0]); at = lambda s, back, up: (x + l[0] * s - d[0] * back, y + l[1] * s - d[1] * back, z + up); us = np.linspace(-1, 1, 11); rise = lambda u: h * (1 - abs(u)) ** 1.22 + .12 * abs(u) ** 6; tiles, board, wall = [], [], []
    for a, b in zip(us, us[1:]):
        o = .28; tiles.append(([at(a * w * 1.12, -o, rise(a) + .1), at(b * w * 1.12, -o, rise(b) + .1), at(b * w * 1.12, deep, rise(b) + .1), at(a * w * 1.12, deep, rise(a) + .1)], (0, 0, 1))); board.append(([at(a * w * 1.12, -o, rise(a) - .1), at(b * w * 1.12, -o, rise(b) - .1), at(b * w * 1.12, -o, rise(b) + .1), at(a * w * 1.12, -o, rise(a) + .1)], (*d, 0)))
        board.append(([at(a * w * 1.12, -o, rise(a) - .1), at(b * w * 1.12, -o, rise(b) - .1), at(b * w * 1.12, .05, rise(b) - .1), at(a * w * 1.12, .05, rise(a) - .1)], (0, 0, -1))); wall.append(([at(a * w, 0, -.35), at(b * w, 0, -.35), at(b * w, 0, rise(b)), at(a * w, 0, rise(a))], (*d, 0)))
    put(L, q, "roof~", tiles); put(L, q, trim, board); put(L, q, "daub~", wall)
    if gold: e = .16 * min(1.3, h); put(L, q, "gild~", [([at(0, -.31, h - .1 - 3 * e), at(e, -.31, h - .1 - 1.7 * e), at(.5 * e, -.31, h - .05 - .4 * e), at(-.5 * e, -.31, h - .05 - .4 * e), at(-e, -.31, h - .1 - 1.7 * e)], (*d, 0))])


def crown(L, q, a, b, z, high):
    """The top roof of a building nobody owns (half sizes a < b, ridge along y): gables all round, fish on the ridge, dark edges."""
    for s in (-1, 1): gable(L, q, s * (a + .62), 0, z + .34, (s, 0), 1.9, 1.35, 1.9); gable(L, q, 0, s * (b - .3), z + .6, (0, s), a * .78, high * .56, 1.5); fish(L, q, 0, s * (b - a + .1), z + .09 + high, -s)


def brow(L, q, a, b, z, places, w=.95, h=.78):
    """Small gables on the long sides of a lower roof."""
    for s in (-1, 1):
        for y in places: gable(L, q, s * (a + .66), y, z + .3, (s, 0), w, h, 1.05)


def fish(L, q, x, y, z, side):
    """Shachihoko: a gilded fish standing on its head at the end of the ridge."""
    r = [(0., 0., .2), (.02, .2, .19), (.1, .42, .15), (.13, .62, .1), (.06, .8, .06)]
    for (a, h0, e0), (b, h1, e1) in zip(r, r[1:]): ring = lambda c, e: [q(x + e * .7 * math.cos(t), y + side * c + e * math.sin(t)) for t in np.arange(7) * math.tau / 7]; L.prism("gild~", ring(a, e0), z + h0, z + h1, ring(b, e1))
    put(L, q, "gild~", [([(x + s * .02, y + side * .06, z + .78), (x + s * .02, y + side * .36, z + 1.12), (x + s * .02, y + side * .08, z + 1.02), (x + s * .02, y - side * .22, z + 1.16)], (s, 0, 0)) for s in (-1, 1)])


def nobori(L, q, x, y, z, cloth, colour, side=1):
    """A tall war banner on its pole."""
    L.ngon("beam~", *q(x, y), .05, 6, z - .3, z + 4.5, .035); L.ngon("gild~", *q(x, y), .02, 6, z + 4.5, z + 4.72, .075); L.prism("beam~", [q(x - .03, y), q(x + .03, y), q(x + .03, y + side * .95), q(x - .03, y + side * .95)], z + 4.26, z + 4.32); card(L, q, cloth, (x, y + side * .06), (x, y + side * .9), z + 1.15, z + 4.24, (1, 0))


def lantern(L, q, x, y, z, colour):
    """A fat paper lantern in the owner's colour, hanging from z."""
    p = q(x, y); L.ngon("beam~", *p, .02, 4, z - .25, z); L.ngon("dark~", *p, .13, 10, z - .32, z - .25)
    for a, b, h0, h1 in ((.15, .25, -.92, -.78), (.25, .27, -.78, -.6), (.27, .24, -.6, -.45), (.24, .14, -.45, -.32)): L.ngon(colour, *p, a, 10, z + h0, z + h1, b)
    L.ngon("dark~", *p, .15, 10, z - .99, z - .92); L.ngon("gild~", *p, .035, 6, z - 1.25, z - .99, .02)


def rope(L, q, x, y0, y1, z, colour, n=5):
    """A straw rope sagging between two posts, with tassels."""
    f = lambda t: (y0 + (y1 - y0) * t, z - .34 * (1 - (2 * t - 1) ** 2)); t = np.linspace(0, 1, 15); faces = []
    for a, b in zip(t, t[1:]):
        (ya, za), (yb, zb) = f(a), f(b); e = .055
        for dx, dz, nx, nz in ((e, 0, 1, 0), (-e, 0, -1, 0)): faces.append(([(x + dx, ya, za - e), (x + dx, yb, zb - e), (x + dx, yb, zb + e), (x + dx, ya, za + e)], (nx, 0, nz)))
        for dz in (e, -e): faces.append(([(x - e, ya, za + dz), (x - e, yb, zb + dz), (x + e, yb, zb + dz), (x + e, ya, za + dz)], (0, 0, dz)))
    put(L, q, "straw~", faces)
    for i in range(n): y, h = f((i + .5) / n); p = q(x, y); L.ngon("gild~", *p, .06, 8, h - .16, h - .04, .05); L.ngon(colour, *p, .1, 8, h - .52, h - .16, .05)


def dress(L, q, team, B, UP, HALF, KEEP, CX, ridge):
    colour, flag, curtain = TEAM[team]; ways = ((1, 0), (-1, 0), (0, 1), (0, -1)); on = lambda d, n, t: (CX + d[0] * n - d[1] * t, d[1] * n + d[0] * t)
    def strip(tag, d, n, t0, t1, z0, z1, deep=.05): L.prism(tag, [q(*on(d, *c)) for c in ((n, t0), (n + deep, t0), (n + deep, t1), (n, t1))], z0, z1)
    for l, K in enumerate(KEEP):
        z0 = B + UP * l; ceiling = z0 + UP - .3
        for d in ways:
            door = (2. if d[0] else 1.3) if not l else 1.1
            for s in (-1, 1):
                a, b = sorted((s * (door / 2 + .06), s * (K + .03))); strip("dark~", d, K, a, b, z0 + .01, z0 + .5); w = s * 1.62; card(L, q, flag, on(d, K + .07, w - .3), on(d, K + .07, w + .3), z0 + .72, z0 + 2.42, d)
            strip(colour, d, K, -K - .03, K + .03, ceiling - .2, ceiling - .06)
        if l < 2:
            r = K + 1.15; eaves(L, q, CX, 0, (r, r), z0 + UP - .71, (K - .01, K - .01), z0 + UP - .03, .4, colour)
            for d in ways:
                for s in (-1, 1): gable(L, q, *on(d, K + .92, s * (K - 1.3)), z0 + UP - .42, d, .8, .72, .95, colour)
    top = B + 3 * UP - .3
    for d in ways[:2]: gable(L, q, *on(d, KEEP[2] + .72, 0), top + .42, d, 2.2, 1.75, 2.6, colour)
    for d in ways[2:]: gable(L, q, *on(d, KEEP[2] - .5, 0), top + .95, d, 1.75, 1.75, 1.8, colour)
    for s in (-1, 1): fish(L, q, CX, s * ridge, top + .14 + 3.2 - .05, -s)
    gable(L, q, HALF - .38 + .98, 0, B + 2.52, (1, 0), 1.5, .8, .9, colour); rope(L, q, HALF - .12, -1.42, 1.42, B + 2.22, colour)
    for s in (-1, 1):
        lantern(L, q, HALF + .28, s * 2.05, B + 2.32, colour)
        for x in (HALF + 1.2, HALF + 2.8): nobori(L, q, x, s * 2.15, 0., flag, colour, s)
    for y0, y1 in ((-5.3, -3.65), (-3.6, -1.95), (1.95, 3.35)): card(L, q, curtain, (HALF + .07, y0), (HALF + .07, y1), B - .42, B + .47, (1, 0))
    for y in (-7.15, 7.15): card(L, q, flag, (HALF - .33, y - .95), (HALF - .33, y - .6), B + .45, B + 1.5, (1, 0)); card(L, q, flag, (HALF - .33, y + .6), (HALF - .33, y + .95), B + .45, B + 1.5, (1, 0))
