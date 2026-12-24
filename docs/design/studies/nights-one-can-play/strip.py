# Draws the first eight hours of worlds 1 to 4 as strips of film by the light one has (strip.py <out.png> <counted json> ...): the json is what core/Experiments/NightsCounted writes, a row a way (before, moon, short), an inch an hour, world 1 with what the crew is doing under it.
import json
import sys
from PIL import Image, ImageDraw, ImageFont

KINDS = [("D", (150, 196, 224), "day"), ("T", (232, 146, 84), "dusk, dawn"), ("M", (84, 116, 196), "night, moon out"), ("C", (92, 98, 122), "night, moon behind cloud"), ("S", (24, 26, 62), "no moon, stars"), ("B", (0, 0, 0), "no moon, cloud")]
COLOURS = {k: c for k, c, _ in KINDS}
WAYS = [("before", "as it was"), ("moon", "the moon's new start"), ("short", "and shorter nights")]
DOINGS = [("sailing", (120, 170, 200)), ("half way", (120, 170, 200)), ("walking", (120, 176, 96)), ("gathering", (190, 160, 90)), ("riding", (190, 80, 80)), ("", (205, 190, 165))]
WIDE, LEFT, HIGH, INK, PAPER = 3, 250, 26, (40, 40, 44), (246, 243, 236)


def font(size):
    return ImageFont.load_default(size)


def main(out, files):
    ways = {(w["way"], w["world"]): w for f in files for w in json.load(open(f))}
    worlds = sorted({world for _, world in ways})
    wide = LEFT + 480 * WIDE + 40
    im = Image.new("RGB", (wide, 1200), PAPER)
    d = ImageDraw.Draw(im)
    x = LEFT
    for k, c, name in KINDS:
        d.rectangle((x, 16, x + 26, 34), fill=c, outline=INK)
        d.text((x + 34, 15), name, fill=INK, font=font(17))
        x += 60 + int(d.textlength(name, font=font(17)))
    y = 62
    for world in worlds:
        d.text((16, y), f"World {world}", fill=INK, font=font(22))
        y += 6
        for hour in range(9):
            at = LEFT + hour * 60 * WIDE
            d.text((at - 8, y - 6), f"{hour} h", fill=INK, font=font(14))
        y += 18
        for way, name in WAYS:
            if (way, world) not in ways:
                continue
            w = ways[way, world]
            d.text((16, y + 3), name, fill=INK, font=font(17))
            for i, m in enumerate(w["minutes"]):
                a = LEFT + int(i * 0.5 * WIDE)
                d.rectangle((a, y, a + 1, y + HIGH), fill=COLOURS[m[2]])
            first = w["firstDark"]
            if first >= 0:
                a = LEFT + first * WIDE
                d.polygon(((a - 6, y - 8), (a + 6, y - 8), (a, y + 1)), fill=(200, 40, 40))
            y += HIGH + 10
        if world == 1:
            d.text((16, y - 2), "sails, walks, gathers, at home", fill=INK, font=font(15))
            for i, m in enumerate(ways[WAYS[0][0], world]["minutes"]):
                a = LEFT + int(i * 0.5 * WIDE)
                d.rectangle((a, y, a + 1, y + 10), fill=next(c for k, c in DOINGS if m[7].startswith(k)))
            y += 26
        y += 14
    d.text((16, y), "Red: the first night with no moon from end to end. A pair at an ordinary pace; under sail the clock runs quicker, so a night at sea is short.", fill=INK, font=font(16))
    im.crop((0, 0, wide, y + 34)).save(out, optimize=True)


main(sys.argv[1], sys.argv[2:])
