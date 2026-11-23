# The setting sun's disc in a picture (F26): from pictures.json's sunAt, the pixels joined to the sun's middle that are the disc's red (green under a share of the red, half by default, red over 150 of 255), and the width and height of that patch in pixels. python sun_disc.py <take> [--green 0.8] <view> ... (0.8 for a clear evening's orange disc in a yellow glow)
import json, os, sys
from PIL import Image

def disc(take, rec, green):
    im = Image.open(os.path.join(take, rec["file"])).convert("RGB")
    w, h = im.size
    px = im.load()
    x0, y0 = int(rec["sunAt"][0] * w), int(rec["sunAt"][1] * h)
    red = lambda p: p[0] > 150 and p[1] < green * p[0]
    seen, todo = set(), [(x0, y0)]
    while todo:
        x, y = todo.pop()
        if (x, y) in seen or not (0 <= x < w and 0 <= y < h) or not red(px[x, y]):
            continue
        seen.add((x, y))
        todo += [(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)]
    if not seen:
        return None
    xs, ys = [p[0] for p in seen], [p[1] for p in seen]
    return max(xs) - min(xs) + 1, max(ys) - min(ys) + 1, min(ys), max(ys)

if __name__ == "__main__":
    take = sys.argv[1]
    args = sys.argv[2:]
    green = 0.5
    if args[:1] == ["--green"]:
        green, args = float(args[1]), args[2:]
    recs = {p["name"]: p for p in json.load(open(os.path.join(take, "pictures.json")))}
    print("| view | eye (m) | width | height | top row | bottom row | horizon row |")
    print("|---|---|---|---|---|---|---|")
    for v in args:
        r = recs[v]
        d = disc(take, r, green)
        line = r["rows"][1] * 720
        print(f"| {v} | {r['eye']:.0f} | " + (" | ".join(str(x) for x in d) if d else "none | | |") + f" | {line:.0f} |")
