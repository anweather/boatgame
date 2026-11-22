# The horizon behind a near thing (B239, tools/guards/horizon.mjs): three pictures of one held moment, without the near thing, with it and without it again; the near thing is where they differ hugely, and the number is how much the sky and sea round its outline (2 to 30 pixels from it, in the band of the horizon) differ with it from without it, less what differs between the two without it (the foam and the clouds' own flicker, single pixels left out) and less the band's difference far from it, as the mean of each channel's difference (0 to 255), with a picture of where.
import json
import sys

from PIL import Image, ImageChops, ImageFilter


def ring(a_path, b_path, c_path, horizon, band, heat_path=None):
    a = Image.open(a_path).convert("RGB")
    b = Image.open(b_path).convert("RGB")
    c = Image.open(c_path).convert("RGB")
    w, h = a.size
    noise = ImageChops.difference(b, c).convert("L")
    diff = ImageChops.subtract(ImageChops.darker(ImageChops.difference(a, b).convert("L"), ImageChops.difference(a, c).convert("L")), noise).filter(ImageFilter.MedianFilter(3))
    thing = diff.point(lambda v: 255 if v > 60 else 0)
    thing = thing.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.MaxFilter(3))
    near = thing.filter(ImageFilter.MaxFilter(7))
    away = thing.filter(ImageFilter.MaxFilter(161))
    far = thing.filter(ImageFilter.MaxFilter(61))
    top = max(0, int(h * (horizon - band)))
    bottom = min(h, int(h * (horizon + band)))
    d = diff.load()
    n_px = near.load()
    f_px = far.load()
    t_px = thing.load()
    a_px = away.load()
    total, count, thing_count, worst, base, base_count = 0, 0, 0, 0, 0, 0
    for y in range(top, bottom):
        for x in range(w):
            if t_px[x, y]:
                thing_count += 1
            if not a_px[x, y]:
                base += d[x, y]
                base_count += 1
            if f_px[x, y] and not n_px[x, y]:
                v = d[x, y]
                total += v
                count += 1
                worst = max(worst, v)
    if heat_path:
        heat = diff.point(lambda v: min(255, v * 8))
        Image.merge("RGB", (heat, b.convert("L").point(lambda v: v // 3), Image.new("L", (w, h), 0))).save(heat_path)
    baseline = base / base_count if base_count else 0
    return {"ring": (total / count - baseline) if count else None, "baseline": baseline, "pixels": count, "thing": thing_count, "worst": worst}


if __name__ == "__main__":
    a, b, c, horizon, band = sys.argv[1], sys.argv[2], sys.argv[3], float(sys.argv[4]), float(sys.argv[5])
    heat = sys.argv[6] if len(sys.argv) > 6 else None
    print(json.dumps(ring(a, b, c, horizon, band, heat)))
