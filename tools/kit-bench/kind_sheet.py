# One kind's pictures from the kit bench on one sheet for the user to judge: the corner view beside the 1.8 m figure large, the four sides under it, the four variations (each a building of the plan) at the right. Usage: python3 kind_sheet.py <bench folder> <picture stem> <out.jpg> "<title>" [side names: street,right,back,left]
import json
import sys
from PIL import Image, ImageDraw, ImageFont

folder, stem, out, title = sys.argv[1:5]
words = (sys.argv[5] if len(sys.argv) > 5 else "street side,right side,back,left side").split(",")
W, GAP, TOP, LINE = 1920, 8, 52, 30
facts = json.load(open(f"{folder}/{stem}.json"))
names = [t["what"].split(", ", 1)[1] for t in facts["things"]]
paper = Image.new("RGB", (W, 1500), (32, 34, 36))
draw = ImageDraw.Draw(paper)


def say(x, y, text, size, colour=(235, 235, 230)):
    draw.text((x, y), text, font=ImageFont.load_default(size=size), fill=colour)


def lay(name, x, y, wide):
    p = Image.open(f"{folder}/{stem}-{name}.png").convert("RGB")
    high = round(p.height * wide / p.width)
    paper.paste(p.resize((wide, high), Image.LANCZOS), (x, y))
    return high


say(14, 10, title, 28)
several = len(names) > 1
big = 1100 if several else W
high = lay("corner", 0, TOP, big)
say(12, TOP + 8, f"from the corner, beside a figure 1.8 m tall: {names[0]}", 18, (25, 30, 36))
if several:
    x, wide = big + GAP, W - big - GAP
    tall = lay("sheet", x, TOP, wide)
    say(x + 6, TOP + tall + 6, f"{len(names)} of the plan's own:", 18)
    for i, n in enumerate(names):
        say(x + 6, TOP + tall + LINE * (i + 1), f"{i + 1}  {n}", 18)
y = TOP + high + GAP
each = (W - 3 * GAP) // 4
for i, (name, word) in enumerate(zip(["street", "right", "back", "left"], words)):
    h = lay(name, i * (each + GAP), y, each)
    say(i * (each + GAP) + 10, y + 6, word, 18, (25, 30, 36))
paper.crop((0, 0, W, y + h)).save(out, quality=88)
