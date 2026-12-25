# The mountain hamlet at eye height as blocks (C145): reads plan.json, ground.f32 and cover.u8 written by
# `dotnet run --project core/Islands -c Release -- village-mountain <png> <folder>`, flattens the ground to each pad's
# floor (a crude stand-in for C144's earthwork: steps where it will cut scars and build retaining walls), raises the
# spoil heap, and draws the buildings, walls, fences, hedges, lanes and clutter as blocks from a standing eye.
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
cover_col = [(120, 150, 80), (100, 130, 75), (125, 105, 80), (140, 138, 132), (160, 156, 148), (152, 148, 138), (235, 238, 242), (95, 80, 62), (60, 90, 130)]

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
    xs = [c[0] for c in p['corners']]; zs = [c[1] for c in p['corners']]
    for j in range(max(0, int(min(zs) - z0)), min(gh, int(max(zs) - z0) + 2)):
        for i in range(max(0, int(min(xs) - x0)), min(gw, int(max(xs) - x0) + 2)):
            if inside(p['corners'], x0 + i, z0 + j):
                H[j, i] = p['floor']
                if p['kind'] == 'Terrace':
                    col[j, i] = (130, 158, 78)
                elif p['kind'] == 'QuarryFloor':
                    col[j, i] = (110, 110, 118)
                else:
                    col[j, i] = (128, 110, 86)
for w in plan['works']:
    if w['kind'] == 'SpoilHeap':
        poly = w['points']
        cx = sum(q[0] for q in poly) / len(poly); cz = sum(q[1] for q in poly) / len(poly)
        for j in range(gh):
            for i in range(gw):
                x, z = x0 + i, z0 + j
                if inside(poly, x, z):
                    d = min(seg_dist((x, z), poly[k], poly[k - 1]) for k in range(len(poly)))
                    H[j, i] += min(w['size'], d * 0.7)
                    col[j, i] = (88, 90, 98)
for l in plan['lanes']:
    pts = l['points']
    for j in range(gh):
        for i in range(gw):
            x, z = x0 + i, z0 + j
            d = min(seg_dist((x, z), pts[k - 1], pts[k]) for k in range(1, len(pts)))
            if d < l['width'] * 0.5 + 0.3:
                col[j, i] = (150, 130, 100) if l['way'] != 'Path' else (140, 150, 100)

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

wall_col = {'Rubble': (150, 145, 135), 'RubbleAndLog': (150, 145, 135), 'Log': (110, 80, 55)}
roof_col = {'Slate': (70, 72, 80), 'Shingle': (105, 85, 65), 'Turf': (90, 110, 60)}
for b in plan['buildings']:
    cs = b['corners']; f = b['floor']
    low = min(ground(c[0], c[1]) for c in cs) - 0.3
    lo = min(low, f)
    eave = f + b['eaves']
    box(cs, lo, eave, wall_col[b['walling']])
    if b['walling'] == 'RubbleAndLog':
        box(cs, f + 2.6, eave, (115, 85, 58))
    rc = roof_col[b['covering']]
    ov = 0.4
    a = b['along']
    c0, c1, c2, c3 = [np.array(c) for c in cs]
    al = np.array(a); ac = (c3 - c0) / np.linalg.norm(c3 - c0)
    e = [c0 - al * ov - ac * ov, c1 + al * ov - ac * ov, c2 + al * ov + ac * ov, c3 - al * ov + ac * ov]
    if b['roof'] == 'Gable':
        r0 = (e[0] + e[3]) / 2; r1 = (e[1] + e[2]) / 2
        top = eave + b['rise']
        add([(e[0][0], eave, e[0][1]), (e[1][0], eave, e[1][1]), (r1[0], top, r1[1]), (r0[0], top, r0[1])], rc)
        add([(e[3][0], eave, e[3][1]), (e[2][0], eave, e[2][1]), (r1[0], top, r1[1]), (r0[0], top, r0[1])], rc)
        m0 = (c0 + c3) / 2; m1 = (c1 + c2) / 2
        add([(c0[0], eave, c0[1]), (c3[0], eave, c3[1]), (m0[0], top, m0[1])], wall_col[b['walling']])
        add([(c1[0], eave, c1[1]), (c2[0], eave, c2[1]), (m1[0], top, m1[1])], wall_col[b['walling']])
    else:
        add([(e[0][0], eave + b['rise'], e[0][1]), (e[1][0], eave + b['rise'], e[1][1]), (e[2][0], eave, e[2][1]), (e[3][0], eave, e[3][1])], rc)

edge_kind = {'DryStoneWall': (0.9, 0.5, (140, 136, 126)), 'Hedge': (1.4, 0.8, (55, 80, 45)), 'PostAndRail': (1.1, 0.12, (100, 75, 50)), 'Wattle': (1.0, 0.15, (115, 95, 60))}
for p in plan['plots']:
    pts = p['points']
    for k, e in enumerate(p['edges']):
        if e not in edge_kind:
            continue
        hi, th, rgb = edge_kind[e]
        a, b = np.array(pts[k]), np.array(pts[(k + 1) % len(pts)])
        L = np.linalg.norm(b - a)
        n = max(1, int(L / 2))
        d = (b - a) / L; nrm = np.array([-d[1], d[0]]) * th / 2
        for s in range(n):
            p0 = a + (b - a) * s / n; p1 = a + (b - a) * (s + 1) / n
            g = min(ground(*p0), ground(*p1))
            box([p0 - nrm, p1 - nrm, p1 + nrm, p0 + nrm], g - 0.2, g + hi, rgb)
for c in plan['clutter']:
    x, z = c['at']; g = ground(x, z); s = 0.5
    box([(x - s, z - s), (x + s, z - s), (x + s, z + s), (x - s, z + s)], g, g + 0.9, (130, 100, 60))

img = Image.new('RGB', (W, Hh), (178, 196, 214))
dr = ImageDraw.Draw(img)
for i in range(Hh // 2 + 20):
    t = i / (Hh / 2 + 20)
    dr.line([(0, i), (W, i)], fill=(int(150 + 40 * t), int(175 + 25 * t), int(205 + 10 * t)))
for dist, pts, rgb in sorted(polys, key=lambda q: -q[0]):
    dr.polygon(pts, fill=rgb)
img.save(out)
print(out, len(polys), 'faces, eye', round(ey, 1))
