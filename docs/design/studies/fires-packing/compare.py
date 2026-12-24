#!/usr/bin/env python3
# The fire's pictures as they are and packed smaller, side by side (#1726): the flipbook by FireOptions.hlsl's own sums at its nearest, half way between two frames, where the motion sheet matters most; prints how far each packing is from today's and writes side-by-side.png. Needs numpy and Pillow. No Unity's compression, no particles laid over each other.
import os

import numpy as np
from PIL import Image, ImageDraw, ImageFont

Image.MAX_IMAGE_PIXELS = None
HERE = os.path.dirname(os.path.abspath(__file__))
FIRE = os.path.join(HERE, '..', '..', '..', '..', 'unity', 'Assets', 'Resources', 'Fire')
LOOKS = {'torch': (0.88, 0.65, 0.1, 0.08), 'bonfire': (0.85, 0.6, 0.3, 0.08), 'meadow': (0.8, 0.6, 0.2, 0.08), 'ship': (0.78, 0.55, 1.0, 0.22)}
SEEN, FRAMES = 640, (3, 19, 34, 50)


def sheet(name, motion):
    return Image.open(os.path.join(FIRE, f'Fire {name}{" motion" if motion else ""}.png')).convert('RGB')


def texels(im, by=1):
    if by > 1:
        im = im.resize((im.width // by, im.height // by), Image.BOX)
    return np.asarray(im, dtype=np.float32)[..., :2] / 255


def step(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def read(tex, frame, uv):
    uv = np.clip(uv, 0.004, 0.996)
    n = tex.shape[0]
    x = (frame % 8 + uv[..., 0]) / 8 * n - 0.5
    y = (1 - (7 - frame // 8 + uv[..., 1]) / 8) * n - 0.5
    x0, y0 = np.floor(x).astype(int), np.floor(y).astype(int)
    fx, fy = (x - x0)[..., None], (y - y0)[..., None]

    def at(i, j):
        return tex[np.clip(j, 0, n - 1), np.clip(i, 0, n - 1)]
    return (at(x0, y0) * (1 - fx) + at(x0 + 1, y0) * fx) * (1 - fy) + (at(x0, y0 + 1) * (1 - fx) + at(x0 + 1, y0 + 1) * fx) * fy


def heat_colour(h):
    t = (1000 + 3000 * np.clip(h, 0, 1) ** 1.8) / 100
    g = np.clip((99.4708025861 * np.log(t) - 161.1195681661) / 255, 0, 1)
    b = np.where(t <= 19, 0, np.clip((138.5177312231 * np.log(np.maximum(t - 10, 0.01)) - 305.0447927307) / 255, 0, 1))
    bright = 0.15 + 1.1 * np.clip(h, 0, 1) ** 0.5
    return (np.stack([np.ones_like(g), g, b], -1) * bright[..., None]) ** 2.2


def flame(fire, motion, frame, look, f=0.5):
    hot, cools_to, soot, torn = look
    v, u = np.mgrid[0:SEEN, 0:SEEN].astype(np.float32)
    uv = np.stack([(u + 0.5) / SEEN, 1 - (v + 0.5) / SEEN], -1)
    after = (frame + 1) % 64
    drift = [np.zeros_like(uv)] * 2 if motion is None else [(read(motion, k, uv) - 0.5) * 0.5 for k in (frame, after)]
    hs = read(fire, frame, uv - drift[0] * f) * (1 - f) + read(fire, after, uv + drift[1] * (1 - f)) * f
    x, y = uv[..., 0], uv[..., 1]
    hs = hs * (step(0, 0.14, x) * (1 - step(0.86, 1, x)) * (1 - step(0.86, 1, y)))[..., None]
    cools = 1 + (cools_to - 1) * step(0.12, 0.85, y)
    heat = 0.26 + (hot * cools - 0.26) * np.clip(hs[..., 0], 0, 1) ** 1.8
    rises = torn * step(0.3, 1, y)
    lick = np.clip((hs[..., 0] - 0.07 - rises) / 0.15, 0, 1)
    lick = lick * lick * (3 - 2 * lick)
    sooty = np.clip(hs[..., 1] * (1 - heat) * (0.55 + soot * 2.5 * step(0.25, 0.85, y)), 0, 1)
    light = heat_colour(heat) * (lick * (1 - 0.75 * sooty))[..., None]
    cover = np.clip(sooty + lick * 0.9 * (0.55 + 0.6 * heat) * (1 - 0.55 * step(0.5, 0.95, y)), 0, 1)
    behind = np.array([0.02, 0.03, 0.05], dtype=np.float32)
    return np.clip(light + behind * (1 - cover)[..., None], 0, 1) ** (1 / 2.2) * 255


def main():
    ways = ('today', 'motion at half', 'motion at a quarter', 'fire at half', 'no motion at all')
    cell = 320
    out = Image.new('RGB', (cell * 5, 30 + cell * 4), (246, 243, 236))
    pen, font = ImageDraw.Draw(out), ImageFont.truetype('DejaVuSans.ttf', 14)
    print('mean and 99.9th percentile of the difference from today, of 255, over the flame')
    for row, (name, look) in enumerate(LOOKS.items()):
        fire, motion = sheet(name, False), sheet(name, True)
        a, m = texels(fire), texels(motion)
        made = {'today': (a, m), 'motion at half': (a, texels(motion, 2)), 'motion at a quarter': (a, texels(motion, 4)), 'fire at half': (texels(fire, 2), m), 'no motion at all': (a, None)}
        off = {w: [] for w in ways}
        for frame in FRAMES:
            now = flame(a, m, frame, look)
            lit = now.max(-1) > 60
            for col, way in enumerate(ways):
                p = flame(*made[way], frame, look)
                off[way].append(np.abs(p - now).max(-1)[lit])
                if frame == FRAMES[1]:
                    at = SEEN // 4
                    out.paste(Image.fromarray(p[at:at + cell, at:at + cell].astype(np.uint8)), (col * cell, 30 + row * cell))
                    if row == 0:
                        pen.text((col * cell + 8, 7), way, font=font, fill=(38, 30, 34))
            pen.text((8, 36 + row * cell), name, font=font, fill=(235, 235, 235))
        for way in ways[1:]:
            d = np.concatenate(off[way])
            print(f'  {name:8} {way:20} {d.mean():5.2f} {np.percentile(d, 99.9):6.1f}')
    out.save(os.path.join(HERE, 'side-by-side.png'), optimize=True)


if __name__ == '__main__':
    main()
