# The drawing from above of a breathing shower and the wind round it (#1722): python3 above.py <the json of `E1722 above`> <out.png>.
import json, math, sys
from PIL import Image, ImageDraw, ImageFont
d = json.load(open(sys.argv[1]))
W, F, M = 1200, 2, 0.095
im = Image.new('RGB', (W * F, W * F), (222, 232, 232))
g = ImageDraw.Draw(im)
def font(n):
    try: return ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', n * F)
    except OSError: return ImageFont.load_default(n * F)
way = d['way']
turn = math.atan2(way[1], way[0])
def at(x, z):
    a, b = x * math.cos(-turn) - z * math.sin(-turn), x * math.sin(-turn) + z * math.cos(-turn)
    return ((W * 0.42 + a * M) * F, (W * 0.5 - b * M) * F)
def ease(a, b, x):
    t = max(0, min(1, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)
def edge(k):
    c = math.cos(k - turn)
    return d['radius'] + d['lead'] * (1 + (ease(-0.2, 0.5, c) - 1) * d['moves'])
ring = [at(edge(k) * math.cos(k), edge(k) * math.sin(k)) for k in [i * math.pi / 90 for i in range(180)]]
g.polygon(ring, fill=(196, 214, 222))
g.line(ring + ring[:1], fill=(28, 52, 74), width=6 * F)
c, r = at(0, 0), d['radius'] * M * F
g.ellipse((c[0] - r, c[1] - r, c[0] + r, c[1] + r), fill=(120, 134, 150))
for x, z, u, v in d['arrows']:
    a, speed = at(x, z), math.hypot(u, v)
    if not (20 * F < a[0] < (W - 20) * F and 90 * F < a[1] < (W - 90) * F): continue
    b = at(x + u * 42, z + v * 42)
    colour = (176, 52, 40) if speed > 8.5 else (52, 104, 170) if speed < 3.5 else (60, 66, 70)
    g.line((a, b), fill=colour, width=3 * F)
    t = math.atan2(b[1] - a[1], b[0] - a[0])
    g.polygon([b] + [(b[0] - 9 * F * math.cos(t + s), b[1] - 9 * F * math.sin(t + s)) for s in (0.5, -0.5)], fill=colour)
def say(x, y, text, n=22, colour=(20, 30, 40)): g.text((x * F, y * F), text, font=font(n), fill=colour)
say(30, 22, 'A shower from above, 300 s after its first drop, going to the right', 26)
say(30, 58, 'red: more than 8.5 m/s    blue: less than 3.5 m/s    dark line: the edge of the cold wind on the water', 18)
g.text((c[0] - 26 * F, c[1] - 12 * F), 'rain', font=font(22), fill=(255, 255, 255))
g.line((40 * F, (W - 40) * F, (40 + 1000 * M) * F, (W - 40) * F), fill=(20, 30, 40), width=4 * F)
say(40 + 1000 * M + 12, W - 54, '1 km', 20)
im.resize((W, W), Image.LANCZOS).save(sys.argv[2])
