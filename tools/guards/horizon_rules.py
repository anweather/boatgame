# The horizon's four rules as sums over a picture (T54, tools/guards/horizon-rules.mjs), in plain Python with Pillow alone so the Mac's python3 runs it: never black (by day, the share of the pixels within 3 degrees of the horizon darker than a third of the haze just above it and than half the sea's own middle brightness under the line: a black shape, not a sea dark against a bright sky), never flat (the largest patch with no change from one row to the next in the band from 2 degrees over the horizon to 10 under it, or anywhere in a picture with no horizon in it, as a share of the picture), the sea meets the haze (by day, how much of the step from the haze above the line to the sea 3 to 5 degrees under it has not yet come 0.5 to 1.5 degrees under it: a gap of sky-coloured smear between the line and the drawn sea; at night, how much brighter the sea is than the sky above it), and the same with a near thing (how much the horizon round the thing's outline differs with it and without it, the worst pixels and not the mean, less the same far from it). measure writes the numbers of every picture in a list; tamper makes the three faults painted on a clean picture; heat draws where a rule found its fault.
import json
import math
import sys

from PIL import Image, ImageDraw

W, H = 640, 360
BAND_DEGREES = 3.0
FLAT_OVER = 2.0
FLAT_STEP = 0.5
FLAT_DARK = 24.0
FLAT_UNDER = 10.0
RING_FROM, RING_TO = 2, 12
GAP_LEAST = 20.0


def luma(im):
    r, g, b = im.split()
    return [0.2126 * x + 0.7152 * y + 0.0722 * z for x, y, z in zip(r.getdata(), g.getdata(), b.getdata())]


def small(path):
    return Image.open(path).convert("RGB").resize((W, H), Image.BOX)


def line_at(rows, x, w, h):
    left, mid, right = rows
    t = x / max(w - 1, 1)
    share = left + (mid - left) * (t / 0.5) if t <= 0.5 else mid + (right - mid) * ((t - 0.5) / 0.5)
    return share * h


def per_degree(fov, h):
    return h / fov


def band_rows(rows, x, w, h, fov, lo, hi):
    y = line_at(rows, x, w, h)
    d = per_degree(fov, h)
    return int(math.floor(y + lo * d)), int(math.ceil(y + hi * d))


