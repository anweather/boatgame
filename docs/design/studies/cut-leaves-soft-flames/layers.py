# How many times over a crown's or a grove's leaves are drawn (#1709): the leaves of a kept bench run seen from one eye, as they are and as cut sprays, put on a 1920 x 1080 picture in the order they are drawn: the layers of leaf faces over each pixel, how many of those are worked out once nearer ones hide some, and the same by the blocks of two by two pixels a card works in. Usage: python3 layers.py kit <run folder> | grove <ashore run folder> [eye name]
import ctypes, json, os, subprocess, sys, tempfile
import numpy as np

W, H = 1920, 1080
C = r'''
#include <math.h>
#include <string.h>
#include <stdlib.h>
void count(const float *v, const float *uv, long n, int w, int h, const float *sheet, int sw, int sh, double *out)
{
    float *deep = calloc(w * h, 4); int *layers = calloc(w * h, 4); int *quad = malloc((w / 2 + 1) * (h / 2 + 1) * 4);
    memset(quad, 255, (w / 2 + 1) * (h / 2 + 1) * 4);
    double all = 0, seen = 0, blocks = 0, faces = 0;
    for (long t = 0; t < n; t++) {
        const float *p = v + t * 9;
        float x0 = p[0], y0 = p[1], x1 = p[3], y1 = p[4], x2 = p[6], y2 = p[7], area = (x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0);
        if (fabsf(area) < 1e-9f) continue;
        int ax = (int)floorf(fminf(x0, fminf(x1, x2)) - 0.5f), bx = (int)ceilf(fmaxf(x0, fmaxf(x1, x2)) + 0.5f), ay = (int)floorf(fminf(y0, fminf(y1, y2)) - 0.5f), by = (int)ceilf(fmaxf(y0, fmaxf(y1, y2)) + 0.5f), hit = 0;
        if (ax < 0) ax = 0; if (ay < 0) ay = 0; if (bx > w - 1) bx = w - 1; if (by > h - 1) by = h - 1;
        for (int y = ay; y <= by; y++) for (int x = ax; x <= bx; x++) {
            float px = x + 0.5f, py = y + 0.5f;
            float b = ((px - x0) * (y2 - y0) - (x2 - x0) * (py - y0)) / area, c = ((x1 - x0) * (py - y0) - (px - x0) * (y1 - y0)) / area, a = 1 - b - c;
            if (a < 0 || b < 0 || c < 0) continue;
            hit = 1; all++;
            int i = y * w + x; layers[i]++;
            float z = a * p[2] + b * p[5] + c * p[8];
            if (z < deep[i]) continue;
            seen++;
            int q = (y / 2) * (w / 2 + 1) + x / 2;
            if (quad[q] != (int)t) { quad[q] = (int)t; blocks++; }
            if (sheet) {
                const float *u = uv + t * 6; float s = (a * u[0] * p[2] + b * u[2] * p[5] + c * u[4] * p[8]) / z, r = (a * u[1] * p[2] + b * u[3] * p[5] + c * u[5] * p[8]) / z;
                int sx = (int)(s * sw), sy = (int)(r * sh);
                if (sx < 0 || sy < 0 || sx >= sw || sy >= sh || sheet[(long)(sy * (long)sw + sx) * 4 + 3] < 0.5f) continue;
            }
            deep[i] = z;
        }
        faces += hit;
    }
    double under = 0, most = 0, leaf = 0;
    for (int i = 0; i < w * h; i++) { under += layers[i] > 0; leaf += deep[i] > 0; if (layers[i] > most) most = layers[i]; }
    out[0] = all; out[1] = seen; out[2] = blocks * 4; out[3] = under; out[4] = most; out[5] = leaf; out[6] = faces;
    free(deep); free(layers); free(quad);
}
'''
folder = tempfile.mkdtemp()
open(folder + '/c.c', 'w').write(C)
subprocess.check_call(['gcc', '-O2', '-shared', '-fPIC', '-o', folder + '/c.so', folder + '/c.c', '-lm'])
lib = ctypes.CDLL(folder + '/c.so')


def screen(p, eye, at, fov):
    eye, at = np.array(eye, float), np.array(at, float)
    f = at - eye
    f /= np.linalg.norm(f)
    r = np.cross([0, 1, 0], f)
    r /= np.linalg.norm(r)
    u = np.cross(f, r)
    q = p.reshape(-1, 3) - eye
    d = q @ f
    k = 1 / np.tan(np.radians(fov) / 2)
    z = np.maximum(d, 1e-3)
    out = np.stack([(q @ r) / z * k * H / 2 + W / 2, H / 2 - (q @ u) / z * k * H / 2, 1 / z], 1).reshape(-1, 9).astype(np.float32)
    return out, (d.reshape(-1, 3) > 0.15).all(1)


def told(name, tris, eye, at, fov, uv=None, sheet=None):
    s, ok = screen(tris, eye, at, fov)
    s = np.ascontiguousarray(s[ok])
    out = (ctypes.c_double * 7)()
    F = lambda a: a.ctypes.data_as(ctypes.POINTER(ctypes.c_float)) if a is not None else None
    uv = np.ascontiguousarray(uv[ok].astype(np.float32)) if uv is not None else None
    lib.count(F(s), F(uv), ctypes.c_long(len(s)), W, H, F(sheet), 2048, 1024, out)
    every, seen, blocks, under, most, leaf, faces = out
    print(f'{name}: {len(tris)} triangles, {int(faces)} of them met a pixel; {under / W / H:.0%} of the picture under leaf faces, {leaf / W / H:.0%} leaf; {every / max(under, 1):.1f} layers ({int(most)} at most); worked out {seen / 1e6:.2f} M pixels, by blocks of four {blocks / 1e6:.2f} M')


