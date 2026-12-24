# The golden views' pictures (T43, tools/check/golden.mjs): jpg makes the small JPEGs of a take; compare sets each taken view beside its approved one region by region (the sky, the horizon's band, the sea or ground below it, and the near thing's box) as a perceptual difference (CIE76 delta E in Lab, and each region's lightness, its mean and spread, approved and taken, for the rails check (T159), in plain Python with Pillow alone so it runs on the Mac's python3 too (T48), on a picture 320 wide softened a little), with a picture of the approved, the taken and where they differ; sheet lays a folder's views out on one contact sheet with their names; pairs lays each view at a release tag beside it now (T159).
import json
import math
import os
import sys

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageStat

WIDTH = 640
SMALL = 320


def jpg(folder):
    for name in sorted(os.listdir(folder)):
        if not name.endswith(".png"):
            continue
        src = os.path.join(folder, name)
        im = Image.open(src).convert("RGB")
        im = im.resize((WIDTH, round(im.height * WIDTH / im.width)), Image.LANCZOS)
        im.save(src[:-4] + ".jpg", quality=85, optimize=True)
        os.remove(src)


def linear(c):
    c = c / 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


LINEAR = [linear(c) for c in range(256)]
WHITE = (0.95047, 1.0, 1.08883)
M = ((0.4124, 0.3576, 0.1805), (0.2126, 0.7152, 0.0722), (0.0193, 0.1192, 0.9505))


def lab_f(t):
    return t ** (1.0 / 3.0) if t > 0.008856 else 7.787 * t + 16 / 116


def lab(im):
    out = []
    data = im.tobytes()
    for k in range(0, len(data), 3):
        lr, lg, lb = LINEAR[data[k]], LINEAR[data[k + 1]], LINEAR[data[k + 2]]
        fx, fy, fz = (lab_f((m[0] * lr + m[1] * lg + m[2] * lb) / w) for m, w in zip(M, WHITE))
        out.append((116 * fy - 16, 500 * (fx - fy), 200 * (fy - fz)))
    return out


def small(path):
    im = Image.open(path).convert("RGB")
    im = im.resize((SMALL, round(im.height * SMALL / im.width)), Image.LANCZOS)
    return im.filter(ImageFilter.GaussianBlur(0.8))


def regions(h, w, horizon, near):
    def near_at(i, j):
        if not near:
            return False
        l, t, r, b = near
        return l <= j / w <= r and t <= i / h <= b

    band = 0.05
    if horizon is not None and -band < horizon < 1 + band:
        def which(i):
            row = i / h
            return "sky" if row < horizon - band else "below" if row > horizon + band else "horizon"
    else:
        def which(i):
            return "all"
    out = {}
    for i in range(h):
        for j in range(w):
            k = "near" if near_at(i, j) else which(i)
            out.setdefault(k, []).append(i * w + j)
    order = ["near", "sky", "horizon", "below", "all"]
    return {k: out[k] for k in order if k in out}


def fine(path, size=None):
    im = Image.open(path).convert("L")
    if im.size != (size or im.size):
        im = im.resize(size, Image.LANCZOS)
    return ImageChops.difference(im, im.filter(ImageFilter.GaussianBlur(2)))


def fineness(detail, cells, w, h):
    mask = bytearray(w * h)
    for c in cells:
        mask[c] = 255
    whole = Image.frombytes("L", (w, h), bytes(mask)).resize(detail.size, Image.NEAREST)
    return round(ImageStat.Stat(detail, whole).mean[0], 3)


def percentile(values, q):
    v = sorted(values)
    at = (len(v) - 1) * q / 100.0
    lo = math.floor(at)
    hi = min(lo + 1, len(v) - 1)
    return v[lo] + (v[hi] - v[lo]) * (at - lo)


def spread(values):
    m = sum(values) / len(values)
    return [round(m, 2), round(math.sqrt(sum((x - m) ** 2 for x in values) / len(values)), 2)]


