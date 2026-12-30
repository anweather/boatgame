"""Painted by functions: cherry blossom, fallen petals, bamboo leaves, koi, rice, the two crests, banners and curtains.
   python pictures.py OUT_DIR"""
import math, os, random, sys
from PIL import Image, ImageDraw


def paint(size=512, over=3, seed=4):
    r = random.Random(seed); n = size * over; a = Image.new("RGBA", (n, n), (236, 158, 184, 0)); d = ImageDraw.Draw(a); mid = n / 2
    edge = [r.uniform(.72, .97) for _ in range(9)]; rim = lambda t: (lambda k, f: edge[k % 9] * (1 - f) + edge[(k + 1) % 9] * f)(int(t / math.tau * 9), t / math.tau * 9 % 1)
    for _ in range(9):                                                                # twigs behind the flowers
        t = r.uniform(0, math.tau); q = rim(t) * mid * .9; d.line([(mid, mid), (mid + q * .5 * math.cos(t + .2), mid + q * .5 * math.sin(t + .2)), (mid + q * math.cos(t), mid + q * math.sin(t))], fill=(74, 50, 46, 255), width=over * 4)
    spots = []
    for _ in range(420): t = r.uniform(0, math.tau); q = math.sqrt(r.random()) * rim(t) * (mid - 24 * over); spots.append((q, t))
    for k, (q, t) in enumerate(sorted(spots, key=lambda s: r.random())):
        x, y = mid + q * math.cos(t), mid + q * math.sin(t); s = r.uniform(12, 21) * over; turn = r.uniform(0, math.tau); squash = r.uniform(.6, 1.); deep = k < 150       # the first ones lie underneath: darker
        c = r.choice([(232, 146, 178), (238, 158, 188), (226, 134, 168)] if deep else [(255, 196, 216), (252, 178, 204), (255, 214, 228), (248, 164, 194)])
        for i in range(5):
            u = turn + i * math.tau / 5; px, py = x + math.cos(u) * s * .55, y + math.sin(u) * s * .55 * squash; e = s * .43; d.ellipse((px - e, py - e * (.6 + .4 * squash), px + e, py + e * (.6 + .4 * squash)), fill=(*[max(0, v - r.randrange(14)) for v in c], 255))
        e = s * .17; d.ellipse((x - e, y - e, x + e, y + e), fill=(206, 96, 132, 255))
    a = a.resize((size, size), Image.LANCZOS); solid = a.getchannel("A").point(lambda v: 255 if v > 110 else 0); back = Image.new("RGB", a.size, (236, 158, 184)); back.paste(a.convert("RGB"), mask=solid); back.putalpha(solid); return back


def loose(size=512, over=3, seed=7):
    """Single petals lying about, thinner towards the edge."""
    r = random.Random(seed); n = size * over; a = Image.new("L", (n, n), 0); c = Image.new("RGB", (n, n), (246, 184, 206)); d, e = ImageDraw.Draw(a), ImageDraw.Draw(c)
    for _ in range(330):
        q, t, u = r.random() ** .8 * n * .46, r.uniform(0, math.tau), r.uniform(0, math.tau); x, y, s, w = n / 2 + q * math.cos(t), n / 2 + q * math.sin(t), r.uniform(7, 12) * over, r.uniform(.45, .8)
        p = [(x + s * math.cos(k) * math.cos(u) - s * w * math.sin(k) * math.sin(u), y + s * math.cos(k) * math.sin(u) + s * w * math.sin(k) * math.cos(u)) for k in (i * math.tau / 14 for i in range(14))]; d.polygon(p, fill=255); e.polygon(p, fill=r.choice([(255, 206, 222), (250, 188, 210), (242, 170, 196)]))
    c = c.resize((size, size), Image.LANCZOS); c.putalpha(a.resize((size, size), Image.LANCZOS).point(lambda v: 255 if v > 110 else 0)); return c


