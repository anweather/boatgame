"""Keep: a square great house after the public plans of the Château de Chambord. A cross of halls round a double winding stair, four corner towers, open galleries between them, and a village of chimneys on the roof.
Ours, not Chambord's: the galleries on all sides and the second doors (no dead ends), the flights in two towers, holes to drop through. Units: 1 = 3.048 m; the user wanted the stair as the centrepiece (2026-12-28): twice as wide as at first, with a broad landing round it on every floor, so the house grew to about 62 m.
characterize: nothing yet; the numbers come from docs/CHAMBORD_RESEARCH.md."""
import math
import numpy as np
import spiral
from garden import GAP, garden
from spiral import P, SEG, wedge
DEFAULTS = {"storeys": 3, "storey": 3.2, "half": 10.2, "hall": 2.2, "tower_at": 10., "tower_r": 3.6, "core": 1.25, "flight": 1.8, "door": 36, "tower_wall": .5, "wall": .4, "outer_wall": .55, "gallery": 2.2, "chamfer": 7., "slab": .25, "lantern": 11.8, "gardens": [],
            "coats": ["daub", "house", "limewash", "ashlar"], "floors": ["boards", "setts", "deck", "floor"], "face": "house", "roof": "slate"}


def generate(scene, s, R):
    from shapes import Castle
    L = Castle("keep", 1); L.R = R; N, S, H, W, Q = s["storeys"], s["storey"], s["half"], s["hall"], s["slab"]; TC, TR, TW = s["tower_at"], s["tower_r"], s["tower_wall"]; TM = TR - TW / 2; TI = TR - TW; IW, OW, G = s["wall"], s["outer_wall"], s["gallery"]; top = N * S; face = s["face"]
    L.fittings, L.fires, L.effects, L.shade = [], [], [], []; L.links = {}; doors = {}; cells = []
    turn = lambda k: (lambda x, y: [(x, y), (-y, x), (-x, -y), (y, -x)][k % 4])

    def poly(tag, q, pts, z0, z1, up=None): L.prism(tag, [q(*p) for p in pts], z0, z1, None if up is None else [q(*p) for p in up] if np.ndim(up) == 2 else up)
    def rect(tag, q, x0, x1, y0, y1, z0, z1): poly(tag, q, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], z0, z1)
    def wall(tag, a, b, z0, z1, t, holes=(), trim="trim"):
        """From a to b, with arched openings (middle, width, sill, height); frames stand proud of both faces."""
        l = math.dist(a, b); d = ((b[0] - a[0]) / l, (b[1] - a[1]) / l); T = t / 2; at = 0.
        slab = lambda tg, p, n0, n1: L.slab(tg, a, d, p, n0, n1)
        for m, w, sill, h in sorted(holes):
            u, v, r = m - w / 2, m + w / 2, w / 2; spring = z0 + sill + h - r; n = 6
            if u - at > .01: slab(tag, [(at, z0), (u, z0), (u, z1), (at, z1)], -T, T)
            if sill: slab(tag, [(u, z0), (v, z0), (v, z0 + sill), (u, z0 + sill)], -T, T); slab(trim, [(u - .1, z0 + sill - .02), (v + .1, z0 + sill - .02), (v + .1, z0 + sill + .06), (u - .1, z0 + sill + .06)], -T - .07, T + .07)
            c = lambda i, k: (m - k * math.cos(math.pi * i / n), spring + k * math.sin(math.pi * i / n))
            for i in range(n): p, q = c(i, r), c(i + 1, r); slab(tag, [p, q, (q[0], z1), (p[0], z1)], -T, T); slab(trim, [c(i, r - .02), c(i + 1, r - .02), c(i + 1, r + .13), c(i, r + .13)], -T - .05, T + .05)
            for e, g in ((u - .13, u + .02), (v - .02, v + .13)): slab(trim, [(e, z0 + sill), (g, z0 + sill), (g, spring), (e, spring)], -T - .05, T + .05)
            at = v
        if l - at > .01: slab(tag, [(at, z0), (l, z0), (l, z1), (at, z1)], -T, T)
    def rail(tag, a, b, z, h=.42, t=.14):
        """Open railing of small posts between two ends."""
        l = math.dist(a, b); yaw = math.atan2(b[1] - a[1], b[0] - a[0]); m = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2; L.box(tag, *m, z - .02, z + .06, l, t, yaw); L.box(tag, *m, z + h - .08, z + h, l, t + .02, yaw); n = max(2, round(l / .24))
        for i in range(n): f = (i + .5) / n; big = i in (0, n - 1); L.box(tag if big else tag + "~", a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, z + (.03 if big else .063), z + h + (.05 if big else -.083), *((.15, t + .05) if big else (.065, .065)), yaw)
    def gate(room, q, x, y, z): doors.setdefault(room, []).append((*q(x, y), z))
    def hang(kind, q, x, y, z, dx, dy): a, b = q(x, y); c, d = q(x + dx, y + dy); L.fittings.append((kind, a, b, z, math.atan2(d - b, c - a), R.randrange(4)))

    hole = spiral.double(L, 0., 0., N, S, s["core"], s["flight"], s["door"], tags=("wall", "trim", "wall")); D = [q for q in range(0, 360, SEG)]; ang = sorted(set(D) | {45, 135, 225, 315}); chamfer = s["chamfer"]; RH = chamfer - W; dy = TC - math.sqrt(TR ** 2 - (H - TC) ** 2) - 3.706      # RH: where the halls leave the landing; dy: how far the towers stand further out than in the first version
    rim = lambda t: P(0, 0, min(RH / max(abs(math.cos(math.radians(t))), abs(math.sin(math.radians(t)))), (chamfer + .28) / (abs(math.cos(math.radians(t))) + abs(math.sin(math.radians(t))))), t)
    cuts = sorted(set(ang) | {round(math.degrees(math.atan2(b, a)) % 360, 6) for g in range(4) for a, b in (turn(g)(RH, chamfer + .28 - RH), turn(g)(chamfer + .28 - RH, RH))})
    def edge(t):                                                                 # the floor meets the cage along the sides of a 40-gon, as the steps do
        a = t // 9 * 9; u, v = np.array(P(0, 0, hole, a)), np.array(P(0, 0, hole, a + 9)); d = np.array(P(0, 0, 1, t)); m = np.array([d[1], -d[0]]); k = (m @ u) / (m @ u - m @ v) if t != a else 0.; return tuple(u + (v - u) * k)
    fine = sorted(set(cuts) | {t for t in range(0, 360, 9)})
    door = {k: math.radians(t) for k, t in enumerate((153, 225, 297))}           # doors of a tower: gallery, rooms, gallery

    for l in range(N + 1):
        z = l * S; hi = z + S - Q; roof = l == N; pave = "floor" if l in (0, N) else "setts"
        if not l: L.ngon("floor", 0, 0, hole, 40, -Q, 0)
        for a, b in zip(fine, fine[1:] + [360.]): poly(pave, turn(0), [edge(a), rim(a), rim(b % 360), edge(b % 360)], z - Q, z)
        for i in range(20):                                                      # a railing round the well on every floor
            t = i * SEG
            if l and (t % 180) not in (0, 18, 144, 162): spiral.leaning(L, "trim", 0, 0, hole + .02, t, t + SEG, .2, (z - Q - .01, z - Q - .01), (z + .02, z + .02)); spiral.balusters(L, "trim", 0, 0, hole + .02, t, t + SEG, .12, (z, z), .4)
        for t in (36, 144, 216, 324, 72, 252) if not roof else (): a, b = P(0, 0, 1, t); e, g = (s["core"] - .16, -1) if t in (72, 252) else (hole + .16, 1); hang("lantern", turn(0), a * e, b * e, z + 1.5, a * g, b * g)      # on the posts of the cage: the stair is the heart of the house and was dark
        for k in range(4):
            q = turn(k); coat = s["coats"][k]; wood = s["floors"][k] if l < N else "floor"; twin = k % 2 == 0; r3 = (H - OW / 2)
            open_hall = (l, k) in ((1, 1), (1, 3), (2, 0), (2, 2))                                # a hole in the floor of one hall on two storeys: look, shoot, drop
            # hall floor, along +x of this quarter
            x0, x1 = RH, H
            if open_hall:
                rect(pave, q, x0, 5.6, -W - .2, W + .2, z - Q, z); rect(pave, q, 8.8, x1, -W - .2, W + .2, z - Q, z)
                for y0, y1 in ((-W - .2, -1.1), (1.1, W + .2)): rect(pave, q, 5.6, 8.8, y0, y1, z - Q, z)
                for y in (-1.1, 1.1): rail("trim", q(5.6, y), q(8.8, y), z)
            else: rect(pave, q, x0, x1, -W - .2, W + .2, z - Q, z)
            # rooms between two halls and the tower: a fan from the inner corner
            c = (chamfer + .28) / 2; arc = [(TC + TM * math.cos(math.radians(t)), TC + TM * math.sin(math.radians(t))) for t in range(180, 271, 18)]; m = W + .2; far = H - .04; e = chamfer + .28 - m
            lo = (far, TC - math.sqrt(TM ** 2 - (TC - far) ** 2)); hi_p = (lo[1], far); arc = [p for p in arc if p[0] < far and p[1] < far]; ring = [(e, m), (far, m), lo] + arc[::-1] + [hi_p, (m, far), (m, e)]
            for a, b in zip(ring, ring[1:]): poly(wood, q, [(c, c), a, b], z - Q, z)
            # tower floor
            tx, ty = q(TC, TC); spin = 90 * k; ground = l == 0; full = range(0, 360, SEG)
            if ground: L.ngon(wood, tx, ty, TM, 20, z - Q - .012, z - .006, rot=math.radians(spin))
            elif twin:                                                           # stair tower: a round floor, a landing by the doors, the rest is open over the flight
                L.ngon(wood, tx, ty, 1.72, 20, z - Q - .012, z - .006, rot=math.radians(spin))
                for t in full:
                    if 144 <= t < 306 or (roof and (t - 306) % 360 < 90): wedge(L, wood, tx, ty, 1.72 * math.cos(math.radians(9)) - .03, TM, spin + t, spin + t + SEG, z - Q - .016, z - .009)
            else:                                                                # hole in the floor, on another side each storey so nobody falls two
                L.ngon(wood, tx, ty, .9, 20, z - Q - .012, z - .006, rot=math.radians(spin)); gap = (342, 0, 18, 36) if l % 2 else (54, 72, 90, 108)
                for t in full:
                    if t not in gap: wedge(L, wood, tx, ty, .86, 1.95, spin + t, spin + t + SEG, z - Q - .016, z - .009)
                    wedge(L, wood, tx, ty, 1.9, TM, spin + t, spin + t + SEG, z - Q - .02, z - .012)
            for t in full: wedge(L, "trim", tx, ty, TI / math.cos(math.radians(9)), (TR + .04) / math.cos(math.radians(9)), spin + t, spin + t + SEG, z - Q - .04, z + .004)      # a band of stone closes the wall between two storeys: the floors only reach its middle
            # gallery outside the +x side
            y7, y9 = 3.96 + dy, 4.7 + dy
            poly("floor", q, [(H - .02, -y7), (H + G, -y9), (H + G, y9), (H - .02, y7)], z - Q - .026, z - .016) if not roof else None
            if not roof:
                e = 4.45 + dy; green = k in s["gardens"]                            # railing, open where steps lead down or a green deck adjoins
                for a, b in ((-e, -4.9), (-3.1, -.9), (.9, 3.1), (4.9, e)) if green and not l else ((-e, -GAP[1]), (-GAP[0], GAP[0]), (GAP[1], e)) if green and l == N - 1 else ((-e, e),): rail("trim", q(H + G - .1, a), q(H + G - .1, b), z)
                for y in (-5, -3, -1, 1, 3, 5) if l < N - 1 else (): L.ngon("trim", *q(H + G - .1, y), .16, 8, z, hi, rot=.39); poly("trim", q, [(H + G - .3, y - .22), (H + G + .06, y - .22), (H + G + .06, y + .22), (H + G - .3, y + .22)], hi - .16, hi)
                for y in (-2, 2): gate(("gallery", l, k), q, H + G / 2, y * 1.9, z)
                gate(("gallery", l, k), q, H + .3, 0, z)
            if not k and not roof: L.shade.append((0., 0., z + 1.9, "stair"))      # a warm glow up the open core, as if from all its lanterns
            if roof: continue
            # walls: hall side, then the outer side; pinwheel: a room opens to one hall near the stair, to the other near the end
            wall(face, q(RH - .05, W + IW / 2), q(H - .1, W + IW / 2), z, hi, IW, [(1.15, 1.1, 0, 1.75), (3.4, 1.35, .45, 1.75)]); wall(face, q(W + IW / 2, H - .1), q(W + IW / 2, RH - .05), z, hi, IW, [(1.7, 1.1, 0, 1.75), (4.05, 1.1, .45, 1.75)])
            d = .5 * IW / math.sqrt(2); f = chamfer - W; wall(face, q(f + d + .16, W + d - .16), q(W + d - .16, f + d + .16), z, hi, IW, [((f - W) / math.sqrt(2) + .22, 1.5, 0, 2.)])
            for a, b in ((q(r3, W + .3), q(r3, 3.92 + dy)), (q(3.92 + dy, r3), q(W + .3, r3))): wall(face, a, b, z, hi, OW, [(1.25, .8, .5, 1.65), (2.95, .8, .5, 1.65)])
            wall(face, q(r3, -W - .3), q(r3, W + .3), z, hi, OW, [(W + .3, 2.2, 0, 2.3)])
            for x in (5.05, 7.25, 9.45):                                          # stone arches across the hall, on flat pillars
                a, b = q(x, -W), q(x, W); d = ((b[0] - a[0]) / (2 * W), (b[1] - a[1]) / (2 * W)); e = lambda i: (W - (W - .12) * math.cos(math.pi * i / 10), z + 1.7 + .9 * math.sin(math.pi * i / 10))
                for i in range(10): L.slab("trim", a, d, [e(i), e(i + 1), (e(i + 1)[0], hi - .01), (e(i)[0], hi - .01)], -.11, .11)
                for u, v in ((-.02, .12), (2 * W - .12, 2 * W + .02)): L.slab("trim", a, d, [(u, z), (v, z), (v, hi - .01), (u, hi - .01)], -.11, .11); c = (u - .03, v + .03); L.slab("trim", a, d, [(c[0], z + 1.6), (c[1], z + 1.6), (c[1], z + 1.5), (c[0], z + 1.5)], -.15, .15)
            for y in (-.0,): gate(("hall", l, k), q, H - .5, 0, z); gate(("hall", l, k), q, W + .9, 0, z)
            gate(("hall", l, k), q, 3.4, W - .25, z); gate(("hall", l, k), q, H - 2.0, -W + .25, z); gate(("rooms", l, k), q, 3.4, W + .7, z); gate(("rooms", l, k), q, W + .7, H - 2., z); gate(("rooms", l, k), q, TC - 2.7, TC - 2.7, z)
            # tower wall, twenty sides
            for t in full:
                mid = t + 9; a, b = (P(tx, ty, TM / math.cos(math.radians(9)) * 1.0, spin + e) for e in (t, t + SEG)); w = math.dist(a, b)
                opening = [(w / 2, .82, 0, 1.55)] if mid in (153, 225, 297) else [(w / 2, .6, .5, 1.45)] if mid in (9, 45, 81, 333, 117) else [(w / 2, .72, .45, 1.45)] if mid in (207, 243) else []
                wall(coat if 180 < mid < 270 and mid != 225 else face, a, b, z, hi, TW, opening)
            for g, rr in ((153, TI - .3), (225, TI - .3), (297, TI - .3)): gate(("tower", l, k), q, *P(TC, TC, rr, g), z)
            if twin: spiral.along_wall(L, tx, ty, 1.77, TI + .06, spin + 306, spin + 504, z, S)
            # lights and cloth
            hang("torch", q, 6.8, W - .12, z + .95, 0, -1); hang("torch", q, 6.8, -W + .12, z + .95, 0, 1); hang("lantern", q, 6.8, W + IW, z + 1.2, 0, 1); hang("banner", q, W + IW, 7.4, z + 1.4, 1, 0); hang("lantern", q, H, 4.6 if l % 2 else -4.6, z + 1.2, 1, 0)
            a = P(TC, TC, TI - .02, 189); hang("torch", q, *a, z + .95, 1, .15); a = P(TC, TC, TI - .02, 261); hang("torch", q, *a, z + .95, .15, 1)
            L.shade += [(*q(7.2, 0), z + 1.6, "indoors"), (*q(5.6, 5.6), z + 1.6, "indoors"), (*q(TC, TC), z + 1.6, "indoors")] + ([(*q(H + 1, 0), z + 1.6, "street")] if l < N - 1 else [])
            cells += [("hall", l, k, (*q(9.4, .2), z)), ("rooms", l, k, (*q(3.3, 6.7), z)), ("tower", l, k, (*q(*P(TC, TC, 1.2, 225)), z)), ("gallery", l, k, (*q(H + .8, 2.2), z))]

    # the roof: a railing with gaps to drop to the open gallery below, open tower tops under slate cones, chimneys, and the lantern over the stair
    for k in range(4):
        q = turn(k); z = top; tx, ty = q(TC, TC); spin = 90 * k
        e = 3.95 + dy
        for a, b in ((-e, -GAP[1]), (-GAP[0], GAP[0]), (GAP[1], e)) if k in s["gardens"] else ((-e, 1.6), (2.7, e)): rail("trim", q(H - .13, a), q(H - .13, b), z, .45, .2)
        for t in range(0, 360, SEG):
            if not 198 <= t < 252: spiral.leaning(L, "trim", tx, ty, TM + .05, spin + t, spin + t + SEG, .3, (z - .28, z - .28), (z + .45, z + .45))
            if t % 36 == 18: L.ngon("trim", *P(tx, ty, TM + .03, spin + t), .17, 8, z, z + 2.2)
        L.ngon("trim", tx, ty, TR + .1, 20, z + 2.2, z + 2.45, TR + .3, rot=math.radians(spin)); L.ngon(s["roof"], tx, ty, TR + .35, 20, z + 2.45, z + 6.6, .35, rot=math.radians(spin)); L.ngon("trim", tx, ty, .42, 10, z + 6.5, z + 7.2, .3); L.ngon(s["roof"], tx, ty, .4, 10, z + 7.2, z + 8.3, .04)
        b0, b1 = 4.95, 6.6; rect(face, q, b0, b1, b0, b1, z - .02, z + 1.45); rect("trim", q, b0 - .1, b1 + .1, b0 - .1, b1 + .1, z + 1.45, z + 1.6); c = (b0 + b1) / 2; poly(s["roof"], q, [(b0 - .06, b0 - .06), (b1 + .06, b0 - .06), (b1 + .06, b1 + .06), (b0 - .06, b1 + .06)], z + 1.6, z + 3.7, [(c + a * .22, c + b * .22) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
        for x, y, h in ((b0 + .22, b1 - .2, 3.6), (b1 - .2, b0 + .25, 3.1)): rect(face, q, x - .2, x + .2, y - .2, y + .2, z + 1.5, z + h); rect("trim", q, x - .27, x + .27, y - .27, y + .27, z + h, z + h + .12); rect("dark", q, x - .12, x + .12, y - .12, y + .12, z + h + .1, z + h + .3)
        for y in (-1.8, 1.8): rect(face, q, 8.1, 8.65, y - .28, y + .28, z - .02, z + 2.5); rect("trim", q, 8.02, 8.73, y - .36, y + .36, z + 2.5, z + 2.64); rect("dark", q, 8.22, 8.53, y - .16, y + .16, z + 2.6, z + 2.85)      # chimneys along the hall lines: cover
        gate(("roof", N, k), q, RH + .2, 0, z); gate(("roof", N, k), q, TC - 2.3, TC - 2.3, z); cells += [("tower", N, k, (*q(*P(TC, TC, 1.2, 225)), z)), ("terrace", N, k, (*q(9.4, .3), z))]
    z = top; r = hole + .02; ring = lambda tag, r0, r1, z0, z1: [wedge(L, tag, 0, 0, r0, r1, t, t + SEG, z0, z1) for t in range(0, 360, SEG)]      # lantern: open arcade over the well, a hollow drum, flying buttresses, a smaller storey, a spire. Nothing stands in the well: the sky lights the stair
    for t in range(36, 360, 36):
        if t != 180: L.ngon("wall", *P(0, 0, r, t), .18, 8, z, z + 2.45)
    ring("trim", r - .3, r + .3, z + 2.4, z + 2.7); ring(face, r - .25, r + .1, z + 2.7, z + 3.1); ring("trim", r - .3, r + .22, z + 4.5, z + 4.7)
    for t in range(0, 360, SEG): L.ngon("wall", *P(0, 0, r - .08, t), .12, 8, z + 3.08, z + 4.52)
    for i in range(8):
        t = 22.5 + 45 * i; a = P(0, 0, r + 1.3, t); yaw = math.radians(t)
        if i % 4 in (0, 3): continue                                              # none before the two doors
        L.box("trim", *a, z - .02, z + 2.1, .4, .3, yaw); L.box("trim", *a, z + 2.1, z + 2.27, .5, .4, yaw); L.ngon("trim", *a, .18, 4, z + 2.27, z + 3.1, .03, yaw)
        L.slab("trim", (0, 0), (math.cos(yaw), math.sin(yaw)), [(r + .05, z + 2.75), (r + 1.2, z + 1.6), (r + 1.2, z + 2.1), (r + .05, z + 3.08)], -.1, .1)
    L.ngon(s["roof"], 0, 0, r + .15, 20, z + 4.7, z + 6.2, 1.5); L.ngon("trim", 0, 0, 1.6, 16, z + 6.15, z + 6.35)
    for i in range(8): L.ngon("wall", *P(0, 0, 1.25, 45 * i), .13, 8, z + 6.35, z + 7.9)
    L.ngon("wall", 0, 0, .6, 16, z + 6.3, z + 7.95); L.ngon("trim", 0, 0, 1.5, 16, z + 7.9, z + 8.15, 1.6); L.ngon(s["roof"], 0, 0, 1.4, 16, z + 8.15, z + 9.6, .6); L.ngon("trim", 0, 0, .68, 12, z + 9.55, z + 9.8); L.ngon(s["roof"], 0, 0, .5, 12, z + 9.8, z + s["lantern"], .04)

    # what it stands on
    rect("foundation", turn(0), -H + .02, H - .02, -H + .02, H - .02, -9, -Q)
    for k in range(4):
        q = turn(k); L.ngon("foundation", *q(TC, TC), TR + .35, 20, -9.03 - .01 * k, -Q - .03, TR + .02, rot=math.radians(90 * k)); poly("foundation", q, [(H - .1, -3.96 - dy), (H + G - .02, -4.7 - dy), (H + G - .02, 4.7 + dy), (H - .1, 3.96 + dy)], -9.1 - .01 * k, -Q - .04)

    more = [garden(L, turn(k), H + G, top, k) for k in s["gardens"]]
    for (kind, l, k), g in doors.items(): L.lanes = getattr(L, "lanes", []) + [(g[i], g[j]) for i in range(len(g)) for j in range(i)]
    spot = {(a, b, c): p for a, b, c, p in cells}
    L.spawns = [spot[a] for a in [("tower", 0, 0), ("tower", 0, 2), ("rooms", 0, 1), ("rooms", 0, 3), ("gallery", 0, 1), ("tower", 1, 1), ("tower", 1, 3), ("rooms", 1, 0), ("rooms", 1, 2), ("tower", 2, 0), ("tower", 2, 2), ("rooms", 2, 1), ("rooms", 2, 3), ("tower", 3, 1), ("tower", 3, 3)]]
    L.pads = [("rocket", 0., 0., 0.), ("shotgun", *spot["hall", 1, 3]), ("sniper", *spot["gallery", 2, 0]), ("needle", *spot["hall", 2, 2]), ("rifle", *spot["terrace", 3, 0]), ("grenades", *spot["terrace", 3, 2]), ("rifle", *spot["hall", 0, 3]), ("grenades", *spot["gallery", 1, 2]), ("rifle", *spot["gallery", 1, 0]), ("needle", *spot["gallery", 0, 3]), ("rifle", *spot["hall", 2, 0]), ("grenades", *spot["hall", 1, 1]), ("rifle", *spot["gallery", 2, 2])]
    for i, (starts, pads) in enumerate(more): L.spawns += starts; L.pads += [(n, *p) for n, p in zip((("rifle", "needle")[i % 2], "grenades"), pads)]
    L.kill = (-90, 90, -90, 90, -3.); L.plan = {"doors": sum(map(len, doors.values()))}; return L
