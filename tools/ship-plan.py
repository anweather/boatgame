# The ship's plan drawn from its numbers (B260): builds core/Sailing, asks `sailing.dll plan` for ShipPlan as JSON and draws her side, her top, her midship section and each level's floor (the lower deck; the main deck with the stern room and the cabin; the wheel deck and the fore deck) to a PNG. python tools/ship-plan.py [out.png] (default docs/backlog/pictures/B260/ship-plan.png)
import json, math, os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(root, 'docs', 'backlog', 'pictures', 'B260', 'ship-plan.png')
project = os.path.join(root, 'core', 'Sailing', 'Sailing.csproj')
subprocess.run(['dotnet', 'build', project, '-c', 'Release', '-nologo', '-v', 'q'], check=True, stdout=subprocess.DEVNULL)
dll = os.path.join(root, 'core', 'Sailing', 'bin', 'Release', 'net8.0', 'sailing.dll')
p = json.loads(subprocess.run(['dotnet', dll, 'plan'], check=True, capture_output=True, text=True).stdout)


def font(size):
    for name in ('arial.ttf', 'DejaVuSans.ttf', '/System/Library/Fonts/Supplemental/Arial.ttf'):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


small, label, big = font(14), font(18), font(28)
PAPER, INK, HULL, DECK, WATER, SEA, WOOD, SAIL, ROPE, BLOCK, PLACE, STAIR, RED = (
    (247, 244, 236), (40, 36, 32), (74, 52, 38), (196, 170, 128), (120, 170, 210), (205, 225, 240),
    (110, 80, 55), (236, 228, 205), (150, 120, 80), (170, 160, 150), (40, 120, 60), (200, 120, 40), (190, 50, 40))
S = 42
W, H = 2100, 3700
img = Image.new('RGB', (W, H), PAPER)
g = ImageDraw.Draw(img)
stations = p['stations']


def half_at(st, y):
    if y >= st['top']:
        return st['half']
    best = 0.0
    for yy, hw in st['widths']:
        if yy <= y:
            best = hw
    return best


def inside(z, y):
    st = min(stations, key=lambda s: abs(s['z'] - z))
    return max(0.0, half_at(st, y) - p['wall'])


def text(xy, s, f=small, fill=INK, anchor='la'):
    g.text(xy, s, font=f, fill=fill, anchor=anchor)


class View:
    def __init__(self, ox, oy, sx=S, sy=S):
        self.ox, self.oy, self.sx, self.sy = ox, oy, sx, sy

    def __call__(self, a, b):
        return (self.ox + a * self.sx, self.oy - b * self.sy)

    def line(self, pts, fill=INK, width=2):
        g.line([self(a, b) for a, b in pts], fill=fill, width=width)

    def poly(self, pts, fill=None, outline=INK, width=2):
        g.polygon([self(a, b) for a, b in pts], fill=fill, outline=outline, width=width)

    def rect(self, a0, b0, a1, b1, fill=None, outline=INK, width=2):
        x0, y0 = self(a0, b0)
        x1, y1 = self(a1, b1)
        g.rectangle([min(x0, x1), min(y0, y1), max(x0, x1), max(y0, y1)], fill=fill, outline=outline, width=width)

    def dot(self, a, b, r=4, fill=INK, outline=None):
        x, y = self(a, b)
        g.ellipse([x - r, y - r, x + r, y + r], fill=fill, outline=outline)

    def circle(self, a, b, radius, fill=None, outline=INK, width=2):
        x, y = self(a, b)
        r = radius * self.sx
        g.ellipse([x - r, y - r, x + r, y + r], fill=fill, outline=outline, width=width)


def figure(v, z, y, fill=INK):
    h = p['tall']
    v.line([(z, y), (z, y + h * 0.5)], fill=fill, width=3)
    v.line([(z, y + h * 0.5), (z, y + h * 0.82)], fill=fill, width=4)
    v.circle(z, y + h * 0.91, 0.1, fill=fill, outline=fill)


