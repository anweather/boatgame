# The tundra village at eye height as blocks (C145): reads plan.json, ground.f32 and cover.u8 written by
# `dotnet run --project core/Islands -c Release -- village-tundra <png> <folder>`, flattens the ground to each pad's
# floor (a crude stand-in for C144's earthwork: steps where it will cut scars), heaps the midden and the peat, and
# draws the turf houses, the corral's stone wall, the dykes, fences, racks, boats, lanes and clutter as blocks from a
# standing eye.
# python3 view.py <folder> <out.png> <eye x,z> <look x,z> [eye height] [width]
import json, math, sys
import numpy as np
from PIL import Image, ImageDraw

folder, out = sys.argv[1], sys.argv[2]
eye_xz = tuple(map(float, sys.argv[3].split(',')))
look_xz = tuple(map(float, sys.argv[4].split(',')))
eye_up = float(sys.argv[5]) if len(sys.argv) > 5 else 1.7
W = int(sys.argv[6]) if len(sys.argv) > 6 else 960
Hh = W * 9 // 16

plan = json.load(open(f'{folder}/plan.json'))
gw, gh, x0, z0 = open(f'{folder}/ground.txt').read().split()
gw, gh, x0, z0 = int(gw), int(gh), float(x0), float(z0)
G = np.fromfile(f'{folder}/ground.f32', np.float32).reshape(gh, gw).astype(np.float64)
C = np.fromfile(f'{folder}/cover.u8', np.uint8).reshape(gh, gw)
cover_col = [(107, 120, 64), (168, 163, 128), (128, 140, 77), (153, 148, 138), (178, 166, 133), (115, 92, 69), (77, 64, 51), (237, 242, 250), (51, 77, 102)]

def inside(poly, x, z):
    c = False
    n = len(poly)
    for i in range(n):
        (xi, zi), (xj, zj) = poly[i], poly[i - 1]
        if (zi > z) != (zj > z) and x < (xj - xi) * (z - zi) / (zj - zi) + xi:
            c = not c
    return c

def seg_dist(p, a, b):
    ax, az = a; bx, bz = b; px, pz = p
    dx, dz = bx - ax, bz - az
    L = dx * dx + dz * dz
    t = 0 if L == 0 else max(0, min(1, ((px - ax) * dx + (pz - az) * dz) / L))
    return math.hypot(px - ax - t * dx, pz - az - t * dz)

H = G.copy()
col = np.zeros((gh, gw, 3))
for j in range(gh):
    for i in range(gw):
        col[j, i] = cover_col[C[j, i]]
pads = sorted(plan['pads'], key=lambda p: 0 if p['kind'] == 'Terrace' else 1)
for p in pads:
    if p['kind'] == 'Posts':
        continue
    xs = [c[0] for c in p['corners']]; zs = [c[1] for c in p['corners']]
    for j in range(max(0, int(min(zs) - z0)), min(gh, int(max(zs) - z0) + 2)):
        for i in range(max(0, int(min(xs) - x0)), min(gw, int(max(xs) - x0) + 2)):
            if inside(p['corners'], x0 + i, z0 + j):
                H[j, i] = p['floor']
                col[j, i] = (118, 100, 78)
for w in plan['works']:
    if w['kind'] in ('Midden', 'PeatBank'):
        poly = w['points']
        for j in range(gh):
            for i in range(gw):
                x, z = x0 + i, z0 + j
                if inside(poly, x, z):
                    d = min(seg_dist((x, z), poly[k], poly[k - 1]) for k in range(len(poly)))
                    if w['kind'] == 'Midden':
                        H[j, i] += min(w['size'], d * 0.6)
                        col[j, i] = (70, 60, 45)
                    else:
                        H[j, i] -= w['size']
                        col[j, i] = (60, 42, 28)
for l in plan['lanes']:
    pts = l['points']
    for j in range(gh):
        for i in range(gw):
            x, z = x0 + i, z0 + j
            d = min(seg_dist((x, z), pts[k - 1], pts[k]) for k in range(1, len(pts)))
            if d < l['width'] * 0.5 + 0.3:
                col[j, i] = (150, 135, 110) if l['way'] != 'Path' else (120, 110, 80)

def ground(x, z):
    i = min(gw - 2, max(0, x - x0)); j = min(gh - 2, max(0, z - z0))
    a, b = int(i), int(j); fx, fz = i - a, j - b
    return H[b, a] * (1 - fx) * (1 - fz) + H[b, a + 1] * fx * (1 - fz) + H[b + 1, a] * (1 - fx) * fz + H[b + 1, a + 1] * fx * fz

