"""Round stairs for the level kit: two flights winding round one hollow core that never meet (Chambord's trick), and a wide single flight along the wall of a tower.
All angles in degrees. Every piece is a closed convex solid. Measured on nobody's model: the proportions are ours, see docs/CHAMBORD_RESEARCH.md."""
import math
import numpy as np
SEG = 18                                                                         # one side of the round cage; a step is half of it
P = lambda x, y, r, t: (x + r * math.cos(math.radians(t)), y + r * math.sin(math.radians(t)))


def wedge(L, tag, x, y, r0, r1, t0, t1, z0, z1):
    """A piece of a ring. r0 = 0 gives a slice of cake."""
    out = [P(x, y, r1, t0), P(x, y, r1, t1)]; L.prism(tag, ([(x, y)] if r0 < 1e-6 else [P(x, y, r0, t1), P(x, y, r0, t0)]) + out, z0, z1)


def leaning(L, tag, x, y, r, t0, t1, thick, low, high):
    """Upright board from angle t0 to t1 whose lower and upper edge both slope: low and high = (height at t0, height at t1)."""
    a, b = np.array(P(x, y, r, t0)), np.array(P(x, y, r, t1)); d = (b - a) / np.linalg.norm(b - a); n = np.array([d[1], -d[0]]) * thick / 2; a, b = a - d * .012, b + d * .012
    q = [a - n, b - n, b + n, a + n]; z = lambda e: [e[0], e[1], e[1], e[0]]; L.solid(tag, [(*p, h) for p, h in zip(q, z(low))] + [(*p, h) for p, h in zip(q, z(high))], [[0, 1, 2, 3], [4, 5, 6, 7]] + [[i, (i + 1) % 4, 4 + (i + 1) % 4, 4 + i] for i in range(4)])


def balusters(L, tag, x, y, r, t0, t1, thick, z, rail, n=3, post=.055):
    """An open stone railing between two angles: a kerb, a handrail and n small posts. z = floor height at both ends. The gaps are far too small for a player, but he can see and shoot through."""
    leaning(L, tag, x, y, r, t0, t1, thick, (z[0] - .02, z[1] - .02), (z[0] + .05, z[1] + .05)); leaning(L, tag, x, y, r, t0, t1, thick, (z[0] + rail - .075, z[1] + rail - .075), (z[0] + rail, z[1] + rail))
    a, b = np.array(P(x, y, r, t0)), np.array(P(x, y, r, t1)); yaw = math.atan2(*(b - a)[::-1])
    for i in range(n): f = (i + .5) / n; q = a + (b - a) * f; h = z[0] + (z[1] - z[0]) * f; L.box(tag + "~", *q, h + .062, h + rail - .087, post, post, yaw)      # ~: only to look at; kerb and handrail stop people, shots pass. The ends stay clear of the stone: lit per corner, a buried corner is black


def double(L, x, y, storeys, storey, core=1.25, wide=1.8, door=36, turn=0., rail=.42, tags=("trim", "trim", "wall")):
    """Two flights, half a turn apart, each one turn per storey, round an open core you can see through. On every floor flight one opens at `turn`, flight two opposite;
    there the flight is a flat landing from -door to +door degrees, open over its whole width. -> radius of the hole the floors must leave."""
    step, stone, cage = tags; r0, r1 = core, core + wide; rc = r1 + .1; S2 = SEG // 2; n = 360 // S2; flat = door // S2; up = storey / (n - 2 * flat); top = storeys * storey
    def height(f):                                                               # of the step that starts f degrees after the middle of the door
        k, q = divmod(f, 360); return k * storey + min(max((q - door) / S2 + 1, 0), n - 2 * flat) * up
    for a in (0, 180):
        for i in range(flat, storeys * n + flat):                                # steps; the first landing is the ground floor itself
            f = i * S2; h = height(f); wedge(L, step, x, y, r0 - .02, r1 + .08, turn + a + f, turn + a + f + S2, 0. if h < 1.05 else h - (.2 if door <= f % 360 < 360 - door else .25), h)      # solid only where nobody fits under it
        for i in range(door // SEG, storeys * n // 2 + door // SEG):             # railings outside (not at the doors) and inside
            f = i * SEG; q = f % 360; run = door <= q < 360 - door; h0, h1 = height(f) - (up if run else 0), height(f + S2); t = turn + a + f
            if f >= storeys * 360 - door: h0 = h1 = top
            for r, w in ([(rc, .16)] if run else []) + [(r0 - .06, .12)]:
                if h1 > .3: leaning(L, stone, x, y, r, t, t + SEG, w, (max(h0 - .3, 0), max(h1 - .3, 0)), (h0, h1))      # the string: hides the ends of the steps
                balusters(L, stone, x, y, r, t, t + SEG, w * .8, (h0, h1), rail, 4 if r > r0 else 2)
    for t in range(36, 360, 36):                                                 # posts round the cage and the core, none in the doors
        if t != 180: L.ngon(cage, *P(x, y, rc, turn + t), .14, 8, 0, top - .02, rot=math.radians(t)); L.ngon(cage, *P(x, y, r0 - .06, turn + t), .09, 8, 0, top - .02, rot=math.radians(t))
    return r1 + .08


def along_wall(L, x, y, r0, r1, t0, t1, z, storey, tags=("trim", "trim"), rail=.42, solid_to=.95):
    """One wide flight from angle t0 (at z) to t1 (a storey higher) between radius r0 and r1; what lies under its low end is filled."""
    n = round((t1 - t0) / 5.5); d = (t1 - t0) / n; up = storey / n
    for i in range(n): h = z + (i + 1) * up; wedge(L, tags[0], x, y, r0, r1, t0 + i * d, t0 + (i + 1) * d, z - .02 if h - z < solid_to else h - .25, h)
    m = round((t1 - t0) / SEG); e = (t1 - t0) / m
    for i in range(m):
        h = z + i * e / d * up, z + (i + 1) * e / d * up; q = r0 - .05, t0 + i * e, t0 + (i + 1) * e; leaning(L, tags[1], x, y, *q, .1, (max(h[0] - .27, z - .02), max(h[1] - .27, z - .01)), h); balusters(L, tags[1], x, y, *q, .09, h, rail)
