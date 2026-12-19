import json, sys, statistics
from PIL import Image, ImageChops

def spread(path, line_row, bright=200):
    im = Image.open(path).convert("L")
    w, h = im.size
    top = max(int(line_row * h) + 2, 0)
    xs, ys = [], []
    px = im.load()
    for y in range(top, h, 2):
        for x in range(0, w, 2):
            if px[x, y] >= bright:
                xs.append(x)
                ys.append(y)
    if len(xs) < 10:
        return len(xs), 0.0, 0.0
    return len(xs), statistics.pstdev(xs), statistics.pstdev(ys)

def changed(a, b):
    d = ImageChops.difference(Image.open(a).convert("RGB"), Image.open(b).convert("RGB")).convert("L")
    hist = d.histogram()
    n = sum(hist)
    return sum(i * c for i, c in enumerate(hist)) / n, sum(c for i, c in enumerate(hist) if i > 8) / n

if __name__ == "__main__":
    off, on = sys.argv[1], sys.argv[2]
    recs = {p["name"]: p for p in json.load(open(f"{on}/pictures.json"))}
    print("view | glints off: count, across, down (px) | glints on: count, across, down | mean change | share over 8")
    for name in sorted(recs):
        row = recs[name]["rows"][1]
        a = spread(f"{off}/{name}.png", row)
        b = spread(f"{on}/{name}.png", row)
        m, s = changed(f"{off}/{name}.png", f"{on}/{name}.png")
        print(f"{name} | {a[0]}, {a[1]:.0f}, {a[2]:.0f} | {b[0]}, {b[1]:.0f}, {b[2]:.0f} | {m:.2f} | {s * 100:.2f}%")
