# The worn mountains of the valley isle beside real ones (#1770): slopes on one grid of about 9 m, and how far apart the gullies run as a share of the mountain's height, on a grid an eightieth of it. python3 worn.py <folder of e1770 worn-valley> [<more folders>]; real heights are Mapzen's public terrain tiles on AWS.
import io, math, sys, urllib.request, heapq
import numpy as np
from PIL import Image

REAL = {"Na Pali, Kauai": (22.172, -159.640), "Moorea, the inner valleys": (-17.530, -149.830), "Quiraing, Skye": (57.640, -6.270), "Saksun, the Faroes": (62.250, -7.170)}

def real(lat, lon, z=14, tiles=2):
    n = 2 ** z
    x = (lon + 180) / 360 * n
    y = (1 - math.asinh(math.tan(math.radians(lat))) / math.pi) / 2 * n
    def one(i, j):
        with urllib.request.urlopen(f"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{z}/{i}/{j}.png", timeout=20) as r:
            a = np.asarray(Image.open(io.BytesIO(r.read())).convert("RGB"), float)
        return a[..., 0] * 256 + a[..., 1] + a[..., 2] / 256 - 32768
    x0, y0 = round(x) - 1, round(y) - 1
    h = np.vstack([np.hstack([one(x0 + i, y0 + j) for i in range(tiles)]) for j in range(tiles)])
    return h, 156543.034 * math.cos(math.radians(lat)) / n

def resample(h, cell, to):
    k = np.arange(int(h.shape[0] * cell / to)) * to / cell
    m = np.arange(int(h.shape[1] * cell / to)) * to / cell
    i, j = np.minimum(k.astype(int), h.shape[0] - 2), np.minimum(m.astype(int), h.shape[1] - 2)
    u, v = (k - i)[:, None], (m - j)[None]
    return (h[np.ix_(i, j)] * (1 - u) + h[np.ix_(i + 1, j)] * u) * (1 - v) + (h[np.ix_(i, j + 1)] * (1 - u) + h[np.ix_(i + 1, j + 1)] * u) * v

def drained(h):
    H, W = h.shape
    f, done, q, order, to = h.copy(), np.zeros(h.shape, bool), [], [], {}
    for y in range(H):
        for x in range(W):
            if y in (0, H - 1) or x in (0, W - 1) or h[y, x] <= 0:
                done[y, x] = True
                heapq.heappush(q, (f[y, x], y, x))
    while q:
        l, y, x = heapq.heappop(q)
        order.append((y, x))
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                a, b = y + dy, x + dx
                if 0 <= a < H and 0 <= b < W and not done[a, b]:
                    done[a, b] = True
                    f[a, b] = max(h[a, b], l + 1e-4)
                    heapq.heappush(q, (f[a, b], a, b))
    area = np.ones(h.shape)
    for y, x in reversed(order):
        best, at = 0, None
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                a, b = y + dy, x + dx
                if (dy or dx) and 0 <= a < H and 0 <= b < W:
                    s = (f[y, x] - f[a, b]) / math.hypot(dx, dy)
                    if s > best: best, at = s, (a, b)
        if at: area[at] += area[y, x]
    return area

def spaced(h, cell, where):
    tall = np.percentile(h[where], 99) - np.percentile(h[where], 5)
    fine = resample(h, cell, tall / 60)
    on = resample(where.astype(float), cell, tall / 60) > 0.5
    channels = on & (drained(fine) > 60)
    return on.sum() / channels.sum() / 60

def said(name, h, cell, where=None, fine=None):
    gy, gx = np.gradient(h, cell)
    s = np.degrees(np.arctan(np.hypot(gx, gy)))
    on = (s > 20) & (h > 5) if where is None else where & (s > 20)
    apart = spaced(*(fine or (h, cell, on)))
    bent = np.abs(np.gradient(np.gradient(h, cell, axis=0), cell, axis=0) + np.gradient(np.gradient(h, cell, axis=1), cell, axis=1))
    p = np.percentile(s[on], [25, 50, 75, 95])
    print(f"| {name} | {p[0]:.0f} / {p[1]:.0f} / {p[2]:.0f} / {p[3]:.0f} | {100 * np.mean(s[on] > 45):.0f}% | {100 * apart:.0f}% | {100 * bent[on].mean():.1f} |")

if __name__ == "__main__":
    print("| | slope: a quarter under / half / three quarters / 95 in 100, degrees | steeper than 45 | from gully to gully, % of the height | bends, % a metre |\n|---|---|---|---|---|")
    if "--real" in sys.argv:
        for name, at in REAL.items(): said(name, *real(*at))
    for f in [a for a in sys.argv[1:] if not a.startswith("--")]:
        was, now = (np.fromfile(f"{f}/{n}.f32", "<f4").reshape(1728, 1728) for n in ("was", "now"))
        box = np.s_[360:1180, 420:1300]
        for name, h in (("the isle today", was), ("worn " + f.split("/")[-1], now)):
            r = resample(h[box], 1.5, 9.0)
            m = resample((was != now)[box].astype(float), 1.5, 9.0) > 0.5
            said(name, r, 9.0, m, (h[box], 1.5, (was != now)[box]))
