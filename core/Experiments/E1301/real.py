# Fetches the heights of the real islands experiment #1301 sets the made ones beside (Mapzen's terrain tiles on AWS, terrarium encoding, public): Kohala (old, cut on its north-east), Mauna Loa (young), the Ko'olau range of Oahu and Kauai, each cropped to a box and written as raw little-endian float32 metres with a .txt of width, height and metres a pixel: python3 real.py <folder>.
import io, math, os, sys, urllib.request
import numpy as np
from PIL import Image

Z = 12
BOXES = {
    "kohala": (19.93, 20.27, -155.95, -155.66),
    "maunaloa": (19.20, 19.70, -155.90, -155.30),
    "koolau": (21.25, 21.62, -157.97, -157.64),
    "kauai": (21.85, 22.25, -159.80, -159.28),
}

def tile(lat, lon):
    n = 2 ** Z
    x = (lon + 180) / 360 * n
    y = (1 - math.asinh(math.tan(math.radians(lat))) / math.pi) / 2 * n
    return x, y

def fetch(x, y):
    url = f"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{Z}/{x}/{y}.png"
    with urllib.request.urlopen(url) as r:
        a = np.asarray(Image.open(io.BytesIO(r.read())).convert("RGB"), dtype=np.float64)
    return a[..., 0] * 256 + a[..., 1] + a[..., 2] / 256 - 32768

def main(folder):
    os.makedirs(folder, exist_ok=True)
    for name, (s, n, w, e) in BOXES.items():
        x0, y0 = tile(n, w)
        x1, y1 = tile(s, e)
        tx = range(int(x0), int(x1) + 1)
        ty = range(int(y0), int(y1) + 1)
        whole = np.vstack([np.hstack([fetch(x, y) for x in tx]) for y in ty])
        px0, py0 = int((x0 - tx[0]) * 256), int((y0 - ty[0]) * 256)
        px1, py1 = int((x1 - tx[0]) * 256), int((y1 - ty[0]) * 256)
        h = np.maximum(whole[py0:py1, px0:px1], -50).astype(np.float32)
        metres = 156543.03392 * math.cos(math.radians((s + n) / 2)) / 2 ** Z
        h.tofile(os.path.join(folder, name + ".f32"))
        with open(os.path.join(folder, name + ".txt"), "w") as f:
            f.write(f"{h.shape[1]} {h.shape[0]} {metres:.4f}\n")
        print(name, h.shape, f"{metres:.2f} m/px", f"highest {h.max():.0f} m", f"land {np.mean(h > 0) * 100:.0f}%")

main(sys.argv[1])
