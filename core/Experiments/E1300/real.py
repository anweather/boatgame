# Fetches real high islands' heights for the land experiments #1300, #1301, #1316, #1476 and #1485 (Mapzen's terrain tiles on AWS, terrarium encoding, public): each box of latitude and longitude written as raw little-endian float32 metres, north row first, with a .txt of width, height and metres a pixel: python3 real.py <folder>.
import io, math, os, sys, urllib.request
import numpy as np
from PIL import Image

PLACES = {
    "oahu": (12, 21.25, 21.73, -158.29, -157.64),
    "kohala": (12, 19.93, 20.27, -155.93, -155.58),
    "maunaloa": (12, 19.15, 19.55, -155.95, -155.45),
    "kauai": (12, 21.86, 22.24, -159.80, -159.28),
    "tahiti": (12, -17.90, -17.50, -149.63, -149.13),
}

def tile(lat, lon, z):
    n = 2 ** z
    x = (lon + 180) / 360 * n
    y = (1 - math.asinh(math.tan(math.radians(lat))) / math.pi) / 2 * n
    return x, y

def fetch(z, x, y):
    url = f"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{z}/{x}/{y}.png"
    with urllib.request.urlopen(url) as r:
        a = np.asarray(Image.open(io.BytesIO(r.read())).convert("RGB"), dtype=np.float64)
    return a[..., 0] * 256 + a[..., 1] + a[..., 2] / 256 - 32768

def main(folder):
    os.makedirs(folder, exist_ok=True)
    for name, (z, s, nlat, w, e) in PLACES.items():
        x0, y0 = tile(nlat, w, z)
        x1, y1 = tile(s, e, z)
        xs, ys = range(int(x0), int(x1) + 1), range(int(y0), int(y1) + 1)
        rows = [np.hstack([fetch(z, x, y) for x in xs]) for y in ys]
        h = np.vstack(rows)
        px0, py0 = int((x0 - xs[0]) * 256), int((y0 - ys[0]) * 256)
        px1, py1 = int((x1 - xs[0]) * 256), int((y1 - ys[0]) * 256)
        h = h[py0:py1, px0:px1].astype(np.float32)
        metres = 156543.03392 * math.cos(math.radians((s + nlat) / 2)) / 2 ** z
        h.tofile(os.path.join(folder, name + ".f32"))
        with open(os.path.join(folder, name + ".txt"), "w") as f:
            f.write(f"{h.shape[1]} {h.shape[0]} {metres:.4f}\n")
        print(name, h.shape, f"{metres:.2f} m/px", f"highest {h.max():.0f} m")

main(sys.argv[1])
