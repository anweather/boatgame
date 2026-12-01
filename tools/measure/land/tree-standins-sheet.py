# The trees' stand-ins' contact sheet (F49, tools/measure/land/tree-standins.mjs): python3 tools/measure/land/tree-standins-sheet.py <folder> <metres,...> lays the home island's and the forest island's pictures before and after in rows, a column a distance, into <folder>/sheet.png.
import os
import sys

from PIL import Image, ImageDraw

CELL_W, CELL_H = 480, 270


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python3 tools/measure/land/tree-standins-sheet.py <folder> <metres,...>')
        return 0
    folder = sys.argv[1]
    distances = [int(m) for m in sys.argv[2].split(',')]
    rows = [(p, m) for p in ('home', 'forest') for m in ('before', 'after')]
    rows = [(p, m) for p, m in rows if os.path.exists(os.path.join(folder, f'{p}-{distances[0]}m-{m}.png'))]
    out = Image.new('RGB', (CELL_W * len(distances), CELL_H * max(1, len(rows))), (0, 0, 0))
    for r, (place, mode) in enumerate(rows):
        for c, metres in enumerate(distances):
            path = os.path.join(folder, f'{place}-{metres}m-{mode}.png')
            if not os.path.exists(path):
                continue
            cell = Image.open(path).convert('RGB').resize((CELL_W, CELL_H), Image.LANCZOS)
            ImageDraw.Draw(cell).text((6, 4), f'{place} {mode} {metres} m', fill=(255, 255, 0))
            out.paste(cell, (c * CELL_W, r * CELL_H))
    into = os.path.join(folder, 'sheet.png')
    out.save(into)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
