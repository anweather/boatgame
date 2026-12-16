import sys, os, glob
import numpy as np
from PIL import Image

def load(film):
    return [np.asarray(Image.open(f).convert('RGB'), dtype=np.float32) / 255.0 for f in sorted(glob.glob(os.path.join(film, '*.png')))]

def luma(a):
    return a[..., 0] * 0.2126 + a[..., 1] * 0.7152 + a[..., 2] * 0.0722

def colour(frames):
    px = np.concatenate([f.reshape(-1, 3) for f in frames[::4]])
    top = px.max(1)
    fire = px[(top > 140 / 255) & (px[:, 0] > px[:, 2])]
    order = np.argsort(luma(fire))
    fire = fire[order]
    n = len(fire)
    dim = fire[: n // 4]
    hot = fire[-max(1, n // 10):]
    dim_gr = float(np.mean(dim[:, 1] / np.maximum(dim[:, 0], 1e-4)))
    mx, mn = hot.max(1), hot.min(1)
    hot_sat = float(np.mean((mx - mn) / np.maximum(mx, 1e-4)))
    hot_gr = float(np.mean(hot[:, 1] / np.maximum(hot[:, 0], 1e-4)))
    return dim_gr, hot_sat, hot_gr

def at(frames, t, loop):
    x = t / loop * len(frames)
    a = int(np.floor(x)) % len(frames)
    b = (a + 1) % len(frames)
    w = x - np.floor(x)
    return frames[a] * (1 - w) + frames[b] * w

def coarse(a, k):
    h, w = a.shape[0] // k * k, a.shape[1] // k * k
    return a[:h, :w].reshape(h // k, k, w // k, k).mean((1, 3))

def change(frames, loop, dt=0.1, block=1):
    ls = []
    steps = 40
    for k in range(steps):
        t = loop * k / steps
        la, lb = coarse(luma(at(frames, t, loop)), block), coarse(luma(at(frames, t + dt, loop)), block)
        ls.append(np.abs(la - lb).sum() / max(1e-6, 0.5 * (la.sum() + lb.sum())))
    return float(np.mean(ls))

def stacked(frames, cards):
    n = len(frames)
    out = []
    for f in range(n):
        layers = [frames[(f + k * n // cards + k * 7) % n] for k in range(cards)]
        layers = [l[:, ::-1] if k % 2 else l for k, l in enumerate(layers)]
        out.append(np.mean(layers, 0))
    return out

if __name__ == '__main__':
    film, loop = sys.argv[1], float(sys.argv[2])
    frames = load(film)
    d, s, g = colour(frames)
    c = change(frames, loop)
    k = max(1, frames[0].shape[1] // 32)
    cc = change(frames, loop, block=k)
    cards = int(sys.argv[3]) if len(sys.argv) > 3 else 0
    sc = change(stacked(frames, cards), loop, block=k) if cards else 0.0
    print(f'{os.path.basename(film.rstrip("/"))}: dimmest quarter G/R {d:.2f}, hottest tenth saturation {s:.2f} (G/R {g:.2f}), change per 0.1 s {c:.3f} by pixel, {cc:.3f} on a 32-wide grid, {sc:.3f} with {cards} cards stacked')
