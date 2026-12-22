# How much a film's picture flickers in a part of the frame (B405): each frame's lightness against the mean of the frames either side, over the region asked, with its share of change in the two- and four-frame beats.
import argparse
import json
import os
import sys

import numpy as np
from PIL import Image


def frames(folder):
    names = sorted(n for n in os.listdir(folder) if n.startswith("f") and n.endswith((".png", ".jpg")))
    for n in names:
        yield np.asarray(Image.open(os.path.join(folder, n)).convert("RGB"), dtype=np.float32)


def lightness(rgb):
    return rgb @ np.array([0.2126, 0.7152, 0.0722], dtype=np.float32)


def measure(folder, box):
    stack = []
    for rgb in frames(folder):
        h, w = rgb.shape[:2]
        x0, y0, x1, y1 = (int(box[0] * w), int(box[1] * h), int(box[2] * w), int(box[3] * h))
        stack.append(lightness(rgb[y0:y1, x0:x1]))
    if len(stack) < 4:
        return None
    s = np.stack(stack)
    jump = np.abs(s[1:-1] - 0.5 * (s[:-2] + s[2:]))
    spectrum = np.abs(np.fft.rfft(s - s.mean(axis=0), axis=0)) ** 2
    total = spectrum[1:].sum() + 1e-9
    n = s.shape[0]
    bins = np.fft.rfftfreq(n)
    two = spectrum[np.abs(bins - 0.5) < 0.02].sum() / total
    four = spectrum[np.abs(bins - 0.25) < 0.02].sum() / total
    return {
        "mean": float(jump.mean()),
        "p99": float(np.percentile(jump, 99)),
        "over4": float((jump > 4).mean()),
        "beat2": float(two),
        "beat4": float(four),
        "map": jump.mean(axis=0),
    }


def main():
    a = argparse.ArgumentParser()
    a.add_argument("take")
    a.add_argument("--box", action="append", default=[], help="name=x0,y0,x1,y1 as shares of the frame")
    a.add_argument("--heat", help="folder for a heat map a film")
    a.add_argument("--json")
    o = a.parse_args()
    boxes = {}
    for b in o.box or ["all=0,0,1,1"]:
        name, v = b.split("=")
        boxes[name] = [float(x) for x in v.split(",")]
    out = {}
    for film in sorted(d for d in os.listdir(o.take) if d.endswith("-film")):
        folder = os.path.join(o.take, film)
        view = film[:-5]
        for name, box in boxes.items():
            r = measure(folder, box)
            if r is None:
                continue
            m = r.pop("map")
            out[f"{view}/{name}"] = r
            print(f"{view:22s} {name:8s} mean {r['mean']:.2f}  p99 {r['p99']:.1f}  over4 {r['over4']*100:.2f}%  beat2 {r['beat2']:.3f}  beat4 {r['beat4']:.3f}")
            if o.heat and name == list(boxes)[0]:
                os.makedirs(o.heat, exist_ok=True)
                Image.fromarray(np.clip(m * 40, 0, 255).astype(np.uint8)).save(os.path.join(o.heat, f"{view}-{name}.png"))
    if o.json:
        with open(o.json, "w") as f:
            json.dump(out, f, indent=1)


if __name__ == "__main__":
    sys.exit(main())
