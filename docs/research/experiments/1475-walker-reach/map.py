# Draws a made island's walker reach from WalkerReachTests' map file (WALKER_REACH_MAPS): reached ground green, ground not reached red, faces too steep to walk up dark, the summit yellow. python3 map.py <seedN.bin> <out.png> [size]
import math, struct, sys
from PIL import Image, ImageDraw

src, out = sys.argv[1], sys.argv[2]
size = int(sys.argv[3]) if len(sys.argv) > 3 else 360
data = open(src, "rb").read()
n, grid, top = struct.unpack_from("<ifi", data, 0)
h = struct.unpack_from("<%df" % (n * n), data, 12)
state = data[12 + 4 * n * n:]
grade = 1.5
xs = [i for i in range(n) if any(h[j * n + i] > 0 for j in range(0, n, 2))]
ys = [j for j in range(n) if any(h[j * n + i] > 0 for i in range(0, n, 2))]
lo, hi = min(min(xs), min(ys)) - 6, max(max(xs), max(ys)) + 6
lo, hi = max(lo, 1), min(hi, n - 2)
span = hi - lo
scale = span / size
img = Image.new("RGB", (size, size))
px = img.load()
for y in range(size):
    j = min(n - 2, lo + int(y * scale))
    for x in range(size):
        i = min(n - 2, lo + int(x * scale))
        c = j * n + i
        if state[c] == 0:
            px[x, size - 1 - y] = (40, 70, 110)
            continue
        dx = h[c + 1] - h[c - 1]
        dy = h[c + n] - h[c - n]
        shade = max(0.25, min(1.0, 0.75 + (-dx - dy) * 0.12))
        wall = False
        for o, run in ((1, 1), (-1, 1), (n, 1), (-n, 1)):
            if h[c + o] - h[c] > grade * run * grid:
                wall = True
        if wall:
            col = (30, 25, 25)
        elif state[c] == 1:
            col = (int(120 * shade), int(185 * shade), int(95 * shade))
        else:
            col = (int(215 * shade), int(90 * shade), int(80 * shade))
        px[x, size - 1 - y] = col
d = ImageDraw.Draw(img)
tx, ty = (top % n - lo) / scale, size - 1 - (top // n - lo) / scale
d.ellipse([tx - 4, ty - 4, tx + 4, ty + 4], fill=(250, 215, 40), outline=(0, 0, 0))
d.text((4, 4), "%d m across" % int(span * grid), fill=(255, 255, 255))
img.save(out, optimize=True)