sheet_of = lambda f: np.fromfile(f, np.float32, 2048 * 1024 * 4)
what, run = sys.argv[1:3]
if what == 'kit':
    k = json.load(open(run + '/kit.json'))
    v, t = np.fromfile(run + '/vertices.bin', np.float32).reshape(-1, 8), np.fromfile(run + '/triangles.bin', np.uint32)
    leafy = ['kit.flame', 'kit.flamedeep', 'kit.flamegold', 'kit.leaf', 'kit.leaflight', 'kit.leafdeep', 'kit.cutspray', 'kit.crowntop', 'kit.crownunder']
    parts = [v[t[s['first']:s['first'] + s['count']].reshape(-1, 3)] for s in k['things'][0]['skins'] if s['look'] in leafy]
    p = np.concatenate(parts)
    p = p[p[:, :, 1].min(1) > 12]
    cut = any(s['look'] == 'kit.cutspray' for s in k['things'][0]['skins'])
    uv = p[:, :, 6:8] % 1
    told('cut' if cut else 'as it is', p[:, :, :3].reshape(-1, 9).astype(float), k['scene']['eye'], k['scene']['at'], float(sys.argv[3]), uv.reshape(-1, 6), sheet_of(run + '/sprays.f32') if cut else None)
else:
    s = json.load(open(run + '/scene.json'))
    shapes = {x['id']: x for x in s['shapes']}
    thick = 3.2
    half, rows, rng = [0.3, 0.5, 0.36], [0.0, 0.5, 1.0], np.random.default_rng(1)
    for e in s['eyes']:
        if len(sys.argv) > 3 and e['name'] != sys.argv[3]: continue
        old, new, uvs = [], [], []
        for d in e['drawn']:
            x = shapes[d['shape']]
            if x['name'].split()[0] in ('Village', 'Water', 'Palm', 'Taro') or x['cut']: continue
            v, t = np.fromfile(f"{run}/shape-{d['shape']}.bin", np.float32).reshape(-1, 18), np.fromfile(f"{run}/shape-{d['shape']}-tris.bin", np.int32).reshape(-1, 3)
            leaf = v[t][:, :, 15].max(1) > 0
            if not leaf.any(): continue
            m = np.fromfile(f"{run}/{e['id']}-{d['shape']}.places", np.float32).reshape(-1, 4, 4).transpose(0, 2, 1)
            q = v[t[leaf]][:, :, :3]
            lo, hi = q.reshape(-1, 3).min(0), q.reshape(-1, 3).max(0)
            c, r = (lo + hi) / 2, (hi - lo) / 2
            for place in m:
                old.append((q @ place[:3, :3].T + place[:3, 3]).reshape(-1, 9))
                scale = np.linalg.norm(place[:3, :3], axis=0)
                rw = r * scale
                wide = max((rw[0] + rw[2]) / 2, 0.05)
                long = min(float(np.clip(0.55 * wide, 0.35, 2.4)) * [1, 1.6, 2.6][int(d['shape'].split('-')[1])], 1.3 * wide) if wide > 0.45 else 1.1 * wide
                n = int(np.clip(thick * np.pi * wide * max(wide, rw[1]) / (long * long * 0.82), 3, 220))
                y = 1 - 2 * (np.arange(n) + 0.5) / n
                a = np.arange(n) * 2.39996 + rng.random() * 6
                out = np.stack([np.cos(a) * np.sqrt(1 - y * y), y, np.sin(a) * np.sqrt(1 - y * y)], 1)
                at = (c + out * r * 0.62) @ place[:3, :3].T + place[:3, 3]
                way = out + rng.normal(0, 0.4, (n, 3)) + [0, 0.3, 0]
                way /= np.linalg.norm(way, axis=1)[:, None]
                side = np.cross(way, out * 0.4 + [0, 1, 0] + rng.normal(0, 0.5, (n, 3)))
                side /= np.linalg.norm(side, axis=1)[:, None]
                up = np.cross(side, way)
                corner = lambda j, h: at - way * (0.18 * long) + way * (long * rows[j]) + side * (h * half[j] * long) + up * (0.09 * long if j == 1 else 0)
                base = (rng.integers(0, 2, n) * 0.25 + 0.5)[:, None]
                place_on = lambda j, h: np.concatenate([base + (0.5 + h * half[j]) * 0.25, np.full((n, 1), rows[j] * 0.49 + 0.005)], 1)
                for f in (((0, -1), (0, 1), (1, 1)), ((0, -1), (1, 1), (1, -1)), ((1, -1), (1, 1), (2, 1)), ((1, -1), (2, 1), (2, -1))):
                    new.append(np.concatenate([corner(*g) for g in f], 1))
                    uvs.append(np.concatenate([place_on(*g) for g in f], 1))
        fov = float(sys.argv[4]) if len(sys.argv) > 4 else 62
        told(e['name'] + ', as it is', np.concatenate(old).astype(float), e['eye'], e['at'], fov)
        told(e['name'] + ', every tree and bush cut', np.concatenate(new).astype(float), e['eye'], e['at'], fov, np.concatenate(uvs), sheet_of(sys.argv[5]) if len(sys.argv) > 5 else None)
