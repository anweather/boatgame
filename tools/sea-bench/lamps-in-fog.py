# A lamp's glow seen over the sea through a haze and a fog (#1739, LampGlow.Through): Flame.shader's own two sums for a round glow (what the fog leaves of it, and how it falls to its rim) laid on a sea bench picture at the distances asked, before (nothing through the fog) beside after. python3 lamps-in-fog.py <picture> <the run's sea/sea.json> <fov> <horizon's row> <lamp's height over the eye> <out.png> <metres,metres,...>
import json
import sys
import numpy as np
from PIL import Image, ImageDraw

picture, inputs, fov, horizon, over, out, metres = sys.argv[1], sys.argv[2], float(sys.argv[3]), float(sys.argv[4]), float(sys.argv[5]), sys.argv[6], [float(m) for m in sys.argv[7].split(",")]
thick = json.load(open(inputs))["globals"]["_FogLook"][1]
sea = np.asarray(Image.open(picture).convert("RGB")).astype(float) / 255
sea = np.where(sea <= 0.04045, sea / 12.92, ((sea + 0.055) / 1.055) ** 2.4)
high, wide = sea.shape[:2]
focal = high / 2 / np.tan(np.radians(fov / 2))
colour = np.array([1.0, 0.5088, 0.1329])
ys, xs = np.mgrid[0:high, 0:wide] + 0.5
sheets = []
for through in (0.0, 1.0):
    c = sea.copy()
    for k, d in enumerate(metres):
        left = 0.85 * ((1 - through) * np.exp(-(thick * d) ** 2) + through)
        x, y, r = wide * (k + 0.5) / len(metres), horizon - over * focal / d, 0.275 * focal / d
        sum_ = np.zeros((high, wide))
        for sx in (-0.375, -0.125, 0.125, 0.375):
            for sy in (-0.375, -0.125, 0.125, 0.375):
                sum_ += np.clip(1 - np.hypot(xs + sx - x, ys + sy - y) / r, 0, 1) ** 2 / 16
        c += colour * 2.2 * left * sum_[..., None]
        print(f"{'after' if through else 'before'}: {d:.0f} m, {100 * left / 0.85:.1f}% of its glow left, {2 * r:.1f} dots wide")
    c = np.clip(c, 0, 1)
    sheets.append(np.where(c <= 0.0031308, c * 12.92, 1.055 * np.maximum(c, 1e-9) ** (1 / 2.4) - 0.055))
im = Image.fromarray((np.concatenate(sheets) * 255 + 0.5).astype(np.uint8))
pen = ImageDraw.Draw(im)
for row, name in ((0, "before"), (high, "after")):
    pen.text((12, row + 10), f"{name}: a lamp at " + ", ".join(f"{m:.0f}" for m in metres) + " m", fill=(230, 230, 230))
im.save(out)
