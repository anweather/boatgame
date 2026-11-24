"""The hand-over from an island's far shape to its raised ground (I16): for each pair of pictures taken just outside and just inside it (tools/views/far/made-island-handover.txt), the mean colour of the land over the horizon (the pixels over the horizon's row that are land: red or green over blue by 20 of 255, and coloured, not the grey or white of haze and cloud), and how far apart the two are, as a share of the far one's brightness. Usage: python tools/views/handover.py <take folder>"""
import json
import os
import sys

from PIL import Image


def land(path, row_share):
    img = Image.open(path).convert("RGB")
    w, h = img.size
    px = img.load()
    horizon = int(row_share * h)
    total = [0.0, 0.0, 0.0]
    n = 0
    for y in range(max(0, horizon - int(h * 0.2)), max(0, horizon - 1)):
        for x in range(w):
            r, g, b = px[x, y]
            if max(r, g) < b + 20 or max(r, g, b) - min(r, g, b) < 30:
                continue
            total[0] += r
            total[1] += g
            total[2] += b
            n += 1
    if n == 0:
        return None, 0
    return [c / n for c in total], n


def main(folder):
    pictures = json.load(open(os.path.join(folder, "pictures.json")))
    rows = {p["name"]: p["rows"][1] for p in pictures}
    names = sorted({n[len("handover-"):].rsplit("-", 1)[0] for n in rows if n.startswith("handover-")})
    worst = 0.0
    for island in names:
        a, na = land(os.path.join(folder, f"handover-{island}-far.png"), rows[f"handover-{island}-far"])
        b, nb = land(os.path.join(folder, f"handover-{island}-near.png"), rows[f"handover-{island}-near"])
        if a is None or b is None:
            print(f"{island}: no land found (far {na} px, near {nb} px)")
            continue
        bright = sum(a) / 3
        apart = sum(abs(x - y) for x, y in zip(a, b)) / 3 / max(bright, 1)
        worst = max(worst, apart)
        print(f"{island}: far {a[0]:.0f},{a[1]:.0f},{a[2]:.0f} ({na} px), near {b[0]:.0f},{b[1]:.0f},{b[2]:.0f} ({nb} px): apart {apart * 100:.0f}% of the far's brightness")
    print(f"worst {worst * 100:.0f}%")


if __name__ == "__main__":
    main(sys.argv[1])
