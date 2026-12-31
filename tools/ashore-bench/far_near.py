# The island itself against its far shape in two pictures from one place (far-near.mjs draws them, and the same with neither): the mean colour of 21 patches of the slopes and the outline, as numbers; a dot is counted as the game's at 1440 rows and 60 degrees. Usage: python3 tools/ashore-bench/far_near.py <near.png> <far.png> <neither.png> <field of view> [<sheet.png>]
import json
import math
import sys

import numpy as np
from PIL import Image

ACROSS, UP = 7, 3


def lab(rgb):
    c = rgb / 255.0
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    xyz = c @ np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]]).T / np.array([0.9505, 1.0, 1.089])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def linear_mean(rgb):
    c = rgb / 255.0
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).mean(0)
    return 255 * np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def tops(shape, sea):
    rows = np.where(shape[:sea].any(0), shape[:sea].argmax(0), sea).astype(float)
    return np.array([np.median(rows[max(0, x - 4):x + 5]) for x in range(len(rows))])


def main(near, far, neither, fov):
    a, b, none = (np.asarray(Image.open(p).convert('RGB')).astype(float) for p in (near, far, neither))
    on_a, on_b = (np.abs(x - none).max(-1) > 6 for x in (a, b))
    tall, wide = on_a.shape
    sea = next((y for y in range(tall // 4, tall) if on_a[y].mean() > 0.02 or on_b[y].mean() > 0.02), tall // 2)
    while sea < tall and (on_a[sea].mean() > 0.02 or on_b[sea].mean() > 0.02):
        sea += 1
    top_a, top_b = tops(on_a, sea), tops(on_b, sea)
    seen = [x for x in range(wide) if sea - top_a[x] > 8 or sea - top_b[x] > 8]
    dot = (1440 / math.tan(math.radians(30))) / (tall / math.tan(math.radians(fov / 2)))
    off = np.array([top_a[x] - top_b[x] for x in seen]) * dot
    patches = []
    for i in range(ACROSS):
        columns = seen[len(seen) * i // ACROSS:len(seen) * (i + 1) // ACROSS]
        for j in range(UP):
            pa, pb = [], []
            for x in columns:
                top = int(max(top_a[x], top_b[x])) + 2
                y0, y1 = top + (sea - top) * j // UP, top + (sea - top) * (j + 1) // UP
                pa.append(a[y0:y1, x])
                pb.append(b[y0:y1, x])
            if not pa:
                continue
            pa, pb = np.concatenate(pa), np.concatenate(pb)
            if len(pa) < 60:
                continue
            ma, mb = linear_mean(pa), linear_mean(pb)
            la, lb = lab(ma), lab(mb)
            patches.append({'at': [i, j], 'near': [round(v) for v in ma], 'far': [round(v) for v in mb], 'lighter': round(float(lb[0] - la[0]), 1), 'apart': round(float(np.linalg.norm(la - lb)), 1)})
    apart = [p['apart'] for p in patches]
    return {'patches': patches, 'apart': {'mean': round(float(np.mean(apart)), 1), 'worst': max(apart)}, 'lighter': round(float(np.mean([p['lighter'] for p in patches])), 1),
            'outline': {'mean': round(float(np.abs(off).mean()), 2), 'higher': round(float(off.mean()), 2), 'most of 95 in 100': round(float(np.percentile(np.abs(off), 95)), 2)}}


if __name__ == '__main__':
    print(json.dumps(main(*sys.argv[1:4], float(sys.argv[4]))))
