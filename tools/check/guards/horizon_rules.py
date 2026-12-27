# The horizon's rules as sums over a picture (T54, T58; tools/check/guards/horizon-rules.mjs judges them), in plain Python with Pillow alone so the Mac's python3 runs it. Every sum is made on the picture at 640x360, the horizon where the camera puts it (pictures.json's rows), a near thing's outline masked out. Never black: by day, dusk and dawn the share of the pixels from the line to 3 degrees under it darker than a tenth of the haze above them on their own bearing; at night darker than a third of the night sea round them (or the sky above, the brighter). Never untextured: the largest patch of sea, from 0.3 to 10 degrees under the line (the whole picture with no horizon in it), with no variation in any direction (the largest second difference in its 3x3 under half a level), in square degrees, a patch too dark to hold texture (under 10 of 255) apart. No blank block: how high a block of one flat colour stands on the line (the mean across the width, in degrees), its colour level across and changing by under half a level a row and under 4 of 255 in all (F24: a band with a slight slope is still a block); a run is not a block where the sky over it runs on from it with no edge, no step of 4 of 255 from one row to the next for 1.5 degrees over its top in the median of nine columns (T71: a star or a small cloud over a night storm's glow is not an edge), and the sky is there to see and not clipped white (where the picture shows under 2 degrees of sky over the line, what is there is judged, B427) (T66: the night's smooth glow down to the line), nor by day where it darkens softly up into a cloud's grey base, no two rows holding three quarters of the change over its top and nothing there brighter (#1518: the bright haze under a far bank or a far storm; a block ends at an edge, and a dull band has brighter sky over it, F24), nor with the sun low (dusk, dawn) where it does so gently, no row falling by 12 of 255 or by half the whole change (the plain dusk sky under small clouds, a dawn's glow fading into the overcast; a slab's top falls faster; one of nearly the glow's own brightness is not told from it), never from under the sea. The sea meets the haze: on each bearing where the haze and the sea differ, how far under the line the sea begins (the 80th percentile, degrees), how thick a band under the line is paler or darker than both (the median, degrees), and how much brighter the sea just under the line is than the haze just over it (the median, of 255). The same with a near thing: the worst 3x3 patch of the difference with and without the thing, from its outline out to 12 pixels and within 3 degrees of the line, and the median difference everywhere else. measure writes every picture's numbers; tamper paints the review's faults on a clean picture; heat draws where a rule found its fault.
import json
import math
import os
import sys
from multiprocessing import Pool

from PIL import Image, ImageDraw

W, H = 640, 360
DAY_SUN, NIGHT_SUN = 0.2, -0.2
BAND_DEGREES = 3.0
BLACK_FROM = 0.2
BLACK_OF_HAZE = 0.1
BLACK_OF_NIGHT_SEA = 1 / 3
TEXTURE_STEP = 0.5
SEA_FROM, SEA_TO = 0.3, 10.0
TOO_DARK = 10.0
CLIPPED = 245.0
SEA_BLUE = 4
FLAT_STEP = 0.5
BLOCK_START = 0.5
BLOCK_UP = 8.0
BLOCK_ALLOWED = 0.5
BLOCK_DRIFT = 4.0
BLOCK_SKY = 1.5
BLOCK_EDGE = 4.0
BLOCK_ACROSS = 4
BLOCK_HARD = 0.75
BLOCK_LOW_STEP = 12.0
BLOCK_LOW_SHARE = 0.5
SUN_OVER_LINE = 6.0
SUN_GLOW = 12.0
STEP_LEAST = 10.0
OFF_BY = 10.0
GAP_SHARE = 0.8
RING_TO = 12
SUN_NEAR_LINE = 15.0
SMOOTH = 4


def regime(sun):
    return "day" if sun > DAY_SUN else "night" if sun < NIGHT_SUN else "low"


def small(path):
    im = Image.open(path).convert("RGB")
    return im if im.size == (W, H) else im.resize((W, H), Image.BOX)


def luma(im):
    r, g, b = im.split()
    return [0.2126 * x + 0.7152 * y + 0.0722 * z for x, y, z in zip(r.getdata(), g.getdata(), b.getdata())]


