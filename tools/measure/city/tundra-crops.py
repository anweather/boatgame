# The tundra ground's landforms close up from above (C143's biome test grounds): python tools/measure/city/tundra-crops.py <folder> <out.png> reads the near ground `ground-tundra <png> <folder>` (core/Islands) wrote at a quarter metre and lays out a sheet: the pingo, a thaw pond's shore, the braid plain and a stretch of polygons, each lit low from the north-west and tinted by its cover, with a 10 m bar, and the pingo's profile west to east and south to north drawn to scale against a 1.8 m figure.
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

COVER = np.array([
    [0.42, 0.47, 0.25],
    [0.66, 0.64, 0.50],
    [0.50, 0.55, 0.30],
    [0.60, 0.58, 0.54],
    [0.70, 0.65, 0.52],
    [0.45, 0.36, 0.27],
    [0.30, 0.25, 0.20],
    [0.93, 0.95, 0.98],
    [0.20, 0.30, 0.40],
])

CROPS = [
    ('pingo', 122.0, 306.0, 90.0),
    ('pond', 262.0, 346.0, 130.0),
    ('braid', 150.0, 146.0, 130.0),
    ('polygons', 330.0, 180.0, 90.0),
]

SIDE = 360


def grid(folder, name):
    with open(os.path.join(folder, name + '.txt')) as f:
        x0, step, n = f.read().split()
    x0, step, n = float(x0), float(step), int(n)
    h = np.fromfile(os.path.join(folder, name + '-height.f32'), dtype=np.float32).reshape(n, n)
    w = np.fromfile(os.path.join(folder, name + '-water.f32'), dtype=np.float32).reshape(n, n)
    c = np.fromfile(os.path.join(folder, name + '-cover.u8'), dtype=np.uint8).reshape(n, n)
    return x0, step, n, h, w, c


def crop(x0, step, n, h, w, c, cx, cz, across):
    i0 = int(round((cx - across / 2 - x0) / step))
    j0 = int(round((cz - across / 2 - x0) / step))
    k = int(round(across / step))
    i0, j0 = max(0, min(n - k - 1, i0)), max(0, min(n - k - 1, j0))
    hh = h[j0:j0 + k + 1, i0:i0 + k + 1]
    ww = w[j0:j0 + k + 1, i0:i0 + k + 1]
    cc = c[j0:j0 + k + 1, i0:i0 + k + 1]
    gz, gx = np.gradient(hh, step)
    light = np.array([-0.6, 0.55, 0.6])
    light /= np.linalg.norm(light)
    normal = np.stack([-gx, np.ones_like(hh), -gz], axis=-1)
    normal /= np.linalg.norm(normal, axis=-1, keepdims=True)
    lit = np.clip(normal @ light, 0, 1) * 0.85 + 0.15
    col = COVER[cc] * lit[..., None]
    wet = ~np.isnan(ww)
    col[wet] = col[wet] * 0.3 + COVER[8] * 0.7
    img = Image.fromarray((np.clip(col[::-1], 0, 1) * 255).astype(np.uint8)).resize((SIDE, SIDE), Image.BILINEAR)
    d = ImageDraw.Draw(img)
    px = 10.0 / across * SIDE
    d.rectangle([8, SIDE - 14, 8 + px, SIDE - 10], fill=(255, 255, 255))
    return img


def profile(x0, step, n, h, cx, cz, half):
    W, H = 2 * SIDE, SIDE
    img = Image.new('RGB', (W, H), (236, 238, 240))
    d = ImageDraw.Draw(img)
    scale = (W - 20) / (2 * half)
    base = H - 30
    colours = [(60, 70, 40), (140, 90, 50)]
    lows = []
    for k, (ux, uz) in enumerate([(1.0, 0.0), (0.0, 1.0)]):
        pts = []
        for t in np.arange(-half, half, step):
            x, z = cx + ux * t, cz + uz * t
            i, j = int(round((x - x0) / step)), int(round((z - x0) / step))
            pts.append((t, float(h[j, i])))
        lows.append(min(p[1] for p in pts))
        low = min(lows)
        line = [(10 + (t + half) * scale, base - (y - low) * scale) for t, y in pts]
        d.line(line, fill=colours[k], width=2)
    fx = 10 + 0.15 * W
    d.rectangle([fx, base - 1.8 * scale, fx + 0.5 * scale, base], fill=(30, 40, 60))
    d.text((10, 8), 'pingo: west-east (green), south-north (brown), true scale, figure 1.8 m', fill=(0, 0, 0))
    return img


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python tools/measure/city/tundra-crops.py <folder> <out.png>')
        return 0
    x0, step, n, h, w, c = grid(sys.argv[1], 'near')
    sheet = Image.new('RGB', (2 * SIDE + 6, 3 * SIDE + 12), (255, 255, 255))
    for k, (name, cx, cz, across) in enumerate(CROPS):
        img = crop(x0, step, n, h, w, c, cx, cz, across)
        ImageDraw.Draw(img).text((8, 6), f'{name} {across:.0f} m', fill=(255, 255, 255))
        sheet.paste(img, ((k % 2) * (SIDE + 6), (k // 2) * (SIDE + 6)))
    sheet.paste(profile(x0, step, n, h, 122.0, 306.0, 45.0), (0, 2 * SIDE + 12))
    sheet.save(sys.argv[2])
    print(sys.argv[2])
    return 0


if __name__ == '__main__':
    sys.exit(main())