text((40, 24), "The ship's plan (B260): a pirate-ship hull of three levels, drawn from ShipPlan's numbers", big)
text((40, 62), f"{p['length']:.0f} m long, {p['beam']:.0f} m wide, {p['depth']:.1f} m from gunwale to bottom and a {p['keel']:.1f} m keel; draws {p['draft']:.1f} m; "
     f"{p['mass'] / 1000:.0f} t with its centre of weight {p['centre']:.2f} m from the gunwale's middle; {p['sailArea']:.0f} m2 of square sail on three masts. "
     f"A figure is {p['tall']} m tall. Heights are from the gunwale's middle, lengths from midships (+ forward).", small)

side = View(660, 960)
z0, z1 = p['stern'], p['bow']
side.rect(-20, p['waterline'], 32, -7, fill=SEA, outline=SEA)
top = [(s['z'], s['top']) for s in stations]
bottom = [(s['z'], s['bottom']) for s in stations]
side.poly(top + bottom[::-1], fill=HULL, outline=INK)
kl = p['length'] * 0.5 * p['keelLength']
side.poly([(-kl, -p['depth'] * 0.9), (kl, -p['depth'] * 0.9), (kl * 0.75, -p['depth'] - p['keel']), (-kl * 0.75, -p['depth'] - p['keel'])], fill=HULL, outline=INK)
sternTop = stations[0]['top']
side.poly([(z0, sternTop), (z0, p['wheelDeck']), (p['breakZ'], p['wheelDeck']), (p['breakZ'], p['mainDeck'] + 0.6), (z0 + 3, sternTop)], fill=HULL, outline=INK)
side.poly([(p['forecastle'], p['mainDeck'] + 0.6), (p['forecastle'], p['foreDeck']), (z1 - 0.6, p['foreDeck']), (z1, stations[-1]['top'])], fill=HULL, outline=INK)
side.line([(-20, p['waterline']), (32, p['waterline'])], fill=WATER, width=3)
text(side(-19.5, p['waterline'] - 0.15), f"waterline {p['waterline']:.2f} m", small, WATER)
for room in p['rooms']:
    if room['ceiling'] is None:
        continue
    side.rect(room['aft'], room['floor'], room['fore'], room['ceiling'], fill=(92, 66, 48), outline=DECK, width=1)
    text(side((room['aft'] + room['fore']) * 0.5, room['floor'] + 0.9), f"{room['name']}", small, PAPER, 'mm')
    text(side((room['aft'] + room['fore']) * 0.5, room['floor'] + 0.4), f"{room['ceiling'] - room['floor']:.2f} m headroom", small, PAPER, 'mm')
for y, a, b in [(p['lowerDeck'], p['breakZ'], p['forecastle']), (p['mainDeck'], p['breakZ'], p['forecastle']), (p['wheelDeck'], z0, p['breakZ']), (p['foreDeck'], p['forecastle'], p['foreDeckEnd'])]:
    side.line([(a, y), (b, y)], fill=DECK, width=4)
for pt in p['ports']:
    if pt[0] > 0:
        side.rect(pt[2] - p['portWide'] / 2, pt[1] - p['portHigh'] / 2, pt[2] + p['portWide'] / 2, pt[1] + p['portHigh'] / 2, fill=INK, outline=DECK, width=1)
for o in p['portholes']:
    if o['at'][0] > 0:
        side.circle(o['at'][2], o['at'][1], o['wide'] / 2, fill=SEA, outline=DECK)
for a, b in p['rails']:
    if a[0] >= 0 and b[0] >= 0 and abs(a[2] - b[2]) > 0.01:
        side.line([(a[2], a[1]), (b[2], b[1])], fill=DECK, width=2)
        for k in range(0, 5):
            z = a[2] + (b[2] - a[2]) * k / 4
            yb = a[1] + (b[1] - a[1]) * k / 4
            side.line([(z, yb), (z, yb - p['rail'])], fill=DECK, width=1)
for s in p['stairs']:
    side.line([(s['foot'][2], s['foot'][1]), (s['head'][2], s['head'][1])], fill=STAIR, width=4)