def line_at(rows, x, w, h):
    left, mid, right = rows
    t = x / max(w - 1, 1)
    share = left + (mid - left) * (t / 0.5) if t <= 0.5 else mid + (right - mid) * ((t - 0.5) / 0.5)
    return share * h


def thing(path):
    im = Image.open(path).convert("RGB")
    solid = Image.new("L", im.size)
    solid.putdata([0 if r > 200 and g < 60 and b > 200 else 255 for r, g, b in im.getdata()])
    if solid.size != (W, H):
        solid = solid.resize((W, H), Image.BOX)
    return bytearray(1 if v > 4 else 0 for v in solid.getdata())


def grown(mask, n):
    m = bytearray(mask)
    for _ in range(n):
        o = bytearray(m)
        for i in range(W * H):
            if m[i]:
                x = i % W
                if x > 0: o[i - 1] = 1
                if x < W - 1: o[i + 1] = 1
                if i >= W: o[i - W] = 1
                if i < W * H - W: o[i + W] = 1
        m = o
    return m


def median(v):
    s = sorted(v)
    return s[len(s) // 2] if s else None


def share_of(v, q):
    s = sorted(v)
    return s[min(len(s) - 1, int(len(s) * q))] if s else None


def mean(v):
    return sum(v) / len(v) if v else None


def smooth(vals, k=SMOOTH):
    out = []
    for x in range(len(vals)):
        s = [v for v in vals[max(0, x - k):x + k + 1] if v is not None]
        out.append(sum(s) / len(s) if s else None)
    return out


class Picture:
    def __init__(self, path, rows, fov, outline=None, sun_at=None, nosea=None, land_same=3.0):
        im = small(path)
        self.sun_at = sun_at
        self.p = luma(im)
        self.bluish = [b - r for r, g, b in im.getdata()]
        self.d = H / fov
        self.rows = rows
        self.ys = [line_at(rows, x, W, H) for x in range(W)]
        self.seen = any(0.0 <= v <= 1.0 for v in rows)
        self.mask = grown(thing(outline), 1) if outline else bytearray(W * H)
        self.land = bytearray(W * H)
        self.seen_land = bytearray(W * H)
        if nosea and os.path.exists(nosea):
            bare = luma(small(nosea))
            hazes = [v for v in self.haze() if v is not None]
            haze = median(hazes) if hazes else None
            for x in range(W):
                for y in range(max(int(math.ceil(self.ys[x])), 0), H):
                    i = y * W + x
                    if abs(self.p[i] - bare[i]) <= land_same:
                        self.land[i] = 1
                        if haze is not None and abs(bare[i] - haze) > STEP_LEAST:
                            self.seen_land[i] = 1

    def rows_of(self, x, lo, hi):
        a, b = int(math.floor(self.ys[x] + lo * self.d)), int(math.ceil(self.ys[x] + hi * self.d))
        return range(max(a, 0), min(b, H))

    def column(self, x, lo, hi):
        return [self.p[y * W + x] for y in self.rows_of(x, lo, hi) if not self.mask[y * W + x]]

    def haze(self):
        return smooth([mean(self.column(x, -1.5, -0.5)) for x in range(W)])

    def sea(self):
        return smooth([median(self.column(x, 3.0, 5.0)) for x in range(W)])


def black(pic, sun, haze):
    night = regime(sun) == "night"
    round_it = median([pic.p[y * W + x] for x in range(W) for y in range(max(int(pic.ys[x] + BAND_DEGREES * pic.d), 0), H) if not pic.mask[y * W + x] and not pic.land[y * W + x]]) if night else None
    dark = n = 0
    pixels = []
    for x in range(W):
        if haze[x] is None: continue
        ref = (round_it or 0.0) * BLACK_OF_NIGHT_SEA if night else haze[x] * BLACK_OF_HAZE
        for y in pic.rows_of(x, BLACK_FROM, BAND_DEGREES):
            i = y * W + x
            if pic.mask[i] or pic.land[i]: continue
            n += 1
            if pic.p[i] < ref:
                dark += 1
                pixels.append(i)
    return {"share": dark / n if n else 0.0, "night_sea": round_it, "pixels": pixels}


def texture(p):
    lap = [0.0] * (W * H)
    for y in range(1, H - 1):
        r = y * W
        for x in range(1, W - 1):
            i = r + x
            v = p[i] - (p[i - 1] + p[i + 1] + p[i - W] + p[i + W]) * 0.25
            lap[i] = v if v >= 0 else -v
    tex = [1e9] * (W * H)
    for y in range(2, H - 2):
        r = y * W
        for x in range(2, W - 2):
            i = r + x
            tex[i] = max(lap[i - W - 1], lap[i - W], lap[i - W + 1], lap[i - 1], lap[i], lap[i + 1], lap[i + W - 1], lap[i + W], lap[i + W + 1])
    return tex


def patches(flag):
    seen = bytearray(W * H)
    for s in range(W * H):
        if not flag[s] or seen[s]: continue
        seen[s] = 1
        stack, part = [s], []
        while stack:
            i = stack.pop()
            part.append(i)
            x = i % W
            for j in (i - 1 if x > 0 else -1, i + 1 if x < W - 1 else -1, i - W, i + W):
                if 0 <= j < W * H and flag[j] and not seen[j]:
                    seen[j] = 1
                    stack.append(j)
        yield part


def into_the_sun(pic):
    if not pic.sun_at or not 0.0 <= pic.sun_at[0] <= 1.0:
        return False
    x = min(int(pic.sun_at[0] * W), W - 1)
    return abs(pic.ys[x] - pic.sun_at[1] * H) / pic.d <= SUN_NEAR_LINE


def far_band_excused(pic, sun, far_band):
    return far_band and pic.seen and (regime(sun) == "night" or into_the_sun(pic))


def under_line_at(eye, world_km, metres):
    radius = world_km * 1000.0
    dip = math.acos(radius / (radius + eye)) if radius > 0 else 0.0
    bend = metres / (2.0 * radius) if radius > 0 else 0.0
    return math.degrees(math.atan(eye / metres + bend) - dip)


def far_band_to(far_band, eye, world_km, sun=-1.0):
    past = far_band[2] if len(far_band) > 2 and regime(sun) != "night" else far_band[1]
    return max(far_band[0], under_line_at(eye, world_km, past)) if eye > 0 else far_band[0]


def untextured(pic, sun=1.0, far_band=None, eye=0.0, world_km=0.0):
    tex = texture(pic.p)
    region = bytearray(W * H)
    sea_from = max(SEA_FROM, far_band_to(far_band, eye, world_km, sun)) if far_band_excused(pic, sun, far_band) else SEA_FROM
    for x in range(W):
        rng = pic.rows_of(x, sea_from, SEA_TO) if pic.seen else range(H)
        for y in rng:
            i = y * W + x
            if not pic.mask[i] and not pic.seen_land[i] and tex[i] < TEXTURE_STEP and pic.p[i] < CLIPPED and (pic.seen or pic.bluish[i] >= SEA_BLUE):
                region[i] = 1
    best = {"lit": [], "dark": []}
    for part in patches(region):
        kind = "dark" if mean([pic.p[i] for i in part]) < TOO_DARK else "lit"
        if len(part) > len(best[kind]):
            best[kind] = part
    area = lambda part: len(part) / (pic.d * pic.d)
    return {"lit": area(best["lit"]), "dark": area(best["dark"]), "pixels": best["lit"] if area(best["lit"]) >= area(best["dark"]) / 50 else best["dark"]}


def sun_glow(pic):
    if not pic.sun_at:
        return None
    sx, sy = pic.sun_at[0] * W, pic.sun_at[1] * H
    if not 0 <= sx < W:
        return None
    over = (line_at(pic.rows, sx, W, H) - sy) / pic.d
    return sx if -1.0 <= over <= SUN_OVER_LINE else None


def over_the_top(pic, x, top, n):
    def across(y):
        v = sorted(pic.p[y * W + c] for c in range(max(0, x - BLOCK_ACROSS), min(W, x + BLOCK_ACROSS + 1)) if not pic.mask[y * W + c])
        return v[len(v) // 2] if v else pic.p[y * W + x]
    return [across(y) for y in range(top, top - n - 1, -1)]


def cloud_over_it(pic, x, top):
    n = int(round(BLOCK_SKY * pic.d))
    if top - n < 0:
        return False
    col = over_the_top(pic, x, top, n)
    most = col[0] - min(col)
    return most >= BLOCK_EDGE and max(col) - col[0] < BLOCK_EDGE and max(abs(col[k + 2] - col[k]) for k in range(n - 1)) < BLOCK_HARD * most


def softly_over_it(pic, x, top):
    col = over_the_top(pic, x, top, int(round(BLOCK_SKY * pic.d)))
    step = max(a - b for a, b in zip(col, col[1:]))
    return step < BLOCK_LOW_STEP and step < BLOCK_LOW_SHARE * (col[0] - min(col))


def excused_by_cloud(pic, x, top, sun):
    when = regime(sun)
    return when != "night" and cloud_over_it(pic, x, top) and (when == "day" or softly_over_it(pic, x, top))


def sky_runs_on(pic, x, top):
    n = int(round(BLOCK_SKY * pic.d))
    if top - n < 0:
        if pic.ys[x] / pic.d >= BLOCK_ALLOWED + BLOCK_SKY:
            return False
        n = top
        if n < 1:
            return True
    col = over_the_top(pic, x, top, n)
    return all(abs(col[k] - col[k + 1]) < BLOCK_EDGE for k in range(n))


def block(pic, under=0.0, sun=0.0):
    p = pic.p
    heights, pixels = [], []
    glow = sun_glow(pic)
    for x in range(1, W - 1):
        y = int(math.floor(pic.ys[x]))
        top = int(pic.ys[x] - BLOCK_UP * pic.d)
        start = int(pic.ys[x] - BLOCK_START * pic.d)
        run, first, last = [], None, None
        while y > max(top, 1):
            i = y * W + x
            v = p[i]
            level = not pic.mask[i] and (abs(v - p[i - 1]) < FLAT_STEP or abs(v - p[i + 1]) < FLAT_STEP)
            if first is None:
                if level and abs(v - p[i - W]) < FLAT_STEP:
                    first = last = v
                    run.append(i)
                elif y < start:
                    break
            elif level and abs(v - last) < FLAT_STEP and abs(v - first) < BLOCK_DRIFT:
                run.append(i)
                last = v
            else:
                break
            y -= 1
        if first is not None and first < TOO_DARK:
            run = []
        if first is not None and first >= CLIPPED and glow is not None and abs(x - glow) <= SUN_GLOW * pic.d:
            run = []
        if run and under <= 0 and first < CLIPPED and sky_runs_on(pic, x, min(i // W for i in run)):
            run = []
        if run and under <= 0 and first < CLIPPED and excused_by_cloud(pic, x, min(i // W for i in run), sun):
            run = []
        heights.append(max(0.0, len(run) / pic.d - BLOCK_ALLOWED))
        pixels.extend(run)
    return {"height": mean(heights), "pixels": pixels}


def meets(pic, haze, sea):
    gaps, offs, brighter = [], [], []
    for x in range(W):
        h_ = haze[x]
        under = mean(pic.column(x, 0.5, 1.5))
        if h_ is not None and under is not None:
            brighter.append(under - h_)
        s_ = sea[x]
        if h_ is None or s_ is None or abs(h_ - s_) < STEP_LEAST: continue
        prof = []
        for y in pic.rows_of(x, 0.0, BAND_DEGREES):
            if y < pic.ys[x]: continue
            vs = [pic.p[y * W + xx] for xx in range(max(0, x - 2), min(W, x + 3)) if not pic.mask[y * W + xx]]
            prof.append(sum(vs) / len(vs) if vs else None)
        if h_ > s_:
            gap = len(prof)
            for j, q in enumerate(prof):
                if q is not None and abs(q - s_) <= abs(q - h_):
                    gap = j
                    break
            gaps.append(gap / pic.d)
        run = most = 0
        for q in prof:
            if q is not None and (q > max(h_, s_) + OFF_BY or q < min(h_, s_) - OFF_BY):
                run += 1
                most = max(most, run)
            else:
                run = 0
        offs.append(most / pic.d)
    judged = len(offs) >= W * 0.2
    return {
        "gap": share_of(gaps, GAP_SHARE) if len(gaps) >= W * 0.2 else None,
        "off": median(offs) if judged else None,
        "brighter": median(brighter) if brighter else None,
        "bearings": len(offs),
    }


def near(with_path, without_path, outline_path, rows, fov):
    pa, pb = luma(small(with_path)), luma(small(without_path))
    solid = thing(outline_path)
    reach = [None] * (W * H)
    frontier = [i for i in range(W * H) if solid[i]]
    for i in frontier:
        reach[i] = 0
    d = 0
    while frontier and d < RING_TO:
        d += 1
        nxt = []
        for i in frontier:
            x = i % W
            for j in (i - 1 if x > 0 else -1, i + 1 if x < W - 1 else -1, i - W, i + W):
                if 0 <= j < W * H and reach[j] is None:
                    reach[j] = d
                    nxt.append(j)
        frontier = nxt
    diff = [abs(a - b) for a, b in zip(pa, pb)]
    per = H / fov
    worst, at = 0.0, None
    for x in range(1, W - 1):
        y0 = line_at(rows, x, W, H)
        for y in range(max(int(y0 - BAND_DEGREES * per), 1), min(int(y0 + BAND_DEGREES * per), H - 1)):
            i = y * W + x
            if not reach[i]: continue
            around = [diff[j] for j in (i - W - 1, i - W, i - W + 1, i - 1, i, i + 1, i + W - 1, i + W, i + W + 1) if not solid[j]]
            v = sum(around) / len(around)
            if v > worst:
                worst, at = v, i
    rest = [diff[i] for i in range(W * H) if reach[i] is None]
    ringed = any(reach[i] for i in range(W * H))
    return {"ring": worst if ringed else None, "at": at, "everywhere": median(rest) if rest else 0.0}


def measure_one(it):
    pic = Picture(it["file"], it["rows"], it["fov"], it.get("outline"), it.get("sunAt"), it.get("nosea"), it.get("landSame", 3.0))
    r = {"name": it["name"], "view": it["view"], "seen": pic.seen, "regime": regime(it["sun"])}
    u = untextured(pic, it["sun"], it.get("farBand"), it.get("eye") or 0.0, it.get("world") or 0.0)
    r["farBandExcused"] = bool(far_band_excused(pic, it["sun"], it.get("farBand")))
    r["flat"] = {"lit": u["lit"], "dark": u["dark"]}
    if pic.seen:
        haze, sea = pic.haze(), pic.sea()
        b = black(pic, it["sun"], haze)
        r["black"] = {"share": b["share"], "night_sea": b["night_sea"]}
        r["block"] = block(pic, it.get("under") or 0.0, it["sun"])["height"]
        r["meets"] = meets(pic, haze, sea)
    if it.get("without") and it.get("outline"):
        n = near(it["file"], it["without"], it["outline"], it["rows"], it["fov"])
        r["near"] = {"ring": n["ring"], "everywhere": n["everywhere"]}
    return r


def measure(items, workers=None):
    if len(items) < 3:
        return [measure_one(it) for it in items]
    with Pool(workers or max(1, min(os.cpu_count() or 1, 12))) as pool:
        return pool.map(measure_one, items, chunksize=1)


def review_faults(im, rec):
    w, h = im.size
    d = h / rec["fov"]
    y = line_at(rec["rows"], w / 2, w, h)
    out = {}

    def drawn(fn):
        a = im.copy()
        fn(a, ImageDraw.Draw(a))
        return a

    out["A"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, int(y + 3.2 * d)], fill=(4, 5, 6)))
    out["A2"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, int(y + 6 * d)], fill=(4, 5, 6)))
    out["A3"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, h], fill=(4, 5, 6)))
    out["B"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, int(y + 1.2 * d)], fill=(150, 155, 160)))

    def gradient(a, dr):
        for yy in range(int(y), h):
            t = min(1, (yy - y) / (h - y))
            v = int(200 - 120 * t)
            dr.line([(0, yy), (w, yy)], fill=(v, v + 3, v + 6))
    out["C"] = drawn(gradient)

    def wave(lo, hi, colour):
        def f(a, dr):
            for x in range(int(w * lo), int(w * hi)):
                mid = y + 0.2 * d + 0.5 * d * math.sin(x * 1280 / w / 9.0)
                dr.line([(x, mid - 0.5 * d), (x, mid + 0.5 * d)], fill=colour)
        return f
    out["D"] = drawn(wave(0.48, 0.52, (6, 8, 10)))
    out["F"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, int(y + 1.4 * d)], fill=(255, 255, 255)))

    def sky_down(a, dr):
        strip = im.crop((0, int(y - 0.9 * d) - 1, w, int(y) - 1))
        a.paste(strip.transpose(Image.FLIP_TOP_BOTTOM), (0, int(y)))
    out["H"] = drawn(sky_down)

    def smear(a, dr):
        row = im.crop((0, int(y) - 2, w, int(y) - 1))
        for yy in range(int(y), int(y + 1.4 * d)):
            a.paste(row, (0, yy))
    out["H2"] = drawn(smear)

    def quarter(a, dr):
        a.paste(im.crop((0, int(y - 3 * d), w // 4, int(y))), (0, int(y)))
    out["I"] = drawn(quarter)
    out["S1"] = drawn(wave(0.3, 0.6, (0, 0, 0)))

    def slab(tall, grey=70, at=0.29):
        return lambda a, dr: dr.rectangle([int(at * w), int(y - tall * d), int(at * w) + w // 4, int(y)], fill=(grey, grey, grey + 3))
    out["L"] = drawn(slab(3))
    out["M"] = drawn(slab(1.5))
    out["G1"] = drawn(slab(3, 30, 0.7))
    out["G2"] = drawn(slab(1.5, 50))
    out["G3"] = drawn(slab(1.5, 70, 0.7))

    def beside_sun(a, dr):
        sx = rec["sunAt"][0] * w if rec.get("sunAt") else w / 2
        right = min(w, int(sx - 20 * d))
        left = max(0, right - w // 4)
        if right > left:
            dr.rectangle([left, int(y - 3 * d), right, int(y)], fill=(200, 200, 200))
    out["J"] = drawn(beside_sun)

    def on_the_glow(a, dr):
        colour = im.getpixel((w // 2, int(y) - 1))
        dr.rectangle([w // 3, int(y - 3 * d), w // 3 + w // 4, int(y)], fill=colour)
    out["K"] = drawn(on_the_glow)
    out["N1"] = drawn(lambda a, dr: dr.rectangle([0, int(y), w, int(y + 10 * d)], fill=(44, 46, 48)))
    out["N2"] = drawn(lambda a, dr: dr.rectangle([0, int(y - 3 * d), w, int(y + 10 * d)], fill=(0, 0, 0)))
    return out


def near_faults(im, outline_path):
    w, h = im.size
    solid = Image.open(outline_path).convert("RGB").resize((w, h), Image.NEAREST)
    mask = [not (r > 200 and g < 60 and b > 200) for r, g, b in solid.getdata()]
    reach = max(1, round(3 * w / 1280))
    halo = im.copy()
    px = halo.load()
    for yy in range(1, h - 1):
        for x in range(reach, w - reach):
            i = yy * w + x
            if not mask[i] and any(mask[i + k] for k in range(-reach, reach + 1) if k):
                r, g, b = px[x, yy]
                px[x, yy] = (min(255, r + 90), min(255, g + 90), min(255, b + 90))
    return {"E": halo, "G": Image.eval(im, lambda v: max(0, v - 40))}


FAULTS = {
    "A": ("hz-1200-fair", "a black band from the line to 3.2 degrees under it, full width"),
    "A2": ("hz-1200-fair", "a black band from the line to 6 degrees under it"),
    "A3": ("hz-1200-fair", "the whole sea black"),
    "B": ("hz-1200-fair", "a flat grey band 1.2 degrees thick under the line"),
    "C": ("hz-1200-fair", "the whole sea a smooth gradient with no texture"),
    "D": ("hz-1200-fair", "a small black wave on the line"),
    "F": ("hz-1200-fair", "a white band 1.4 degrees under the line"),
    "H": ("hz-1200-fair", "the sky repeated 0.9 degrees under the line"),
    "H2": ("hz-1200-fair", "the line's row smeared 1.4 degrees down"),
    "I": ("hz-1200-fair", "a block of sky 3 degrees tall under the line over a quarter of the width"),
    "S1": ("hz-1754-fair", "a black wave across the line at sunset"),
    "J": ("hz-0618-fog", "a blank block 3 degrees tall on the line over a quarter of the width, 20 degrees from the sun in the dawn fog"),
    "K": ("f24-hz-0000-fair", "a blank block 3 degrees tall on the night's line over a quarter of the width, the colour of the glow just over the line"),
    "L": ("n1226-hz-1812-east", "a grey slab 3 degrees tall on the line under the clouds of a clear dusk, over a quarter of the width"),
    "M": ("n1226-hz-0530-grey", "a grey slab 1.5 degrees tall in the red glow of a grey dawn, over a quarter of the width"),
    "G1": ("n1226-hz-0530-grey", "a known gap: a dark grey slab 3 degrees tall under the overcast of a grey dawn"),
    "G2": ("n1226-hz-0530-grey", "a known gap: a slab 1.5 degrees tall of the dawn glow's own brightness"),
    "G3": ("n1226-hz-0530-grey", "a known gap: a grey slab 1.5 degrees tall to the side of the dawn's glow"),
    "N1": ("hz-0000-fair", "a night sea of flat grey 46 under a sky of 7"),
    "N2": ("hz-0000-fair", "a black void from 3 degrees over the line to 10 under it at night"),
    "E": ("near-figure-noon-1", "a halo 3 pixels wide and 90 brighter all round the figure"),
    "G": ("near-figure-noon-1", "the picture with the figure 40 darker everywhere"),
}


def tamper(folder, out):
    recs = {p["name"]: p for p in json.load(open(os.path.join(folder, "pictures.json"), encoding="utf8"))}
    os.makedirs(out, exist_ok=True)
    items = []
    made = {}
    for base in sorted({b for b, _ in FAULTS.values()}):
        rec = recs[base]
        im = Image.open(os.path.join(folder, rec["file"])).convert("RGB")
        made.setdefault(base, {}).update(review_faults(im, rec) if not rec.get("outline") else near_faults(im, os.path.join(folder, rec["outline"])))
    for k, (base, what) in FAULTS.items():
        rec = dict(recs[base])
        f = os.path.join(out, f"tamper-{k}.png")
        made[base][k].save(f)
        items.append({**rec, "name": f"tamper-{k}", "view": f"tamper-{k}", "what": what, "base": base, "file": f,
                      "without": os.path.join(folder, rec["without"]) if rec.get("without") else None,
                      "outline": os.path.join(folder, rec["outline"]) if rec.get("outline") else None})
    return items


def heat(item, rule, out):
    pic = Picture(item["file"], item["rows"], item["fov"], item.get("outline"), item.get("sunAt"), item.get("nosea"), item.get("landSame", 3.0))
    over = Image.new("RGB", (W, H), (0, 0, 0))
    put = lambda i, c: over.putpixel((i % W, i // W), c)
    if rule == "flat":
        for i in untextured(pic, item["sun"], item.get("farBand"), item.get("eye") or 0.0, item.get("world") or 0.0)["pixels"]: put(i, (255, 0, 0))
    elif rule == "block" and pic.seen:
        for i in block(pic, item.get("under") or 0.0, item["sun"])["pixels"]: put(i, (255, 0, 255))
    elif rule == "black" and pic.seen:
        for i in black(pic, item["sun"], pic.haze())["pixels"]: put(i, (255, 0, 0))
    elif rule == "haze" and pic.seen:
        for x in range(W):
            for y in pic.rows_of(x, 0.0, 1.5):
                over.putpixel((x, y), (0, 160, 255))
    elif rule == "near" and item.get("without"):
        pa, pb = luma(small(item["file"])), luma(small(item["without"]))
        for i in range(W * H):
            v = min(255, int(abs(pa[i] - pb[i]) * 8))
            if v: put(i, (v, 0, 0))
    for x in range(0, W, 4):
        yy = line_at(item["rows"], x, W, H)
        if 0 <= yy < H:
            over.putpixel((x, int(yy)), (255, 255, 0))
    Image.blend(small(item["file"]), over, 0.45).save(out, quality=85)


if __name__ == "__main__":
    what = sys.argv[1]
    if what == "measure":
        items = json.load(open(sys.argv[2], encoding="utf8"))
        json.dump(measure(items), open(sys.argv[3], "w", encoding="utf8"), indent=1)
    elif what == "tamper":
        json.dump(tamper(sys.argv[2], sys.argv[3]), open(sys.argv[4], "w", encoding="utf8"), indent=1)
    elif what == "heat":
        heat(json.loads(open(sys.argv[2], encoding="utf8").read()), sys.argv[3], sys.argv[4])
