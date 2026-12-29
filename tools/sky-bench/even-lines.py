# Evenly spaced parallel lines anywhere in a picture of the sky (#1814), for even-lines.mjs: each patch, its broad light taken off, is laid on itself moved by every small step. A row of lines at one distance is like itself at one, two and three of its distances and its own opposite half way between them; the least of the six is how even the row is (1 a ruled sheet, 0 none). A patch too faint to be seen counts for nothing. It is asked at the picture's own size and at a half and a third of it, and how much of the sky is ruled is how many patches stand over RULED.
import json
import sys

import numpy as np
from PIL import Image

SIDE, STRIDE, SEEN, LEAST, MOST, BROAD, RULED = 80, 20, 2.0, 4.5, 12, 9, 0.05


SIDE_FULL = 2 * SIDE
STEPS = [(dy, dx) for dy in range(0, MOST + 1) for dx in range(-MOST, MOST + 1) if LEAST <= np.hypot(dy, dx) <= MOST and (dy > 0 or dx > 0)]
AT = np.array(STEPS, dtype=float)
WINDOW = np.outer(np.hanning(SIDE), np.hanning(SIDE))
OVER = np.fft.irfft2(np.abs(np.fft.rfft2(WINDOW, (SIDE_FULL, SIDE_FULL))) ** 2)


def read(like, times):
    y, x = AT[:, 0] * times, AT[:, 1] * times
    i, j = np.floor(y).astype(int), np.floor(x).astype(int)
    f, g = y - i, x - j
    at = lambda a, b: like[..., (i + a) % SIDE_FULL, (j + b) % SIDE_FULL]
    return at(0, 0) * (1 - f) * (1 - g) + at(0, 1) * (1 - f) * g + at(1, 0) * f * (1 - g) + at(1, 1) * f * g


def broadly(grey):
    reach = np.arange(-3 * BROAD, 3 * BROAD + 1)
    weights = np.exp(-0.5 * (reach / BROAD) ** 2)
    weights /= weights.sum()
    for axis in (0, 1):
        edged = np.pad(grey, [(3 * BROAD, 3 * BROAD) if a == axis else (0, 0) for a in (0, 1)], mode="edge")
        grey = sum(w * np.take(edged, range(n, n + grey.shape[axis]), axis) for n, w in enumerate(weights))
    return grey


def even(picture, scale, to):
    high, wide = picture.shape[0] // scale, picture.shape[1] // scale
    grey = picture[: high * scale, : wide * scale].reshape(high, scale, wide, scale).mean((1, 3))
    fine = grey - broadly(grey)
    found = []
    for y in range(0, int(grey.shape[0] * to) - SIDE + 1, STRIDE):
        row = np.stack([fine[y : y + SIDE, x : x + SIDE] for x in range(0, grey.shape[1] - SIDE + 1, STRIDE)])
        row = row - row.mean((1, 2), keepdims=True)
        rms = np.sqrt((row**2 * WINDOW).sum((1, 2)) / WINDOW.sum())
        like = np.fft.irfft2(np.abs(np.fft.rfft2(row * WINDOW, (SIDE_FULL, SIDE_FULL))) ** 2) / np.maximum(OVER, OVER.max() * 0.02)
        like /= np.maximum(like[:, :1, :1], 1e-9)
        least = np.min([read(like, 1), read(like, 2), read(like, 3), -read(like, 0.5), -read(like, 1.5), -read(like, 2.5)], axis=0)
        for n, k in enumerate(least.argmax(1)):
            found.append((round(float(least[n, k]) if rms[n] >= SEEN else 0.0, 3), round(float(rms[n]), 2), n * STRIDE * scale, y * scale, SIDE * scale, round(float(np.hypot(*AT[k])) * scale, 1)))
    return found


def seen(job):
    picture = np.asarray(Image.open(job["file"]).convert("RGB")).astype(float) @ np.array([0.2126, 0.7152, 0.0722])
    found = sorted((p for scale in (1, 2, 3) for p in even(picture, scale, job.get("to", 1.0))), reverse=True)
    return {"name": job["name"], "ruled": sum(p[0] > RULED for p in found), "even": found[0][0], "places": [dict(zip(("even", "levels", "x", "y", "side", "every"), p)) for p in found[:6]]}


print(json.dumps([seen(job) for job in json.load(sys.stdin)]))
