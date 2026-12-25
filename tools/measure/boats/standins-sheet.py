# The boats' stand-ins' contact sheet (F48, tools/measure/boats/standins.mjs): python3 tools/measure/boats/standins-sheet.py <folder> <metres,...> lays each boat's pictures before and after, at 60 degrees and narrowed (-near, whole), in rows by distance, each 60 degree one cut to the middle of the picture (the whole picture to 200 m, then a share of it shrinking with the distance, at most a sixteenth) and enlarged pixel for pixel, into <folder>/sheet.png.
import os
import sys

from PIL import Image, ImageDraw

CELL_W, CELL_H = 400, 225


def cut(im, metres):
    w, h = im.size
    share = max(1 / 16, min(1.0, 200.0 / metres))
    cw, ch = max(8, int(w * share)), max(8, int(h * share))
    box = ((w - cw) // 2, (h - ch) // 2, (w + cw) // 2, (h + ch) // 2)
    return im.crop(box).resize((CELL_W, CELL_H), Image.NEAREST if share < 1 else Image.LANCZOS), share


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python3 tools/measure/boats/standins-sheet.py <folder> <metres,...>')
        return 0
    folder = sys.argv[1]
    distances = [int(m) for m in sys.argv[2].split(',')]
    rows = [(b, m) for b in ('ship', 'canoe') for m in ('before', 'after', 'before-near', 'after-near')]
    rows = [(b, m) for b, m in rows if os.path.exists(os.path.join(folder, f'{b}-{distances[0]}m-{m}.png'))]
    out = Image.new('RGB', (CELL_W * len(distances), CELL_H * len(rows)), (0, 0, 0))
    for r, (boat, mode) in enumerate(rows):
        for c, metres in enumerate(distances):
            path = os.path.join(folder, f'{boat}-{metres}m-{mode}.png')
            if not os.path.exists(path):
                continue
            cell, share = cut(Image.open(path).convert('RGB'), 1.0 if mode.endswith('near') else metres)
            ImageDraw.Draw(cell).text((6, 4), f'{boat} {mode} {metres / 1000:g} km' + (f' (x{1 / share:.0f})' if share < 1 else ''), fill=(255, 255, 0))
            out.paste(cell, (c * CELL_W, r * CELL_H))
    into = os.path.join(folder, 'sheet.png')
    out.save(into)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