def leaves(size=512, over=3, seed=11):
    """A spray of bamboo: thin twigs with long pointed leaves that hang a little."""
    r = random.Random(seed); n = size * over; a = Image.new("RGBA", (n, n), (92, 124, 56, 0)); d = ImageDraw.Draw(a); mid = n / 2
    for k in range(15):
        t = r.uniform(0, math.tau); far = r.uniform(.45, .8) * mid; x1, y1 = mid + far * math.cos(t), mid + far * math.sin(t); d.line((mid, mid, x1, y1), fill=(104, 112, 58, 255), width=over * 3)
        for i in range(8):
            f = r.uniform(.25, 1.); x, y = mid + (x1 - mid) * f, mid + (y1 - mid) * f; u = t + r.uniform(-.95, .95); s = r.uniform(62, 104) * over; w = s * r.uniform(.075, .11); c, q = math.cos(u), math.sin(u); s = min(s, mid * .97 - math.hypot(x - mid, y - mid)); p = [(0, 0), (s * .25, w), (s * .55, w * .8), (s, 0), (s * .55, -w * .8), (s * .25, -w)]
            if s > 20 * over: d.polygon([(x + a1 * c - b * q, y + a1 * q + b * c) for a1, b in p], fill=(*r.choice([(96, 134, 52), (118, 154, 66), (78, 112, 46), (138, 166, 78)]), 255)); d.line((x, y, x + s * .9 * c, y + s * .9 * q), fill=(160, 180, 104, 255), width=over)
    a = a.resize((size, size), Image.LANCZOS); solid = a.getchannel("A").point(lambda v: 255 if v > 110 else 0); back = Image.new("RGB", a.size, (92, 124, 56)); back.paste(a.convert("RGB"), mask=solid); back.putalpha(solid); return back


def koi(base, patch, size=512, over=2, seed=5):
    """One koi from above, head to the right: a bent body with patches, fins and a forked tail."""
    r = random.Random(seed); n = size * over; a = Image.new("RGBA", (n, n), (*base, 0)); d = ImageDraw.Draw(a); mid = n / 2; line = [(n * (.1 + .8 * i / 40), mid + n * .035 * math.sin(i / 40 * 5)) for i in range(41)]; wide = lambda u: n * .105 * math.sin(math.pi * min(1, max(0, (u - .16) / .84)) ** .62) ** .8 + n * .012
    fin = tuple(min(255, c + 12) for c in base); x, y = line[7]
    for s in (-1, 1):
        d.polygon([(x, y), (n * .02, y + s * n * .13), (n * .07, y + s * n * .03)], fill=(*fin, 255)); px, py = line[27]; d.polygon([(px, py + s * n * .07), (px - n * .1, py + s * n * .2), (px - n * .13, py + s * n * .13)], fill=(*fin, 255)); px, py = line[17]; d.polygon([(px, py + s * n * .05), (px - n * .07, py + s * n * .13), (px - n * .08, py + s * n * .08)], fill=(*fin, 255))
    d.polygon([(x, y - wide(u)) for (x, y), u in zip(line, (i / 40 for i in range(41)))] + [(x, y + wide(u)) for (x, y), u in list(zip(line, (i / 40 for i in range(41))))[::-1]], fill=(*base, 255)); body = a.getchannel("A").copy()
    for u, s, e in ((.86, 0, .062), (.62, -.35, .085), (.58, .3, .07), (.38, .1, .065), (.24, 0, .035)):
        x, y = line[int(u * 40)]; y += s * n * .07
        for _ in range(9): q = e * n * r.uniform(.45, .8); c, w = x + r.uniform(-.5, .5) * e * n, y + r.uniform(-.4, .4) * e * n; d.ellipse((c - q, w - q * .8, c + q, w + q * .8), fill=(*patch, 255))
    x, y = line[37]
    for s in (-1, 1): d.ellipse((x - n * .012, y + s * n * .035 - n * .012, x + n * .012, y + s * n * .035 + n * .012), fill=(24, 20, 20, 255))
    a.putalpha(body); a = a.resize((size, size), Image.LANCZOS); solid = a.getchannel("A").point(lambda v: 255 if v > 110 else 0); back = Image.new("RGB", a.size, base); back.paste(a.convert("RGB"), mask=solid); back.putalpha(solid); return back


def rice(size=512, over=2, seed=9):
    """A row of young rice plants seen from the side, standing on the lower edge of the picture."""
    r = random.Random(seed); n = size * over; a = Image.new("RGBA", (n, n), (120, 160, 60, 0)); d = ImageDraw.Draw(a)
    for k in range(7):
        x0 = n * (k + .5) / 7
        for _ in range(24):
            lean, h, w = r.uniform(-.5, .5), n * r.uniform(.55, .96), n * r.uniform(.004, .008); p = [(x0 + r.uniform(-1, 1) * n * .012 + lean * n * .16 * v * v, n - h * v) for v in (i / 8 for i in range(9))]; c = r.choice([(128, 172, 58), (156, 190, 78), (104, 146, 46), (178, 196, 92)])
            d.polygon([(x - w * (1 - i / 8.5), y) for i, (x, y) in enumerate(p)] + [(x + w * (1 - i / 8.5), y) for i, (x, y) in list(enumerate(p))[::-1]], fill=(*c, 255))
    a = a.resize((size, size), Image.LANCZOS); solid = a.getchannel("A").point(lambda v: 255 if v > 100 else 0); back = Image.new("RGB", a.size, (120, 160, 60)); back.paste(a.convert("RGB"), mask=solid); back.putalpha(solid); return back


