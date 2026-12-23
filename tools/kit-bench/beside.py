# The kit bench's side by side: the kept picture, ours, and ours half laid over it, each part cut out and brought to one size.
import json
import sys

from PIL import Image

ours_file, kept_file, out, ours_part, kept_part = sys.argv[1:]
Wide, Gap = 640, 6


def cut(file, part):
    im = Image.open(file).convert("RGB")
    w, h = im.size
    return im.crop((round(part[0] * w), round(part[1] * h), round(part[2] * w), round(part[3] * h)))


kept = cut(kept_file, json.loads(kept_part))
high = round(Wide * kept.height / kept.width)
kept = kept.resize((Wide, high), Image.LANCZOS)
ours = cut(ours_file, json.loads(ours_part)).resize((Wide, high), Image.LANCZOS)
sheet = Image.new("RGB", (Wide * 3 + Gap * 2, high), (40, 40, 40))
for i, im in enumerate((kept, ours, Image.blend(kept, ours, 0.5))):
    sheet.paste(im, (i * (Wide + Gap), 0))
sheet.save(out)
print(json.dumps({"picture": out}))
