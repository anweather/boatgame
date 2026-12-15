# Fetches a real high island's heights (Mapzen's terrain tiles on AWS, terrarium encoding, public) and writes them as raw little-endian float32 metres with a .txt of width, height and metres a pixel: python3 real.py <folder>.
import io, math, os, struct, sys, urllib.request
import numpy as np
from PIL import Image

ISLANDS = {
    "moorea": (13, range(684, 689), range(4499, 4504), -17.54),
    "kauai": (12, range(230, 236), range(1788, 1793), 22.06),
}

def fetch(z, x, y):
    url = f"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{z}/{x}/{y}.png"
    with urllib.request.urlopen(url) as r:
        a = np.asarray(Image.open(io.BytesIO(r.read())).convert("RGB"), dtype=np.float64)
    return a[..., 0] * 256 + a[..., 1] + a[..., 2] / 256 - 32768

def main(folder):
    os.makedirs(folder, exist_ok=True)
    for name, (z, xs, ys, lat) in ISLANDS.items():
        rows = [np.hstack([fetch(z, x, y) for x in xs]) for y in ys]
        h = np.vstack(rows).astype(np.float32)
        metres = 156543.03392 * math.cos(math.radians(lat)) / 2 ** z
        h.tofile(os.path.join(folder, name + ".f32"))
        with open(os.path.join(folder, name + ".txt"), "w") as f:
            f.write(f"{h.shape[1]} {h.shape[0]} {metres:.4f}\n")
        print(name, h.shape, f"{metres:.2f} m/px", f"highest {h.max():.0f} m", f"land {np.mean(h > 0) * 100:.0f}%")

main(sys.argv[1])
