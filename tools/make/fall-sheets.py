# The sheets of the Evening Door's fall before and after (#1707): python3 tools/make/fall-sheets.py <pictures before> <pictures now> <out folder>, from core/Experiments/E1625/pictures.mjs's own files; a view with no picture before stands alone.
import os
import sys

from PIL import Image, ImageDraw, ImageFont

before, now, out = sys.argv[1:4]
views = [("fallbeach@7.5", "from the beach in the morning"), ("fallbeach", "from the beach at noon"), ("fallbeach@17.5", "from the beach in the evening"), ("fallbay", "from a boat in the bay"),
         ("fallfoot", "beside the pool in the afternoon"), ("fallunder", "right under it"), ("fallbehind", "from behind the water"), ("fallbehind@17.5", "from behind the water in the evening")]
font = ImageFont.load_default(22)
os.makedirs(out, exist_ok=True)
for k, (name, said) in enumerate(views, 1):
    parts = [(folder, word) for folder, word in ((before, "before"), (now, "now")) if os.path.exists(os.path.join(folder, f"coming-{name}.png"))]
    sheet = Image.new("RGB", (1600, 944 * len(parts)), (248, 241, 228))
    pen = ImageDraw.Draw(sheet)
    for j, (folder, word) in enumerate(parts):
        pen.text((14, 944 * j + 9), said + (f": {word}" if len(parts) > 1 else ""), fill=(24, 24, 24), font=font)
        sheet.paste(Image.open(os.path.join(folder, f"coming-{name}.png")).convert("RGB"), (0, 944 * j + 44))
    sheet.save(os.path.join(out, f"{k}-{name.replace('@', '-at-').replace('.', '')}.jpg"), quality=84)
