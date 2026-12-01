# The village's stand-ins' contact sheet (F50, tools/measure/land/village-standins.mjs): python3 tools/measure/land/village-standins-sheet.py <folder> <metres,...> lays the village's pictures before and after in rows, at the game's view and narrowed, a column a distance, into <folder>/sheet.png.
import os
import sys

from PIL import Image, ImageDraw

CELL_W, CELL_H = 480, 270


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python3 tools/measure/land/village-standins-sheet.py <folder> <metres,...>')
        return 0
    folder = sys.argv[1]
    distances = [int(m) for m in sys.argv[2].split(',')]
    rows = [(kind, mode) for kind in ('', '-zoom') for mode in ('before', 'after')]
    out = Image.new('RGB', (CELL_W * len(distances), CELL_H * len(rows)), (0, 0, 0))
    for r, (kind, mode) in enumerate(rows):
        for c, metres in enumerate(distances):
            path = os.path.join(folder, f'village-{metres}m{kind}-{mode}.png')
            if not os.path.exists(path):
                continue
            cell = Image.open(path).convert('RGB').resize((CELL_W, CELL_H), Image.LANCZOS)
            ImageDraw.Draw(cell).text((6, 4), f'village {mode} {metres} m{" narrowed" if kind else ""}', fill=(255, 255, 0))
            out.paste(cell, (c * CELL_W, r * CELL_H))
    into = os.path.join(folder, 'sheet.png')
    out.save(into)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