for m in p['masts']:
    d = m['diameter']
    side.rect(m['z'] - d / 2, m['foot'], m['z'] + d / 2, m['truck'], fill=WOOD, outline=INK, width=1)
    for high, length in m['yards']:
        side.rect(m['z'] - 0.35, high - 0.35, m['z'] + 0.35, high + 0.1, fill=SAIL, outline=ROPE, width=1)
    side.poly([(m['z'], m['truck']), (m['z'] + 1.4, m['truck'] - 0.35), (m['z'], m['truck'] - 0.7)], fill=RED, outline=RED)
    text(side(m['z'] + 0.5, m['truck'] + 0.3), f"{m['name']}: {m['truck'] - p['mainDeck']:.1f} m over the deck, {m['sail']:.0f} m2", small)
n = p['nest']
side.rect(n['z'] - n['radius'], n['floor'] - 0.15, n['z'] + n['radius'], n['floor'], fill=WOOD, outline=INK, width=1)
side.line([(n['z'] - n['radius'], n['floor'] + p['rail']), (n['z'] + n['radius'], n['floor'] + p['rail'])], fill=INK, width=2)
text(side(n['z'] + n['radius'] + 0.3, n['floor'] + 0.3), "crow's nest", small)
for l in p['ladders']:
    if l['foot'][0] > 0:
        side.line([(l['foot'][2], l['foot'][1]), (l['head'][2], l['head'][1])], fill=ROPE, width=2)
b = p['bowsprit']
side.line([(b['heel'][2], b['heel'][1]), (b['tip'][2], b['tip'][1])], fill=WOOD, width=6)
text(side(b['tip'][2] - 2, b['tip'][1] + 0.6), 'the pole over the bow', small)
wh = p['wheel']
side.circle(wh['at'][2], wh['at'][1], wh['diameter'] / 2, outline=WOOD, width=3)
figure(side, wh['helm'][2], wh['helm'][1])
figure(side, -2.0, p['mainDeck'])
figure(side, 3.2, p['lowerDeck'])
figure(side, 10.4, p['mainDeck'])
figure(side, -11.0 + 0.0, p['mainDeck'])
eye = wh['eye']
slope = min((eye[1] - a[1]) / (a[2] - eye[2]) for a, c in p['rails'] for a in (a, c) if a[2] > eye[2] + 1 and a[1] < eye[1] and abs(a[0]) < 1.6)
reach = (eye[1] - p['waterline']) / slope
side.line([(eye[2], eye[1]), (min(eye[2] + reach, 31.5), eye[1] - slope * min(reach, 31.5 - eye[2]))], fill=RED, width=1)
text(side(20, 4.2), f"from the wheel the sea is seen {reach - (p['bow'] - eye[2]):.0f} m past the bow", small, RED)
text(side(-19.5, 19), 'Side', label)
for y, name in [(p['wheelDeck'], 'wheel deck'), (p['foreDeck'], 'fore deck'), (p['mainDeck'], 'main deck'), (p['lowerDeck'], 'lower deck')]:
    text(side(-19.5, y), f"{name} {y:+.2f} m", small)

plan = View(660, 1530)
text(plan(-19.5, 2.8), 'From above', label)
outline = [(s['z'], s['half']) for s in stations] + [(s['z'], -s['half']) for s in stations[::-1]]
plan.poly([(z, -x) for z, x in outline], fill=HULL, outline=INK)
plan.rect(z0, -stations[0]['half'], p['breakZ'], stations[0]['half'], fill=(96, 70, 50), outline=DECK, width=1)
fz = [s for s in stations if s['z'] >= p['forecastle']]
plan.poly([(s['z'], s['half']) for s in fz] + [(s['z'], -s['half']) for s in fz[::-1]], fill=(96, 70, 50), outline=DECK)
x0, z0h, x1, z1h = p['hatch']
plan.rect(z0h, -x0, z1h, -x1, fill=INK, outline=DECK)
for s in p['stairs']:
    plan.line([(s['foot'][2], -s['foot'][0]), (s['head'][2], -s['head'][0])], fill=STAIR, width=int(s['width'] * S))
