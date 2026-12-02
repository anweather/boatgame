# The sky just over the horizon against the far haze (F25): on a take of tools/views/far/sky-haze-views.txt (the sea not drawn, so under the line the sky draws FarHaze on its bearing, the same colour all the way down), at two bearings a picture (the yaw and 22.5 degrees right of it, 16 in all), the sky's colour 2 to 4 pixels over the horizon's row against the far haze 2 to 4 under it, each the median of 7 columns, red, green and blue of 255; a column where something stands in front of the haze (an island: the haze 2 to 4 under the line and 20 to 24 under it differ by over 3) is left out. Prints the table and the worst difference by weather; exits 1 when one is over 6 (the spec's) or a weather has no bearing judged. python tools/views/far/sky_haze.py <take> [--limit 6]
import json
import math
import os
import sys

from PIL import Image

LIMIT = 6.0
HALF_FOV_H = None


def median(v):
    s = sorted(v)
    return s[len(s) // 2]


def patch(px, xs, ys):
    return [median([px[x, y][c] for x in xs for y in ys]) for c in range(3)]


def measure(take, rec, bearing_off):
    im = Image.open(os.path.join(take, rec["file"])).convert("RGB")
    w, h = im.size
    px = im.load()
    half_v = math.radians(rec["fov"]) / 2
    half_h = math.atan(math.tan(half_v) * w / h)
    x = int(round(w / 2 + math.tan(math.radians(bearing_off)) / math.tan(half_h) * w / 2))
    line = int(round(rec["rows"][1] * h))
    xs = range(x - 3, x + 4)
    over = patch(px, xs, range(line - 4, line - 1))
    under = patch(px, xs, range(line + 2, line + 5))
    deep = patch(px, xs, range(line + 20, line + 25))
    blocked = max(abs(a - b) for a, b in zip(under, deep)) > 3
    return over, under, blocked


def main():
    take = sys.argv[1]
    limit = float(sys.argv[sys.argv.index("--limit") + 1]) if "--limit" in sys.argv else LIMIT
    recs = json.load(open(os.path.join(take, "pictures.json")))
    rows, worst, judged = [], {}, {}
    print("| view | bearing | sky over the line | far haze under it | worst channel |")
    print("|---|---|---|---|---|")
    for rec in recs:
        if not rec["view"].startswith("sh-"):
            continue
        _, hour, weather, yaw = rec["view"].split("-")
        for off in (0.0, 22.5):
            over, under, blocked = measure(take, rec, off)
            diff = max(abs(a - b) for a, b in zip(over, under))
            bearing = (int(yaw) + off) % 360
            say = "left out (in front)" if blocked else f"{diff:.0f}"
            print(f"| {rec['view']} | {bearing:g} | {tuple(over)} | {tuple(under)} | {say} |")
            if blocked:
                continue
            judged[weather] = judged.get(weather, 0) + 1
            if diff > worst.get(weather, (-1, None))[0]:
                worst[weather] = (diff, f"{rec['view']} at {bearing:g}")
    failed = False
    for weather in ("fair", "grey", "storm"):
        n = judged.get(weather, 0)
        d, where = worst.get(weather, (None, None))
        ok = n > 0 and d <= limit
        failed |= not ok
        print(f"{weather}: {n} bearings judged, the worst {d if d is not None else '-'} of 255 ({where}); {'PASS' if ok else 'FAIL'} (limit {limit:g})")
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
