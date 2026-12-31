# The sheets of every kind of high cloud from the pictures of kinds.mjs (brief 579): one at full width with each kind's name and the weather it tells of, and one a way (toward the sun, away) with every hour and the photographs' colours over ours.
import json
import sys

from PIL import Image, ImageDraw, ImageFont

KINDS = {
    'threads': ('Threads', 'Something is coming, about a day off.'),
    'sheet': ('The torn sheet', 'A large front or storm that holds its course: half a day.'),
    'veil': ('The smooth veil', 'Rain within hours; the grey is next.'),
    'ripples': ('Ripples and small tufts', 'The high air is unsettled: a shower, short and small.'),
    'plume': ("The storm's plume", 'The storm has passed. The plume streams back from where it went.'),
}
HOURS = {'noon': 'Noon', 'low': 'Low sun', 'sunset': 'Sunset', 'after': 'After sunset'}
folder, out = sys.argv[1:3]
rows = [[c.strip() for c in line.split('|')[1:-1]] for line in open(f'{folder}/colours.md').read().splitlines()[2:]]


def font(size):
    return ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', size)


def said(draw, at, words, size):
    draw.text(at, words, font=font(size), fill='white', stroke_width=max(size // 14, 1), stroke_fill=(20, 24, 32))


def full():
    sheet = Image.new('RGB', (1920, len(KINDS) * 760), (20, 24, 32))
    draw = ImageDraw.Draw(sheet)
    for j, (kind, (name, tells)) in enumerate(KINDS.items()):
        big = Image.open(f'{folder}/{kind}-day.png').convert('RGB').resize((1920, 1080), Image.LANCZOS).crop((0, 0, 1920, 750))
        sheet.paste(big, (0, j * 760))
        evening = Image.open(f'{folder}/{kind}-sunset-toward.png').convert('RGB').resize((560, 315), Image.LANCZOS)
        draw.rectangle((1332, j * 760 + 407, 1899, j * 760 + 729), fill=(235, 235, 235))
        sheet.paste(evening, (1336, j * 760 + 411))
        said(draw, (30, j * 760 + 620), name, 52)
        said(draw, (32, j * 760 + 688), tells, 28)
    sheet.save(f'{out}/every-kind.jpg', quality=88)


def by_hour(way):
    wide, high = 478, 269
    sheet = Image.new('RGB', (4 * 480, 34 + len(KINDS) * (high + 48)), (20, 24, 32))
    draw = ImageDraw.Draw(sheet)
    for i, name in enumerate(HOURS.values()):
        said(draw, (i * 480 + 8, 6), f'{name}, {"toward the sun" if way == "toward" else "away from the sun"}', 18)
    for j, kind in enumerate(KINDS):
        for i, hour in enumerate(HOURS):
            x, y = i * 480, 34 + j * (high + 48)
            sheet.paste(Image.open(f'{folder}/{kind}-{hour}-{way}.png').convert('RGB').resize((wide, high), Image.LANCZOS), (x, y))
            seen = [r for r in rows if r[0] == f'{kind}-{hour}-{way}']
            for n, r in enumerate(seen):
                at = x + n * wide // len(seen)
                for k, colour in enumerate((r[2], r[3])):
                    draw.rectangle((at, y + high + 2 + k * 20, at + wide // len(seen) - 3, y + high + 20 + k * 20), fill=tuple(int(v) for v in colour.split(',')))
        said(draw, (6, 34 + j * (high + 48) + 6), KINDS[kind][0], 18)
    sheet.save(f'{out}/by-hour-{way}.jpg', quality=86)


full()
by_hour('toward')
by_hour('away')
