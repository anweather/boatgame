# The sea bench's comparison: the sea part of our picture against a kept one, by the golden views' own sums (tools/check/golden.py: CIE76 colour difference a pixel on a picture 320 wide softened a little), from a row down and without the boxes that hold an island or a person, for the whole, the far and the near sea, each side's mean colour, its lightness and how much of it is white; with a picture of the kept, ours and where they differ.
import json
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "../check"))
import golden

ours, kept, out, top, boxes = sys.argv[1], sys.argv[2], sys.argv[3], float(sys.argv[4]), json.loads(sys.argv[5])
a, b = golden.small(kept), golden.small(ours)
if a.size != b.size:
    b = b.resize(a.size)
la, lb = golden.lab(a), golden.lab(b)
w, h = a.size
apart = [math.dist(p, q) for p, q in zip(la, lb)]


def left_out(i, j):
    return i / h < top or any(l <= j / w <= r and t <= i / h <= u for l, t, r, u in boxes)


def told(cells):
    d = [apart[c] for c in cells]
    side = lambda lab: {
        "colour": [round(sum(lab[c][k] for c in cells) / len(cells), 1) for k in range(3)],
        "spread": golden.spread([lab[c][0] for c in cells])[1],
        "white": round(sum(lab[c][0] > 70 for c in cells) / len(cells), 4),
    }
    return {"mean": round(sum(d) / len(d), 2), "p95": round(golden.percentile(d, 95), 2), "kept": side(la), "ours": side(lb)}


sea = [i * w + j for i in range(h) for j in range(w) if not left_out(i, j)]
middle = (top + 1) / 2 * h
found = {"sea": told(sea), "far": told([c for c in sea if c // w < middle]), "near": told([c for c in sea if c // w >= middle])}
seen = set(sea)
heat = Image.new("L", (w, h))
heat.putdata([int(min(apart[c] * 12, 255)) if c in seen else 0 for c in range(w * h)])
grey = b.convert("L").point(lambda x: x // 3)
trio = Image.new("RGB", (w * 3 + 8, h + 18), (20, 20, 20))
wide = [Image.open(p).convert("RGB").resize((w, h), Image.LANCZOS) for p in (kept, ours)] + [Image.merge("RGB", (heat, grey, grey))]
names = ["kept (Unity)", "ours (no Unity)", "where the sea differs: %.1f a pixel" % found["sea"]["mean"]]
draw = ImageDraw.Draw(trio)
for i, (im, name) in enumerate(zip(wide, names)):
    trio.paste(im, (i * (w + 4), 18))
    draw.text((i * (w + 4) + 4, 3), name, fill=(230, 230, 230))
trio.save(out, quality=85, optimize=True)
print(json.dumps(found))
