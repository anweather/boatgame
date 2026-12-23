# Two takes of light.mjs set side by side: how far each picture moved, of 255, and a sheet of before, after and the difference eight times over.
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw


def main():
    before, after, sheet, *names = sys.argv[1:]
    rows = []
    for name in names:
        a, b = Path(before) / f"{name}.png", Path(after) / f"{name}.png"
        if not (a.exists() and b.exists()):
            continue
        x, y = Image.open(a).convert("RGB"), Image.open(b).convert("RGB")
        apart = np.abs(np.asarray(x, dtype=np.int16) - np.asarray(y, dtype=np.int16))
        said = f"mean {apart.mean():.3f}, 99th {np.percentile(apart, 99):.0f}, most {apart.max()}, over 4 of 255 {100 * (apart.max(axis=2) > 4).mean():.2f}%"
        print(f"{name}: {'the same to the byte' if apart.max() == 0 else said}")
        rows.append((name, x, y, Image.fromarray(np.minimum(apart * 8, 255).astype(np.uint8)), said if apart.max() else "the same to the byte"))
    if not sheet or not rows:
        return
    w, h = 640, 360
    out = Image.new("RGB", (w * 3, (h + 16) * len(rows)), "black")
    draw = ImageDraw.Draw(out)
    for i, (name, x, y, d, said) in enumerate(rows):
        top = i * (h + 16)
        draw.text((4, top + 2), f"{name}: before, after, the difference times 8 ({said})", fill="white")
        for k, picture in enumerate((x, y, d)):
            out.paste(picture.resize((w, h), Image.LANCZOS), (k * w, top + 16))
    Path(sheet).parent.mkdir(parents=True, exist_ok=True)
    out.save(sheet, quality=82)


main()