def black(px, rows, fov):
    def values(lo, hi):
        v = []
        for x in range(W):
            a, b = band_rows(rows, x, W, H, fov, lo, hi)
            v.extend(px[y * W + x] for y in range(max(a, 0), min(b, H)))
        return v
    above, sea = values(-1.5, -0.5), sorted(values(0.5, BAND_DEGREES))
    if not above or not sea:
        return None
    haze = sum(above) / len(above)
    under = min(haze / 3.0, sea[len(sea) // 2] / 2.0)
    band = values(-BAND_DEGREES, BAND_DEGREES)
    dark = sum(1 for p in band if p < under)
    return {"share": dark / len(band) if band else 0.0, "haze": haze, "under": under}


def flat_patch(px, rows, mask, fov):
    flat = bytearray(W * H)
    over, under = FLAT_OVER * per_degree(fov, H), FLAT_UNDER * per_degree(fov, H)
    seen_line = any(0.0 <= v <= 1.0 for v in rows)
    for x in range(W):
        y0 = line_at(rows, x, W, H)
        top, bottom = (max(1, int(y0 - over)), min(H - 1, int(y0 + under))) if seen_line else (1, H - 1)
        for y in range(top, bottom):
            i = y * W + x
            p = px[i]
            if FLAT_DARK < p and abs(px[i + W] - p) < FLAT_STEP and abs(p - px[i - W]) < FLAT_STEP and not (mask and mask[i]):
                flat[i] = 1
    best = []
    seen = bytearray(W * H)
    for start in range(W * H):
        if not flat[start] or seen[start]:
            continue
        seen[start] = 1
        stack, part = [start], []
        while stack:
            i = stack.pop()
            part.append(i)
            x = i % W
            for j in (i - 1 if x > 0 else -1, i + 1 if x < W - 1 else -1, i - W, i + W):
                if 0 <= j < W * H and flat[j] and not seen[j]:
                    seen[j] = 1
                    stack.append(j)
        if len(part) > len(best):
            best = part
    return best


def never_flat(px, rows, mask, fov):
    part = flat_patch(px, rows, mask, fov)
    return {"share": len(part) / (W * H), "pixels": part}


def meets(px, rows, fov):
    def mean(lo, hi):
        s = n = 0
        for x in range(W):
            a, b = band_rows(rows, x, W, H, fov, lo, hi)
            for y in range(max(a, 0), min(b, H)):
                s += px[y * W + x]
                n += 1
        return s / n if n else None
    above, below, far = mean(-1.5, -0.5), mean(0.5, 1.5), mean(3.0, 5.0)
    if above is None or below is None:
        return None
    r = {"above": above, "below": below, "step": abs(above - below), "brighter": below - above}
    if far is not None:
        total = abs(above - far)
        r["far"] = far
        r["gap"] = (total - abs(above - below)) / max(total, GAP_LEAST)
    return r


def outline_mask(path, w, h):
    im = Image.open(path).convert("RGB").resize((w, h), Image.NEAREST)
    return [not (r > 200 and g < 60 and b > 200) for r, g, b in im.getdata()]


def near(with_path, without_path, outline_path, rows, fov):
    a = Image.open(with_path).convert("RGB")
    w, h = a.size
    pa, pb = luma(a), luma(Image.open(without_path).convert("RGB"))
    thing = outline_mask(outline_path, w, h)
    reach = [None] * (w * h)
    frontier = [i for i in range(w * h) if thing[i]]
    for i in frontier:
        reach[i] = 0
    d = 0
    while frontier and d < 60:
        d += 1
        nxt = []
        for i in frontier:
            x, y = i % w, i // w
            for j in ((i - 1) if x > 0 else None, (i + 1) if x < w - 1 else None, (i - w) if y > 0 else None, (i + w) if y < h - 1 else None):
                if j is not None and reach[j] is None:
                    reach[j] = d
                    nxt.append(j)
        frontier = nxt
    ring, far = [], []
    scale = w / W
    for x in range(w):
        lo, hi = band_rows(rows, x, w, h, fov, -BAND_DEGREES, BAND_DEGREES)
        for y in range(max(lo, 0), min(hi, h)):
            i = y * w + x
            r = reach[i]
            if r is not None and RING_FROM * scale <= r <= RING_TO * scale:
                ring.append(abs(pa[i] - pb[i]))
            elif r is None:
                far.append(abs(pa[i] - pb[i]))
    if not ring:
        return None

    def p99(v):
        s = sorted(v)
        return s[min(len(s) - 1, int(len(s) * 0.99))] if s else 0.0
    return {"ring": p99(ring), "far": p99(far), "value": max(0.0, p99(ring) - p99(far)), "pixels": len(ring), "worst": max(ring)}


def mask_small(path):
    return outline_mask(path, W, H) if path else None


def measure(items):
    out = []
    for it in items:
        im = small(it["file"])
        px = luma(im)
        rows, fov = it["rows"], it["fov"]
        r = {"name": it["name"], "view": it["view"]}
        visible = any(0.0 <= v <= 1.0 for v in rows)
        r["seen"] = visible
        if visible:
            r["black"] = black(px, rows, fov)
            r["meets"] = meets(px, rows, fov)
        f = never_flat(px, rows, mask_small(it.get("outline")), fov)
        r["flat"] = f["share"]
        if it.get("without") and it.get("outline"):
            r["near"] = near(it["file"], it["without"], it["outline"], rows, fov)
        out.append(r)
    return out


def tamper(src, outline, folder, rows, fov):
    import os
    im = Image.open(src).convert("RGB")
    w, h = im.size
    d = per_degree(fov, h)
    y = line_at(rows, w / 2, w, h)
    wave = im.copy()
    dr = ImageDraw.Draw(wave)
    for x in range(int(w * 0.3), int(w * 0.6)):
        mid = y + 0.2 * d + 0.5 * d * math.sin(x / 9.0)
        dr.line([(x, mid - 0.5 * d), (x, mid + 0.5 * d)], fill=(6, 8, 10))
    wave.save(os.path.join(folder, "tamper-black.png"))
    band = im.copy()
    ImageDraw.Draw(band).rectangle([0, int(y + 0.5 * d), w, int(y + 2.5 * d)], fill=(128, 132, 136))
    band.save(os.path.join(folder, "tamper-flat.png"))
    smear = im.copy()
    if outline:
        thing = outline_mask(outline, w, h)
        xs = [i % w for i in range(w * h) if thing[i] and abs(i // w - y) < 2 * d]
        if xs:
            x0 = min(max(xs) + 6, w - 8)
            row = int(y - 2 * d)
            for dx in range(6):
                c = tuple(min(255, v + 40) for v in im.getpixel((x0 + dx, row)))
                for yy in range(row, int(y + 2 * d)):
                    smear.putpixel((x0 + dx, yy), c)
    smear.save(os.path.join(folder, "tamper-near.png"))


def heat(item, result, rule, out):
    im = small(item["file"])
    px = luma(im)
    rows, fov = item["rows"], item["fov"]
    over = Image.new("RGB", (W, H), (0, 0, 0))
    dr = ImageDraw.Draw(over)
    if rule == "flat":
        for i in never_flat(px, rows, mask_small(item.get("outline")), fov)["pixels"]:
            over.putpixel((i % W, i // W), (255, 0, 0))
    elif rule == "black" and result.get("black"):
        under = result["black"]["under"]
        for x in range(W):
            a, b = band_rows(rows, x, W, H, fov, -BAND_DEGREES, BAND_DEGREES)
            for y in range(max(a, 0), min(b, H)):
                if px[y * W + x] < under:
                    over.putpixel((x, y), (255, 0, 0))
    elif rule == "near" and item.get("without"):
        a, b = small(item["file"]), small(item["without"])
        pa, pb = luma(a), luma(b)
        for i in range(W * H):
            v = min(255, int(abs(pa[i] - pb[i]) * 8))
            if v:
                over.putpixel((i % W, i // W), (v, 0, 0))
    for x in range(0, W, 4):
        yy = line_at(rows, x, W, H)
        if 0 <= yy < H:
            over.putpixel((x, int(yy)), (255, 255, 0))
    Image.blend(im, over, 0.45).save(out, quality=85)


if __name__ == "__main__":
    what = sys.argv[1]
    if what == "measure":
        items = json.load(open(sys.argv[2], encoding="utf8"))
        json.dump(measure(items), open(sys.argv[3], "w", encoding="utf8"), indent=1)
    elif what == "tamper":
        tamper(sys.argv[2], sys.argv[3] if sys.argv[3] != "-" else None, sys.argv[4], json.loads(sys.argv[5]), float(sys.argv[6]))
    elif what == "heat":
        item, result = json.loads(open(sys.argv[2], encoding="utf8").read()), json.loads(open(sys.argv[3], encoding="utf8").read())
        heat(item, result, sys.argv[4], sys.argv[5])