ex, ez = eye_xz
ey = ground(ex, ez) + eye_up
fwd = np.array([look_xz[0] - ex, 0.0, look_xz[1] - ez]); fwd /= np.linalg.norm(fwd)
pitch = math.atan2(ground(*look_xz) + 2.0 - ey, math.hypot(look_xz[0] - ex, look_xz[1] - ez)) * 0.6 - 0.02
fwd = np.array([fwd[0] * math.cos(pitch), math.sin(pitch), fwd[2] * math.cos(pitch)])
right = np.cross(fwd, [0, 1, 0]); right /= np.linalg.norm(right)
up = np.cross(right, fwd)
focal = W / 2 / math.tan(math.radians(32))
light = np.array([-0.5, 0.75, -0.45]); light /= np.linalg.norm(light)
polys = []

def project(p):
    v = np.array(p) - np.array([ex, ey, ez])
    zc = v @ fwd
    if zc < 0.3:
        return None, zc
    return (W / 2 + focal * (v @ right) / zc, Hh / 2 - focal * (v @ up) / zc), zc

def add(pts3, rgb):
    pr = [project(p) for p in pts3]
    if any(q[0] is None for q in pr):
        return
    a, b, c = np.array(pts3[0]), np.array(pts3[1]), np.array(pts3[2])
    n = np.cross(b - a, c - a)
    if np.linalg.norm(n) == 0:
        return
    n /= np.linalg.norm(n)
    centre = np.mean(np.array(pts3), axis=0)
    if n @ (np.array([ex, ey, ez]) - centre) < 0:
        n = -n
    shade = 0.45 + 0.55 * max(0.0, n @ light)
    dist = np.linalg.norm(centre - np.array([ex, ey, ez]))
    haze = min(0.55, dist / 900)
    rgbs = tuple(int(c * shade * (1 - haze) + 190 * haze) for c in rgb)
    polys.append((dist, [q[0] for q in pr], rgbs))

step = 1
for j in range(0, gh - step, step):
    for i in range(0, gw - step, step):
        x, z = x0 + i, z0 + j
        pts = [(x, H[j, i], z), (x + step, H[j, i + step], z), (x + step, H[j + step, i + step], z + step), (x, H[j + step, i], z + step)]
        add(pts, tuple(col[j, i]))

def box(cs, lo, hi, rgb):
    for k in range(4):
        a, b = cs[k], cs[(k + 1) % 4]
        add([(a[0], lo, a[1]), (b[0], lo, b[1]), (b[0], hi, b[1]), (a[0], hi, a[1])], rgb)
    add([(c[0], hi, c[1]) for c in cs], rgb)

wall_col = {'Turf': (96, 104, 60), 'TurfOnStone': (120, 118, 100), 'Plank': (120, 100, 75), 'Driftwood': (150, 140, 125)}
roof_col = {'Turf': (92, 108, 58), 'Plank': (105, 88, 70), 'Hide': (140, 120, 95)}
for b in plan['buildings']:
    cs = b['corners']; f = b['floor']
    low = min(ground(c[0], c[1]) for c in cs) - 0.3
    lo = min(low, f)
    eave = f + b['eaves']
    box(cs, lo, eave, wall_col[b['walling']])
    if b['walling'] == 'TurfOnStone':
        box(cs, lo, f + 0.7, (130, 128, 120))
    rc = roof_col[b['covering']]
    ov = 0.25
    a = b['along']
    c0, c1, c2, c3 = [np.array(c) for c in cs]
    al = np.array(a); ac = (c3 - c0) / np.linalg.norm(c3 - c0)
    e = [c0 - al * ov - ac * ov, c1 + al * ov - ac * ov, c2 + al * ov + ac * ov, c3 - al * ov + ac * ov]
    top = eave + b['rise']
    if b['roof'] == 'Gable':
        r0 = (e[0] + e[3]) / 2; r1 = (e[1] + e[2]) / 2
        add([(e[0][0], eave, e[0][1]), (e[1][0], eave, e[1][1]), (r1[0], top, r1[1]), (r0[0], top, r0[1])], rc)
        add([(e[3][0], eave, e[3][1]), (e[2][0], eave, e[2][1]), (r1[0], top, r1[1]), (r0[0], top, r0[1])], rc)
        m0 = (c0 + c3) / 2; m1 = (c1 + c2) / 2
        add([(c0[0], eave, c0[1]), (c3[0], eave, c3[1]), (m0[0], top, m0[1])], wall_col[b['walling']])
        add([(c1[0], eave, c1[1]), (c2[0], eave, c2[1]), (m1[0], top, m1[1])], wall_col[b['walling']])
    else:
        add([(e[0][0], eave + b['rise'], e[0][1]), (e[1][0], eave + b['rise'], e[1][1]), (e[2][0], eave, e[2][1]), (e[3][0], eave, e[3][1])], rc)