for m in p['masts']:
    for high, length in m['yards'][:1]:
        plan.line([(m['z'], -length / 2), (m['z'], length / 2)], fill=SAIL, width=7)
    plan.circle(m['z'], 0, m['diameter'] / 2, fill=WOOD)
plan.circle(n['z'], 0, n['radius'], outline=INK, width=2)
for l in p['ladders']:
    plan.line([(l['foot'][2], -l['foot'][0]), (l['head'][2], -l['head'][0])], fill=ROPE, width=2)
plan.line([(b['heel'][2], 0), (b['tip'][2], 0)], fill=WOOD, width=8)
plan.rect(wh['at'][2] - 0.1, -wh['diameter'] / 2, wh['at'][2] + 0.1, wh['diameter'] / 2, fill=WOOD, outline=WOOD)
plan.dot(wh['helm'][2], 0, 6, fill=PLACE)

section = View(1880, 960)
text(section(-3.5, 19), 'Midships, looking forward', label)
mid = min(stations, key=lambda s: abs(s['z']))
right = [(hw, y) for y, hw in mid['widths']]
section.rect(-4.8, p['waterline'], 4.8, -7, fill=SEA, outline=SEA)
section.poly([(-x, y) for x, y in right] + [(x, y) for x, y in right[::-1]], fill=HULL, outline=INK)
section.line([(-4.8, p['waterline']), (4.8, p['waterline'])], fill=WATER, width=3)
for y in (p['lowerDeck'], p['mainDeck']):
    w = inside(0, y)
    section.line([(-w, y), (w, y)], fill=DECK, width=4)
w = inside(0, p['mainDeck'] - p['deckThick'] - 0.01)
section.rect(-w, p['mainDeck'] - p['deckThick'], w, p['mainDeck'], fill=DECK, outline=DECK)
for pt in p['ports']:
    if abs(pt[2] - p['ports'][10][2]) < 0.01:
        section.rect(pt[0] - 0.12 * (1 if pt[0] > 0 else -1), pt[1] - p['portHigh'] / 2, pt[0], pt[1] + p['portHigh'] / 2, fill=INK, outline=INK)
section.rect(-0.8, p['lowerDeck'], 0.8, p['lowerDeck'] + 0.45, fill=WOOD, outline=INK, width=1)
figure(section, 0, p['lowerDeck'] + 0.0)
figure(section, 1.8, p['mainDeck'])
half = mid['half']
section.line([(-half, mid['top']), (-half, p['mainDeck'] + p['rail'])], fill=DECK, width=3)
section.line([(half, mid['top']), (half, p['mainDeck'] + p['rail'])], fill=DECK, width=3)
mm = p['masts'][0]
section.rect(-mm['diameter'] / 2, mm['foot'], mm['diameter'] / 2, p['mainDeck'] + 6, fill=WOOD, outline=INK, width=1)
text(section(-3.5, p['mainDeck'] + 0.2), 'main deck', small, PAPER)
text(section(-3.5, p['lowerDeck'] + 1.0), 'lower deck', small, PAPER)
text(section(-4.6, p['lowerDeck'] + 0.7), 'oar port', small)
text(section(-4.6, p['waterline'] - 2.4), f"ports {p['ports'][0][1] - p['portHigh'] / 2 - p['waterline']:.2f} m over the water", small)

