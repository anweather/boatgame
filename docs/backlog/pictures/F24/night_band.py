# The night's sky over the line against the sky 10 degrees up and the sea under it (F24): for each picture named, from its pictures.json row, the median across the width of each row's luma (0 to 255), then the darkest row in the 2 degrees over the line, the mean of the 2 degrees, the sky at 9.5 to 10.5 degrees up and the sea 0.5 to 1.5 degrees under. python night_band.py <take> <view> ...
import json, os, sys
from PIL import Image

def luma(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]

def rows_luma(im):
    w, h = im.size
    px = im.load()
    out = []
    for y in range(h):
        v = sorted(luma(px[x, y]) for x in range(0, w, 2))
        out.append(v[len(v) // 2])
    return out

def band(take, rec):
    im = Image.open(os.path.join(take, rec["file"])).convert("RGB")
    w, h = im.size
    per = h / rec["fov"]
    line = rec["rows"][1] * h
    r = rows_luma(im)
    def rows(lo, hi):
        a, b = int(round(line - hi * per)), int(round(line - lo * per))
        return [r[y] for y in range(max(a, 0), min(b, h))]
    over = rows(0.15, 2.0)
    up10 = rows(9.5, 10.5)
    sea = [r[y] for y in range(int(line + 0.5 * per), int(line + 1.5 * per))]
    m = lambda v: sum(v) / len(v)
    return min(over), m(over), m(up10), m(sea)

if __name__ == "__main__":
    take = sys.argv[1]
    recs = {p["name"]: p for p in json.load(open(os.path.join(take, "pictures.json")))}
    print("| view | darkest row 0.15 to 2 degrees over | mean 0.15 to 2 over | 10 degrees up | sea 0.5 to 1.5 under |")
    print("|---|---|---|---|---|")
    for v in sys.argv[2:]:
        d, o, u, s = band(take, recs[v])
        print(f"| {v} | {d:.1f} | {o:.1f} | {u:.1f} | {s:.1f} |")
