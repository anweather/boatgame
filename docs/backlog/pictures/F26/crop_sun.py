# The sun's disc from each height side by side, enlarged three times (F26): python crop_sun.py <take> <out.jpg> <view> ...
import json, os, sys
from PIL import Image
take, out, views = sys.argv[1], sys.argv[2], sys.argv[3:]
recs = {p["name"]: p for p in json.load(open(os.path.join(take, "pictures.json")))}
sheet = Image.new("RGB", (300 * len(views), 300))
for i, v in enumerate(views):
    r = recs[v]
    im = Image.open(os.path.join(take, r["file"])).convert("RGB")
    x, y = int(r["sunAt"][0] * im.width), int(r["sunAt"][1] * im.height)
    sheet.paste(im.crop((x - 50, y - 50, x + 50, y + 50)).resize((300, 300), Image.NEAREST), (300 * i, 0))
sheet.save(out, quality=90)
