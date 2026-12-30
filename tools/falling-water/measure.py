# How much falling water in a picture is streaks and how much is clumps (620): for each picture and its box of water, how much longer than wide its bright shapes are at three sizes (the picture kept to one band of sizes, its own correlation down and across, where it falls to a half), how far the light at each size stands off its middle, and the share of light at each size. Usage: python3 measure.py <dots a metre> <picture>:<left>,<top>,<right>,<bottom>[:<dots a metre>] ...
import sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as soft

SIZES = [0.05, 0.2, 0.8]

def half(c):
    c = c / c[0]
    k = int(np.argmax(c < 0.5))
    if k == 0: return len(c) - 1.0
    return k - 1 + (c[k - 1] - 0.5) / (c[k - 1] - c[k])

def long(band, most):
    f = np.fft.rfft2(band - band.mean(), s=[2 * n for n in band.shape])
    c = np.fft.irfft2(f * f.conj())
    n = [min(most, s // 2) for s in band.shape]
    down = c[:n[0], 0] / np.arange(band.shape[0], band.shape[0] - n[0], -1)
    across = c[0, :n[1]] / np.arange(band.shape[1], band.shape[1] - n[1], -1)
    return half(down), half(across)

def of(path, box, scale):
    p = np.asarray(Image.open(path).convert('RGB')).astype(float) / 255
    grey = (p ** 2.2) @ [0.2126, 0.7152, 0.0722]
    l, t, r, b = box
    grey = grey[t:b, l:r]
    row = [f'{path.split("/")[-1][:34]:34}']
    for s in SIZES:
        w = s * scale / 2.355
        fine, broad = (soft(grey, w * 0.7) if w > 0.8 else grey), soft(grey, max(w * 1.6, 1.1))
        band = fine - broad
        d, a = long(band, int(max(s * scale * 12, 40)))
        row.append(f'{d / a:5.2f} ({2 * d / scale * 100:3.0f} by {2 * a / scale * 100:3.0f} cm) {band.std() / max(grey.mean(), 1e-6):.2f}')
    parts, last = [], grey
    for w in [1, 2, 4, 8, 16, 32]:
        now = soft(grey, w)
        parts.append(((last - now) ** 2).mean())
        last = now
    parts = np.array(parts) / sum(parts)
    return ' | '.join(row + [' '.join(f'{100 * v:2.0f}' for v in parts), f'{np.percentile(grey, 5):.2f} {np.median(grey):.2f} {np.percentile(grey, 95):.2f}'])

scale = float(sys.argv[1])
print('longer than wide (size), and how strong:  5 cm | 20 cm | 80 cm | share of light by size, 1 to 32 dots | dark, middle, bright')
for a in sys.argv[2:]:
    path, box, *own = a.split(':')
    print(of(path, [int(v) for v in box.split(',')], float(own[0]) if own else scale))
