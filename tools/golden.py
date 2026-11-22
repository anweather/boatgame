# The golden views' pictures (T43, tools/golden.mjs): jpg makes the small JPEGs of a take; compare sets each taken view beside its approved one region by region (the sky, the horizon's band, the sea or ground below it, and the near thing's box) as a perceptual difference (CIE76 delta E in Lab, on a picture 320 wide softened a little), with a picture of the approved, the taken and where they differ; sheet lays a folder's views out on one contact sheet with their names.
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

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


def lab(im):
    rgb = np.asarray(im, dtype=np.float64) / 255.0
    lin = np.where(rgb <= 0.04045, rgb / 12.92, ((rgb + 0.055) / 1.055) ** 2.4)
    m = np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]])
    xyz = lin @ m.T / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], axis=-1)


def small(path):
    im = Image.open(path).convert("RGB")
    im = im.resize((SMALL, round(im.height * SMALL / im.width)), Image.LANCZOS)
    return im.filter(ImageFilter.GaussianBlur(0.8))


def regions(h, w, horizon, near):
    rows = np.arange(h)[:, None] / h
    cols = np.arange(w)[None, :] / w
    out = {}
    near_mask = np.zeros((h, w), bool)
    if near:
        l, t, r, b = near
        near_mask = (cols >= l) & (cols <= r) & (rows >= t) & (rows <= b)
        out["near"] = near_mask
    band = 0.05
    if horizon is not None and -band < horizon < 1 + band:
        out["sky"] = (rows < horizon - band) & ~near_mask
        out["horizon"] = (rows >= horizon - band) & (rows <= horizon + band) & ~near_mask
        out["below"] = (rows > horizon + band) & ~near_mask
    else:
        out["all"] = ~near_mask
    return {k: np.broadcast_to(v, (h, w)) for k, v in out.items() if np.broadcast_to(v, (h, w)).any()}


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
        de = np.sqrt(((lab(a) - lab(b)) ** 2).sum(-1))
        h, w = de.shape
        found = {}
        for k, mask in regions(h, w, v.get("horizon"), v.get("near")).items():
            d = de[mask]
            found[k] = {"mean": round(float(d.mean()), 2), "p95": round(float(np.percentile(d, 95)), 2)}
        heat = Image.fromarray(np.clip(de * 12, 0, 255).astype(np.uint8))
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


if __name__ == "__main__":
    what = sys.argv[1]
    if what == "jpg":
        jpg(sys.argv[2])
    elif what == "compare":
        compare(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5])
    elif what == "sheet":
        sheet(sys.argv[2], sys.argv[3], sys.argv[4] if len(sys.argv) > 4 else "")
