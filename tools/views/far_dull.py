"""Far islands' colour against the sky's (I17): for each view <name> with its <name>-sky beside it (the same view with layer=far, the island hidden), the land is where the two differ by over 20 of 255, from 8 degrees over the horizon to half a degree under it; prints the land's mean colour, how saturated it is (HSV's S of the mean), the sky's mean colour behind the same pixels, and how far the land's colour is from the sky's (RGB distance, of 255). Usage: python tools/views/far_dull.py <take folder> [suffix, default -noon]"""
import json
import os
import sys

from PIL import Image


def measure(folder, name, row_share, fov):
    a = Image.open(os.path.join(folder, name + ".png")).convert("RGB")
    b = Image.open(os.path.join(folder, name + "-sky.png")).convert("RGB")
    w, h = a.size
    pa, pb = a.load(), b.load()
    horizon = int(row_share * h)
    per = h / fov
    land = [0.0, 0.0, 0.0]
    sky = [0.0, 0.0, 0.0]
    n = 0
    for y in range(max(0, horizon - int(8 * per)), min(h, horizon + int(0.5 * per) + 1)):
        for x in range(w):
            c, s = pa[x, y], pb[x, y]
            if abs(c[0] - s[0]) + abs(c[1] - s[1]) + abs(c[2] - s[2]) <= 20:
                continue
            for k in range(3):
                land[k] += c[k]
                sky[k] += s[k]
            n += 1
    if n == 0:
        return None
    land = [v / n for v in land]
    sky = [v / n for v in sky]
    saturation = (max(land) - min(land)) / max(max(land), 1e-6)
    distance = sum((land[k] - sky[k]) ** 2 for k in range(3)) ** 0.5
    return n, land, sky, saturation, distance


def main(folder, suffix):
    pictures = {p["view"]: p for p in json.load(open(os.path.join(folder, "pictures.json")))}
    for view in sorted(pictures):
        if not view.endswith(suffix) or (view + "-sky") not in pictures:
            continue
        got = measure(folder, view, pictures[view]["rows"][1], pictures[view]["fov"])
        if got is None:
            print(f"{view:22} no land over the horizon")
            continue
        n, land, sky, saturation, distance = got
        print(f"{view:22} {n:7d} px  land {land[0]:5.1f} {land[1]:5.1f} {land[2]:5.1f}  sky {sky[0]:5.1f} {sky[1]:5.1f} {sky[2]:5.1f}  saturation {saturation:5.3f}  from the sky {distance:6.1f}")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "-noon")
