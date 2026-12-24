# What home's fall and its palms cost, by count (#1709): from kept ashore bench runs, for each eye the plants (every trunk, stem and leaf, palms too) and the palms alone, on a 1920 x 1080 picture in the order they are drawn, a cut leaf's air read from its own sheet: triangles and the pixels worked out by the blocks of two by two a card works in; and the fall's own pieces, the clear ones every pixel under them, hidden or not, so the most they can cost. Usage: python3 pixels.py <ashore run folder> [<another> ...]
import json, os, sys
import numpy as np

here = os.path.dirname(os.path.abspath(__file__))
exec(open(here + '/../cut-leaves-soft-flames/layers.py').read().split('sheet_of =')[0])
lib.count.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.c_long, ctypes.c_int, ctypes.c_int, ctypes.c_void_p, ctypes.c_int, ctypes.c_int, ctypes.c_void_p]


def counted(faces, uvs, eye, at, every, high):
    p, ok = screen(np.asarray(faces).astype(float), eye, at, 60)
    out = np.zeros(7)
    if not ok.any(): return out, 0
    p = np.ascontiguousarray(p[ok])
    u = np.ascontiguousarray(np.asarray(uvs)[ok].astype(np.float32)) if uvs is not None else None
    lib.count(p.ctypes.data, u.ctypes.data if u is not None else None, len(p), W, H, every.ctypes.data if u is not None else None, 2048, high, out.ctypes.data)
    return out, len(p)


for run in sys.argv[1:]:
    s = json.load(open(run + '/scene.json'))
    shapes = {x['id']: x for x in s['shapes']}
    sheets = [np.fromfile(f'{run}/sprays{k}.f32', np.float32, 2048 * 1024 * 4) for k in range(9) if os.path.exists(f'{run}/sprays{k}.f32')]
    every, high = np.concatenate([np.ones(2048 * 1024 * 4, np.float32)] + sheets), 1024 * (1 + len(sheets))
    for e in s['eyes']:
        faces, uvs, palm = [], [], []
        eye = np.array(e['eye'], float)
        for d in sorted(e['drawn'], key=lambda d: d['shape'].split('-')[1]):
            x = shapes[d['shape']]
            if x['name'].split()[0] in ('Village', 'Far', 'Fall'): continue
            v, t = np.fromfile(f"{run}/shape-{d['shape']}.bin", np.float32).reshape(-1, 18), np.fromfile(f"{run}/shape-{d['shape']}-tris.bin", np.int32).reshape(-1, 3)
            m = np.fromfile(f"{run}/{e['id']}-{d['shape']}.places", np.float32).reshape(-1, 4, 4).transpose(0, 2, 1)
            q, uv, cut = v[t][:, :, :3], v[t][:, :, 10:12] % 1, np.arange(len(t)) * 3 >= x['cutFrom']
            uv = np.where(cut[:, None, None], (uv + [0, x['sheet'] + 1]) / [1, 1 + len(sheets)], 0.5 / high)
            for place in m[np.argsort(np.round(np.linalg.norm(m[:, :3, 3] - eye, axis=1) / 32), kind='stable')]:
                faces.append((q @ place[:3, :3].T + place[:3, 3]).reshape(-1, 9))
                uvs.append(uv.reshape(-1, 6))
                palm.append(np.full(len(t), x['name'].startswith('Palm')))
        faces, uvs, palm = np.concatenate(faces), np.concatenate(uvs), np.concatenate(palm)
        said = []
        for what, which in (('plants', np.ones(len(palm), bool)), ('palms alone', palm)):
            out, n = counted(faces[which], uvs[which], e['eye'], e['at'], every, high)
            said.append(f'{what} {n} triangles, {out[2] / 1e6:.2f} M pixels')
        fall = s.get('fall')
        off = np.hypot(eye[0] - fall['foot'][0], eye[2] - fall['foot'][2]) if fall else 1e9
        for name in ('wall' if off < 260 else 'wallfar', 'bed', 'steps', 'sheet', 'stream', 'pool', 'mist'):
            if not fall or name not in fall: continue
            wide = 13 if name == 'mist' else 16
            v, t = np.fromfile(f'{run}/fall-{name}.bin', np.float32).reshape(-1, wide), np.fromfile(f'{run}/fall-{name}-tris.bin', np.int32).reshape(-1, 3)
            at = v[:, :3].copy()
            if name == 'mist':
                look = np.array(e['at'], float) - eye
                look /= np.linalg.norm(look)
                right = np.cross([0, 1, 0], look)
                right /= np.linalg.norm(right)
                phase, size, life, rise = v[:, 9:13].T
                age = (30 / life + phase) % 1
                at += np.outer(v[:, 7] * size * (0.45 + 0.9 * age), right) + np.outer(v[:, 8] * size * (0.45 + 0.9 * age), np.cross(look, right)) + np.outer(rise * np.sqrt(age), [0, 1, 0])
            out, n = counted(at[t].reshape(-1, 9), None, e['eye'], e['at'], every, high)
            said.append(f'{name} {n} triangles, {(out[2] if name.startswith(("wall", "bed", "steps")) else out[0]) / 1e6:.2f} M pixels')
        print(f"{os.path.basename(run)} {e['name']}: " + '; '.join(said), flush=True)
