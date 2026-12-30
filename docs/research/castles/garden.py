"""A walled garden before one side of a great house: steps down from the ground gallery, lawns between low hedges, a round fountain, and on each side two green decks on pillars, a high and a low one.
The decks are the way down from the roof: Reach hurts a player who lands faster than 6.25 (a fall of 4.7) and kills him near 8.5 (8.7), and the roof is 10 up, so nobody can jump it in one go. Roof -> high deck 3.8, high -> low 3.2, low -> lawn 3.2: check_leaps.py jumps them all.
q turns (out from the house, along it) into the level's own x, y. Units: 1 = 3.048 m."""
import math, random
GROUND, OUT, SIDE, HIGH, LOW, DECK = -.6, 25., 9.5, 5.8, 2.6, (3.5, 6.9)        # floor; how far it reaches from the middle of the house; half its width; tops of the decks; how they lie along the house
GAP = (4.2, 6.2)                                                                 # openings in the railings above the decks


def garden(L, q, near, roof, seed):
    """near: the outer edge of the gallery; roof: how high the roof is."""
    R = random.Random(f"garden/{seed}"); g = GROUND
    def poly(tag, pts, z0, z1, up=None): L.prism(tag, [q(*p) for p in pts], z0, z1, None if up is None else [q(*p) for p in up])
    def rect(tag, x0, x1, y0, y1, z0, z1): y0, y1 = sorted((y0, y1)); poly(tag, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], z0, z1)
    def round_(tag, x, y, r, n, z0, z1, r1=None): L.ngon(tag, *q(x, y), r, n, z0, z1, r1, rot=math.pi / n)
    def hedge(x0, x1, y0, y1, h, z=g): y0, y1 = sorted((y0, y1)); poly("hedge", [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], z - .03, z + h, [(x0 + .04, y0 + .04), (x1 - .04, y0 + .04), (x1 - .04, y1 - .04), (x0 + .04, y1 - .04)])
    def hang(kind, x, y, z, dx, dy): a, b = q(x, y); c, d = q(x + dx, y + dy); L.fittings.append((kind, a, b, z, math.atan2(d - b, c - a), R.randrange(4)))

    rect("foundation", near - .13, OUT - .03, -SIDE + .03, SIDE - .03, -9.25, g - .24); rect("gravel", near - .1, OUT, -SIDE, SIDE, g - .25, g)
    for y0, y1 in ((-.84, .84), (3.16, 4.84), (-4.84, -3.16)):                   # three flights of three low steps
        for i in (1, 2): rect("trim", near - .05 - .01 * i, near + .4 * (3 - i), y0, y1, g - .02, g + .2 * i)
    # hedge walls all round, too high to jump: nobody falls out by accident
    for x0, x1, y0, y1 in ((OUT - .5, OUT, -SIDE, SIDE), (13.3, OUT - .55, SIDE - .5, SIDE), (13.3, OUT - .55, -SIDE, -SIDE + .5)): rect("trim", x0 - .06, x1 - .015, y0 + (-.06 if y0 > 0 else .015), y1 + (.06 if y1 < 0 else -.015), g - .1, g + .16); hedge(x0, x1, y0, y1, 1.1)
    for y in (-SIDE + .3, -1.7, 1.7, SIDE - .3): x = OUT - .3; rect("trim", x - .33, x + .33, y - .33, y + .33, g - .12, g + 1.35); rect("trim", x - .4, x + .4, y - .4, y + .4, g + 1.35, g + 1.47); round_("trim", x, y, .16, 10, g + 1.46, g + 1.72, .27); round_("trim", x, y, .27, 10, g + 1.72, g + 1.98, .1)
    for y in (-6.6, -4.1, 4.1, 6.6): round_("needles", OUT - .27, y, .4, 9, g + .9, g + 2.4, .46); round_("needles", OUT - .27, y, .46, 9, g + 2.4, g + 5.2 + R.uniform(-.3, .3), .05)      # cypresses in the hedge

    for s in (-1, 1):
        for x0, x1 in ((14.2, 17.5), (21.4, 23.5)):
            rect("lawn", x0, x1, s * 1.9, s * 8.3, g - .02, g + .03); hedge(x0 + .5, x1 - .5, s * 1.75, s * 2.15, .44)
            for x in (x0 + .2, x1 - .2): round_("needles", x, s * 1.95, .32, 9, g - .02, g + 1.45, .05)
        hedge(23.2, 23.6, s * 3.3, s * 7.1, .9); hedge(14.3, 17.3, s * 7.95, s * 8.35, .44); round_("needles", 21.7, s * 8., .4, 9, g - .02, g + 1.9, .06)
        hang("bench", 19.5, s * 3.05, g, 0, -s)
        # the decks
        a, b = s * DECK[0], s * DECK[1]; lo, hi = sorted((a, b))
        for x0, x1, z in ((near + .1, 17.2, HIGH), (16.5, 21.8, LOW)):
            rect("trim", x0, x1, lo, hi, z - .25, z - .05); rect("lawn", x0 + .06, x1 - .06, lo + .06, hi - .06, z - .07, z)
            wide = (lo + .02, lo + .26), (hi - .26, hi - .02)                      # hedges too high to jump wherever a leap would end in the ravine or too deep: the high deck is open towards the low one, the low one towards the fountain
            for i, (y0, y1) in enumerate(wide):
                if z == HIGH or i == (s > 0): hedge(x0 + .1, x1 - .1, y0, y1, 1., z)
            if z == LOW: hedge(x1 - .34, x1 - .1, lo + .02, hi - .02, .99, z)
            for e, f in ((lo, -1), (hi, 1)):                                       # ivy over the edge
                x = x0 + .1
                while x < x1 - .4: w = R.uniform(.16, .34); d = R.uniform(.2, .5) if R.random() < .7 else R.uniform(.6, 1.1); y = e + f * .05; m = x + w * R.uniform(.35, .65); poly("hedge~", [(m - .03, y - .015), (m + .03, y - .015), (m + .03, y + .015), (m - .03, y + .015)], z - d, z + .1, [(x, y - .05), (x + w, y - .05), (x + w, y + .05), (x, y + .05)]); x += w * R.uniform(.6, .95)      # tails that taper to a tip and overlap at the top
        for x, top in ((near + .5, HIGH), (16.85, HIGH), (21.45, LOW)):
            for y in (lo + .3, hi - .3): round_("wall", x, y, .17, 10, g - .05, top - .24); rect("trim", x - .25, x + .25, y - .25, y + .25, g - .06, g + .18); rect("trim", x - .24, x + .24, y - .24, y + .24, top - .4, top - .23)
        for x in (16.85, 21.45): hang("lantern", x, s * (DECK[0] + .13), g + 1.6, 0, -s)
        hang("lantern", 16.85, s * (DECK[1] - .13), g + 1.6, 0, s)
    # the fountain
    for i in range(16): t, u = (math.radians(22.5 * j) for j in (i, i + 1)); poly("trim", [(19.5 + r * math.cos(k), r * math.sin(k)) for r, k in ((1.2, t), (1.5, t), (1.5, u), (1.2, u))], g - .03, g + .34)
    round_("water", 19.5, 0, 1.25, 16, g - .04, g + .22); round_("trim", 19.5, 0, .34, 10, g, g + .8, .2); round_("trim", 19.5, 0, .2, 10, g + .8, g + 1., .75); round_("water", 19.5, 0, .66, 10, g + .95, g + 1.02); round_("trim", 19.5, 0, .12, 10, g + 1., g + 1.5, .08); round_("trim", 19.5, 0, .08, 10, g + 1.5, g + 1.75, .2); round_("trim", 19.5, 0, .2, 10, g + 1.75, g + 1.95, .03)
    # one way up again: a sender in the far corner, its receiver on the roof over the OTHER garden, so leap, cross, ride up, leap goes round and round and nobody can duck back out of a fight up there
    aim = lambda x, y, u, v: (*q(x, y), math.atan2(*q(u, v)[::-1]))
    x, y, a = aim(OUT - 1.05, -SIDE + 1.25, -1, 1); u, v, b = aim(-7.7, 3.2, -1, 0); L.teleports = getattr(L, "teleports", []) + [{"kind": "sender", "at": [x, y, g], "yaw": a, "channel": seed}, {"kind": "receiver", "at": [u, v, roof], "yaw": b, "channel": seed}]
    (x0, y0), (x1, y1) = q(near, -SIDE), q(OUT, SIDE); L.quiet = getattr(L, "quiet", []) + [(min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), -9.)]      # furniture of the house stays out
    (x0, y0), (x1, y1) = q(6.7, -GAP[1] - .2), q(near, GAP[1] + .2); L.quiet.append((min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), HIGH))      # and off the run-up for the leap
    return [(*q(22.4, 6.), g + .03), (*q(22.4, -6.), g + .03)], [(*q(22.5, .3), g), (*q(14.9, 0.), g)]      # spawns, places for weapons
