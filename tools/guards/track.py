# A boat's drawn place at the dock frame by frame (tools/guards/moored.mjs): from a -guard-watch file, one boat's x, y and z against the dock's head over the frames as three lines on one picture, so a flicker between two places shows as a comb.
import sys

from PIL import Image, ImageDraw


def track(csv_path, raft, out):
    rows = []
    for line in open(csv_path, encoding="utf8").read().splitlines()[1:]:
        f = line.split(",")
        if len(f) >= 9 and f[2] == raft:
            rows.append((int(f[0]), float(f[3]), float(f[4]), float(f[5])))
    rows.sort()
    w, h = 1200, 600
    im = Image.new("RGB", (w, h), (24, 24, 24))
    d = ImageDraw.Draw(im)
    if not rows:
        im.save(out)
        return
    f0, f1 = rows[0][0], rows[-1][0]
    colours = [(240, 120, 100), (120, 220, 120), (120, 160, 250)]
    for k, name in enumerate("xyz"):
        vals = [r[k + 1] for r in rows]
        lo, hi = min(vals), max(vals)
        span = max(hi - lo, 1e-3)
        top = 20 + k * 190
        pts = [(10 + (r[0] - f0) * (w - 20) / max(1, f1 - f0), top + 170 - (r[k + 1] - lo) * 170 / span) for r in rows]
        d.line(pts, fill=colours[k], width=1)
        d.text((14, top), f"{name}: {lo:.2f} to {hi:.2f} m from the dock's head, frames {f0} to {f1}", fill=(230, 230, 230))
    im.save(out)


if __name__ == "__main__":
    track(sys.argv[1], sys.argv[2], sys.argv[3])
