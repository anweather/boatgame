# Does the grain of the last pass (ToneCurve.shader, #1740) take the stripes out of a dark sky? Two kept runs of the sky bench's draw, without it and with it, taken through what the game does next: rounded to the frame's short numbers (11, 11 and 10 bits, Unity's HDR frame), then to the screen's 8 bits. Says how much of the sky is flat (8 by 8 patches of one shade, whose borders are the stripes), how far a patch's brightness is from the true sky, and what a pixel's own noise is; writes the two as the screen has them and with the contrast stretched. python3 grain.py <run without> <run with> <width> <out folder>
import sys
import numpy as np
from PIL import Image


def short(c):
    out = np.empty_like(c)
    for k, bits in enumerate((6, 6, 5)):
        v = np.maximum(c[..., k], 0.0)
        e = np.maximum(np.floor(np.log2(np.maximum(v, 2.0 ** -30))), -14)
        s = 2.0 ** (e - bits)
        out[..., k] = np.round(v / s) * s
    return out


def screen(c):
    v = np.clip(c, 0.0, 1.0)
    return np.where(v <= 0.0031308, v * 12.92, 1.055 * np.maximum(v, 1e-9) ** (1 / 2.4) - 0.055) * 255.0


def patches(v, side=8):
    h, w = v.shape[0] // side * side, v.shape[1] // side * side
    return v[:h, :w].reshape(h // side, side, w // side, side, 3).mean((1, 3))


def told(name, true, seen):
    h, w = seen.shape[0] // 8 * 8, seen.shape[1] // 8 * 8
    flat = np.ptp(seen[:h, :w].reshape(h // 8, 8, w // 8, 8, 3), axis=(1, 3)).max(-1) == 0
    off = patches(seen.astype(float)) - patches(true)
    print(f"{name}: {100 * flat.mean():.0f}% of the 8 by 8 patches are one flat shade, an 8 by 8 patch off the true sky by {np.sqrt((off ** 2).mean()):.3f} of a step ({np.abs(off).max():.2f} at most), a pixel by {np.sqrt(((seen - true) ** 2).mean()):.3f}")


without, with_, width, out = sys.argv[1], sys.argv[2], int(sys.argv[3]), sys.argv[4]
pictures = [np.fromfile(f + "/toned.f32", "f4").reshape(-1, width, 4)[..., :3].astype(float) for f in (without, with_)]
sky = slice(0, int(pictures[0].shape[0] * 0.8))
plain, grained = (p[sky] for p in pictures)
print(f"the grain itself: {np.abs(screen(grained) - screen(plain)).max():.2f} of a step at most, {(screen(grained) - screen(plain)).mean():+.4f} on the whole")
true = screen(plain)
for name, p in (("without", plain), ("with", grained)):
    seen = np.round(screen(short(p))).astype(int)
    told(name, true, seen)
    Image.fromarray(seen.astype(np.uint8)).save(f"{out}/{name}.png")
    lo, hi = np.percentile(true, 1), np.percentile(true, 97)
    Image.fromarray(np.clip((seen - lo) / (hi - lo) * 255, 0, 255).astype(np.uint8)).save(f"{out}/{name}-stretched.png")
