# The by-hand islands' sheets (#1625): python3 tools/make/by-hand.py <the pictures' folder> <the maps' folder> <out>, once core/Experiments/E1625/pictures.mjs has drawn the views and `e1625 above` the maps: letters each island's map with its places, ways and water, and lays one sheet an island (every picture 1600 wide) and one with the three side by side.
import json, os, sys
from PIL import Image, ImageDraw, ImageFont

pictures, maps, out = sys.argv[1:4]
WIDE = 1600
PAPER, INK, SOFT = (246, 242, 232), (44, 38, 32), (110, 98, 84)
ISLANDS = {
    'sail': ('The Standing Sail', 'A white wall cut like a sail on the side you come from; behind it one green slope down to an evening bay.'),
    'sisters': ('The Two Sisters', 'Two horns of rock, and between them a river that falls 125 m to the ground behind the beach you land on.'),
    'door': ('The Evening Door', 'A ring of cliffs with one way in, an arch the ship sails through; each evening the sun comes in by it.'),
}
VIEWS = [
    ('dawn', 'From the sea, 8 km off, at dawn (as through a spyglass: a 22 degree lens; to the bare eye it is a third of this size)'),
    ('near', '2 km off'),
    ('landing', 'Coming in to land'),
    ('beach', "On the beach, at a person's height"),
    ('camp', "On the camp's ground"),
    ('air', 'From the air, at noon'),
    ('high', 'From the high place, over the sea, in the evening'),
]
LEFT = {('landing', 'sail'), ('ship', 'sail'), ('camp', 'sisters'), ('landing', 'door')}
MARKS = [('landing', 'landing', (214, 60, 46)), ('camp', 'camp', (238, 146, 40)), ('village', 'village', (255, 255, 255)), ('growing', 'room to grow', (150, 226, 236)), ('high', 'high place', (226, 120, 214)), ('ship', 'ship', (250, 220, 80))]


def font(size, bold=False):
    return ImageFont.truetype(f"/usr/share/fonts/truetype/dejavu/DejaVuSans{'-Bold' if bold else ''}.ttf", size)


def words(draw, at, text, size, fill=INK, bold=False, halo=None):
    draw.text(at, text, font=font(size, bold), fill=fill, stroke_width=3 if halo else 0, stroke_fill=halo)


def map_of(key):
    d = json.load(open(os.path.join(maps, key, 'above.json')))
    n = d['cells']
    im = Image.frombytes('RGB', (n, n), open(os.path.join(maps, key, 'above.rgb'), 'rb').read())
    draw = ImageDraw.Draw(im)
    dark = (20, 24, 28)

    def at(p):
        return p[0] / d['cell'] + n / 2, n / 2 - p[1] / d['cell']

    for w in d['ways']:
        line = [at(p) for p in w['line']]
        for k in range(0, len(line) - 1, 2):
            draw.line(line[k:k + 2], fill=(255, 238, 150), width=4)
    for f in d['falls']:
        x, y = at(f['foot'])
        draw.line([at(f['lip']), (x, y)], fill=(255, 255, 255), width=8)
        label = f"fall, {f['drop']:.0f} m"
        words(draw, (x - 26 - draw.textlength(label, font=font(24)) if key == 'sisters' else x + 26, y - 52), label, 24, (255, 255, 255), halo=dark)
    for name, label, colour in MARKS:
        x, y = at(d[name])
        if name in ('village', 'growing'):
            r = 55 / d['cell']
            draw.ellipse((x - r, y - r, x + r, y + r), outline=colour, width=4)
        draw.ellipse((x - 8, y - 8, x + 8, y + 8), fill=colour, outline=dark, width=2)
        label = f"{label}, {d['heights']['high']:.0f} m" if name == 'high' else label
        aside = -20 - draw.textlength(label, font=font(24)) if (name, key) in LEFT else 16
        words(draw, (x + aside, y - 14), label, 24, (255, 255, 255), halo=dark)
    up = next(w for w in d['ways'] if 'high place' in w['name'])
    bar = 200 / d['cell']
    draw.line((60, n - 60, 60 + bar, n - 60), fill=(255, 255, 255), width=6)
    words(draw, (60, n - 104), '200 m', 26, (255, 255, 255), halo=dark)
    words(draw, (60, 48), f"{d['heights']['land']:.0f} hectares, {d['heights']['top']:.0f} m high; {up['minutes']:.0f} minutes on foot from the camp to the high place; north is up", 26, (255, 255, 255), halo=dark)
    return im


def view(key, name):
    return Image.open(os.path.join(pictures, f'{key}-{name}.png')).convert('RGB')


def sheet(key):
    name, line = ISLANDS[key]
    parts = [(caption, view(key, v)) for v, caption in VIEWS] + [('From above', map_of(key))]
    parts = [(c, p if p.width == WIDE else p.resize((WIDE, round(p.height * WIDE / p.width)), Image.LANCZOS)) for c, p in parts]
    im = Image.new('RGB', (WIDE, 170 + sum(p.height + 62 for _, p in parts)), PAPER)
    draw = ImageDraw.Draw(im)
    words(draw, (36, 28), name, 54, bold=True)
    words(draw, (36, 104), line, 25, SOFT)
    y = 160
    for caption, p in parts:
        words(draw, (36, y + 14), caption, 25)
        im.paste(p, (0, y + 56))
        y += p.height + 62
    im.save(os.path.join(out, f'{key}.jpg'), quality=88)


def beside():
    each, gap, left = 1040, 16, 16
    rows = [(v, c) for v, c in VIEWS]
    high = round(each * 9 / 16)
    square = each
    im = Image.new('RGB', (left * 2 + 3 * each + 2 * gap, 130 + len(rows) * (high + 48) + square + 60), PAPER)
    draw = ImageDraw.Draw(im)
    for i, key in enumerate(ISLANDS):
        x, y = left + i * (each + gap), 120
        words(draw, (x + 6, 30), ISLANDS[key][0], 46, bold=True)
        for v, caption in rows:
            if i == 0:
                words(draw, (x + 6, y + 6), caption.split(' (')[0], 24)
            im.paste(view(key, v).resize((each, high), Image.LANCZOS), (x, y + 42))
            y += high + 48
        if i == 0:
            words(draw, (x + 6, y + 6), 'From above, at one scale', 24)
        im.paste(map_of(key).resize((square, square), Image.LANCZOS), (x, y + 42))
    im.save(os.path.join(out, 'side-by-side.jpg'), quality=86)


os.makedirs(out, exist_ok=True)
for key in ISLANDS:
    sheet(key)
beside()
print(f"by-hand: {', '.join(ISLANDS)} and side-by-side in {out}")
