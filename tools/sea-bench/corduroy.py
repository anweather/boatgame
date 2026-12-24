# How much a sea seen from a height looks like corduroy: the picture's water is laid flat on the ground by its camera, and its own spectrum asked how much of the pattern one wave makes (the strongest lobe's share) and one way (the share within ten degrees of the strongest way; an even pattern has 0.11). python3 corduroy.py <picture.png> ... ; the camera is read from the .json beside each.
import json
import sys

import numpy as np
from PIL import Image

SIDE, FINEST, WAY, LONGER = 256, 0.35, 10.0, 0.18


def rectified(path, near=1.5, wide=3.0):
    said = json.load(open(path[:-4] + ".json"))
    view = said.get("view", said)
    eye, pitch, fov = float(view["eye"]), np.radians(float(view["pitch"])), np.radians(float(view["fov"]))
    grey = np.asarray(Image.open(path).convert("RGB"), dtype=float) @ [0.2126, 0.7152, 0.0722]
    high, broad = grey.shape
    ahead = eye * near + (np.arange(SIDE) + 0.5) / SIDE * eye * wide
    aside = ((np.arange(SIDE) + 0.5) / SIDE - 0.5) * eye * wide
    z, x = np.meshgrid(ahead, aside, indexing="ij")
    f = high / 2 / np.tan(fov / 2)
    deep = z * np.cos(pitch) - eye * np.sin(pitch)
    up = -eye * np.cos(pitch) - z * np.sin(pitch)
    col, row = broad / 2 + f * x / deep, high / 2 - f * up / deep
    seen = (col >= 0) & (col < broad - 1) & (row >= 0) & (row < high - 1)
    c, r = np.clip(col, 0, broad - 2), np.clip(row, 0, high - 2)
    i, j = r.astype(int), c.astype(int)
    a, b = r - i, c - j
    flat = grey[i, j] * (1 - a) * (1 - b) + grey[i + 1, j] * a * (1 - b) + grey[i, j + 1] * (1 - a) * b + grey[i + 1, j + 1] * a * b
    return flat, seen, eye * wide


def lobes(flat, seen, metres):
    clipped = np.clip(flat, *np.percentile(flat[seen], [1, 98]))
    ys, xs = np.mgrid[0:SIDE, 0:SIDE] / SIDE - 0.5
    terms = np.stack([np.ones_like(xs), xs, ys, xs * xs, ys * ys, xs * ys], -1)
    fit, *_ = np.linalg.lstsq(terms[seen], clipped[seen], rcond=None)
    left = np.where(seen, clipped - terms @ fit, 0)
    window = np.hanning(SIDE)
    power = np.abs(np.fft.fftshift(np.fft.fft2(left * window[:, None] * window[None]))) ** 2
    k = np.arange(SIDE) - SIDE // 2
    ky, kx = np.meshgrid(k, k, indexing="ij")
    size, way = np.hypot(kx, ky), np.degrees(np.arctan2(ky, kx)) % 180
    kept = (size >= 3) & (size <= SIDE * FINEST)
    power = np.where(kept, power, 0)
    power /= power.sum()
    ways = [power[np.abs((way - w + 90) % 180 - 90) <= WAY].sum() for w in range(0, 180, 3)]
    best = int(np.argmax(ways)) * 3
    top, most = 0.0, 0.0
    flat_order = np.argsort(power.ravel())[::-1][:12]
    for at in flat_order:
        s, w = size.ravel()[at], way.ravel()[at]
        near = (np.abs(np.log(np.maximum(size, 1e-3) / s)) < LONGER) & (np.abs((way - w + 90) % 180 - 90) <= WAY)
        share = power[near].sum()
        if share > most:
            most, top = share, metres / s
    return {"one wave": most, "its length": top, "one way": ways[best // 3], "contrast": left[seen].std() / clipped[seen].mean()}


if __name__ == "__main__":
    for path in sys.argv[1:]:
        said = lobes(*rectified(path))
        print(f"{path.split('/')[-1]:28} one wave {said['one wave']:.2f} of {said['its length']:4.0f} m   one way {said['one way']:.2f}   contrast {said['contrast']:.3f}")
