# The crests in a picture of the sea taken straight down against the sea's own (F23): the power-weighted direction and length of the picture's waves near each of the swell's and the wind sea's (a 2D Fourier transform of its middle 512 pixels square, its whitest 3% clipped, each ring's median taken off as the background, within 0.6 to 1.6 times the length and 35 degrees; pure Python with Pillow) set against the slope-weighted direction and length of the drawn waves written beside it (a view's waves=1, tools/views/far/f23-crest-views.txt). python3 tools/views/far/crests.py <folder> <view>
import cmath, json, math, os, sys
from PIL import Image

N = 512


def fft(a):
    n = len(a)
    if n == 1:
        return a
    even, odd = fft(a[0::2]), fft(a[1::2])
    out = [0] * n
    for k in range(n // 2):
        t = cmath.exp(-2j * math.pi * k / n) * odd[k]
        out[k] = even[k] + t
        out[k + n // 2] = even[k] - t
    return out


def spectrum(path):
    im = Image.open(path).convert("L")
    w, h = im.size
    x0, y0 = (w - N) // 2, (h - N) // 2
    px = list(im.crop((x0, y0, x0 + N, y0 + N)).getdata())
    ranked = sorted(px)
    top = ranked[int(len(ranked) * 0.97)]
    px = [min(v, top) for v in px]
    mean = sum(px) / len(px)
    hann = [0.5 - 0.5 * math.cos(2 * math.pi * i / (N - 1)) for i in range(N)]
    rows = [fft([(px[y * N + x] - mean) * hann[x] * hann[y] for x in range(N)]) for y in range(N)]
    cols = [fft([rows[y][x] for y in range(N)]) for x in range(N)]
    return {(x, y): abs(cols[x][y]) ** 2 for x in range(N) for y in range(N)}, h


def axial_deg(dx, dz):
    return math.degrees(math.atan2(dx, dz)) % 180.0


def gap(a, b):
    d = abs(a - b) % 180.0
    return min(d, 180.0 - d)


def family(waves, pick):
    rows = [w for w in waves if pick(w)]
    sx = sy = sk = sw = 0.0
    for t, l, a, tag in rows:
        k = 2 * math.pi / l
        e = (a * k) ** 2
        th = math.radians(2 * t)
        sx += e * math.cos(th); sy += e * math.sin(th); sk += e * k; sw += e
    if sw <= 0:
        return None
    return (math.degrees(math.atan2(sy, sx)) / 2) % 180.0, 2 * math.pi / (sk / sw)


def main(folder, view):
    rec = [r for r in json.load(open(os.path.join(folder, "pictures.json"))) if r["name"] == view][0]
    waves = []
    for line in open(os.path.join(folder, view + "-waves.txt")).read().splitlines()[1:]:
        t, l, a, tag = (float(v) for v in line.split())
        waves.append((t, l, a, tag))
    spec, h = spectrum(os.path.join(folder, view + ".png"))
    metre = 2 * rec["eye"] * math.tan(math.radians(rec["fov"] / 2)) / h
    out = []
    for name, pick in (("swell", lambda w: 0.5 < w[3] < 1.5 or w[3] > 7.5), ("wind sea", lambda w: w[3] < 0.5)):
        fam = family(waves, pick)
        if fam is None:
            continue
        want_deg, want_len = fam
        rings = {}
        cells = []
        for (x, y), p in spec.items():
            fx = x if x < N // 2 else x - N
            fy = y if y < N // 2 else y - N
            r = math.hypot(fx, fy)
            if r < 1:
                continue
            rings.setdefault(int(r), []).append(p)
            cells.append((fx, fy, r, p))
        floor = {r: sorted(v)[len(v) // 2] for r, v in rings.items()}
        sx = sy = sk = sw = 0.0
        for fx, fy, r, p in cells:
            length = N * metre / r
            if not (0.6 * want_len <= length <= 1.6 * want_len):
                continue
            deg = axial_deg(fx, -fy)
            if gap(deg, want_deg) > 35:
                continue
            e = max(p - floor[int(r)], 0.0)
            th = math.radians(2 * deg)
            sx += e * math.cos(th); sy += e * math.sin(th); sk += e * 2 * math.pi / length; sw += e
        if sw <= 0:
            out.append((name, want_deg, want_len, None, None))
            continue
        out.append((name, want_deg, want_len, (math.degrees(math.atan2(sy, sx)) / 2) % 180.0, 2 * math.pi / (sk / sw)))
    for name, wd, wl, gd, gl in out:
        if gd is None:
            print(f"{view} {name}: the sea {wd:.0f} deg {wl:.1f} m; the picture: none found")
        else:
            print(f"{view} {name}: the sea {wd:.0f} deg {wl:.1f} m; the picture {gd:.0f} deg {gl:.1f} m; off by {gap(gd, wd):.1f} deg and {100 * (gl / wl - 1):+.0f}%")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
