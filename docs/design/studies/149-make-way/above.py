"""The film's walk from above: everybody's path, the clock's own thin and what they walked thick, the player's in gold, a mark where somebody showed something.
python3 above.py <paths.json> <out.png> [before|after] [metres a picture's pixel, 0.02]"""
import json, sys
from PIL import Image, ImageDraw, ImageFont

d = json.load(open(sys.argv[1]))
after = len(sys.argv) < 4 or sys.argv[3] == 'after'
s = 1 / float(sys.argv[4]) if len(sys.argv) > 4 else 50
w, h = int((d['hx'] - d['lx']) * s), int((d['hz'] - d['lz']) * s)
im = Image.new('RGB', (w, h), (236, 229, 214))
g = ImageDraw.Draw(im, 'RGBA')
P = lambda x, z: ((x - d['lx']) * s, h - (z - d['lz']) * s)
for i, j in d['shut']:
    x, y = P(d['lx'] + i * 0.2, d['lz'] + (j + 1) * 0.2)
    g.rectangle([x, y, x + 0.2 * s, y + 0.2 * s], fill=(150, 134, 124))
try:
    small, big = ImageFont.truetype('DejaVuSans.ttf', 15), ImageFont.truetype('DejaVuSans-Bold.ttf', 24)
except OSError:
    small = big = ImageFont.load_default(15)
loaded, stands, walks, child = (150, 78, 40), (110, 110, 120), (40, 92, 150), (30, 140, 110)
near = lambda x, z: min((x - p[0]) ** 2 + (z - p[1]) ** 2 for p in d['player'][::10]) < 81
told = {1: 'glance', 2: 'nod', 3: 'greets', 4: 'looks back', 5: 'hand on the child', 6: 'looks up', 7: 'lifts a lamp', 8: '"mind!"', 9: 'runs round'}
for i, path in enumerate(d['paths']):
    if not path or not any(near(q[1], q[2]) for q in path[::5]):
        continue
    who = d['who'][i]
    c = child if 'Child' in who else loaded if 'Loaded' in who else walks if 'Walker' in who else stands
    own = [P(q[3], q[4]) for q in path]
    went = [P(q[1], q[2]) for q in path] if after else own
    if after:
        g.line(own, fill=c + (90,), width=2)
    g.line(went, fill=c + (230,), width=5 if after else 4)
    for q in path[::20]:
        x, y = P(q[1], q[2]) if after else P(q[3], q[4])
        g.ellipse([x - 5, y - 5, x + 5, y + 5], fill=c)
    x, y = went[0]
    r = 0.22 * s
    g.ellipse([x - r, y - r, x + r, y + r], fill=c + (120,), outline=c)
    g.text((x + r, y - r), str(i), fill=(60, 50, 45), font=small)
    if after:
        was = 0
        for q in path:
            if q[5] and q[5] != was:
                x, y = P(q[1], q[2])
                g.text((x + 6, y + 6), f"{told[int(q[5])]} {q[0]:.0f}s", fill=(150, 20, 60), font=small)
            was = q[5]
g.line([P(*p) for p in d['player']], fill=(226, 160, 20, 255), width=7)
for k, p in enumerate(d['player'][::20]):
    x, y = P(*p)
    g.ellipse([x - 7, y - 7, x + 7, y + 7], fill=(226, 160, 20), outline=(90, 60, 0))
    g.text((x + 8, y - 20), f'{2 * k}s', fill=(90, 60, 0), font=small)
g.text((14, 10), 'After: they make way' if after else "Before: the clock's ways, through you", fill=(50, 40, 40), font=big)
im.save(sys.argv[2])
