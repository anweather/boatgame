import json, sys, statistics
from PIL import Image

def column(folder, name, x0=0.06, x1=0.2, top=20):
    rec = [p for p in json.load(open(f"{folder}/pictures.json")) if p["name"] == name][0]
    im = Image.open(f"{folder}/{name}.png").convert("RGB")
    w, h = im.size
    line = rec["rows"][0] * h
    per = h / rec["fov"]
    out = []
    for deg in range(0, top + 1):
        y = int(line - (deg + 0.5) * per)
        px = [im.getpixel((x, y)) for x in range(int(x0 * w), int(x1 * w))]
        r, g, b = (statistics.median(c[i] for c in px) for i in range(3))
        out.append((deg, r, g, b))
    return out

if __name__ == "__main__":
    folder, name = sys.argv[1], sys.argv[2]
    for deg, r, g, b in column(folder, name):
        luma = 0.2126 * r + 0.7152 * g + 0.0722 * b
        print(f"{deg:3d} deg  rgb {r:5.0f} {g:5.0f} {b:5.0f}  luma {luma:5.1f}  pink r-g {r - g:5.0f}  blue b-r {b - r:5.0f}")