def compare(taken, golden, out, views_json):
    views = json.load(open(views_json, encoding="utf8"))
    os.makedirs(out, exist_ok=True)
    results = []
    for v in views:
        name = v["name"]
        a_path = os.path.join(golden, name + ".jpg")
        b_path = os.path.join(taken, name + ".jpg")
        if not os.path.exists(a_path) or not os.path.exists(b_path):
            results.append({"name": name, "missing": "golden" if not os.path.exists(a_path) else "taken"})
            continue
        a, b = small(a_path), small(b_path)
        if a.size != b.size:
            b = b.resize(a.size)
        la, lb = lab(a), lab(b)
        de = [math.sqrt((p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2 + (p[2] - q[2]) ** 2) for p, q in zip(la, lb)]
        w, h = a.size
        fa = fine(a_path)
        fb = fine(b_path, fa.size)
        found = {}
        for k, cells in regions(h, w, v.get("horizon"), v.get("near")).items():
            d = [de[c] for c in cells]
            found[k] = {"mean": round(sum(d) / len(d), 2), "p95": round(percentile(d, 95), 2), "light": [spread([la[c][0] for c in cells]), spread([lb[c][0] for c in cells])],
                        "fine": [fineness(fa, cells, w, h), fineness(fb, cells, w, h)]}
        heat = Image.new("L", (w, h))
        heat.putdata([int(min(max(x * 12, 0), 255)) for x in de])
        grey = b.convert("L").point(lambda x: x // 3)
        heat = Image.merge("RGB", (heat, grey, grey))
        trio = Image.new("RGB", (w * 3 + 8, h + 18), (20, 20, 20))
        for i, im in enumerate([a, b, heat]):
            trio.paste(im, (i * (w + 4), 18))
        d = ImageDraw.Draw(trio)
        for i, t in enumerate(["approved", "taken", "where they differ"]):
            d.text((i * (w + 4) + 4, 3), t, fill=(230, 230, 230))
        trio.save(os.path.join(out, name + "-compare.jpg"), quality=85)
        results.append({"name": name, "regions": found})
    print(json.dumps(results))


def sheet(folder, out, title):
    names = sorted(n for n in os.listdir(folder) if n.endswith(".jpg") and not n.endswith("-compare.jpg"))
    cols = 4
    tw = 400
    ims = [Image.open(os.path.join(folder, n)).convert("RGB") for n in names]
    th = max(round(im.height * tw / im.width) for im in ims) if ims else 180
    rows = (len(ims) + cols - 1) // cols
    page = Image.new("RGB", (cols * (tw + 6) + 6, rows * (th + 22) + 30), (24, 24, 24))
    d = ImageDraw.Draw(page)
    d.text((8, 8), title, fill=(240, 240, 240))
    for i, (n, im) in enumerate(zip(names, ims)):
        x, y = 6 + (i % cols) * (tw + 6), 30 + (i // cols) * (th + 22)
        page.paste(im.resize((tw, round(im.height * tw / im.width)), Image.LANCZOS), (x, y + 16))
        d.text((x + 2, y + 2), n[:-4], fill=(230, 230, 230))
    page.save(out, quality=88)


def pairs(listing, out, title):
    rows = json.load(open(listing, encoding="utf8"))
    tw, th = 320, 180
    page = Image.new("RGB", (2 * (2 * tw + 12) + 18, ((len(rows) + 1) // 2) * (th + 22) + 30), (24, 24, 24))
    d = ImageDraw.Draw(page)
    d.text((8, 8), title + "   (each: at the tag | now)", fill=(240, 240, 240))
    for i, r in enumerate(rows):
        x, y = 6 + (i % 2) * (2 * tw + 18), 30 + (i // 2) * (th + 22)
        d.text((x + 2, y + 2), r["name"], fill=(230, 230, 230))
        for k, which in enumerate(["then", "now"]):
            if r.get(which):
                im = Image.open(r[which]).convert("RGB")
                page.paste(im.resize((tw, th), Image.LANCZOS), (x + k * (tw + 4), y + 16))
            else:
                d.text((x + k * (tw + 4) + 8, y + 16 + th // 2), "not a golden view then", fill=(200, 160, 120))
    page.save(out, quality=88)


if __name__ == "__main__":
    what = sys.argv[1]
    if what == "jpg":
        jpg(sys.argv[2])
    elif what == "compare":
        compare(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5])
    elif what == "pairs":
        pairs(sys.argv[2], sys.argv[3], sys.argv[4])
    elif what == "sheet":
        sheet(sys.argv[2], sys.argv[3], sys.argv[4] if len(sys.argv) > 4 else "")
