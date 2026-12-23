# The Evening Door's sheet of coming home (#1625): python3 tools/make/coming-home.py <the pictures' folder> <out.jpg>, once core/Experiments/E1625/pictures.mjs --only coming has drawn them: the steps one under another, each with its line.
import os, sys
from PIL import Image, ImageDraw, ImageFont

pictures, out = sys.argv[1:3]
WIDE, PAPER, INK, SOFT = 1600, (246, 242, 232), (44, 38, 32), (110, 98, 84)
STEPS = [
    ('dawnbare', '1. First sight at dawn, 8 km off, from the fore deck (the game\'s own view)'),
    ('dawn', '1b. The same through a spyglass (a 22 degree lens): the sun comes up inside the stone'),
    ('near', '2. Two kilometres off, in the afternoon'),
    ('smoke', '2b. Later, when people live there: the village\'s smoke seen through the arch'),
    ('under', '3. Under the arch, from the wheel, looking up: 58 m to spare over her masts in the highest sea'),
    ('opening', '4. The bay opens'),
    ('beach', '5. The beach, from the boat, the first evening\'s sails and fire behind it'),
    ('fire', '6. The first night: their fire, from under the arch (a 22 degree lens)'),
    ('evening', '7. The village whole, a few weeks on, as the sun goes down in the door'),
]


def font(size, bold=False):
    return ImageFont.truetype(f"/usr/share/fonts/truetype/dejavu/DejaVuSans{'-Bold' if bold else ''}.ttf", size)


drawn = [(line, Image.open(os.path.join(pictures, f'coming-{name}.png')).convert('RGB')) for name, line in STEPS]
drawn = [(line, p if p.width == WIDE else p.resize((WIDE, round(p.height * WIDE / p.width)), Image.LANCZOS)) for line, p in drawn]
sheet = Image.new('RGB', (WIDE, 160 + sum(p.height + 62 for _, p in drawn)), PAPER)
draw = ImageDraw.Draw(sheet)
draw.text((36, 28), 'Coming home to the Evening Door', font=font(50, True), fill=INK)
draw.text((36, 100), 'Drawn without Unity: the sea, sky and sun are the game\'s own; the rock, huts, trees and smoke are stand-ins.', font=font(23), fill=SOFT)
y = 150
for line, p in drawn:
    draw.text((36, y + 14), line, font=font(25), fill=INK)
    sheet.paste(p, (0, y + 56))
    y += p.height + 62
sheet.save(out, quality=86)
print(f'coming-home: {out}, {sheet.width} by {sheet.height}')