levels = [
    ('The lower deck: the oar ports, the rowing places (one works every oar; more add power), the masts\' feet, the stair up through the hatch', ['lower deck'], 1900),
    ('The main deck, the stern room under the wheel deck (the windows in the flat stern) and the cabin under the fore deck (beds, portholes)', ['main deck', 'stern room', 'cabin'], 2480),
    ('The wheel deck (the wheel) and the fore deck (the pole over the bow), up the stairs at each end', ['wheel deck', 'fore deck'], 3060),
]
LS = 52
for title, names, oy in levels:
    v = View(130 + 14 * LS, oy + 270, LS, LS)
    text((40, oy), title, label)
    for room in [r for r in p['rooms'] if r['name'] in names]:
        y = room['floor']
        zs = [s['z'] for s in stations if room['aft'] - 0.13 <= s['z'] <= room['fore'] + 0.13]
        head = y + p['tall'] if room['ceiling'] is None else min(y + p['tall'], room['ceiling'] - 0.01)
        pts = [(z, min(inside(z, y + 0.05), inside(z, head))) for z in zs]
        v.poly([(z, x) for z, x in pts] + [(z, -x) for z, x in pts[::-1]], fill=DECK, outline=INK)
        for bx in room['blocks']:
            v.rect(bx[1], -bx[0], bx[3], -bx[2], fill=BLOCK, outline=INK, width=1)
        for r in room['rounds']:
            v.circle(r[2], -r[0], r[1], fill=WOOD)
        for k, pl in enumerate(room['places']):
            v.dot(pl['at'][2], -pl['at'][0], 5, fill=PLACE)
        text(v((room['aft'] + room['fore']) * 0.5, 3.9), f"{room['name']}: floor {y:+.2f} m" + ("" if room['ceiling'] is None else f", headroom {room['ceiling'] - y:.2f} m"), small, INK, 'mm')
        if room['name'] == 'lower deck':
            for pt in p['ports']:
                v.rect(pt[2] - 0.12, -pt[0] - 0.12, pt[2] + 0.12, -pt[0] + 0.12, fill=INK, outline=INK)
            for rp in p['rowing']:
                v.rect(rp[2] - p['seat'][1] / 2, -p['seat'][0] / 2, rp[2] + p['seat'][1] / 2, p['seat'][0] / 2, fill=WOOD, outline=INK)
        if room['name'] == 'cabin':
            for bd in p['beds']:
                v.rect(bd[1], -bd[0], bd[3], -bd[2], fill=SAIL, outline=INK, width=1)
            for o in p['portholes']:
                v.dot(o['at'][2], -o['at'][0], 6, fill=SEA, outline=INK)
        if room['name'] == 'stern room':
            for o in p['windows']:
                v.rect(room['aft'] - 0.12, -o['at'][0] - o['wide'] / 2, room['aft'] + 0.02, -o['at'][0] + o['wide'] / 2, fill=SEA, outline=INK, width=1)
        if room['name'] == 'wheel deck':
            v.circle(wh['at'][2], 0, 0.15, fill=WOOD)
            v.rect(wh['at'][2] - 0.08, -wh['diameter'] / 2, wh['at'][2] + 0.08, wh['diameter'] / 2, fill=WOOD, outline=WOOD)
        if room['name'] == 'fore deck':
            v.line([(b['heel'][2], 0), (b['tip'][2], 0)], fill=WOOD, width=10)
    for s in p['stairs']:
        if s['head'][1] in [r['floor'] for r in p['rooms'] if r['name'] in names] or s['foot'][1] in [r['floor'] for r in p['rooms'] if r['name'] in names]:
            a, c = (s['foot'][2], -s['foot'][0]), (s['head'][2], -s['head'][0])
            v.line([a, c], fill=STAIR, width=int(s['width'] * LS))
            for k in range(s['risers']):
                t = k / max(1, s['risers'] - 1)
                zz, xx = a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t
                v.line([(zz, xx - s['width'] / 2), (zz, xx + s['width'] / 2)], fill=INK, width=1)
            v.dot(c[0], c[1], 6, fill=RED)
    if 'main deck' in names:
        x0, z0h, x1, z1h = p['hatch']
        v.rect(z0h, -x0, z1h, -x1, fill=INK, outline=INK)
        for d in p['doors']:
            v.rect(d['z'] - 0.08, -d['width'] / 2, d['z'] + 0.08, d['width'] / 2, fill=PAPER, outline=RED)
    v.line([(-14, -4.3), (-14 + 5, -4.3)], fill=INK, width=2)
    text(v(-14, -4.5), '5 m', small)
text((40, H - 40), "Green dots: the places a walker 0.9 m wide must reach (stairs' feet and heads, doors, the rowing places, the wheel, the rope ladders, the beds); red: a stair's head; orange: stairs, a line a step; grey: what stands in the way.", small)
os.makedirs(os.path.dirname(out), exist_ok=True)
img.save(out)
print(out)