RED, BLUE, CREAM, GOLD = (182, 26, 34), (24, 66, 168), (244, 238, 222), (224, 176, 66)


def crest(d, x, y, s, team, ink):
    """Our own two crests: a five-petalled cherry blossom for red, three rolling waves for blue."""
    d.ellipse((x - s, y - s, x + s, y + s), outline=ink, width=max(2, int(s * .11)))
    if team == "red":
        for i in range(5):
            t = -math.pi / 2 + i * math.tau / 5; c, k = math.cos(t), math.sin(t); p = [(.1, 0), (.34, .26), (.62, .27), (.78, .1), (.68, 0), (.78, -.1), (.62, -.27), (.34, -.26)]; d.polygon([(x + s * (u * c - v * k), y + s * (u * k + v * c)) for u, v in p], fill=ink)
    else:
        for a, b in ((-.36, .22), (.36, .22), (0, -.3)):
            for r, f in ((.4, ink), (.29, None), (.2, ink), (.1, None)): q = (x + s * (a - r), y + s * (b - r), x + s * (a + r), y + s * (b + r)); d.pieslice(q, 180, 360, fill=f or (BLUE if ink == CREAM else CREAM))


def cloth(kind, team, size=512, over=2):
    """banner: tall, with the crest and stripes (stretched on the card); maku: a curtain in broad stripes; plain: one colour with a little weave; gold."""
    r = random.Random(3); n = size * over; base = {"red": RED, "blue": BLUE, "gold": GOLD}[team]; a = Image.new("RGB", (n, n), base); d = ImageDraw.Draw(a)
    if kind == "banner":                                                              # the card is about 3.6 times as tall as wide: round things are drawn flat here
        b = Image.new("RGB", (n, int(n * 3.4)), base); e = ImageDraw.Draw(b); m = n / 2; h = b.height; e.rectangle((0, 0, n, h * .035), fill=GOLD); e.rectangle((0, h * .965, n, h), fill=GOLD); crest(e, m, h * .2, n * .37, team, CREAM)
        for y0, y1 in ((.4, .43), (.45, .465), (.84, .87)): e.rectangle((0, h * y0, n, h * y1), fill=CREAM)
        for y in (.57, .73): crest(e, m, h * y, n * .19, team, CREAM)
        a = b.resize((n, n), Image.LANCZOS)
    if kind == "maku":
        for i in range(5): d.rectangle((n * i / 5, 0, n * (i + .5) / 5, n), fill=CREAM)
        d.rectangle((0, 0, n, n * .1), fill=GOLD); b = Image.new("RGB", (n, int(n * .55)), 0); q = Image.new("L", b.size, 0); w = n * .23; ImageDraw.Draw(q).ellipse((n / 2 - w * 1.12, b.height / 2 - w * 1.12, n / 2 + w * 1.12, b.height / 2 + w * 1.12), fill=255); e = ImageDraw.Draw(b); e.rectangle((0, 0, *b.size), fill=base); crest(e, n / 2, b.height / 2, w, team, CREAM); a.paste(b.resize((n, n)), mask=q.resize((n, n)))
    a = a.resize((size, size), Image.LANCZOS); p = a.load()
    for y in range(size):
        for x in range(size): g = r.uniform(.94, 1.03) * (1 if kind != "gold" else .9 + .16 * math.sin(x * .05 + math.sin(y * .03) * 2)); p[x, y] = tuple(min(255, int(c * g)) for c in p[x, y])
    a.putalpha(255); return a


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    for name, make in (("blossom", paint), ("petals", loose), ("bamboo", leaves), ("rice", rice), ("gold", lambda: cloth("gold", "gold")), ("koi-red", lambda: koi((250, 238, 226), (240, 84, 22))), ("koi-gold", lambda: koi((255, 168, 60), (250, 120, 20), seed=8)), *((f"{k}-{t}", lambda k=k, t=t: cloth(k, t)) for k in ("banner", "maku") for t in ("red", "blue"))): make().save(os.path.join(out, name + ".png"))
