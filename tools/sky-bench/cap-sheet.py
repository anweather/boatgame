# Lays pictures on one sheet, each with its name: cap-sheet.py <sheet.jpg> [--across 3] a.png b.png ...
import os
import sys

from PIL import Image, ImageDraw

args = sys.argv[1:]
across = 3
if "--across" in args:
    i = args.index("--across")
    across = int(args[i + 1])
    del args[i:i + 2]
out, files = args[0], args[1:]
pictures = [Image.open(f).convert("RGB") for f in files]
wide, high = pictures[0].size
sheet = Image.new("RGB", (across * wide, -(-len(files) // across) * high))
draw = ImageDraw.Draw(sheet)
for n, (f, p) in enumerate(zip(files, pictures)):
    x, y = n % across * wide, n // across * high
    sheet.paste(p, (x, y))
    draw.text((x + 6, y + 4), "/".join(f.split(os.sep)[-2:])[:-4], fill=(255, 255, 0))
sheet.save(out, quality=90)
