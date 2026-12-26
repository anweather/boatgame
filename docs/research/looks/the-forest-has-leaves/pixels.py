# How many pixels the forest's trees and home's beach cost, as drawn (474, after ../../../design/studies/leaves-at-home/pixels.py, with the palms and an island's own sheet, 9, counted too): every plant face (trunk, stem, leaf) of kept ashore bench runs put on a 1920 x 1080 picture in the order they are drawn, a cut leaf's air read from its own sheet, a run with cut leaves nearest squares first as IslandPlantStand now draws them: triangles, layers over a pixel, and the pixels worked out by the blocks of two by two a card works in. Usage: python3 pixels.py <ashore run folder> [<another> ...]
import json, os, sys
import numpy as np

here = os.path.dirname(os.path.abspath(__file__))
exec(open(here + '/../../../design/studies/cut-leaves-soft-flames/layers.py').read().split('sheet_of =')[0])
F = lambda a: a.ctypes.data_as(ctypes.POINTER(ctypes.c_float))
lib.count.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.c_long, ctypes.c_int, ctypes.c_int, ctypes.c_void_p, ctypes.c_int, ctypes.c_int, ctypes.c_void_p]
for run in sys.argv[1:]:
    sheets = {}
    s = json.load(open(run + '/scene.json'))
    shapes = {x['id']: x for x in s['shapes']}
    for k in range(10):
        if os.path.exists(f'{run}/sprays{k}.f32') and k not in sheets: sheets[k] = np.fromfile(f'{run}/sprays{k}.f32', np.float32, 2048 * 1024 * 4)
    every = np.concatenate([np.ones(2048 * 1024 * 4, np.float32)] + [sheets[k] for k in sorted(sheets)])
    high, row = 1024 * (1 + len(sheets)), {k: i + 1 for i, k in enumerate(sorted(sheets))}
    for e in s['eyes']:
        faces, uvs = [], []
        cuts = any(x['cut'] for x in s['shapes'])
        eye = np.array(e['eye'], float)
        for d in sorted(e['drawn'], key=lambda d: d['shape'].split('-')[1]) if cuts else e['drawn']:
            x = shapes[d['shape']]
            if x['name'].split()[0] in ('Village', 'Water', 'Far'): continue
            v, t = np.fromfile(f"{run}/shape-{d['shape']}.bin", np.float32).reshape(-1, 18), np.fromfile(f"{run}/shape-{d['shape']}-tris.bin", np.int32).reshape(-1, 3)
            m = np.fromfile(f"{run}/{e['id']}-{d['shape']}.places", np.float32).reshape(-1, 4, 4).transpose(0, 2, 1)
            q, uv = v[t][:, :, :3], v[t][:, :, 10:12] % 1
            cut = np.arange(len(t)) * 3 >= x.get('cutFrom', x['tris'])
            uv = np.where(cut[:, None, None], (uv + [0, row.get(x.get('sheet', 0), 0)]) / [1, 1 + len(sheets)], 0.5 / high)
            if cuts: m = m[np.argsort(np.round(np.linalg.norm(m[:, :3, 3] - eye, axis=1) / 32), kind='stable')]
            for place in m:
                faces.append((q @ place[:3, :3].T + place[:3, 3]).reshape(-1, 9))
                uvs.append(uv.reshape(-1, 6))
        if not faces: continue
        p, ok = screen(np.concatenate(faces).astype(float), e['eye'], e['at'], 60)
        u = np.ascontiguousarray(np.concatenate(uvs)[ok].astype(np.float32))
        p = np.ascontiguousarray(p[ok])
        out = np.zeros(7)
        lib.count(p.ctypes.data, u.ctypes.data, len(p), W, H, every.ctypes.data, 2048, high, out.ctypes.data)
        print(f"{os.path.basename(run)} {e['name']}: {len(p)} triangles; {out[3] / W / H:.0%} of the picture under them; {out[0] / max(out[3], 1):.1f} layers, {int(out[4])} at most; worked out {out[2] / 1e6:.2f} M pixels by blocks of four")
