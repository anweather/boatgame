# Pictures laid together on one sheet, each named by its file, so many views are looked at in one: under-sheet.py <out.jpg> <across> <picture ...>
import sys
from pathlib import Path

from PIL import Image, ImageDraw

out, across, files = Path(sys.argv[1]), int(sys.argv[2]), sys.argv[3:]
pictures = [Image.open(f).convert("RGB") for f in files]
wide, high = max(p.width for p in pictures), max(p.height for p in pictures)
sheet = Image.new("RGB", (across * wide, -(-len(pictures) // across) * high))
for i, (f, p) in enumerate(zip(files, pictures)):
    at = (i % across * wide, i // across * high)
    sheet.paste(p, at)
    ImageDraw.Draw(sheet).text((at[0] + 6, at[1] + 4), Path(f).stem, fill=(255, 255, 255), stroke_width=2, stroke_fill=(0, 0, 0))
sheet.save(out, quality=88)
