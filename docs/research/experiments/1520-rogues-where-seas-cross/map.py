# The map of one great storm over the stormy seas (#1520): the crossing measure as a shade, the rogues as dots, from the numbers RoguesCrossedTests writes (ROGUES_MAP_OUT). python3 map.py <folder with crossing.csv and rogues.csv> <out.png>
import csv
import sys
from PIL import Image, ImageDraw

folder, out = sys.argv[1], sys.argv[2]
cells = list(csv.DictReader(open(f"{folder}/crossing.csv")))
rogues = list(csv.DictReader(open(f"{folder}/rogues.csv")))
xs = sorted({float(c["x"]) for c in cells})
zs = sorted({float(c["z"]) for c in cells})
step = xs[1] - xs[0]
px = 8
w, h = len(xs) * px, len(zs) * px
legend = 70
img = Image.new("RGB", (w, h + legend), (255, 255, 255))
d = ImageDraw.Draw(img)


def shade(share):
    t = min(1.0, share / 0.35)
    stops = [(0.0, (198, 219, 239)), (0.29, (253, 208, 162)), (0.71, (241, 105, 19)), (1.0, (127, 39, 4))]
    for (a, ca), (b, cb) in zip(stops, stops[1:]):
        if t <= b:
            u = (t - a) / (b - a)
            return tuple(int(ca[k] + (cb[k] - ca[k]) * u) for k in range(3))
    return stops[-1][1]


def at(x, z):
    return (x - xs[0] + step / 2) / step * px, h - (z - zs[0] + step / 2) / step * px


for c in cells:
    x, y = at(float(c["x"]), float(c["z"]))
    colour = shade(float(c["share"])) if c["great"] == "1" else (90, 90, 90)
    d.rectangle([x - px / 2, y - px / 2, x + px / 2 - 1, y + px / 2 - 1], fill=colour)

for r in rogues:
    x, y = at(float(r["x"]), float(r["z"]))
    if r["raised"] == "1":
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(0, 0, 0), outline=(255, 255, 255), width=2)
    else:
        d.ellipse([x - 3, y - 3, x + 3, y + 3], outline=(40, 40, 40), width=1)

for i in range(200):
    d.line([(20 + i, h + 12), (20 + i, h + 26)], fill=shade(0.35 * i / 199))
d.text((20, h + 30), "crossed share 0", fill=(0, 0, 0))
d.text((175, h + 30), "0.35+", fill=(0, 0, 0))
d.rectangle([240, h + 12, 254, h + 26], fill=(90, 90, 90))
d.text((260, h + 15), "not a great storm's sea", fill=(0, 0, 0))
d.ellipse([420, h + 12, 430, h + 22], fill=(0, 0, 0), outline=(255, 255, 255), width=2)
d.text((436, h + 12), "rogue raised", fill=(0, 0, 0))
d.ellipse([420, h + 32, 426, h + 38], outline=(40, 40, 40))
d.text((436, h + 30), "square's draw not raised", fill=(0, 0, 0))
km = 2000 / step * px
d.line([(w - 20 - km, h + 50), (w - 20, h + 50)], fill=(0, 0, 0), width=3)
d.text((w - 150, h + 54), "2 km, one rogue square", fill=(0, 0, 0))
d.text((20, h + 50), "one great storm, the rogues within 15 min of the shade's moment; north up", fill=(0, 0, 0))
img.save(out)