def wall(a, b, hi, th, rgb):
    a, b = np.array(a, float), np.array(b, float)
    L = np.linalg.norm(b - a)
    if L < 0.05:
        return
    n = max(1, int(L / 2))
    d = (b - a) / L; nrm = np.array([-d[1], d[0]]) * th / 2
    for s in range(n):
        p0 = a + (b - a) * s / n; p1 = a + (b - a) * (s + 1) / n
        g = min(ground(*p0), ground(*p1))
        box([p0 - nrm, p1 - nrm, p1 + nrm, p0 + nrm], g - 0.2, g + hi, rgb)

edge_kind = {'StoneWall': (1.1, 0.6, (140, 136, 126)), 'TurfDyke': (0.7, 0.9, (88, 100, 55)), 'Driftwood': (0.9, 0.12, (150, 140, 125))}
for p in plan['plots']:
    pts = p['points']
    for k, e in enumerate(p['edges']):
        if e in edge_kind and p['name'] != 'corral':
            wall(pts[k], pts[(k + 1) % len(pts)], *edge_kind[e])
for w in plan['works']:
    pts = w['points']
    if w['kind'] == 'Corral':
        for k in range(1, len(pts)):
            wall(pts[k - 1], pts[k], w['size'], 0.6, (140, 136, 126))
    elif w['kind'] in ('DryingRack', 'SkinFrame'):
        a, b = np.array(pts[0]), np.array(pts[-1])
        d = (b - a) / max(1e-6, np.linalg.norm(b - a)); nrm = np.array([-d[1], d[0]]) * 0.08
        g = ground(*a)
        box([a - nrm, b - nrm, b + nrm, a + nrm], g + w['size'] - 0.15, g + w['size'], (120, 95, 65))
        for q in (a, b):
            box([q - d * 0.08 - nrm, q + d * 0.08 - nrm, q + d * 0.08 + nrm, q - d * 0.08 + nrm], g, g + w['size'], (110, 85, 60))
        if w['kind'] == 'DryingRack':
            box([a - nrm * 3, b - nrm * 3, b + nrm * 3, a + nrm * 3], g + w['size'] - 0.9, g + w['size'] - 0.15, (165, 150, 120))
        else:
            box([a - nrm, b - nrm, b + nrm, a + nrm], g + 0.3, g + w['size'] - 0.2, (180, 160, 120))
    elif w['kind'] in ('PeatStack', 'MeatCache', 'Hearth'):
        x, z = pts[0]; g = ground(x, z); s = 0.6
        box([(x - s, z - s), (x + s, z - s), (x + s, z + s), (x - s, z + s)], g, g + w['size'], (75, 55, 38) if w['kind'] != 'MeatCache' else (140, 136, 126))
size = {'Boat': (5.5, 1.6, 0.8), 'Kayak': (4.5, 0.6, 0.35), 'Sledge': (2.6, 0.8, 0.4), 'Driftwood': (4.0, 0.35, 0.3), 'Logs': (3.0, 0.8, 0.5), 'Ladder': (3.0, 0.5, 0.15), 'Oars': (3.0, 0.3, 0.1), 'Harpoons': (2.5, 0.3, 1.6), 'Bench': (1.6, 0.4, 0.45), 'SkinFrame': (1.6, 0.15, 1.6), 'DryingRack': (3.0, 0.2, 1.8), 'Hurdles': (3.0, 0.15, 1.0), 'Trough': (1.8, 0.6, 0.4), 'PeatStack': (1.2, 1.2, 1.1), 'Antlers': (0.8, 0.8, 0.5), 'Bones': (1.0, 1.0, 0.25)}
for c in plan['clutter']:
    x, z = c['at']; g = ground(x, z)
    L, Wd, Ht = size.get(c['kind'], (0.7, 0.7, 0.8))
    t = math.radians(c['turn']); d = np.array([math.cos(t), math.sin(t)]); n = np.array([-d[1], d[0]])
    p = np.array([x, z])
    cs = [p - d * L / 2 - n * Wd / 2, p + d * L / 2 - n * Wd / 2, p + d * L / 2 + n * Wd / 2, p - d * L / 2 + n * Wd / 2]
    box(cs, g, g + Ht, (110, 85, 60) if c['kind'] not in ('Boat', 'Kayak') else (70, 60, 50))

img = Image.new('RGB', (W, Hh), (190, 200, 212))
dr = ImageDraw.Draw(img)
for i in range(Hh // 2 + 20):
    t = i / (Hh / 2 + 20)
    dr.line([(0, i), (W, i)], fill=(int(150 + 40 * t), int(175 + 25 * t), int(205 + 10 * t)))
for dist, pts, rgb in sorted(polys, key=lambda q: -q[0]):
    dr.polygon(pts, fill=rgb)
img.save(out)
print(out, len(polys), 'faces, eye', round(ey, 1))
