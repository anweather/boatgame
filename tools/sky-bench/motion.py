# How far the clouds' edges stray from the same sky long at rest, by how many frames ago each dot came into sight (motion.mjs): the speckle (the fine marks that are not the resting sky's own: their spread, and the worst dot of a hundred, of 255), how much of the resting sky's own fine marks is there already, and how far a dot is off in all.
import json
import math
import sys

import numpy as np
from PIL import Image

ROUND, EDGE, OVER_THE_LINE = 9, 18.0, 0.02


def light(path):
    return np.asarray(Image.open(path).convert('RGB')).astype(np.float64) @ [0.2126, 0.7152, 0.0722]


def blurred(a, n=ROUND):
    p = np.pad(a, n // 2, mode='edge')
    s = np.pad(p.cumsum(0).cumsum(1), ((1, 0), (1, 0)))
    return (s[n:, n:] - s[:-n, n:] - s[n:, :-n] + s[:-n, :-n]) / n ** 2


def spread(a, n=ROUND):
    p = np.pad(a, n // 2, mode='edge')
    w = np.lib.stride_tricks.sliding_window_view(p, (n, n))
    return w.max((2, 3)) - w.min((2, 3))


def measured(shown, rest, where):
    d = shown - rest
    soft = blurred(d)
    fine, true = (shown - blurred(shown))[where], (rest - blurred(rest))[where]
    sharp = float((fine * true).sum() / max((true * true).sum(), 1e-9))
    grain = fine - sharp * true
    return {'speckle': float(grain.std()), 'worst': float(np.percentile(np.abs(grain), 99)), 'sharp': sharp, 'off': float(np.sqrt((d[where] ** 2).mean())), 'dots': int(where.sum())}


def main(asked):
    fov, out = math.radians(asked['fov']), {}
    for sky in asked['skies']:
        for what in asked['cases']:
            rest = light(f"{asked['rest']}/{sky}-{what}-rest.png")
            high, wide = rest.shape
            up, across = math.tan(fov / 2), math.tan(fov / 2) * wide / high
            y = (1 - 2 * (np.arange(high) + 0.5) / high) * up
            pitch = math.radians(14)
            seen = (math.sin(pitch) + y * math.cos(pitch) > OVER_THE_LINE * 2)[:, None] & (rest >= 0)
            edge = (spread(rest) > EDGE) & seen
            degrees = np.degrees(np.arctan((2 * (np.arange(wide) + 0.5) / wide - 1) * across))
            for rate in asked['rates']:
                base = f"{asked['folder']}/{sky}-{what}-{rate}"
                rows = {}
                for n in asked['frames']:
                    if what == 'quarter':
                        shown, where = light(f'{base}-{n - 1:03d}.png'), edge & (degrees > 5)[None, :]
                    elif n > 30:
                        continue
                    else:
                        shown = light(f'{base}.png')
                        last = math.degrees(math.atan(across)) if what == 'slow' else asked['edgeAt']
                        age = (last - degrees) * rate / asked['slowly']
                        slack = max(n / 6, 0.5)
                        where = edge & ((age >= n - 1 - slack + 0.5) & (age < n - 0.5 + slack))[None, :]
                    if where.sum() > 40:
                        rows[n] = measured(shown, rest, where)
                out[f'{sky}-{what}-{rate}'] = rows
    json.dump(out, open(f"{asked['folder']}/measured.json", 'w'), indent=1)
    for name, rows in out.items():
        print(name.ljust(20), '  '.join(f"{n}: {r['speckle']:.1f}/{r['worst']:.0f} {100 * r['sharp']:.0f}% {r['off']:.1f}" for n, r in rows.items()))


main(json.load(open(sys.argv[1])))
