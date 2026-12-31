# Draws a piece of a city's ways from above (E1794 map): map.py <file without ending> <x:z> <half metres> <picture>. The floor shaded by its slope, a street's height written along it, each fault a red ring.
import sys
import numpy as np
from PIL import Image, ImageDraw

base, at, half, out = sys.argv[1], [float(v) for v in sys.argv[2].split(":")], float(sys.argv[3]), sys.argv[4]
rows = [r.rstrip("\n").split("\t") for r in open(base + ".txt")]
_, fx, fy, wide, tall, cell = next(r for r in rows if r[0] == "floor")
fx, fy, wide, tall, cell = float(fx), float(fy), int(wide), int(tall), float(cell)
floor = np.fromfile(base + ".floor", dtype=np.float32).reshape(tall, wide)
size = 1100
k = size / (2 * half)


def px(x, z):
    return ((x - at[0] + half) * k, (at[1] + half - z) * k)


g = np.linspace(-half, half, size)
i = np.clip(((at[0] + g - fx) / cell).round().astype(int), 0, wide - 1)
j = np.clip(((at[1] - g - fy) / cell).round().astype(int), 0, tall - 1)
dz, dx = np.gradient(floor, cell)
shade = np.clip(0.75 - dx * 0.12 + dz * 0.12, 0.15, 1)
h = floor[np.ix_(j, i)]
s = shade[np.ix_(j, i)]
t = np.clip(h / 90, 0, 1)
im = np.stack([s * (150 + 90 * t), s * (190 - 10 * t), s * (150 + 20 * t)], -1)
im = np.where((h < 0.2)[..., None], [110, 150, 200], im)
im = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8))
d = ImageDraw.Draw(im, "RGBA")
for r in rows:
    if r[0] == "plot":
        x, z, ux, uz, w, dp = map(float, r[2:8])
        c = [(x + uz * a * w / 2 + ux * b * dp / 2, z - ux * a * w / 2 + uz * b * dp / 2) for a, b in ((1, 1), (1, -1), (-1, -1), (-1, 1))]
        d.polygon([px(*p) for p in c], fill=(90, 60, 50, 120), outline=(50, 30, 20, 255))
        d.text(px(x, z), f"{float(r[8]):.0f}", fill=(255, 255, 255))
    if r[0] == "way":
        pts = [tuple(map(float, p.split(":"))) for p in r[4].split(" ")]
        hue = {"Lane": (30, 60, 200, 90), "Main": (200, 120, 0, 90)}.get(r[2], (40, 40, 40, 70))
        d.line([px(p[0], p[2]) for p in pts], fill=hue, width=max(2, int(float(r[3]) * 2 * k)))
        last = None
        for n, p in enumerate(pts):
            q = px(p[0], p[2])
            if last is None or (q[0] - last[0]) ** 2 + (q[1] - last[1]) ** 2 > 900:
                d.text(q, f"{p[1]:.1f}", fill=(0, 0, 0))
                last = q
        q = px(pts[len(pts) // 2][0], pts[len(pts) // 2][2])
        d.text((q[0], q[1] + 11), r[1], fill=(120, 0, 120))
    if r[0] in ("step", "gap", "hump"):
        x, z = map(float, r[4].split(":"))
        q = px(x, z)
        d.ellipse([q[0] - 12, q[1] - 12, q[0] + 12, q[1] + 12], outline=(255, 0, 0) if r[0] == "step" else (255, 150, 0), width=3)
        d.text((q[0] + 13, q[1] - 13), r[3], fill=(255, 0, 0))
im.save(out)
